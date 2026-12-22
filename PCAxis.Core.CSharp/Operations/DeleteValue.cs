
namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Operation that deletes values from a PXModel object
    /// </summary>
    /// <remarks></remarks>
    public class DeleteValue : IPXOperation
    {

        #region Private members
        private OperationsHelper _operationsHelper = new OperationsHelper();
        private PMatrixHelper _pMatrixHelper;
        #endregion

        #region Public methods
        /// <summary>
        /// Executes the Delete Value operation
        /// </summary>
        /// <param name="lhs">The PXModel object to delete values from</param>
        /// <param name="rhs">Object containing the selection matrix</param>
        /// <returns>A new PXModel object with the selected values deleted</returns>
        /// <remarks>
        /// Throws a PXOperationException if the type of the rhs parameter is others than Selection()
        /// </remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is Selection[]))
            {
                throw new PXOperationException("Paramater not suported");
            }

            return Execute(lhs, (Selection[])rhs);
        }

        /// <summary>
        /// Executes the Delete Value operation
        /// </summary>
        /// <param name="oldModel">The PXModel object to delete values from</param>
        /// <param name="selection">Selection matrix containing the values to delete</param>
        /// <returns>A new PXModel object with the selected values deleted</returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, Selection[] selection)
        {
            PXModel newModel;
            PXMeta newMeta;
            PXData newData;
            Variable @var;
            ValueType val;
            Selection s;
            bool ok;
            int valIndex;
            ValueType valOld;
            ValueType valNew;
            int row = 0;
            int col = 0;
            double theValue;

            if (!VerifyDelete(selection))
            {
                return oldModel;
            }

            // Copy Meta 
            newMeta = oldModel.Meta.CreateCopy();
            foreach (Variable variable in newMeta.Variables)
                VerifyVariableDelete(variable, selection);

            // Delete selected values from Meta
            for (int index = 0, loopTo = selection.Length - 1; index <= loopTo; index++)
            {
                s = selection[index];
                if (s.ValueCodes.Count > 0)
                {
                    @var = newMeta.Variables.GetByCode(s.VariableCode);
                    for (int i = 0, loopTo1 = s.ValueCodes.Count - 1; i <= loopTo1; i++)
                    {
                        val = @var.Values.GetByCode(s.ValueCodes[i]);
                        if (val is not null)
                        {
                            // Check if it is the elimination value
                            if (@var.EliminationValue is not null)
                            {
                                if (@var.EliminationValue.Equals(val))
                                {
                                    @var.EliminationValue = null;
                                    @var.Elimination = false;
                                }
                            }
                            else
                            {
                                // If Eliminationvalue is nothing then elimination is always false when
                                // a value Is deleted
                                @var.Elimination = false;
                            }
                            // Remove the value
                            @var.Values.Remove(val);

                            // Remove hierarchy from variable if present
                            if (@var.Hierarchy.IsHierarchy)
                            {
                                @var.Hierarchy.Clear();
                            }
                        }
                    }
                    // Rebuild the Timevaluestring to match the values
                    @var.BuildTimeValuesString();
                }
            }

            // Removed this prune because it can remove content variables before we are ready
            // newMeta.Prune()

            // Create matrix for new Data
            newData = _operationsHelper.CreateData(newMeta);

            // InitializeHelpMatrixes(oldModel)
            _pMatrixHelper = new PMatrixHelper(oldModel);

            // Read from old Data, write to new Data
            for (int rowIndex = 0, loopTo2 = oldModel.Data.MatrixRowCount - 1; rowIndex <= loopTo2; rowIndex++)
            {
                ok = true;
                // Identify variable values for this row
                // IdentifyStubValues(rowIndex, oldModel.Meta.Stub)
                _pMatrixHelper.CalcStubWeights(rowIndex);

                // Verify that all variable values in the Stub for this row in the old meta
                // exists in the new meta. If not, the data from this datarow shold not be copied to the
                // new data.
                for (int i = 0, loopTo3 = oldModel.Meta.Stub.Count - 1; i <= loopTo3; i++)
                {
                    // valIndex = _stubValues(i)
                    valIndex = _pMatrixHelper.StubVariablesValueIndex[i];

                    valOld = oldModel.Meta.Stub[i].Values[valIndex];
                    valNew = newMeta.Stub[i].Values.GetByCode(valOld.Code);
                    if (valNew is null)
                    {
                        ok = false;
                        break;
                    }
                }

                if (ok)
                {
                    // All stubvalues for this row exists in the new meta!
                    col = 0;
                    for (int colIndex = 0, loopTo4 = oldModel.Data.MatrixColumnCount - 1; colIndex <= loopTo4; colIndex++)
                    {
                        ok = true;
                        // Identify variable values for this column
                        // IdentifyHeadingValues(colIndex, oldModel.Meta.Heading)
                        _pMatrixHelper.CalcHeadingWeights(colIndex);

                        // Verify that all variable values in the heading for this column in the old meta
                        // exists in the new meta. If not, the data from this datacolumn should not be
                        // copied to the new data.
                        for (int i = 0, loopTo5 = oldModel.Meta.Heading.Count - 1; i <= loopTo5; i++)
                        {
                            // valIndex = _headingValues(i)
                            valIndex = _pMatrixHelper.HeadVariablesValueIndex[i];

                            valOld = oldModel.Meta.Heading[i].Values[valIndex];
                            valNew = newMeta.Heading[i].Values.GetByCode(valOld.Code);
                            if (valNew is null)
                            {
                                ok = false;
                                break;
                            }
                        }

                        if (ok)
                        {
                            // All Stubvalues for this row and all Headingvalues for this column exist in new meta.
                            // - The value shall be copied to the new data!

                            // Read from old data
                            theValue = oldModel.Data.ReadElement(rowIndex, colIndex);
                            // Write to new data
                            newData.WriteElement(row, col, theValue);
                            // write new datanotecell
                            newData.WriteDataNoteCellElement(row, col, oldModel.Data.ReadDataCellNoteElement(rowIndex, colIndex));
                            col = col + 1; // Increment which column to write to
                        }
                    }
                    row = row + 1; // Increment which row to write to
                }
            }

            // Create new model to return
            newModel = new PXModel(newMeta, newData);
            newModel.Meta.Prune();
            newModel.IsComplete = true;
            newData.UseDataCellMatrix = oldModel.Data.UseDataCellMatrix;
            return newModel;
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Verifies that at least one value is selected for deletion
        /// </summary>
        /// <param name="selection">The selection matrix containing the values to delete</param>
        /// <returns>True if at least one value is selected for deletion, else false</returns>
        /// <remarks></remarks>
        private bool VerifyDelete(Selection[] selection)
        {
            foreach (Selection sel in selection)
            {
                if (sel.ValueCodes.Count > 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Check that not all values for a variable are selected for removal.
        /// Every variable must have at least one value
        /// </summary>
        /// <param name="variable">Variable in old Meta to verify deletion for</param>
        /// <param name="selection">The selection matix containing the values to delete</param>
        /// <remarks>
        /// Throws a PXOperationException if all values for the variable are selected for removal.
        /// </remarks>
        private void VerifyVariableDelete(Variable variable, Selection[] selection)
        {
            foreach (Selection sel in selection)
            {
                if (variable.Code.Equals(sel.VariableCode))
                {
                    if (variable.Values.Count == sel.ValueCodes.Count)
                    {
                        throw new PXOperationException("Every variable must have at least one value");
                    }
                    break;
                }
            }
        }
        #endregion

    }

}