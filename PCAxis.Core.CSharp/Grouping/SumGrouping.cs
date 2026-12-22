using System.Linq;

namespace PCAxis.Paxiom.Operations
{
    public class SumGrouping : IPXOperation
    {

        private PXMeta newMeta;
        private int[][][] indexMatrix;
        private int[] weightArray;
        private PXModel originalModel;
        private PXData newData;

        /// <summary>
        /// Implementation of IPXOperation Execute function
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is SumGroupingDescription))
            {
                throw new PXOperationException("Parameter not supported");
            }

            return Execute(lhs, (SumGroupingDescription)rhs);
        }

        /// <summary>
        /// Execute the grouping operation
        /// </summary>
        /// <param name="oldModel">PXModel object containg the "micro" data</param>
        /// <param name="rhs">Grouping description object</param>
        /// <returns>PXModel object that reflects the state after the grouping operation has been executed</returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, SumGroupingDescription rhs)
        {

            originalModel = oldModel;
            ValidateGrouping(oldModel, rhs);

            newMeta = CreateMeta(oldModel, rhs);
            newData = CreateData(newMeta);
            indexMatrix = CreateIndexMatrix(oldModel, newMeta, rhs);
            weightArray = CreateWeightArray(oldModel);

            int cellIndex = 0;
            SetData(0, new int[newMeta.Variables.Count], ref cellIndex);

            var model = new PXModel(newMeta, newData);
            return model;
        }

        public void SetData(int currentIndex, int[] variableArr, ref int cellIndex)
        {
            variableArr[currentIndex] = 0;
            for (int index = 0, loopTo = newMeta.Variables[currentIndex].Values.Count - 1; index <= loopTo; index++)
            {
                if (currentIndex < newMeta.Variables.Count - 1)
                {
                    SetData(currentIndex + 1, variableArr, ref cellIndex);
                }
                else
                {
                    SetCellValue(variableArr, cellIndex);
                    cellIndex += 1;
                }
                variableArr[currentIndex] += 1;
            }
        }

        public void SetCellValue(int[] variableValueIndexArr, int cellIndex)
        {
            double data = 0d;
            AggregateCellValue(variableValueIndexArr, 0, 0, ref data);
            newData.WriteElement(cellIndex, data);
        }

        /// <summary>
        /// Aggregates all values for a specific cell in the new data
        /// </summary>
        /// <param name="variableValueIndexArr">Array of indecies for vurrent value per variable</param>
        /// <param name="currentVariableIndex">Index of the current variable</param>
        /// <param name="indexSum">sum of the index for all variables</param>
        /// <param name="aggValue">The aggregated value</param>
        /// <remarks></remarks>
        public void AggregateCellValue(int[] variableValueIndexArr, int currentVariableIndex, int indexSum, ref double aggValue)
        {
            int valueIndex = variableValueIndexArr[currentVariableIndex];
            int[] valueArray = indexMatrix[currentVariableIndex][valueIndex];
            if (currentVariableIndex == variableValueIndexArr.Length - 1)
            {
                // We got all values an can calculate the index for the data in original model
                for (int i = 0, loopTo = valueArray.Length - 1; i <= loopTo; i++)
                {
                    if (valueArray[i] == -1)
                    {
                        continue;
                    }
                    int dataIndex = indexSum + valueArray[i] * weightArray[currentVariableIndex];
                    aggValue = PXData.AddElements(aggValue, originalModel.Data.ReadElement(dataIndex));
                }
            }
            else
            {
                for (int i = 0, loopTo1 = valueArray.Length - 1; i <= loopTo1; i++)
                {
                    if (valueArray[i] == -1)
                    {
                        continue;
                    }
                    AggregateCellValue(variableValueIndexArr, currentVariableIndex + 1, indexSum + valueArray[i] * weightArray[currentVariableIndex], ref aggValue);
                }
            }
        }


        /// <summary>
        /// Create PXMeta object. Values will be taken from the grouped variables
        /// </summary>
        /// <param name="oldModel">PXModel object</param>
        /// <param name="rhs">Grouping description object</param>
        /// <returns>The created PXMeta object</returns>
        /// <remarks></remarks>
        private PXMeta CreateMeta(PXModel oldModel, SumGroupingDescription rhs)
        {
            var newMeta = oldModel.Meta.CreateCopy();

            // Create meta with values from grouped variables
            foreach (var groupVar in rhs.GroupVariables)
            {
                var newVar = newMeta.Variables.GetByCode(groupVar.Code);

                newVar.Values.Clear();
                foreach (ValueType Val in groupVar.Values)
                    newVar.Values.Add(Val.CreateCopy());
            }

            return newMeta;
        }

        /// <summary>
        /// Create the data part of the model
        /// </summary>
        /// <param name="newMeta">PXMeta object</param>
        /// <returns>The created PXData object</returns>
        /// <remarks></remarks>
        private PXData CreateData(PXMeta newMeta)
        {
            var newData = new PXData();

            newData.SetMatrixSize(newMeta.GetRowCount(), newMeta.GetRowLength());

            return newData;
        }

        /// <summary>
        /// Create matix containg information about which values that participates in a variable value.
        /// If it is a grouped more than one value may participate to a resulting value.
        /// </summary>
        /// <param name="oldModel">PXModel object</param>
        /// <param name="newMeta">PXMeta object</param>
        /// <param name="rhs">Grouping description object</param>
        /// <returns>The created matrix</returns>
        /// <remarks></remarks>
        private int[][][] CreateIndexMatrix(PXModel oldModel, PXMeta newMeta, SumGroupingDescription rhs)
        {
            // Create array with one entry per variable
            var varArr = new int[newMeta.Variables.Count][][];

            for (int i = 0, loopTo = newMeta.Variables.Count - 1; i <= loopTo; i++)
            {
                var @var = rhs.GroupVariables.GetByCode(newMeta.Variables[i].Code);

                // Create array with one entry per variable value
                var valArr = new int[newMeta.Variables[i].Values.Count][];

                // Create array with one entry for each participating value for the (grouped) value 
                for (int j = 0, loopTo1 = newMeta.Variables[i].Values.Count - 1; j <= loopTo1; j++)
                {

                    if (@var is null | (@var is not null && @var.CurrentGrouping.GroupPres == GroupingIncludesType.SingleValues))
                    {
                        // This is not a grouped variable - each value has only one participating value
                        var partArr = new int[1];
                        partArr[0] = j;
                        valArr[j] = partArr;
                    }
                    else
                    {
                        // This is a grouped value - create array with one entry per participating value
                        int index = j;
                        var @group = @var.CurrentGrouping.Groups.SingleOrDefault(g => (g.GroupCode ?? "") == (@var.Values[index].Code ?? ""));
                        if (group is null || group.ChildCodes.Count == 0)
                        {
                            throw new PXOperationException("TODO: Fix this");
                        }
                        var partArr = new int[group.ChildCodes.Count];
                        for (int k = 0, loopTo2 = group.ChildCodes.Count - 1; k <= loopTo2; k++)
                        {
                            if (!oldModel.Meta.Variables[i].Values.IsCodesFictional)
                            {
                                partArr[k] = oldModel.Meta.Variables[i].Values.GetIndexByCode(group.ChildCodes[k].Code);
                            }
                            else
                            {
                                partArr[k] = oldModel.Meta.Variables[i].Values.GetIndexByName(group.ChildCodes[k].Code);
                            }
                        }
                        valArr[j] = partArr;
                    }
                }
                varArr[i] = valArr;
            }

            return varArr;
        }

        /// <summary>
        /// Create array containg weights for how often the variables are repeated within the data
        /// </summary>
        /// <param name="oldModel">PXModel object</param>
        /// <returns>Array containing the weights</returns>
        /// <remarks></remarks>
        private int[] CreateWeightArray(PXModel oldModel)
        {
            int rowSize = oldModel.Meta.GetRowLength();
            var weightArr = new int[oldModel.Meta.Variables.Count];

            for (int i = 0, loopTo = oldModel.Meta.Stub.Count - 1; i <= loopTo; i++)
            {
                weightArr[i] = rowSize;
                for (int j = i + 1, loopTo1 = oldModel.Meta.Stub.Count - 1; j <= loopTo1; j++)
                    weightArr[i] *= oldModel.Meta.Stub[j].Values.Count;
            }
            for (int i = 0, loopTo2 = oldModel.Meta.Heading.Count - 1; i <= loopTo2; i++)
            {
                weightArr[i + oldModel.Meta.Stub.Count] = 1;
                for (int j = i + 1, loopTo3 = oldModel.Meta.Heading.Count - 1; j <= loopTo3; j++)
                    weightArr[i + oldModel.Meta.Stub.Count] *= oldModel.Meta.Heading[j].Values.Count;
            }

            return weightArr;
        }

        /// <summary>
        /// Validate that it is possible to perform this grouping
        /// </summary>
        /// <param name="model">PXModel object</param>
        /// <param name="rhs">Grouping description</param>
        /// <remarks></remarks>
        private void ValidateGrouping(PXModel model, SumGroupingDescription rhs)
        {
            Variable groupVariable;

            // Ensure that we have the same number of KeepValue information as we have grouped Variables
            if (rhs.GroupVariables.Count != rhs.KeepValues.Count)
            {
                throw new PXOperationException("Number of GroupVariables and number of KeepValue parameters differ.");
            }

            // Check that all grouping variables has values - grouping values does not neccessary match any values in the model
            for (int i = 0, loopTo = model.Meta.Variables.Count - 1; i <= loopTo; i++)
            {
                if (model.Meta.Variables[i].Values.Count == 0)
                {
                    // No Values in a Variable will cause problems...
                    groupVariable = rhs.GroupVariables.GetByCode(model.Meta.Variables[i].Code);
                    if (groupVariable is not null && groupVariable.CurrentGrouping is not null)
                    {
                        throw new PXOperationException("Selected grouping for " + groupVariable.Name + " does not have any matching values in the PXModel");
                    }
                    else
                    {
                        throw new PXOperationException("Variable " + groupVariable.Name + " has no Values");
                    }
                }
            }
        }

    }
}