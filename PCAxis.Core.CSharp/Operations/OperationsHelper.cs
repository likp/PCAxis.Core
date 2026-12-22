using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Functionality shared by operations
    /// </summary>
    /// <remarks></remarks>
    public class OperationsHelper
    {
        /// <summary>
        /// Pivots a model to be in the same order as the templateModel
        /// The model to change MUST have the same variables as the current model
        /// </summary>
        /// <param name="templateModel"></param>
        /// <param name="modelToChange"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel PivotModelToMatch(PXModel templateModel, PXModel modelToChange)
        {
            var pivotOperation = new Pivot();
            PivotDescription[] pivotDescriptions;
            PivotDescription pv;
            PXModel pivotedModel;

            pivotDescriptions = new PivotDescription[templateModel.Meta.Variables.Count];

            // REM Loop templateModel variables and add to pivotDescription
            int pivotDescriptionIndex = -1;
            for (int i = 0, loopTo = templateModel.Meta.Variables.Count - 1; i <= loopTo; i++)
            {
                pivotDescriptionIndex += 1;
                pv = new PivotDescription();
                pv.VariableName = templateModel.Meta.Variables[i].Name;
                pv.VariablePlacement = templateModel.Meta.Variables[i].Placement;

                pivotDescriptions[pivotDescriptionIndex] = pv;
            }

            pivotedModel = pivotOperation.Execute(modelToChange, pivotDescriptions);

            return pivotedModel;
        }

        /// <summary>
        /// Use templateModel for changing incoming Models valueorder for the variable codes in the variableCodes array
        /// </summary>
        /// <param name="templateModel">PXModel to change valueorder for</param>
        /// <param name="changeModel">PXModel to change valueorder for</param>
        /// <param name="variableCodes">String array with Variable codes to change value order for</param>
        /// <returns>Changed PXModel</returns>
        /// <remarks></remarks>
        public PXModel ChangeValueOrders(PXModel templateModel, PXModel changeModel, string[] variableCodes)
        {
            PXModel changedModel;
            var changeValueOrderDescription = new ChangeValueOrderDescription();
            var changeValueOrderOperation = new ChangeValueOrder();
            int[] modWeight;

            changedModel = changeModel;
            // Loop variables and compare the value order of the models
            Variable oldVar;
            Variable newVar;
            for (int i = 0, loopTo = variableCodes.Length - 1; i <= loopTo; i++)
            {
                if (variableCodes[i] is null == false)
                {
                    oldVar = templateModel.Meta.Variables.GetByCode(variableCodes[i]);
                    newVar = changeModel.Meta.Variables.GetByCode(variableCodes[i]);

                    modWeight = GetModWeight(oldVar, newVar);
                    changeValueOrderDescription.ModifiedVariableValueWeight = modWeight;
                    changeValueOrderDescription.VariableCode = variableCodes[i];

                    changedModel = changeValueOrderOperation.Execute(changedModel, changeValueOrderDescription);
                }
            }

            return changedModel;
        }

        /// <summary>
        /// Initializes an array to act as a translation service for the value index
        /// </summary>
        /// <param name="templateVariable"></param>
        /// <param name="newVariable"></param>
        /// <remarks></remarks>
        private int[] GetModWeight(Variable templateVariable, Variable newVariable)
        {
            int[] modWeight;
            modWeight = new int[newVariable.Values.Count];

            for (int i = 0, loopTo = newVariable.Values.Count - 1; i <= loopTo; i++)
                modWeight[i] = templateVariable.Values.GetIndexByCode(newVariable.Values[i].Code);

            return modWeight;
        }

        /// <summary>
        /// Check if checkModel has same variables as the templateModel
        /// </summary>
        /// <param name="templateModel"></param>
        /// <param name="checkModel"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool CheckModelVariables(PXModel templateModel, PXModel checkModel)
        {
            // Same number of variables?
            if (templateModel.Meta.Variables.Count != checkModel.Meta.Variables.Count)
            {
                return false;
            }

            // Verify that all variables in model1 is available in checkModel
            Variable tmpVar;
            bool returnValue = true;
            foreach (Variable @var in templateModel.Meta.Variables)
            {
                tmpVar = checkModel.Meta.Variables.GetByCode(@var.Code);
                if (tmpVar is null)
                {
                    returnValue = false;
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Get the first Variable where the Value collection differs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="changeModel"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public Variable GetChangedVariable(PXModel oldModel, PXModel changeModel)
        {
            Variable checkVar;
            Variable returnVar = null;

            foreach (Variable @var in oldModel.Meta.Variables)
            {
                checkVar = changeModel.Meta.Variables.GetByCode(@var.Code);
                // If var.Values.Count <> checkVar.Values.Count Then
                // ' Number of values differ - this is the one
                // returnVar = var
                // Exit For
                // End If

                foreach (ValueType val in checkVar.Values)
                {
                    // If var.Values.GetByCode(val.Code) Is Nothing Then
                    // ' Value in changeModel variable was not found in oldModel variable
                    // ' this is the changed variable
                    // returnVar = var
                    // Exit For
                    // End If
                    if (@var.Values.GetByName(val.ValueString) is null)
                    {
                        // Value in changeModel variable was not found in oldModel variable
                        // this is the changed variable
                        returnVar = @var;
                        break;
                    }
                }
            }

            return returnVar;
        }

        // ''' <summary>
        // ''' Returns a value by code or value .... TODO...
        // ''' </summary>
        // ''' <param name="variable"></param>
        // ''' <param name="value"></param>
        // ''' <returns></returns>
        // ''' <remarks></remarks>
        // Public Shared Function GetValue(ByVal variable As Variable, ByVal value As Value) As Value
        // If variable.Values.IsCodesFictional Then
        // Return variable.Values.GetByName(value.Value)
        // Else
        // Return variable.Values.GetByCode(value.Code)
        // End If
        // End Function

        /// <summary>
        /// Creates a new PXData object
        /// </summary>
        /// <param name="meta">PXMeta object for the model</param>
        /// <returns>
        /// A new PXData object with a datamatrix that corresponds to the number of variables and
        /// values in the PXMeta object
        /// </returns>
        /// <remarks></remarks>
        public PXData CreateData(PXMeta meta)
        {
            int rows = 1;
            int columns = 1;

            for (int i = 0, loopTo = meta.Stub.Count - 1; i <= loopTo; i++)
                rows *= meta.Stub[i].Values.Count;

            for (int i = 0, loopTo1 = meta.Heading.Count - 1; i <= loopTo1; i++)
                columns *= meta.Heading[i].Values.Count;

            var data = new PXData();

            data.SetMatrixSize(rows, columns);

            return data;
        }

        /// <summary>
        /// Get the Value index position for the Sum value
        /// </summary>
        /// <param name="oldVar"></param>
        /// <param name="valueCodes"></param>
        /// <param name="keepValues"></param>
        /// <returns></returns>
        /// <remarks>The value position will be after the last selected item</remarks>
        public int SumVariableCalculateSumValueIndex(Variable oldVar, List<string> valueCodes, bool keepValues)
        {
            int result;
            int tmpIndex;
            int numberOfExistingCodes = 0;

            // sum all
            if (valueCodes.Count == oldVar.Values.Count)
            {
                if (keepValues)
                {
                    return oldVar.Values.Count;
                }
                else
                {
                    return 0;
                }
            }

            int max = 0;
            foreach (string valCode in valueCodes)
            {
                tmpIndex = oldVar.Values.GetIndexByCode(valCode);
                max = Math.Max(max, tmpIndex);
                // When grouping - not all values might be present. We need to keep track of number of existing values
                if (tmpIndex > -1)
                    numberOfExistingCodes = numberOfExistingCodes + 1;
            }
            if (keepValues)
            {
                return max + 1;
            }

            // result = max - valueCodes.Count + 1
            if (numberOfExistingCodes == 0)
            {
                // Special case for grouping - put sum value last
                result = oldVar.Values.Count;
            }
            else
            {
                result = max - numberOfExistingCodes + 1;
            }

            return result;
        }

        /// <summary>
        /// Check that the models has the same variables and values.
        /// Returns an array, emtpy or with variable codes that need to change value order
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="checkModel"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public string[] EnsureSameVariablesAndValues(ref PXModel oldModel, ref PXModel checkModel)
        {
            Variable newVar;
            ValueType newValue;
            string[] variableCodesWithDifferentValueIndexPosition;
            int arrayIndex = 0;
            bool variableAdded;

            variableCodesWithDifferentValueIndexPosition = new string[oldModel.Meta.Variables.Count];

            // Loop variables in oldModel and verify that they are present in the checkModel
            foreach (Variable oldVar in oldModel.Meta.Variables)
            {
                newVar = checkModel.Meta.Variables.GetByCode(oldVar.Code);
                if (newVar is null)
                {
                    throw new PXOperationException("Variable (" + oldVar.Name + ") was missing in the overlay model.");
                }

                if (oldVar.Values.Count != newVar.Values.Count)
                {
                    throw new PXOperationException("Variable (" + oldVar.Name + ") did not have the same values in the overlay model.");
                }

                // Loop oldModel variable values and verify that they are present in checkModel variable values
                variableAdded = false;
                foreach (ValueType oldVal in oldVar.Values)
                {
                    newValue = newVar.Values.GetByCode(oldVal.Code);
                    if (newValue is null)
                    {
                        throw new PXOperationException("Variable (" + oldVar.Name + ") did not have the same values in the overlay model.");
                    }

                    // Check indexposition of the value
                    if (oldVar.Values.IndexOf(oldVal) != newVar.Values.IndexOf(newValue) & variableAdded == false)
                    {
                        variableAdded = true;
                        variableCodesWithDifferentValueIndexPosition[arrayIndex] = oldVar.Code;
                        arrayIndex += 1;
                    }
                }
            }

            return variableCodesWithDifferentValueIndexPosition;
        }

        /// <summary>
        /// Perform operation on firstValue and secondValue
        /// </summary>
        /// <param name="firstValue"></param>
        /// <param name="secondValue"></param>
        /// <param name="operation">+, -, /, *</param>
        /// <param name="model"></param>
        /// <returns>double</returns>
        /// <remarks>If firstValue OR secondValue is equal to PXConstant.DATASYMBOL_1 than PXConstant.DATASYMBOL_1 is returned</remarks>
        public double CalculateValue(double firstValue, double secondValue, SumOperationType operation, PXModel model)
        {
            return CalculateValue(firstValue, secondValue, operation, model, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstValue"></param>
        /// <param name="secondValue"></param>
        /// <param name="operation">+, -, /, *</param>
        /// <param name="model"></param>
        /// <param name="precision">Number of decimals</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public double CalculateValue(double firstValue, double secondValue, SumOperationType operation, PXModel model, int precision)
        {
            double returnValue = 0d;

            // Handle special constant values
            if (Array.IndexOf(PXConstant.ProtectedValues, firstValue) > -1 & Array.IndexOf(PXConstant.ProtectedValues, secondValue) > -1)
            {
                if (firstValue == secondValue)
                {
                    return firstValue; // calculation with same symbol gives the symbol as result
                }
                else
                {
                    return PXConstant.DATASYMBOL_7;
                } // calculation with 2 different datasymbols gives the datasymbolsum as result
            }
            else if (Array.IndexOf(PXConstant.ProtectedValues, firstValue) > -1)
            {
                // No calculation done - the result is the DataSymbol
                if (firstValue == PXConstant.DATASYMBOL_NIL)
                {
                    // Calculate with NIL value as zero
                    firstValue = 0d;
                }
                else
                {
                    return firstValue;
                }
            }
            else if (Array.IndexOf(PXConstant.ProtectedValues, secondValue) > -1)
            {
                // No calculation done - the result is the DataSymbol
                if (secondValue == PXConstant.DATASYMBOL_NIL)
                {
                    // Calculate with NIL value as zero
                    secondValue = 0d;
                }
                else
                {
                    return secondValue;
                }
            }

            switch (operation)
            {
                case SumOperationType.Subtraction:
                    returnValue = firstValue - secondValue;
                    break;
                case SumOperationType.Addition:
                    returnValue = firstValue + secondValue;
                    break;
                case SumOperationType.Division:
                    if (secondValue == 0d)
                    {
                        returnValue = PXConstant.DATASYMBOL_1;
                    }
                    else
                    {
                        // returnValue = Math.Round(firstValue / secondValue)
                        var dataFormatter = new DataFormatter(model);
                        // TODO: blir fel DecimalPrecision
                        returnValue = Math.Round(firstValue / secondValue, precision, dataFormatter.RoundingRule);
                    }

                    break;
                case SumOperationType.Multiplication:
                    returnValue = firstValue * secondValue;
                    break;
            }

            return returnValue;
        }

        /// <summary>
        /// Get the number of decimals to use for the Variable (precision)
        /// </summary>
        /// <param name="var"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public int GetVariablePrecision(Variable @var)
        {
            int dec = 0;

            ValueType val;
            for (int j = 0, loopTo = @var.Values.Count - 1; j <= loopTo; j++)
            {
                val = @var.Values[j];
                dec = Math.Max(val.Precision, dec);
            }

            return dec;
        }

        /// <summary>
        /// Get number of decimals for the value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public int GetNumberOfDecimals(double value)
        {
            int returnValue;

            if (value.ToString().IndexOf(".") < 0 & value.ToString().IndexOf(",") < 0)
            {
                returnValue = 0; // No decimals
            }
            else
            {
                // Get number of decimals
                returnValue = value.ToString("R").Substring(value.ToString().Replace(",", ".").IndexOf(".") + 1).Length;
            }

            return returnValue;
        }

        /// <summary>
        /// How many indexpositions does the Variable at sumVariableIndex span?
        /// </summary>
        /// <param name="variableIndex"></param>
        /// <param name="variables"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public int GetVariableIndexSpan(int variableIndex, Variables variables)
        {
            int sum = 1;
            // Start loop at first variable below the sumvariable
            int loopStart = variableIndex + 1;

            if (loopStart <= variables.Count - 1)
            {
                for (int i = loopStart, loopTo = variables.Count - 1; i <= loopTo; i++)
                    sum *= variables[i].Values.Count;
            }

            return sum;
        }
    }
}