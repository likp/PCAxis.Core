
namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Class for handling LinkWithTable Operation
    /// </summary>
    /// <remarks>
    /// The linkWithTable Operation identifies the values by name.
    /// As a result of this the two models that participates in the operation must contain
    /// exactly the same languages.
    /// </remarks>
    public class LinkWithTable : IPXOperation
    {
        #region Private variables
        private PMatrixHelper _PMatrixHelperOldModel;
        private PMatrixHelper _PMatrixHelperLinkModel;
        private OperationsHelper _operationsHelper = new OperationsHelper();
        private Variable _changedVariable;
        private PlacementType _changeVariablePlacement;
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
            if (!(rhs is LinkWithTableDescription))
            {
                throw new PXOperationException("Parameter is not supported");
            }

            return Execute(lhs, (LinkWithTableDescription)rhs);
        }

        /// <summary>
        /// Execute function handling the typecasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, LinkWithTableDescription rhs)
        {
            PXModel linkModel;

            var newModel = oldModel.CreateCopy();
            var newMeta = newModel.Meta;
            var newData = newModel.Data;

            var oldMeta = oldModel.Meta;
            var oldData = oldModel.Data;

            int changedVariableIndex;
            int indexPositionChange;

            int newValueIndex;
            int oldValueIndex;
            ValueType valOld;
            ValueType valNew;
            var calculatedIndexChange = default(int);
            // Dim valueShiftInterval As Integer
            double matrixValue;
            var writeRow = default(int);
            var writeColumn = default(int);


            if (rhs.LinkWithTableModel is null)
            {
                throw new PXOperationException("Model for table to link in was missing.");
            }

            linkModel = rhs.LinkWithTableModel;

            if (!CheckLanguages(oldModel, linkModel))
            {
                throw new PXOperationException("The models must have the same language(s)");
            }

            // Create a helper for the oldModel
            _PMatrixHelperOldModel = new PMatrixHelper(oldModel);

            // Check that variable selection is the same in both models
            if (_operationsHelper.CheckModelVariables(oldModel, linkModel) == false)
            {
                throw new PXOperationException("The models has different variable selections.");
            }

            // Get the variable with different values
            _changedVariable = _operationsHelper.GetChangedVariable(oldModel, linkModel);

            if (_changedVariable is null)
            {
                // Nothing new - return the linkmodel pivoted to match the oldModel
                return _operationsHelper.PivotModelToMatch(oldModel, linkModel);
            }

            // Prepare the linkModel
            linkModel = PrepareLinkModel(ref oldModel, ref linkModel);

            _changeVariablePlacement = _changedVariable.Placement;

            // Add values that are not present in the oldModel
            Variable tmpVariable;
            for (int i = 0, loopTo = newModel.Meta.Variables.Count - 1; i <= loopTo; i++)
            {
                tmpVariable = newModel.Meta.Variables[i];

                if ((tmpVariable.Code ?? "") == (_changedVariable.Code ?? ""))
                {
                    // Add value from the linkModel to the new Model --> expanding the matrix in meta
                    foreach (ValueType v in linkModel.Meta.Variables.GetByCode(tmpVariable.Code).Values)
                    {
                        // Only add values we do not have
                        // If tmpVariable.Values.GetByCode(v.Code) Is Nothing Then
                        // tmpVariable.Values.Add(v.CreateCopy())
                        // End If
                        if (tmpVariable.Values.GetByName(v.ValueString) is null)
                        {
                            if (tmpVariable.Values.IsCodesFictional)
                            {
                                // Values may have the same fictional codes but different values...
                                var tmpValue = v.CreateCopy();
                                PaxiomUtil.SetCode(tmpValue, null);
                                tmpVariable.Values.Add(tmpValue);
                                tmpVariable.Values.SetFictionalCodes();
                            }
                            else
                            {
                                tmpVariable.Values.Add(v.CreateCopy());
                            }
                        }
                    }
                }
            }

            // Create space for the new data
            newData.SetMatrixSize(newMeta.GetRowCount(), newMeta.GetRowLength());

            // Pivot linkmodel to be same as oldModel
            linkModel = _operationsHelper.PivotModelToMatch(oldModel, linkModel);

            // How many columns/rows does the changed variable span?
            if (_changeVariablePlacement == PlacementType.Heading)
            {
                changedVariableIndex = newMeta.Heading.IndexOf(newMeta.Heading.GetByCode(_changedVariable.Code));
                indexPositionChange = _operationsHelper.GetVariableIndexSpan(changedVariableIndex, newMeta.Heading);
            }
            else
            {
                changedVariableIndex = newMeta.Stub.IndexOf(newMeta.Stub.GetByCode(_changedVariable.Code));
                indexPositionChange = _operationsHelper.GetVariableIndexSpan(changedVariableIndex, newMeta.Stub);
            }

            // Set newmeta to the helper to be able to calculate the new position
            _PMatrixHelperOldModel.NewMeta = newMeta;


            // Loop original model and transfer data
            for (int rowIndex = 0, loopTo1 = oldData.MatrixRowCount - 1; rowIndex <= loopTo1; rowIndex++)
            {
                // Calculate stub weights
                _PMatrixHelperOldModel.CalcStubWeights(rowIndex);

                // Calculate the indexpositionchange if changed variable is in the stub
                if (_changeVariablePlacement == PlacementType.Stub)
                {
                    newValueIndex = -1;
                    calculatedIndexChange = 0;
                    // check the sumvariable value for this row
                    oldValueIndex = _PMatrixHelperOldModel.StubVariablesValueIndex[changedVariableIndex];

                    valOld = oldModel.Meta.Stub[changedVariableIndex].Values[oldValueIndex];
                    valNew = newMeta.Stub[changedVariableIndex].Values.GetByCode(valOld.Code);

                    // valueShiftInterval = _PMatrixHelperOldModel.PMStub(changedVariableIndex + 1)

                    // Check if the value has moved in meta
                    if (valNew is not null)
                    {
                        newValueIndex = newMeta.Stub[changedVariableIndex].Values.IndexOf(valNew);

                        if (newValueIndex < oldValueIndex)
                        {
                            // calculate the position change
                            calculatedIndexChange -= (oldValueIndex - newValueIndex) * indexPositionChange;
                        }
                        else if (newValueIndex > oldValueIndex)
                        {
                            calculatedIndexChange += (newValueIndex - oldValueIndex) * indexPositionChange;
                        }
                    }
                }

                // Columns
                for (int columnIndex = 0, loopTo2 = oldData.MatrixColumnCount - 1; columnIndex <= loopTo2; columnIndex++)
                {
                    // Calculate heading weights
                    _PMatrixHelperOldModel.CalcHeadingWeights(columnIndex);

                    // Calculate the indexpositionchange if changed variable is in the heading
                    if (_changeVariablePlacement == PlacementType.Heading)
                    {
                        newValueIndex = -1;
                        calculatedIndexChange = 0;
                        // check the sumvariable value for this col
                        oldValueIndex = _PMatrixHelperOldModel.HeadVariablesValueIndex[changedVariableIndex];

                        valOld = oldModel.Meta.Heading[changedVariableIndex].Values[oldValueIndex];
                        valNew = newMeta.Heading[changedVariableIndex].Values.GetByCode(valOld.Code);

                        // valueShiftInterval = _PMatrixHelperOldModel.PMHeading(changedVariableIndex + 1)

                        // Check if the value has moved in meta
                        if (valNew is not null)
                        {
                            newValueIndex = newMeta.Heading[changedVariableIndex].Values.IndexOf(valNew);

                            if (newValueIndex < oldValueIndex)
                            {
                                // calculate the position change
                                calculatedIndexChange -= (oldValueIndex - newValueIndex) * indexPositionChange;
                            }
                            else if (newValueIndex > oldValueIndex)
                            {
                                calculatedIndexChange += (newValueIndex - oldValueIndex) * indexPositionChange;
                            }
                        }
                    }

                    // Read from old matrix
                    matrixValue = oldData.ReadElement(rowIndex, columnIndex);

                    // Calculate index
                    _PMatrixHelperOldModel.CalculateIndexForNewMeta(ref writeRow, ref writeColumn);

                    // Do we need to adjust the index position?
                    if (calculatedIndexChange != 0)
                    {
                        if (_changeVariablePlacement == PlacementType.Heading)
                        {
                            writeColumn += calculatedIndexChange;
                        }
                        else
                        {
                            writeRow += calculatedIndexChange;
                        }
                    }

                    newData.WriteElement(writeRow, writeColumn, matrixValue);
                }

            }

            // Create PMatrix helper for the linkmodel
            _PMatrixHelperLinkModel = new PMatrixHelper(linkModel);
            // And set the newmeta to be able to calculate the new posision
            _PMatrixHelperLinkModel.NewMeta = newMeta;

            // Loop linkmodel and transfer data not available in oldmodel
            for (int rowIndex = 0, loopTo3 = linkModel.Data.MatrixRowCount - 1; rowIndex <= loopTo3; rowIndex++)
            {
                // Calculate stub weights
                _PMatrixHelperLinkModel.CalcStubWeights(rowIndex);

                // Calculate the indexpositionchange if changed variable is in the stub
                if (_changeVariablePlacement == PlacementType.Stub)
                {
                    newValueIndex = -1;
                    calculatedIndexChange = 0;
                    // check the sumvariable value for this row
                    oldValueIndex = _PMatrixHelperLinkModel.StubVariablesValueIndex[changedVariableIndex];

                    valOld = linkModel.Meta.Stub[changedVariableIndex].Values[oldValueIndex];
                    // valNew = newMeta.Stub(changedVariableIndex).Values.GetByCode(valOld.Code)
                    valNew = newMeta.Stub[changedVariableIndex].Values.GetByName(valOld.ValueString);

                    // valueShiftInterval = _PMatrixHelperLinkModel.PMStub(changedVariableIndex + 1)

                    // Check if the value has moved in meta
                    if (valNew is not null)
                    {
                        newValueIndex = newMeta.Stub[changedVariableIndex].Values.IndexOf(valNew);

                        if (newValueIndex < oldValueIndex)
                        {
                            // calculate the position change
                            calculatedIndexChange -= (oldValueIndex - newValueIndex) * indexPositionChange;
                        }
                        else if (newValueIndex > oldValueIndex)
                        {
                            calculatedIndexChange += (newValueIndex - oldValueIndex) * indexPositionChange;
                        }
                    }
                }

                // Columns
                for (int columnIndex = 0, loopTo4 = linkModel.Data.MatrixColumnCount - 1; columnIndex <= loopTo4; columnIndex++)
                {
                    // Calculate heading weights
                    _PMatrixHelperLinkModel.CalcHeadingWeights(columnIndex);

                    // Calculate the indexpositionchange if changed variable is in the heading
                    if (_changeVariablePlacement == PlacementType.Heading)
                    {
                        newValueIndex = -1;
                        calculatedIndexChange = 0;
                        // check the sumvariable value for this col
                        oldValueIndex = _PMatrixHelperLinkModel.HeadVariablesValueIndex[changedVariableIndex];

                        valOld = linkModel.Meta.Heading[changedVariableIndex].Values[oldValueIndex];
                        // valNew = newMeta.Heading(changedVariableIndex).Values.GetByCode(valOld.Code)
                        valNew = newMeta.Heading[changedVariableIndex].Values.GetByName(valOld.ValueString);

                        // valueShiftInterval = _PMatrixHelperLinkModel.PMHeading(changedVariableIndex + 1)

                        // Check if the value has moved in meta
                        if (valNew is not null)
                        {
                            newValueIndex = newMeta.Heading[changedVariableIndex].Values.IndexOf(valNew);

                            if (newValueIndex < oldValueIndex)
                            {
                                // calculate the position change
                                calculatedIndexChange -= (oldValueIndex - newValueIndex) * indexPositionChange;
                            }
                            else if (newValueIndex > oldValueIndex)
                            {
                                calculatedIndexChange += (newValueIndex - oldValueIndex) * indexPositionChange;
                            }
                        }
                    }


                    // Read from old matrix
                    matrixValue = linkModel.Data.ReadElement(rowIndex, columnIndex);

                    // Calculate index
                    _PMatrixHelperLinkModel.CalculateIndexForNewMeta(ref writeRow, ref writeColumn);

                    // Do we need to adjust the index position?
                    if (calculatedIndexChange != 0)
                    {
                        if (_changeVariablePlacement == PlacementType.Heading)
                        {
                            writeColumn += calculatedIndexChange;
                        }
                        else
                        {
                            writeRow += calculatedIndexChange;
                        }
                    }

                    newData.WriteElement(writeRow, writeColumn, matrixValue);
                }
            }

            // Copy notes
            CopyNotes(newMeta, linkModel);

            newModel = new PXModel(newMeta, newData);
            newModel.Meta.CreateTitle();

            return newModel;
        }

        /// <summary>
        /// Check that the models has the same variables and values.
        /// Returns an array, emtpy or with variable codes that need to change value order
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="checkModel"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        private PXModel PrepareLinkModel(ref PXModel oldModel, ref PXModel checkModel)
        {
            Variable newVar;
            ValueType newValue;
            string[] variableCodesWithDifferentValueIndexPosition;
            int arrayIndex = 0;
            bool variableAdded;
            Selection valueSelection = null;

            variableCodesWithDifferentValueIndexPosition = new string[oldModel.Meta.Variables.Count];

            // Loop variables in oldModel and verify that they are present in the checkModel
            foreach (Variable oldVar in oldModel.Meta.Variables)
            {
                newVar = checkModel.Meta.Variables.GetByCode(oldVar.Code);

                // Check all variables except the changed variable
                if ((oldVar.Code ?? "") != (_changedVariable.Code ?? ""))
                {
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
                else
                {
                    // Get valuecollection for changed variable.
                    // Used to remove values from checkModel that exist in the oldModel
                    valueSelection = new Selection(newVar.Code);
                    foreach (ValueType v in newVar.Values)
                    {
                        // If (oldVar.Values.GetByCode(v.Code) Is Nothing) = False Then
                        // ' Value exist in oldModel variable - add to selection for removal from checkModel
                        // valueSelection.ValueCodes.Add(v.Code)
                        // End If
                        if (oldVar.Values.GetByName(v.ValueString) is null == false)
                        {
                            // Value exist in oldModel variable - add to selection for removal from checkModel
                            valueSelection.ValueCodes.Add(v.Code);
                        }
                    }
                }
            }

            // Remove the values that were present in both oldModel and checkModel for the changedVariable
            if (valueSelection.ValueCodes.Count > 0)
            {
                var s = new Selection[1];
                s[0] = valueSelection;

                var deleteValueOperation = new DeleteValue();
                checkModel = deleteValueOperation.Execute(checkModel, s);
            }

            // Change value order for any variable code present in the array
            checkModel = _operationsHelper.ChangeValueOrders(oldModel, checkModel, variableCodesWithDifferentValueIndexPosition);

            return checkModel;
        }

        /// <summary>
        /// The linkWithTable operation identifies values in the old model and ín the linkmodel by name.
        /// This means the both models must be in the same language. This function compares the languages in 
        /// the two models.
        /// </summary>
        /// <param name="oldModel">The old model</param>
        /// <param name="linkModel">The link model</param>
        /// <returns>True if the old model and the link model contains the same languages, else false</returns>
        /// <remarks></remarks>
        private bool CheckLanguages(PXModel oldModel, PXModel linkModel)
        {
            string[] oldLangs;
            string[] linkLangs;

            oldLangs = oldModel.Meta.GetAllLanguages();
            linkLangs = linkModel.Meta.GetAllLanguages();

            // Only one of the models is multilingual
            if (oldLangs is not null & linkLangs is null)
            {
                return false;
            }
            if (oldLangs is null & linkLangs is not null)
            {
                return false;
            }

            // None of the models as multilingual
            if (oldLangs is null & linkLangs is null)
            {
                if (oldModel.Meta.Language.Equals(linkModel.Meta.Language))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            // Both models are multilingual
            if (oldLangs.Length != linkLangs.Length)
            {
                return false;
            }

            for (int i = 0, loopTo = oldLangs.Length - 1; i <= loopTo; i++)
            {
                if (!oldLangs[i].Equals(linkLangs[i]))
                {
                    return false;
                }
            }

            if (oldModel.Meta.CurrentLanguageIndex != linkModel.Meta.CurrentLanguageIndex)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Copies notes from the linkmodel to the new Meta. 
        /// </summary>
        /// <param name="newMeta">The new meta to copy the notes to</param>
        /// <param name="linkModel">The model to copy notes from</param>
        /// <remarks></remarks>
        private void CopyNotes(PXMeta newMeta, PXModel linkModel)
        {
            CellNote newNote;
            Variable variable;
            ValueType linkValue;
            ValueType newValue;

            foreach (CellNote note in linkModel.Meta.CellNotes)
            {
                newNote = note.CreateCopy();

                foreach (VariableValuePair vvp in newNote.Conditions)
                {
                    // Find value in linkmodel
                    variable = linkModel.Meta.Variables.GetByCode(vvp.VariableCode);

                    if (variable.Values.IsCodesFictional)
                    {
                        // If codes are fictional the code may have been changed - translate to the new one!
                        linkValue = variable.Values.GetByCode(vvp.ValueCode);

                        // Find value in new meta by name
                        variable = newMeta.Variables.GetByCode(vvp.VariableCode);
                        newValue = variable.Values.GetByName(linkValue.ValueString);

                        // Set new value code in condition
                        vvp.ValueCode = newValue.Code;
                    }
                }

                // Add to new meta
                newMeta.CellNotes.Add(newNote);
            }
        }

    }



}