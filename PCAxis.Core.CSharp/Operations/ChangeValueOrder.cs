
namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Class for handling ChangeValueOrder Operation
    /// </summary>
    /// <remarks></remarks>
    public class ChangeValueOrder : IPXOperation
    {

        #region Private members
        private PMatrixHelper _pMatrixHelper;
        // Private _weightHeading As Integer()
        // Private _weightStub As Integer()
        // Public _modWeight As Integer()
        // Private _oldPMHeading As Integer()
        // Private _oldPMStub As Integer()
        // Private _changedVariablePlacement As PCAxis.Paxiom.PlacementType
        // Private _changedVariableIndex As Integer
        #endregion

        /// <summary>
        /// Implementation of IPXOperation Execute function
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is ChangeValueOrderDescription))
            {
                throw new PXOperationException("Parameter is not supported");
            }

            return Execute(lhs, (ChangeValueOrderDescription)rhs);
        }

        /// <summary>
        /// Local Execute function handling the typeCasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, ChangeValueOrderDescription rhs)
        {
            var newModel = oldModel.CreateCopy();
            var newMeta = newModel.Meta;
            var newData = newModel.Data;

            var oldMeta = oldModel.Meta;
            var oldData = oldModel.Data;

            if (rhs.VariableCode is null)
            {
                throw new PXOperationException("Variable Code was missing.");
            }
            else if (rhs.VariableCode.Length == 0)
            {
                throw new PXOperationException("Variable Code was missing.");
            }

            if (rhs.ModifiedVariableValueWeight is null)
            {
                throw new PXOperationException("Modified Variable Value weight was missing.");
            }

            _pMatrixHelper = new PMatrixHelper(oldModel);

            _pMatrixHelper.ModWeight = rhs.ModifiedVariableValueWeight;

            // REM Insert the variables in new Meta from old Meta and the incoming changevalueorderdescription
            Variable tmpVariable;
            tmpVariable = newModel.Meta.Variables.GetByCode(rhs.VariableCode);
            // Change the value order
            ReorderVariableValues(ref tmpVariable);

            // Remove hierarchy from variable if present
            if (tmpVariable.Hierarchy.IsHierarchy)
            {
                tmpVariable.Hierarchy.Clear();
            }

            // Where is our variable placed - stub or head
            _pMatrixHelper.ChangedVariablePlacement = tmpVariable.Placement;

            // Keep track of changeVariables index in the stub/head collection
            if (tmpVariable.Placement == PlacementType.Stub)
            {
                _pMatrixHelper.ChangedVariableIndex = newMeta.Stub.IndexOf(tmpVariable);
            }
            else
            {
                _pMatrixHelper.ChangedVariableIndex = newMeta.Heading.IndexOf(tmpVariable);
            }

            // Create space for the new data
            newData.SetMatrixSize(newMeta.GetRowCount(), newMeta.GetRowLength());

            // Setup the new matrix
            SetupNewMatrix(ref oldModel, ref newData);

            // newModel = New PXModel(newMeta, newData)
            newModel.Meta.CreateTitle();
            newModel.IsComplete = true;

            return newModel;
        }


        #region Private functions/subs
        /// <summary>
        /// Change value order for incoming variable based on the _modWeight array
        /// </summary>
        /// <param name="var"></param>
        /// <remarks></remarks>
        private void ReorderVariableValues(ref Variable @var)
        {
            Variable tmpVar;
            ValueType[] valueArr = new ValueType[@var.Values.Count];

            // Copy the Original Variable
            tmpVar = @var.CreateCopy();
            // Clear the original
            @var.RecreateValues();

            // Now place them in new order
            for (int index = 0, loopTo = _pMatrixHelper.ModWeight.Length - 1; index <= loopTo; index++)
                valueArr[_pMatrixHelper.ModWeight[index]] = tmpVar.Values[index].CreateCopy();
            // and put them back
            for (int index = 0, loopTo1 = _pMatrixHelper.ModWeight.Length - 1; index <= loopTo1; index++)
                @var.Values.Add(valueArr[index]);
        }
        /// <summary>
        /// Move values from old matrix to new matrix
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="newData"></param>
        /// <remarks></remarks>
        private void SetupNewMatrix(ref PXModel oldModel, ref PXData newData)
        {
            var row = new double[oldModel.Data.MatrixColumnCount];
            var nrIndex = default(int);
            var ncIndex = default(int);
            double de;
            bool newValuesInserted = false;

            // Loop all rows/columns in the old matrix.
            // Move value to new matrix using new matrix position where applicable
            for (int rowIndex = 0, loopTo = oldModel.Data.MatrixRowCount - 1; rowIndex <= loopTo; rowIndex++)
            {
                // Setup help array for Stub
                // CalcStubWeights(rowIndex, oldModel.Meta.Stub)
                _pMatrixHelper.CalcStubWeightsForModWeight(rowIndex);
                for (int columnIndex = 0, loopTo1 = oldModel.Data.MatrixColumnCount - 1; columnIndex <= loopTo1; columnIndex++)
                {
                    // Setup help array for Head
                    // CalcHeadingWeights(columnIndex, oldModel.Meta.Heading)
                    _pMatrixHelper.CalcHeadingWeightsForModWeight(columnIndex);

                    // Get value from old matrix
                    de = oldModel.Data.ReadElement(rowIndex, columnIndex);

                    // Calculate index for the new matrix
                    // CalcXIndexes(nrIndex, ncIndex)
                    _pMatrixHelper.CalculateIndex(ref nrIndex, ref ncIndex);

                    newData.WriteElement(nrIndex, ncIndex, de);
                    newData.WriteDataNoteCellElement(nrIndex, ncIndex, oldModel.Data.ReadDataCellNoteElement(rowIndex, columnIndex));
                }

            }
        }
        #endregion
    }
}