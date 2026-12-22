using System;
using Microsoft.VisualBasic;

namespace PCAxis.Paxiom.Operations
{
    public class Sum : IPXOperation
    {

        private OperationsHelper _operationsHelper = new OperationsHelper();
        private PMatrixHelper _PMatrixHelper;

        /// <summary>
        /// Implementation of IPXOperation Execute function
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is SumDescription))
            {
                throw new Exception("Parameter not suported");
            }

            return Execute(lhs, (SumDescription)rhs);
        }

        /// <summary>
        /// Local Execute function handling the typeCasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, SumDescription rhs)
        {
            var newModel = oldModel.CreateCopy();
            var newMeta = newModel.Meta;
            var newData = newModel.Data;

            // Get sum variable from old and new meta
            var oldSumVar = oldModel.Meta.Variables.GetByCode(rhs.VariableCode);
            var newsumVar = newMeta.Variables.GetByCode(rhs.VariableCode);

            // Check if we have a valid selection in the SumDescription
            string check = IsSumDescriptionValidForOperation(rhs, oldSumVar);
            if (check.Length > 0)
            {
                throw new PXOperationException(check);
            }

            // If we should not keepValues, remove them from newSumVar
            if (rhs.KeepValues == false)
            {
                for (int i = newsumVar.Values.Count - 1; i >= 0; i -= 1)
                {
                    // If the value is in the sum
                    if (rhs.ValueCodes.Contains(newsumVar.Values[i].Code))
                    {
                        // Remove Value
                        newsumVar.Values.RemoveAt(i);
                    }
                }
            }

            // Validate elimination info
            if (rhs.KeepValues == false)
            {
                if (newsumVar.EliminationValue is null)
                {
                    // If no EliminationValue exists all values must be selected
                    newsumVar.Elimination = false;
                }
                else if (newsumVar.Values.GetByName(newsumVar.EliminationValue.ValueString) is null)
                {
                    // If EliminationValue exists that value must be selected
                    newsumVar.Elimination = false;
                    newsumVar.EliminationValue = null;
                }
            }
            else if (newsumVar.Elimination & newsumVar.EliminationValue is null)
            {
                newsumVar.Elimination = false;
            }

            // Create the sum value and add to Variable from new Meta
            var newValue = new ValueType(rhs.NewValueName, newModel.Meta.NumberOfLanguages - 1);
            PaxiomUtil.SetCode(newValue, rhs.NewValueCode);

            // Set precision for division or if we multiply with decimal constan
            if (rhs.Operation == SumOperationType.Division)
            {
                newValue.Precision = 2;
            }
            else if (rhs.CalculateWithConstant & _operationsHelper.GetNumberOfDecimals(rhs.ConstantValue) > 0)
            {
                newValue.Precision = _operationsHelper.GetNumberOfDecimals(rhs.ConstantValue);
            }

            // Make sure that the new valuecode is not already in the variable
            if (newsumVar.Values.GetByCode(newValue.Code) is not null)
            {
                throw new PXOperationException("The new value code was not unique");
            }

            if (rhs.Operation == SumOperationType.Grouping & rhs.GroupedVariableIndex > -1)
            {
                newsumVar.Values.Insert(rhs.GroupedVariableIndex, newValue);
            }
            else
            {
                newsumVar.Values.Insert(_operationsHelper.SumVariableCalculateSumValueIndex(oldSumVar, rhs.ValueCodes, rhs.KeepValues), newValue);
            }

            // Create space for the new data
            newData.SetMatrixSize(newMeta.GetRowCount(), newMeta.GetRowLength());

            // Init pmatrix helper
            _PMatrixHelper = new PMatrixHelper(oldModel);

            // Initialize for use with sum functionality
            _PMatrixHelper.SumVariableInit(oldSumVar, rhs.ValueCodes, rhs.KeepValues, newMeta);

            // Transfer data to newData
            _PMatrixHelper.SumVariableTransferData(ref newData, newsumVar, rhs);

            // Set precision on new value to same as highest precision in the sumvariables
            int precision = 0;
            var newVal = newsumVar.Values.GetByCode(rhs.NewValueCode);
            if (newVal is not null)
            {
                foreach (ValueType sumValue in newsumVar.Values)
                {
                    if (sumValue.Precision > precision)
                    {
                        precision = sumValue.Precision;
                    }
                }
                newVal.Precision = precision;
            }



            // If the sum funktion was for all values + to exclude original values we should remove the sumvariable
            // This is indicated in the DoEliminationForSumAll parameter.
            if (rhs.DoEliminationForSumAll & newsumVar.Values.Count == 1)
            {
                // Remove sum variable
                newMeta.RemoveVariable(newsumVar);
            }

            // Remove hierarchy if present
            if (newsumVar.Hierarchy.IsHierarchy)
            {
                newsumVar.Hierarchy.Clear();
            }

            // Create model to return
            newModel.Meta.Prune();
            newModel.Meta.CreateTitle();
            newModel.IsComplete = true;

            return newModel;

        }

        /// <summary>
        /// Check if the SumDescription comply to the rules for using the Sum operation
        /// </summary>
        /// <param name="rhs"></param>
        /// <returns>string to be used as Exception message</returns>
        /// <remarks>Several error messages are separated with vbCrLf</remarks>
        public string IsSumDescriptionValidForOperation(SumDescription rhs, Variable oldSumVar)
        {
            string returnValue = string.Empty;

            foreach (ValueType val in oldSumVar.Values)
            {
                if (!(rhs.Operation == SumOperationType.Grouping))
                {
                    if ((val.Text ?? "") == (rhs.NewValueName ?? ""))
                    {
                        returnValue += "Value name already exists.";
                        break;
                    }
                }
                if ((val.Code ?? "") == (rhs.NewValueCode ?? ""))
                {
                    returnValue += "Value code already exists.";
                    break;
                }
            }

            if (rhs.ValueCodes.Count == 0)
            {
                if (returnValue.Length > 0)
                    returnValue += Constants.vbCrLf;
                returnValue += "Select one value together with a Constant OR select two values";
            }
            else if (rhs.ValueCodes.Count == 1)
            {
                if (rhs.Operation != SumOperationType.Addition & rhs.Operation != SumOperationType.Grouping)
                {
                    // There should be one value and calculate with constant
                    if (!rhs.CalculateWithConstant)
                    {
                        if (returnValue.Length > 0)
                            returnValue += Constants.vbCrLf;
                        returnValue += "Select one value and set the Constant OR select two values";
                    }
                }
            }
            else // Two or more values selected
            {
                // Only addition is possible with more than two values
                if (rhs.ValueCodes.Count > 2)
                {
                    if (rhs.Operation != SumOperationType.Addition & rhs.Operation != SumOperationType.Grouping)
                    {
                        if (returnValue.Length > 0)
                            returnValue += Constants.vbCrLf;
                        returnValue += "This operationType supports a maximum of two values to operate on.";
                    }
                }

                if (rhs.CalculateWithConstant)
                {
                    if (returnValue.Length > 0)
                        returnValue += Constants.vbCrLf;
                    returnValue += "Only one value is allowed to be selected together with a constant.";
                }
            }

            return returnValue;
        }
    }

}