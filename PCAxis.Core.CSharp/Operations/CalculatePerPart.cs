using System.Linq;
using PCAxis.Paxiom.Extensions;

namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Class for handling CalculatePerPart Operation
    /// </summary>
    /// <remarks></remarks>
    public class CalculatePerPart : IPXOperation
    {
        private PMatrixHelper _pMatrixHelper;
        private PXModel newModel;
        private PXMeta newMeta;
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
            if (!(rhs is CalculatePerPartDescription))
            {
                throw new PXOperationException("Parameter is not supported");
            }

            return Execute(lhs, (CalculatePerPartDescription)rhs);
        }

        /// <summary>
        /// Local Execute function handling the typeCasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks>
        /// The new model will only contain the currently selected language. All other languages will be removed
        /// </remarks>
        public PXModel Execute(PXModel oldModel, CalculatePerPartDescription rhs)
        {
            newModel = oldModel.CreateCopy();
            newMeta = newModel.Meta;
            newData = newModel.Data;

            // Keep only the current language
            if (newModel.Meta.NumberOfLanguages > 1)
            {
                newModel.Meta.DeleteAllLanguagesExceptCurrent();
            }

            Variable newVar = null;

            ValidateExecutionParameters(rhs);

            _pMatrixHelper = new PMatrixHelper(oldModel);


            if (rhs.KeepValue)
            {
                AddSortVariable(rhs);
            }
            else
            {
                ModifyExistingVariable(rhs);
            }

            // Get a copy from new meta
            newVar = newMeta.Variables.GetByCode(PXConstant.SORTVARIABLE);

            // Set new meta in pmatrixhelper to setup the support structure
            _pMatrixHelper.NewMeta = newMeta;

            // Create space for the new data
            newData.SetMatrixSize(newMeta.GetRowCount(), newMeta.GetRowLength());

            _pMatrixHelper.CalculatePerPartTransferData(ref newData, newVar, rhs);

            // Create new model, its title and set as complete.
            newModel.Meta.Prune();
            newModel.Meta.CreateTitle();
            newModel.IsComplete = true;

            return newModel;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public CalculatePerPart()
        {

        }

        /// <summary>
        /// Validates that the calculation description has valid parameters
        /// </summary>
        /// <param name="rhs">The calculation description</param>
        /// <remarks>Throws exception if invalid parameters</remarks>
        private void ValidateExecutionParameters(CalculatePerPartDescription rhs)
        {
            if (rhs.ValueName is null || string.IsNullOrEmpty(rhs.ValueName.Trim()))
            {
                throw new PXOperationException("Value name is missing.");
            }
            if (rhs.ValueSelection.Count() < 1)
            {
                throw new PXOperationException("Variable/Value selection is missing.");
            }
        }

        /// <summary>
        /// Creates a new sort variable and inserts it into the new meta
        /// </summary>
        /// <param name="rhs">calculation description</param>
        /// <remarks></remarks>
        private void AddSortVariable(CalculatePerPartDescription rhs)
        {
            Variable newVar = null;
            var newVariablePlacement = default(PlacementType);
            var newVariableIndexInCollection = default(int);

            // TODO: Hur skall hanteringen av code vara - som det är nu så får Variable samma kod och namn - dvs språkhanterad....
            newVar = newModel.Meta.Variables.GetByCode(PXConstant.SORTVARIABLE);

            if (newVar is null)
            {
                FindSortVariablePlacement(rhs, ref newVariablePlacement, ref newVariableIndexInCollection);

                newVar = new Variable(newModel.Meta.GetLocalizedSortVariableName(newModel.Meta.Language), PXConstant.SORTVARIABLE, newVariablePlacement, 0);
                newVar.SortVariable = true;

                newMeta.InsertVariable(newVariableIndexInCollection, newVar);

                string units;
                if (!string.IsNullOrEmpty(newMeta.ContentInfo.Units))
                {
                    units = newMeta.ContentInfo.Units;
                }
                else
                {
                    units = "number";
                }
                var value1 = new ValueType(units);
                newVar.Values.Add(value1);
            }
            else
            {
                RaiseSortVariableAlreadyExistError(rhs);
            }

            // Check that the value does not exist
            if (newVar.Values.GetByName(rhs.ValueName) is not null)
            {
                throw new PXOperationException("New Value name is not unique.");
            }

            var value2 = new ValueType(rhs.ValueName);
            value2.Precision = 2;
            newVar.Values.Add(value2);
            // Ensure that the created values has Codes
            newVar.Values.SetFictionalCodes();

            if (newVar.Values.Count > 1)
            {
                newMeta.ContentInfo.Units = "";
            }
        }

        /// <summary>
        /// Modifies existing variable to display per cent (or per millage)
        /// </summary>
        /// <param name="rhs"></param>
        /// <remarks></remarks>
        private void ModifyExistingVariable(CalculatePerPartDescription rhs)
        {
            string val = null;
            Variable @var;

            if (newModel.Meta.Variables.GetByCode(PXConstant.SORTVARIABLE) is null)
            {

                // Find first variable with selected value
                foreach (Selection s in rhs.ValueSelection)
                {
                    if (s.ValueCodes.Count > 0)
                    {
                        val = s.VariableCode;
                        break;
                    }
                }

                if (val is null)
                {
                    throw new PXOperationException("Variable not found");
                }

                @var = newMeta.Variables.GetByCode(val);

                foreach (ValueType Value in @var.Values)
                    Value.Precision = 2;

                // Set UNIT
                switch (rhs.OperationType)
                {
                    case CalculatePerPartType.PerCent:
                        newMeta.ContentInfo.Units = this.GetLocalizedString("PxcPercent");
                        break;
                    case CalculatePerPartType.PerMil:
                        newMeta.ContentInfo.Units = this.GetLocalizedString("PxcPermil");
                        break;
                }
            }

        }

        /// <summary>
        /// Called if sort variable already exist to raise appropriate error
        /// </summary>
        /// <param name="rhs"></param>
        /// <remarks></remarks>
        private void RaiseSortVariableAlreadyExistError(CalculatePerPartDescription rhs)
        {
            // Not allowed to calculate per cent or per millage if sortvariable exists.
            if (rhs.OperationType == CalculatePerPartType.PerCent)
            {
                throw new PXOperationException(this.GetLocalizedString("PxcPercentUnitVarExists"));
            }
            else if (rhs.OperationType == CalculatePerPartType.PerMil)
            {
                throw new PXOperationException(this.GetLocalizedString("PxcPermilUnitVarExists"));
                // Else
                // ' Get from newMeta
                // If newVar.Placement = PlacementType.Heading Then
                // newVar = newMeta.Heading.GetByCode(PXConstant.SORTVARIABLE)
                // Else
                // newVar = newMeta.Stub.GetByCode(PXConstant.SORTVARIABLE)
                // End If
            }

        }

        /// <summary>
        /// Find out where the new sort variable shall be placed among the variables
        /// </summary>
        /// <param name="rhs">calculation description</param>
        /// <param name="newVariablePlacement">Placement stub/heading</param>
        /// <param name="newVariableIndexInCollection">Index in stub/heading</param>
        /// <remarks></remarks>
        private void FindSortVariablePlacement(CalculatePerPartDescription rhs, ref PlacementType newVariablePlacement, ref int newVariableIndexInCollection)


        {

            Selection singleSelection = null;

            switch (rhs.CalculationVariant)
            {
                case CalculatePerPartSelectionType.OneMatrixValue: // One value from each variable...
                    // If at least one variable is in the stub - place the new variable there. 
                    // If not - place it in the heading
                    if (newModel.Meta.Stub.Count > 0)
                    {
                        newVariablePlacement = PlacementType.Stub;
                    }
                    else
                    {
                        newVariablePlacement = PlacementType.Heading;
                    }

                    newVariableIndexInCollection = 0;
                    break;
                case CalculatePerPartSelectionType.OneVariableAllValues:
                case CalculatePerPartSelectionType.OneVariableOneValue:
                    {
                        // Find the selection where the value is selected
                        for (int i = 0, loopTo = rhs.ValueSelection.Count() - 1; i <= loopTo; i++)
                        {
                            if (rhs.ValueSelection[i].ValueCodes.Count > 0)
                            {
                                singleSelection = rhs.ValueSelection[i];
                                break;
                            }
                        }

                        if (singleSelection is null)
                            throw new PXOperationException("Missing selection for CalculatePerPartVariant");

                        // Find where the parent to the selected variable is at to determine the position of the new variable
                        var v = newModel.Meta.Variables.GetByCode(singleSelection.VariableCode);

                        if (v is not null)
                        {
                            if (ReferenceEquals(v, newModel.Meta.Variables[0]))
                            {
                                // This is the first variable in the stub/heading - place new variable before it
                                newVariableIndexInCollection = 0;
                                newVariablePlacement = v.Placement;
                            }
                            // Check if we got the first variable in the Heading
                            // If so place the new variable last in the Stub
                            else if (ReferenceEquals(v, newModel.Meta.Heading[0]))
                            {
                                newVariableIndexInCollection = newModel.Meta.Stub.Count;
                                newVariablePlacement = PlacementType.Stub;
                            }
                            else
                            {
                                // Place new variable in same collection as the selected one
                                newVariablePlacement = v.Placement;
                                // and get the index where to place it
                                if (newVariablePlacement == PlacementType.Heading)
                                {
                                    newVariableIndexInCollection = newModel.Meta.Heading.IndexOf(v);
                                }
                                else
                                {
                                    newVariableIndexInCollection = newModel.Meta.Stub.IndexOf(v);
                                }
                            }
                        }

                        break;
                    }

                default:
                    throw new PXOperationException("Unsupported CalculatePerPartVariant");
            }
        }
    }

}