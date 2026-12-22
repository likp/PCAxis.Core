using System;
using System.Collections.Generic;
using System.Linq;

namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Class to act as a service for PMatrix functionality
    /// </summary>
    /// <remarks></remarks>
    public class PMatrixHelper
    {
        #region Private variables
        private OperationsHelper _operationsHelper = new OperationsHelper();

        private PXModel _model;
        private PXMeta _newMeta;

        private int[] _PMHeading;
        private int[] _NewPMHeading;

        private int[] _PMStub;
        private int[] _NewPMStub;

        private int[] _headVariablesValueIndex;
        private int[] _NewHeadVariablesValueIndex;
        private int[] _stubVariablesValueIndex;
        private int[] _NewStubVariablesValueIndex;

        private int[] _modWeight;

        private PlacementType _changedVariablePlacement;
        private int _changedVariableIndex = -1;

        // Sum functionalíty related variables
        private PlacementType _sumVariablePlacement;
        private int _sumVariableIndex;
        private Dictionary<int, int> _sumSelectedIndexs = new Dictionary<int, int>();
        // end sum related
        private double _calculatePerPartOneMatrixValue;
        private bool _calculatePerPartValueHasBeenSet = false;
        #endregion

        #region Properties

        /// <summary>
        /// The new Meta
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXMeta NewMeta
        {
            get
            {
                return _newMeta;
            }
            set
            {
                _newMeta = value;
                InitNewMeta();
            }
        }

        /// <summary>
        /// PM for the newMeta heading variables
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int[] NewPMHeading
        {
            get
            {
                return _NewPMHeading;
            }
            set
            {
                _NewPMHeading = value;
            }
        }

        /// <summary>
        /// PM for the newMeta stub variables
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int[] NewPMStub
        {
            get
            {
                return _NewPMStub;
            }
            set
            {
                _NewPMStub = value;
            }
        }

        /// <summary>
        /// PM for the Meta heading variables
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int[] PMHeading
        {
            get
            {
                return _PMHeading;
            }
        }

        /// <summary>
        /// PM for the Meta stub variables
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int[] PMStub
        {
            get
            {
                return _PMStub;
            }
        }


        /// <summary>
        /// Placement of the SumVariable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks>Initialized in the SumVarInit function</remarks>
        public PlacementType SumVariablePlacement
        {
            get
            {
                return _sumVariablePlacement;
            }
            // Set(ByVal value As PCAxis.Paxiom.PlacementType)
            // _sumVariablePlacement = value
            // End Set
        }


        /// <summary>
        /// Indexposition of the changed variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int ChangedVariableIndex
        {
            get
            {
                return _changedVariableIndex;
            }
            set
            {
                _changedVariableIndex = value;
            }
        }

        /// <summary>
        /// Placement of the changed variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public PlacementType ChangedVariablePlacement
        {
            get
            {
                return _changedVariablePlacement;
            }
            set
            {
                _changedVariablePlacement = value;
            }
        }


        /// <summary>
        /// Mod array to be used as an index remapper
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int[] ModWeight
        {
            get
            {
                return _modWeight;
            }
            set
            {
                _modWeight = value;
            }
        }


        /// <summary>
        /// Indexposition of values for each Stub variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int[] StubVariablesValueIndex
        {
            get
            {
                return _stubVariablesValueIndex;
            }
        }

        /// <summary>
        /// Indexposition of values for each Heading variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int[] HeadVariablesValueIndex
        {
            get
            {
                return _headVariablesValueIndex;
            }
        }
        #endregion


        #region Constructors / Initializers
        // Public Sub New()

        // End Sub

        /// <summary>
        /// Constructor - set model to work with and initialize help matrixes
        /// </summary>
        /// <param name="model">PXModel</param>
        /// <remarks></remarks>
        public PMatrixHelper(PXModel model)
        {
            _model = model;

            Init();
        }

        /// <summary>
        /// Functionality to initialize the neccessary helpers
        /// </summary>
        /// <remarks></remarks>
        private void Init()
        {
            _PMHeading = CreatePMatrix(_model.Meta.Heading);
            _PMStub = CreatePMatrix(_model.Meta.Stub);

            // Init _weight arrays
            if (_model.Meta.Heading.Count == 0)
            {
                _headVariablesValueIndex = null;
            }
            else
            {
                _headVariablesValueIndex = new int[_model.Meta.Heading.Count];
            }
            if (_model.Meta.Stub.Count == 0)
            {
                _stubVariablesValueIndex = null;
            }
            else
            {
                _stubVariablesValueIndex = new int[_model.Meta.Stub.Count];
            }

        }

        /// <summary>
        /// Initialize and setup the newMeta helpers
        /// </summary>
        /// <remarks></remarks>
        private void InitNewMeta()
        {
            _NewPMHeading = CreatePMatrix(_newMeta.Heading);
            _NewPMStub = CreatePMatrix(_newMeta.Stub);

            // Init _weight arrays
            if (_newMeta.Heading.Count == 0)
            {
                _NewHeadVariablesValueIndex = null;
            }
            else
            {
                _NewHeadVariablesValueIndex = new int[_newMeta.Heading.Count];
            }
            if (_newMeta.Stub.Count == 0)
            {
                _NewStubVariablesValueIndex = null;
            }
            else
            {
                _NewStubVariablesValueIndex = new int[_newMeta.Stub.Count];
            }
        }

        /// <summary>
        /// Initialize for Sum Variable functionality
        /// </summary>
        /// <param name="var"></param>
        /// <param name="valueCodes"></param>
        /// <param name="keepValues"></param>
        /// <remarks></remarks>
        public void SumVariableInit(Variable @var, List<string> valueCodes, bool keepValues, PXMeta newMeta)
        {
            int tmpIndex;

            _sumVariablePlacement = @var.Placement;

            if (@var.Placement == PlacementType.Stub)
            {
                _sumVariableIndex = _model.Meta.Stub.IndexOf(@var);
            }
            else
            {
                _sumVariableIndex = _model.Meta.Heading.IndexOf(@var);
            }

            for (int i = 0, loopTo = valueCodes.Count - 1; i <= loopTo; i++)
            {
                tmpIndex = @var.Values.GetIndexByCode(valueCodes[i]);
                if (tmpIndex > -1)
                {
                    if (!_sumSelectedIndexs.ContainsKey(tmpIndex))
                    {
                        _sumSelectedIndexs.Add(tmpIndex, default);
                    }
                }
            }

            NewMeta = newMeta;
        }
        #endregion


        /// <summary>
        /// Creates the helpmatrixes that are used to identify which variable values that corresponds
        /// to a given row or column in the datamatrix
        /// </summary>
        /// <param name="variables">The variables (Stub or Heading)</param>
        /// <returns>An Integer array</returns>
        /// <remarks></remarks>
        public int[] CreatePMatrix(Variables variables)
        {
            int size = variables.Count;

            int[] pMatrix;
            // Check that there is at least one variable
            if (size > 0)
            {
                pMatrix = new int[size + 1];

                for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                {
                    pMatrix[index] = 1;
                    for (int j = index, loopTo1 = size - 1; j <= loopTo1; j++)
                        pMatrix[index] *= variables[j].Values.Count;
                }
                pMatrix[size] = 1;
            }
            else
            {
                pMatrix = null;
            }

            return pMatrix;
        }

        /// <summary>
        /// Identifies value position in the heading variables for the incoming columnIndex
        /// </summary>
        /// <param name="columnIndex"></param>
        /// <remarks></remarks>
        public void CalcHeadingWeights(int columnIndex)
        {
            if (_headVariablesValueIndex is not null)
            {
                int size = _headVariablesValueIndex.Length;
                var headingVariables = _model.Meta.Heading;

                for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                    _headVariablesValueIndex[index] = Convert.ToInt32(Math.Floor(columnIndex / (double)_PMHeading[index + 1])) % headingVariables[index].Values.Count;
            }
        }

        /// <summary>
        /// Identifies value position in the heading variables for the incoming columnIndex
        /// If the changed variable is in the Heading it matches the indexposition and remaps using the _modWeight array
        /// </summary>
        /// <param name="columnIndex"></param>
        /// <remarks></remarks>
        public void CalcHeadingWeightsForModWeight(int columnIndex)
        {
            // Check properties
            if (_modWeight is null | _changedVariableIndex == -1)
            {
                throw new PXOperationException("Required properties has not been set for the ModWeight calculation to work.");
            }

            if (_headVariablesValueIndex is not null)
            {
                int size = _headVariablesValueIndex.Length;
                var headingVariables = _model.Meta.Heading;

                for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                {
                    if (index == _changedVariableIndex & _changedVariablePlacement == PlacementType.Heading)
                    {
                        // Get the (possibly) remapped index from the _modWeight array
                        _headVariablesValueIndex[index] = _modWeight[Convert.ToInt32(Math.Floor(columnIndex / (double)_PMHeading[index + 1])) % headingVariables[index].Values.Count];
                    }
                    else
                    {
                        // No change - same index as before
                        _headVariablesValueIndex[index] = Convert.ToInt32(Math.Floor(columnIndex / (double)_PMHeading[index + 1])) % headingVariables[index].Values.Count;
                    }
                }
            }
        }

        /// <summary>
        /// Identifies value position in the stub variables for the incoming rowIndex
        /// </summary>
        /// <param name="rowIndex"></param>
        /// <remarks></remarks>
        public void CalcStubWeights(int rowIndex)
        {
            if (_stubVariablesValueIndex is not null)
            {
                int size = _stubVariablesValueIndex.Length;
                var stubVariables = _model.Meta.Stub;

                for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                    _stubVariablesValueIndex[index] = Convert.ToInt32(Math.Floor(rowIndex / (double)_PMStub[index + 1])) % stubVariables[index].Values.Count;
            }
        }

        /// <summary>
        /// Identifies value position in the stub variables for the incoming rowIndex
        /// If the changed variable is in the Heading it matches the indexposition and remaps using the _modWeight array
        /// </summary>
        /// <param name="rowIndex"></param>
        /// <remarks></remarks>
        public void CalcStubWeightsForModWeight(int rowIndex)
        {
            // Check properties
            if (_modWeight is null | _changedVariableIndex == -1)
            {
                throw new PXOperationException("Required properties has not been set for the ModWeight calculation to work.");
            }

            if (_stubVariablesValueIndex is not null)
            {
                int size = _stubVariablesValueIndex.Length;
                var stubVariables = _model.Meta.Stub;

                for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                {

                    if (index == _changedVariableIndex & _changedVariablePlacement == PlacementType.Stub)
                    {
                        // Get the (possibly) remapped index from the _modWeight array
                        _stubVariablesValueIndex[index] = _modWeight[Convert.ToInt32(Math.Floor(rowIndex / (double)_PMStub[index + 1])) % stubVariables[index].Values.Count];
                    }
                    else
                    {
                        // No change - same index as before
                        _stubVariablesValueIndex[index] = Convert.ToInt32(Math.Floor(rowIndex / (double)_PMStub[index + 1])) % stubVariables[index].Values.Count;
                    }
                }
            }
        }

        /// <summary>
        /// Calculate the row and column index to use in the new matrix
        /// </summary>
        /// <param name="rowIndex"></param>
        /// <param name="columnIndex"></param>
        /// <remarks></remarks>
        public void CalculateIndex(ref int rowIndex, ref int columnIndex)
        {
            rowIndex = 0;
            columnIndex = 0;

            if (_stubVariablesValueIndex is not null)
            {
                for (int i = 0, loopTo = _stubVariablesValueIndex.Length - 1; i <= loopTo; i++)
                    rowIndex += _PMStub[i + 1] * _stubVariablesValueIndex[i];
            }
            if (_headVariablesValueIndex is not null)
            {
                for (int i = 0, loopTo1 = _headVariablesValueIndex.Length - 1; i <= loopTo1; i++)
                    columnIndex += _PMHeading[i + 1] * _headVariablesValueIndex[i];
            }
        }

        /// <summary>
        /// Calculate the row and column index using newMeta setup
        /// </summary>
        /// <param name="rIndex"></param>
        /// <param name="cIndex"></param>
        /// <remarks></remarks>
        public void CalculateIndexForNewMeta(ref int rIndex, ref int cIndex)
        {
            rIndex = 0;
            cIndex = 0;

            if (_stubVariablesValueIndex is not null)
            {
                for (int i = 0, loopTo = _stubVariablesValueIndex.Length - 1; i <= loopTo; i++)
                    rIndex += _NewPMStub[i + 1] * _stubVariablesValueIndex[i];
            }

            if (_headVariablesValueIndex is not null)
            {
                for (int i = 0, loopTo1 = _headVariablesValueIndex.Length - 1; i <= loopTo1; i++)
                    cIndex += _NewPMHeading[i + 1] * _headVariablesValueIndex[i];
            }
        }




        /// <summary>
        /// Transfer data from old model to new data using newMeta as template.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="newSumVar"></param>
        /// <param name="rhs"></param>
        /// <remarks>The supported variants for summarizing data is:
        /// * For addition n numbers of Values can be selected OR one Value and One Constant
        /// * For all other operations: Two Values OR one Value and one Constant
        /// </remarks>
        public void SumVariableTransferData(ref PXData data, Variable newSumVar, SumDescription rhs)
        {
            var oldValueIndex = default(int);
            var newValueIndex = default(int);
            int sumValueIndex = 0;
            var calculatedIndexChange = default(int);
            int calculatedSumValueIndexChange;
            var sumValueCounter = default(int);
            int sumValueCounterReset;
            ValueType valOld;
            ValueType valNew;
            var valueShiftInterval = default(int);
            var writeColumn = default(int);
            var writeRow = default(int);
            double theValue;
            double theSavedValue;
            double writeValue;
            var keepThisCoR = default(bool);
            int indexPositionChange;

            bool rhsKeepValues;
            string rhsNewValueCode;
            List<string> rhsValueCodes;
            bool firstSumValue = false; // Keep track of the selected values position to be able to do the correct calculation for subtraction and division

            bool calculateWithConstant = false;
            bool isValueInSumSelection;

            if (rhs is SumDescription)
            {
                rhsKeepValues = rhs.KeepValues;
                rhsNewValueCode = rhs.NewValueCode;
                rhsValueCodes = rhs.ValueCodes;
            }
            else
            {
                throw new PXOperationException("Paramater not suported");
            }

            // Should we calculate with a constant value? - We do not check this if we are grouping
            if (rhs.ValueCodes.Count == 1)
                calculateWithConstant = true;

            // How many columns/rows does each sumvariable value span?
            if (_sumVariablePlacement == PlacementType.Heading)
            {
                indexPositionChange = _operationsHelper.GetVariableIndexSpan(NewMeta.Heading.IndexOf(newSumVar), NewMeta.Heading);
            }
            else
            {
                indexPositionChange = _operationsHelper.GetVariableIndexSpan(NewMeta.Stub.IndexOf(newSumVar), NewMeta.Stub);
            }

            for (int rowIndex = 0, loopTo = _model.Data.MatrixRowCount - 1; rowIndex <= loopTo; rowIndex++)
            {
                CalcStubWeights(rowIndex);

                if (newSumVar.Placement == PlacementType.Stub)
                {
                    keepThisCoR = true;
                    newValueIndex = -1;
                    calculatedIndexChange = 0;
                    // check the sumvariable value for this row
                    oldValueIndex = StubVariablesValueIndex[_sumVariableIndex];

                    valOld = _model.Meta.Stub[_sumVariableIndex].Values[oldValueIndex];
                    valNew = NewMeta.Stub[_sumVariableIndex].Values.GetByCode(valOld.Code);

                    // We need to know if this value was the first selected for the division/subtraction calculations to be correct
                    firstSumValue = (valOld.Code ?? "") == (rhs.ValueCodes[0] ?? "");

                    valueShiftInterval = _PMStub[_sumVariableIndex + 1];
                    sumValueCounterReset = _PMStub[_sumVariableIndex + 1] * rhs.ValueCodes.Count;

                    // Reset if sumValueCounter has done a full round for the values to summarize
                    if (sumValueCounter == sumValueCounterReset)
                        sumValueCounter = 0;

                    // Check if value is to be summarized
                    isValueInSumSelection = false;
                    foreach (string valueCode in rhs.ValueCodes)
                    {
                        if ((valOld.Code ?? "") == (valueCode ?? ""))
                        {
                            isValueInSumSelection = true;
                            break;
                        }
                    }
                    if (isValueInSumSelection)
                    {
                        sumValueCounter = sumValueCounter + 1;
                    }

                    // Get the sum value index
                    sumValueIndex = NewMeta.Stub[_sumVariableIndex].Values.IndexOf(NewMeta.Stub[_sumVariableIndex].Values.GetByCode(rhsNewValueCode));

                    // Check if the value has moved in meta
                    if (valNew is not null)
                    {
                        newValueIndex = NewMeta.Stub[_sumVariableIndex].Values.IndexOf(valNew);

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
                    else
                    {
                        keepThisCoR = false;
                    }
                }

                // Reset if sumVar is in the heading
                if (newSumVar.Placement == PlacementType.Heading)
                    sumValueCounter = 0;
                for (int colIndex = 0, loopTo1 = _model.Data.MatrixColumnCount - 1; colIndex <= loopTo1; colIndex++)
                {
                    CalcHeadingWeights(colIndex);

                    if (_sumVariablePlacement == PlacementType.Heading)
                    {
                        keepThisCoR = true;
                        newValueIndex = -1;
                        calculatedIndexChange = 0;
                        // check the sumvariable value for this col
                        oldValueIndex = HeadVariablesValueIndex[_sumVariableIndex];

                        valOld = _model.Meta.Heading[_sumVariableIndex].Values[oldValueIndex];
                        valNew = NewMeta.Heading[_sumVariableIndex].Values.GetByCode(valOld.Code);

                        // We need to know if this value was the first one selected for the division/subtraction calculations to be correct
                        firstSumValue = (valOld.Code ?? "") == (rhs.ValueCodes[0] ?? "");

                        valueShiftInterval = _PMHeading[_sumVariableIndex + 1];
                        sumValueCounterReset = _PMHeading[_sumVariableIndex + 1] * rhs.ValueCodes.Count;

                        // Check if value is to be summarized
                        isValueInSumSelection = false;
                        foreach (string valueCode in rhs.ValueCodes)
                        {
                            if ((valOld.Code ?? "") == (valueCode ?? ""))
                            {
                                isValueInSumSelection = true;
                                break;
                            }
                        }

                        // Reset?
                        if (sumValueCounter == sumValueCounterReset)
                            sumValueCounter = 0;

                        if (isValueInSumSelection)
                        {
                            sumValueCounter = sumValueCounter + 1;
                        }

                        // Get the sum value index
                        sumValueIndex = NewMeta.Heading[_sumVariableIndex].Values.IndexOf(NewMeta.Heading[_sumVariableIndex].Values.GetByCode(rhsNewValueCode));

                        // Check if the value has moved in meta
                        if (valNew is not null)
                        {
                            newValueIndex = NewMeta.Heading[_sumVariableIndex].Values.IndexOf(valNew);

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
                        else
                        {
                            keepThisCoR = false;
                        }

                    }

                    // Read from old data
                    theValue = _model.Data.ReadElement(rowIndex, colIndex);

                    // Calculate index
                    CalculateIndexForNewMeta(ref writeRow, ref writeColumn);

                    if (keepThisCoR)
                    {
                        // Do we need to adjust the index position?
                        if (calculatedIndexChange != 0)
                        {
                            if (_sumVariablePlacement == PlacementType.Heading)
                            {
                                writeColumn += calculatedIndexChange;
                            }
                            else
                            {
                                writeRow += calculatedIndexChange;
                            }
                        }

                        // Write to new data
                        data.WriteElement(writeRow, writeColumn, theValue);
                        data.WriteDataNoteCellElement(writeRow, writeColumn, _model.Data.ReadDataCellNoteElement(rowIndex, colIndex));
                    }

                    if (IsSumVariableValueSelected())
                    {
                        // This value should be summarized

                        // Get the index for the sum value
                        calculatedSumValueIndexChange = 0;

                        // Calculate the sum Value index change depending on if we should keep operator values or not
                        if (rhsKeepValues)
                        {
                            calculatedSumValueIndexChange = (sumValueIndex - newValueIndex) * indexPositionChange;
                        }
                        else
                        {
                            // this is a selected value that has been removed
                            calculatedSumValueIndexChange = (sumValueIndex - oldValueIndex) * indexPositionChange;
                        }

                        if (calculatedSumValueIndexChange != 0)
                        {
                            // Index position for the sum value index needs to be corrected
                            if (_sumVariablePlacement == PlacementType.Heading)
                            {
                                writeColumn += calculatedSumValueIndexChange;
                            }
                            else
                            {
                                writeRow += calculatedSumValueIndexChange;
                            }
                        }

                        // Get value that might have been saved in previous loop
                        theSavedValue = data.ReadElement(writeRow, writeColumn);

                        // Write to new matrix
                        writeValue = 0d;
                        switch (rhs.Operation)
                        {
                            case SumOperationType.Grouping:
                                // Just increment value
                                writeValue = _operationsHelper.CalculateValue(theSavedValue, theValue, SumOperationType.Addition, _model);
                                break;
                            case SumOperationType.Addition:
                                if (calculateWithConstant)
                                {
                                    // Calculate with constant
                                    writeValue = _operationsHelper.CalculateValue(theValue, rhs.ConstantValue, SumOperationType.Addition, _model);
                                }
                                else if (rhsValueCodes.Count == 2 && (rhsValueCodes[0] ?? "") == (rhsValueCodes[1] ?? ""))
                                {
                                    // Special case when we want to add one value with itself
                                    writeValue = _operationsHelper.CalculateValue(theValue, theValue, SumOperationType.Addition, _model);
                                }
                                else
                                {
                                    // Just increment value
                                    writeValue = _operationsHelper.CalculateValue(theSavedValue, theValue, SumOperationType.Addition, _model);
                                }

                                break;
                            case SumOperationType.Division:
                                if (calculateWithConstant & !(rhs.ConstantValue != 0d))
                                {
                                    throw new PXOperationException("Constant value cannot be zero!");
                                }
                                if (sumValueCounter > valueShiftInterval & !calculateWithConstant)
                                {
                                    // Perform division with saved value and new value
                                    if (firstSumValue == false)
                                    {
                                        // The previous value was selected first
                                        writeValue = _operationsHelper.CalculateValue(theSavedValue, theValue, SumOperationType.Division, _model, 2);
                                    }
                                    else
                                    {
                                        // The current value was selected first
                                        writeValue = _operationsHelper.CalculateValue(theValue, theSavedValue, SumOperationType.Division, _model, 2);
                                    }
                                }
                                // Set the value for use in next loop, or calculate with the constant
                                else if (calculateWithConstant)
                                {
                                    writeValue = _operationsHelper.CalculateValue(theValue, rhs.ConstantValue, SumOperationType.Division, _model, 2);
                                }
                                else if (rhsValueCodes.Count == 2 && (rhsValueCodes[0] ?? "") == (rhsValueCodes[1] ?? ""))
                                {
                                    // Special case when we want to divide one value with itself
                                    writeValue = 1d;
                                }
                                else
                                {
                                    // Save for use in next loop
                                    writeValue = theValue;
                                }

                                break;
                            case SumOperationType.Multiplication:
                                if (sumValueCounter > valueShiftInterval & !calculateWithConstant)
                                {
                                    // Perform multiplication with saved value and new value
                                    writeValue = _operationsHelper.CalculateValue(theSavedValue, theValue, SumOperationType.Multiplication, _model);
                                }
                                // Set the value for use in next loop, or calculate with the constant
                                else if (calculateWithConstant)
                                {
                                    writeValue = _operationsHelper.CalculateValue(theValue, rhs.ConstantValue, SumOperationType.Multiplication, _model);
                                }
                                else if (rhsValueCodes.Count == 2 && (rhsValueCodes[0] ?? "") == (rhsValueCodes[1] ?? ""))
                                {
                                    // Special case when we want to multiply one value with itself
                                    writeValue = _operationsHelper.CalculateValue(theValue, theValue, SumOperationType.Multiplication, _model);
                                }
                                else
                                {
                                    // Save for use in next loop
                                    writeValue = theValue;
                                }

                                break;

                            case SumOperationType.Subtraction:
                                if (sumValueCounter > valueShiftInterval & !calculateWithConstant)
                                {
                                    // Perform subtraction with saved value and new value
                                    if (firstSumValue == false)
                                    {
                                        // The previous value was selected first
                                        writeValue = _operationsHelper.CalculateValue(theSavedValue, theValue, SumOperationType.Subtraction, _model);
                                    }
                                    else
                                    {
                                        // The current value was selected first
                                        writeValue = _operationsHelper.CalculateValue(theValue, theSavedValue, SumOperationType.Subtraction, _model);
                                    }
                                }
                                // Set the value for use in next loop, or calculate with the constant
                                else if (calculateWithConstant)
                                {
                                    writeValue = _operationsHelper.CalculateValue(theValue, rhs.ConstantValue, SumOperationType.Subtraction, _model);
                                }
                                else if (rhsValueCodes.Count == 2 && (rhsValueCodes[0] ?? "") == (rhsValueCodes[1] ?? ""))
                                {
                                    // Special case when we want to subtract one value with itself
                                    writeValue = 0d;
                                }
                                else
                                {
                                    // Save for use in next loop
                                    writeValue = theValue;
                                }

                                break;
                        }

                        // Write to matrix
                        data.WriteElement(writeRow, writeColumn, writeValue);
                    }
                }
            }
        }

        /// <summary>
        /// Check if current Sum Variable Value is one of the selected values
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool IsSumVariableValueSelected()
        {
            if (_sumVariablePlacement == PlacementType.Stub)
            {
                return _sumSelectedIndexs.ContainsKey(_stubVariablesValueIndex[_sumVariableIndex]);
            }
            return _sumSelectedIndexs.ContainsKey(_headVariablesValueIndex[_sumVariableIndex]);
        }

        /// <summary>
        /// Transfer functionality for the CalculatePerPart Operation
        /// </summary>
        /// <param name="data"></param>
        /// <param name="theNewVariable"></param>
        /// <param name="rhs"></param>
        /// <remarks></remarks>
        public void CalculatePerPartTransferData(ref PXData data, Variable theNewVariable, CalculatePerPartDescription rhs)
        {
            int calcValueIndex = 0; // Index of the value in theNewVariable that the calculation is based upon. Hardcoded now... 
            var calculatedIndexChange = default(int); // Offset for the calculated value
            var valueShiftInterval = default(int);
            int writeColumn;
            int writeRow;
            var calcDataColumn = default(int);
            var calcDataRow = default(int);
            double theValue;
            var indexPositionChange = default(int);
            var newVariableIndex = default(int);
            int intervalCounter = 0;
            double calculatedValue;
            bool rhsKeepValues;

            if (rhs is CalculatePerPartDescription)
            {
                rhsKeepValues = rhs.KeepValue;
            }
            else
            {
                throw new PXOperationException("Paramater not suported");
            }

            // Initiate variables
            // ------------------
            if (rhsKeepValues)
            {
                InitiateTransferData(theNewVariable, ref newVariableIndex, ref indexPositionChange, ref valueShiftInterval);
            }

            for (int rowIndex = 0, loopTo = _model.Data.MatrixRowCount - 1; rowIndex <= loopTo; rowIndex++)
            {
                CalcStubWeights(rowIndex);

                // Handle row counters
                // -------------------
                if (rhsKeepValues)
                {
                    if (theNewVariable.Placement == PlacementType.Stub)
                    {
                        calculatedIndexChange = 0;

                        calculatedIndexChange = indexPositionChange * intervalCounter;

                        // increment interval counter if we have done a full round
                        if ((rowIndex + 1) % valueShiftInterval == 0)
                            intervalCounter = intervalCounter + 1;
                    }

                    // Reset if the variable is in the heading
                    if (theNewVariable.Placement == PlacementType.Heading)
                    {
                        intervalCounter = 0;
                    }
                }

                for (int colIndex = 0, loopTo1 = _model.Data.MatrixColumnCount - 1; colIndex <= loopTo1; colIndex++)
                {
                    CalcHeadingWeights(colIndex);

                    // Handle column counters
                    // ----------------------
                    if (rhsKeepValues)
                    {
                        if (theNewVariable.Placement == PlacementType.Heading)
                        {

                            calculatedIndexChange = indexPositionChange * intervalCounter;

                            // increment interval counter if we have done a full round
                            if ((colIndex + 1) % valueShiftInterval == 0)
                                intervalCounter = intervalCounter + 1;
                        }
                    }

                    // Read from old data
                    // ------------------
                    theValue = _model.Data.ReadElement(rowIndex, colIndex);

                    // Calculate where to write in new data
                    // ------------------------------------
                    if (rhsKeepValues)
                    {
                        // Set the positions to write in matrix
                        if (theNewVariable.Placement == PlacementType.Heading)
                        {
                            writeRow = rowIndex;
                            writeColumn = colIndex + calculatedIndexChange;

                            calcDataRow = writeRow;
                            calcDataColumn = writeColumn + indexPositionChange * (theNewVariable.Values.Count - 1 - calcValueIndex);
                        }
                        else
                        {
                            writeColumn = colIndex;
                            writeRow = rowIndex + calculatedIndexChange;

                            calcDataColumn = writeColumn;
                            calcDataRow = writeRow + indexPositionChange * (theNewVariable.Values.Count - 1 - calcValueIndex);
                        }
                    }
                    else
                    {
                        // Write to the same position in the matrix - replacing the original value
                        writeRow = rowIndex;
                        writeColumn = colIndex;
                    }

                    // Write to new data
                    // -----------------
                    if (rhsKeepValues)
                    {
                        bool writeCalcValue; // True if row/column belongs to the value that the calculation is based upon

                        // Write to new data
                        data.WriteElement(writeRow, writeColumn, theValue);
                        data.WriteDataNoteCellElement(writeRow, writeColumn, _model.Data.ReadDataCellNoteElement(rowIndex, colIndex));
                        if (theNewVariable.Values.Count > 2)
                        {
                            // Check if it is the value the calculation is based upon...
                            if (theNewVariable.Placement == PlacementType.Heading)
                            {
                                if (calcValueIndex == _headVariablesValueIndex[newVariableIndex])
                                {
                                    writeCalcValue = true;
                                }
                                else
                                {
                                    writeCalcValue = false;
                                }
                            }
                            else if (calcValueIndex == _stubVariablesValueIndex[newVariableIndex])
                            {
                                writeCalcValue = true;
                            }
                            else
                            {
                                writeCalcValue = false;
                            }
                        }
                        else
                        {
                            // Allways calculate if there are only two values in on the sortvariable
                            writeCalcValue = true;
                        }

                        if (writeCalcValue)
                        {
                            // Get and write the calculated data
                            calculatedValue = CalculatePerPartGetCalculatedValue(rowIndex, colIndex, rhs);
                            data.WriteElement(calcDataRow, calcDataColumn, calculatedValue);
                            data.WriteDataNoteCellElement(calcDataRow, calcDataColumn, _model.Data.ReadDataCellNoteElement(rowIndex, colIndex));
                        }
                    }
                    else
                    {
                        // Get and write the calculated data
                        calculatedValue = CalculatePerPartGetCalculatedValue(rowIndex, colIndex, rhs);
                        data.WriteElement(writeRow, writeColumn, calculatedValue);
                        data.WriteDataNoteCellElement(writeRow, writeColumn, _model.Data.ReadDataCellNoteElement(rowIndex, colIndex));
                    }

                }
            }

        }


        /// <summary>
        /// Get the calculated value for the CalculatePerPart Operation.
        /// Calculation is dependant on the CalculationPerPartSelectionType
        /// </summary>
        /// <param name="row">Row index</param>
        /// <param name="column">Column index</param>
        /// <param name="rhs">Calculation description</param>
        /// <returns>Calculated value</returns>
        /// <remarks></remarks>
        private double CalculatePerPartGetCalculatedValue(int row, int column, CalculatePerPartDescription rhs)
        {
            double calcValue = 0d;
            double modelValue = 0d;
            double returnValue = 0d;
            var matrixHelper = new PMatrixHelper(_model);

            switch (rhs.CalculationVariant)
            {
                case CalculatePerPartSelectionType.OneMatrixValue:
                    calcValue = GetOneMatrixValueCalculationValue(rhs, matrixHelper);
                    break;

                case CalculatePerPartSelectionType.OneVariableAllValues:
                    calcValue = GetOneVariableAllValuesCalculationValue(row, column, rhs, matrixHelper);
                    break;

                case CalculatePerPartSelectionType.OneVariableOneValue:
                    calcValue = GetOneVariableOneValueCalculationValue(row, column, rhs, matrixHelper);
                    break;
                default:
                    throw new PXOperationException("Calculation variant not supported");
            }

            modelValue = _model.Data.ReadElement(row, column);

            int unitValue = 0;
            if (rhs.OperationType == CalculatePerPartType.PerCent)
            {
                unitValue = 100;
            }
            else
            {
                unitValue = 1000;
            }

            // return in unit format
            modelValue = _operationsHelper.CalculateValue(modelValue, unitValue, SumOperationType.Multiplication, matrixHelper._model);
            returnValue = _operationsHelper.CalculateValue(modelValue, calcValue, SumOperationType.Division, matrixHelper._model, 2);

            return returnValue;
        }

        /// <summary>
        /// Returns value to use in the OneMatrixValue calculation
        /// </summary>
        /// <param name="rhs">Calculation description</param>
        /// <returns>Value to use in the OneMatrixValue calculation</returns>
        /// <remarks></remarks>
        private double GetOneMatrixValueCalculationValue(CalculatePerPartDescription rhs, PMatrixHelper matrixHelper)
        {
            int startCheckIndex;
            bool iFoundTheValue;

            if (_calculatePerPartValueHasBeenSet == false)
            {
                // Get the value from oldModel
                for (int matrixRow = 0, loopTo = _model.Data.MatrixRowCount - 1; matrixRow <= loopTo; matrixRow++)
                {
                    matrixHelper.CalcStubWeights(matrixRow);
                    for (int matrixCol = 0, loopTo1 = _model.Data.MatrixColumnCount - 1; matrixCol <= loopTo1; matrixCol++)
                    {
                        matrixHelper.CalcHeadingWeights(matrixCol);
                        iFoundTheValue = true;

                        // Check if we are at the position in the matrix for the selected variable values
                        // Start to check the stub variables
                        startCheckIndex = 0;
                        if (matrixHelper._stubVariablesValueIndex is not null)
                        {
                            for (int i = 0, loopTo2 = matrixHelper._model.Meta.Stub.Count - 1; i <= loopTo2; i++)
                            {
                                if ((rhs.ValueSelection[i].ValueCodes[0] ?? "") != (matrixHelper._model.Meta.Stub[i].Values[matrixHelper._stubVariablesValueIndex[i]].Code ?? ""))
                                {
                                    iFoundTheValue = false;
                                    break;
                                }
                            }
                        }

                        if (iFoundTheValue == true)
                        {
                            // All variable values were correct in the stub
                            // Now check the heading
                            startCheckIndex = matrixHelper._model.Meta.Stub.Count;
                            if (matrixHelper._headVariablesValueIndex is not null)
                            {
                                for (int i = 0, loopTo3 = matrixHelper._model.Meta.Heading.Count - 1; i <= loopTo3; i++)
                                {
                                    if ((rhs.ValueSelection[startCheckIndex + i].ValueCodes[0] ?? "") != (matrixHelper._model.Meta.Heading[i].Values[matrixHelper._headVariablesValueIndex[i]].Code ?? ""))
                                    {
                                        iFoundTheValue = false;
                                        break;
                                    }
                                }

                                // Did we find it?
                                if (iFoundTheValue)
                                {
                                    // Save value for next round so we do not fetch the value all the time
                                    _calculatePerPartOneMatrixValue = matrixHelper._model.Data.ReadElement(matrixRow, matrixCol);
                                    // to know if we have fetched the matrix value
                                    _calculatePerPartValueHasBeenSet = true;

                                    // Assign value to calculate with
                                    return _calculatePerPartOneMatrixValue;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                // Return the fetched matrix value
                return _calculatePerPartOneMatrixValue;
            }

            return default;
        }

        /// <summary>
        /// Returns value to use in the OneVariableAllValues calculation
        /// </summary>
        /// <param name="row">Row index</param>
        /// <param name="column">Column index</param>
        /// <param name="rhs">Calculation description</param>
        /// <returns>Value to use in the OneVariableAllValues calculation</returns>
        /// <remarks></remarks>
        private double GetOneVariableAllValuesCalculationValue(int row, int column, CalculatePerPartDescription rhs, PMatrixHelper matrixHelper)


        {
            double calcValue = 0d;
            Selection variableSelection = null;
            Variable theVariable = null;
            int variableIndex = 0;

            variableSelection = GetVariableSelection(rhs);

            theVariable = matrixHelper._model.Meta.Variables.GetByCode(variableSelection.VariableCode);

            if (theVariable.Placement == PlacementType.Heading)
            {
                variableIndex = matrixHelper._model.Meta.Heading.IndexOf(theVariable);

                // Check for which column to start
                matrixHelper.CalcHeadingWeights(column);


                // Find the column of the base value
                int baseValueColumn = 0;

                baseValueColumn = GetBaseValueIndex(variableIndex, matrixHelper._headVariablesValueIndex, matrixHelper.PMHeading);


                // Read the base value
                calcValue = 0d;
                for (int z = 0, loopTo = theVariable.Values.Count - 1; z <= loopTo; z++)
                    calcValue = PXData.AddElements(calcValue, _model.Data.ReadElement(row, baseValueColumn + z * matrixHelper.PMHeading[variableIndex + 1]));
            }
            else
            {
                variableIndex = matrixHelper._model.Meta.Stub.IndexOf(theVariable);

                // Check for which row to start
                matrixHelper.CalcStubWeights(row);


                // Find the row of the base value
                int baseValueRow = 0;

                baseValueRow = GetBaseValueIndex(variableIndex, matrixHelper._stubVariablesValueIndex, matrixHelper.PMStub);


                // Read the base value
                calcValue = 0d;
                for (int z = 0, loopTo1 = theVariable.Values.Count - 1; z <= loopTo1; z++)
                    calcValue = PXData.AddElements(calcValue, _model.Data.ReadElement(baseValueRow + z * matrixHelper.PMStub[variableIndex + 1], column));
            }

            return calcValue;
        }

        /// <summary>
        /// Returns value to use in the OneVariableOneValue calculation
        /// </summary>
        /// <param name="row">Row index</param>
        /// <param name="column">Column index</param>
        /// <param name="rhs">Calculation description</param>
        /// <returns>Value to use in the OneVariableOneValue calculation</returns>
        /// <remarks></remarks>
        private double GetOneVariableOneValueCalculationValue(int row, int column, CalculatePerPartDescription rhs, PMatrixHelper matrixHelper)


        {
            double calcValue = 0d;
            Selection variableSelection = null;
            Variable theVariable = null;
            int variableIndex = 0;

            variableSelection = GetVariableSelection(rhs);

            theVariable = matrixHelper._model.Meta.Variables.GetByCode(variableSelection.VariableCode);

            // Index within the variable for the base value - Only 1 in the calculation variant
            int baseValueIndex = theVariable.Values.GetIndexByCode(variableSelection.ValueCodes[0]);

            if (theVariable.Placement == PlacementType.Heading)
            {
                variableIndex = matrixHelper._model.Meta.Heading.IndexOf(theVariable);

                // Check for which column to start
                matrixHelper.CalcHeadingWeights(column);


                // Find the column of the base value
                int baseValueColumn = 0;

                baseValueColumn = GetBaseValueIndex(variableIndex, matrixHelper._headVariablesValueIndex, matrixHelper.PMHeading);


                baseValueColumn = baseValueColumn + baseValueIndex * matrixHelper.PMHeading[variableIndex + 1];

                // Read the base value
                calcValue = _model.Data.ReadElement(row, baseValueColumn);
            }

            else
            {
                variableIndex = matrixHelper._model.Meta.Stub.IndexOf(theVariable);

                // Check for which row to start
                matrixHelper.CalcStubWeights(row);

                // Find the row of the base value
                int baseValueRow;

                baseValueRow = GetBaseValueIndex(variableIndex, matrixHelper._stubVariablesValueIndex, matrixHelper.PMStub);


                baseValueRow = baseValueRow + baseValueIndex * matrixHelper.PMStub[variableIndex + 1];

                // Read the base value
                calcValue = _model.Data.ReadElement(baseValueRow, column);

            }

            return calcValue;
        }

        /// <summary>
        /// Returns the selection from the description
        /// </summary>
        /// <param name="rhs">Description object</param>
        /// <returns>Selection object</returns>
        /// <remarks></remarks>
        private Selection GetVariableSelection(CalculatePerPartDescription rhs)
        {
            Selection variableSelection = null;

            // Get the variable/value selection
            for (int i = 0, loopTo = rhs.ValueSelection.Count() - 1; i <= loopTo; i++)
            {
                if (rhs.ValueSelection[i].ValueCodes.Count > 0)
                {
                    // assign to work with
                    variableSelection = rhs.ValueSelection[i];
                    break;
                }
            }

            if (variableSelection is null)
            {
                throw new PXOperationException("VariableValue selection missing!");
            }

            return variableSelection;
        }

        /// <summary>
        /// Returns the index of the row/column of the value to base the per part calculation upon
        /// </summary>
        /// <param name="variableIndex">Index of the variable to base the calculation upon</param>
        /// <param name="valueIndexes">Integer array with variable indexes</param>
        /// <param name="valueWeights">Integer array with variable weights</param>
        /// <returns></returns>
        /// <remarks>
        /// Offset for the value in CalculatePerPartSelectionType.OneVariableOneValue CalculationVariant
        /// is not included. Must be added outside this function
        /// </remarks>
        private int GetBaseValueIndex(int variableIndex, int[] valueIndexes, int[] valueWeights)

        {
            int baseValueIndex = 0;

            for (int x = 0, loopTo = valueIndexes.Count() - 1; x <= loopTo; x++)
            {
                // Do not check for the selected variable
                if (x != variableIndex)
                {
                    baseValueIndex = baseValueIndex + valueIndexes[x] * valueWeights[x + 1];
                }
            }

            return baseValueIndex;
        }

        /// <summary>
        /// Initiates variables of the CalculatePerPartTransferData method
        /// </summary>
        /// <param name="theNewVariable">The new variable</param>
        /// <param name="newVariableIndex">Index of the new variable</param>
        /// <param name="indexPositionChange"></param>
        /// <param name="valueShiftInterval"></param>
        /// <remarks></remarks>
        private void InitiateTransferData(Variable theNewVariable, ref int newVariableIndex, ref int indexPositionChange, ref int valueShiftInterval)



        {

            // Find the new variables index position
            if (theNewVariable.Placement == PlacementType.Heading)
            {
                newVariableIndex = _newMeta.Heading.IndexOf(theNewVariable);
                indexPositionChange = _operationsHelper.GetVariableIndexSpan(newVariableIndex, NewMeta.Heading);
                valueShiftInterval = _PMHeading[newVariableIndex];
            }
            else
            {
                newVariableIndex = _newMeta.Stub.IndexOf(theNewVariable);
                indexPositionChange = _operationsHelper.GetVariableIndexSpan(newVariableIndex, NewMeta.Stub);
                valueShiftInterval = _PMStub[newVariableIndex];
            }
        }
    }
}