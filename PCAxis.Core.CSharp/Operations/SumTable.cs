using System;

namespace PCAxis.Paxiom.Operations
{
    public class SumTable : IPXOperation
    {

        private OperationsHelper _operationsHelper = new OperationsHelper();

        /// <summary>
        /// Implementation of IPXOperation Execute function
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is SumTableDescription))
            {
                throw new Exception("Parameter not suported");
            }

            return Execute(lhs, (SumTableDescription)rhs);

        }

        /// <summary>
        /// Local Execute function handling the typeCasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, SumTableDescription rhs)
        {
            PXModel sumModel;
            var newModel = oldModel.CreateCopy();
            var newMeta = newModel.Meta;
            var newData = newModel.Data;
            string[] variableCodesToChangeValueOrder;
            Variable newVar;
            ValueType value1;
            ValueType value2;
            ValueType value3;

            if (rhs.SumModel is null & rhs.CalculateWithConstant == false)
            {
                throw new PXOperationException("Invalid operand data.");
            }

            // If exclude and use constant we do not create a new variable
            // Otherwize we validate variable/value data
            if ((rhs.CalculateWithConstant & rhs.KeepValues == false) == false)
            {
                if (rhs.NewVariable is null)
                {
                    throw new PXOperationException("Variable name is missing.");
                }
                if (rhs.NewValue1Code is null | rhs.NewValue1Name is null)
                {
                    throw new PXOperationException("New Variable Value 1 Code or Name is missing.");
                }
                if (rhs.NewValue2Code is null | rhs.NewValue2Name is null)
                {
                    throw new PXOperationException("New Variable Value 2 Code or Name is missing.");
                }
            }

            sumModel = rhs.SumModel;

            if (sumModel is not null)
            {
                // Verify that we have the same variables and values in both models
                variableCodesToChangeValueOrder = _operationsHelper.EnsureSameVariablesAndValues(ref oldModel, ref sumModel);

                // Change value order for any variable code present in the array
                sumModel = _operationsHelper.ChangeValueOrders(oldModel, sumModel, variableCodesToChangeValueOrder);

                // Pivot the model to match oldmodel
                sumModel = _operationsHelper.PivotModelToMatch(oldModel, sumModel);
            }

            // If we are calculating with a constant and are not to keep the original
            // we should not create a new variable.
            if (rhs.KeepValues)
            {
                // Create new Variable and its values
                newVar = new Variable(rhs.NewVariable, PlacementType.Stub);

                value1 = new ValueType(rhs.NewValue1Name);
                PaxiomUtil.SetCode(value1, rhs.NewValue1Code);
                newVar.Values.Add(value1);

                value2 = new ValueType(rhs.NewValue2Name);
                PaxiomUtil.SetCode(value2, rhs.NewValue2Code);

                newVar.Values.Add(value2);

                // Add third value if we are to keep the original table and we are not working with a constant value
                if (rhs.CalculateWithConstant == false)
                {
                    value3 = new ValueType(rhs.NewValue3Name);
                    PaxiomUtil.SetCode(value3, rhs.NewValue3Code);
                    newVar.Values.Add(value3);
                }

                // Insert new Variable first
                newMeta.InsertVariable(0, newVar);
            }
            else
            {
                // Set UNITS
                if (string.IsNullOrEmpty(rhs.Unit))
                {
                    throw new PXOperationException("Unit was expected but missing.");
                }

                if (newMeta.ContentInfo is not null)
                {
                    newMeta.ContentInfo.Units = rhs.Unit;
                }
            }

            // Create space for the new data
            newData.SetMatrixSize(newMeta.GetRowCount(), newMeta.GetRowLength());

            // Loop oldModel and write data for the new values
            int tmpRow;
            double originalValue = 0d;
            double sumModelValue = 0d;
            double calculatedValue = 0d;
            for (int rowIndex = 0, loopTo = oldModel.Data.MatrixRowCount - 1; rowIndex <= loopTo; rowIndex++)
            {
                for (int columnIndex = 0, loopTo1 = oldModel.Data.MatrixColumnCount - 1; columnIndex <= loopTo1; columnIndex++)
                {
                    // Read original value
                    originalValue = oldModel.Data.ReadElement(rowIndex, columnIndex);

                    // Write the original data?
                    if (rhs.KeepValues)
                    {
                        // Value1
                        newData.WriteElement(rowIndex, columnIndex, originalValue);
                    }

                    // Write the selected table data?
                    if (sumModel is not null)
                    {
                        sumModelValue = sumModel.Data.ReadElement(rowIndex, columnIndex);

                        if (rhs.KeepValues)
                        {
                            // Value2
                            tmpRow = rowIndex + oldModel.Data.MatrixRowCount;
                            newData.WriteElement(tmpRow, columnIndex, sumModelValue);
                        }

                        calculatedValue = _operationsHelper.CalculateValue(originalValue, sumModelValue, rhs.Operation, oldModel);
                    }
                    else
                    {
                        // Work with a constant value
                        calculatedValue = _operationsHelper.CalculateValue(originalValue, rhs.ConstantValue, rhs.Operation, oldModel);
                    }

                    // Where do we write the calculated value?
                    if (rhs.KeepValues)
                    {
                        if (sumModel is not null)
                        {
                            // Value3
                            tmpRow = rowIndex + oldModel.Data.MatrixRowCount * 2;
                        }
                        else
                        {
                            // Value2
                            // We are working with a constant
                            tmpRow = rowIndex + oldModel.Data.MatrixRowCount;
                        }
                    }
                    else
                    {
                        // Value1
                        tmpRow = rowIndex;
                    }

                    // Write the calculated value
                    newData.WriteElement(tmpRow, columnIndex, calculatedValue);
                }
            }

            // Create new model, its title and set as complete.
            // newModel = New PXModel(newMeta, newData)
            newModel.Meta.Prune();
            newModel.Meta.CreateTitle();
            newModel.IsComplete = true;

            return newModel;
        }
    }
}