using System.Collections;
using Microsoft.VisualBasic.CompilerServices;
using PCAxis.Paxiom.Localization;

namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Operation that splits the timevariable into two new variables: 
    /// A year variable and a timescale variable. Timescale can be either month or quarter.
    /// </summary>
    /// <remarks></remarks>
    public class SplitTimevariable : IPXOperation
    {

        #region Private members
        private PMatrixHelper _pMatrixHelper;
        private PXModel _oldModel;
        private Variable _timeVar;
        private System.Collections.Specialized.StringCollection _uniqueYears;
        private PxResourceManager _resMan;
        private Variable _yearVar;
        private Variable _TimescaleVar;
        private PXMeta _newMeta;
        private PXData _newData;
        private int _timeVarIndex;
        #endregion

        public SplitTimevariable()
        {
            _uniqueYears = new System.Collections.Specialized.StringCollection();
            _resMan = PxResourceManager.GetResourceManager();
        }

        /// <summary>
        /// Executes the "Split time variable" operation
        /// </summary>
        /// <param name="oldModel">The old model</param>
        /// <param name="rhs">Not used</param>
        /// <returns>The new model containg the year and timescale variables</returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, object rhs)
        {
            PXModel newModel;

            _oldModel = oldModel;
            _newMeta = oldModel.Meta.CreateCopy();

            // Read old meta
            FindTimeVariable();
            FindUniqueYears();

            // Create new model
            CreateNewTimeVariables();
            ReplaceTimeVariable();
            CreateNewData();

            // InitializeHelpMatrixes()
            _pMatrixHelper = new PMatrixHelper(oldModel);
            _pMatrixHelper.NewMeta = _newMeta;

            WriteData();

            newModel = new PXModel(_newMeta, _newData);
            newModel.IsComplete = true;

            return newModel;
        }

        #region Read old meta methods
        /// <summary>
        /// Finds the time variable
        /// </summary>
        /// <remarks>
        /// Throws PXOperationException if no time variable was found
        /// </remarks>
        private void FindTimeVariable()
        {
            // Find the time variable
            // For Each variable As Variable In _oldMeta.Variables
            foreach (Variable variable in _newMeta.Variables)
            {
                if (variable.HasTimeValue)
                {
                    _timeVar = variable;
                    break;
                }
            }

            if (_timeVar is null)
            {
                throw new PXOperationException("Could not find time variable");
            }

            if (_timeVar.TimeScale != TimeScaleType.Monthly & _timeVar.TimeScale != TimeScaleType.Quartely)
            {
                throw new PXOperationException("Can not split time when timescale is year, halfyear or week");
            }

            // Find variable index of the time variable
            if (_timeVar.Placement == PlacementType.Heading)
            {
                _timeVarIndex = _newMeta.Heading.GetIndexByCode(_timeVar.Code);
            }
            else
            {
                _timeVarIndex = _newMeta.Stub.GetIndexByCode(_timeVar.Code);
            }
        }

        /// <summary>
        /// Finds the unique years. Adds them to the _uniqueYears StringCollection.
        /// </summary>
        /// <remarks></remarks>
        private void FindUniqueYears()
        {
            _uniqueYears.Clear();

            foreach (ValueType Value in _timeVar.Values)
                AddYears(Value.TimeValue);

            // Sort the years...
            ArrayList.Adapter(_uniqueYears).Sort();
        }

        /// <summary>
        /// Adds one or more years to the _uniqueYears collection
        /// </summary>
        /// <param name="strVal">The string containing the year or the interval of years</param>
        /// <remarks></remarks>
        private void AddYears(string strVal)
        {
            if (strVal.IndexOf("-") != -1)
            {
                // Interval
                string[] interval;
                int y1, y2;

                interval = strVal.Split('-');
                if (interval.Length != 2)
                {
                    return;
                }

                y1 = Conversions.ToInteger(ReadYear(interval[0]));
                y2 = Conversions.ToInteger(ReadYear(interval[1]));

                if (y2 < y1)
                {
                    throw new PXOperationException("Illegal interval: " + strVal);
                }

                for (int i = y1, loopTo = y2; i <= loopTo; i++)
                    AddYear(i.ToString());
            }
            else
            {
                // Single year
                AddYear(ReadYear(strVal));
            }
        }

        /// <summary>
        /// Adds a single year to the _uniqueYears collection if it does not already exists in 
        /// the collection
        /// </summary>
        /// <param name="year">The year to add</param>
        /// <remarks></remarks>
        private void AddYear(string year)
        {
            if (year.Length == 4)
            {
                if (!_uniqueYears.Contains(year))
                {
                    _uniqueYears.Add(year);
                }
            }
        }

        /// <summary>
        /// Reads out the year part of a time variable value
        /// </summary>
        /// <param name="strVal">The time variable value</param>
        /// <returns>The year string</returns>
        /// <remarks>The year is supposed to be contained in the 4 first characters.</remarks>
        private string ReadYear(string strVal)
        {
            string year = "";

            if (string.IsNullOrEmpty(strVal))
            {
                return year;
            }

            strVal = strVal.Trim('"');

            if (strVal.Length < 4)
            {
                // Must at least contain a year CCYY (C for Century, Y for Year)
                return year;
            }

            year = strVal.Substring(0, 4);
            return year;
        }
        #endregion

        #region Create new model methods
        /// <summary>
        /// Creates the new time variables that will replace the old time variable.
        /// A year variable is allways created. The timescale variable that is created 
        /// corresponds to the type of the time variable.
        /// </summary>
        /// <remarks></remarks>
        private void CreateNewTimeVariables()
        {
            string[] langs = GetLanguages();
            int langIndex = 0;

            // ----------
            // Creation 
            // ----------
            CreateYearVariable(langs.Length);
            CreateTimescaleVariable(langs.Length);

            // --------------------
            // Set language texts
            // --------------------
            foreach (string lang in langs)
            {
                // Set language on Year variable
                PaxiomUtil.SetLanguage(_yearVar, langIndex);
                SetYearVariableLanguage(lang);

                // Set language on Timescale variable
                PaxiomUtil.SetLanguage(_TimescaleVar, langIndex);
                SetTimescaleVariableLanguage(lang);

                langIndex = langIndex + 1;
            }

            PaxiomUtil.SetLanguage(_yearVar, _newMeta.CurrentLanguageIndex);
            PaxiomUtil.SetLanguage(_TimescaleVar, _newMeta.CurrentLanguageIndex);
        }

        /// <summary>
        /// Creates the year variable
        /// </summary>
        /// <param name="languages">Number of languages in the model</param>
        /// <remarks></remarks>
        private void CreateYearVariable(int languages)
        {
            _yearVar = new Variable();
            for (int i = 0, loopTo = _uniqueYears.Count - 1; i <= loopTo; i++)
                _yearVar.Values.Add(new ValueType());
            _yearVar.Values.SetFictionalCodes();
            PaxiomUtil.ResizeLanguageVariables(_yearVar, languages);
            _yearVar.Placement = _timeVar.Placement;
        }

        /// <summary>
        /// Creates the timescale variable
        /// </summary>
        /// <param name="languages">Number of languages in the model</param>
        /// <remarks>Throws PXOperationException if timescale is other than Monthly or Quarterly</remarks>
        private void CreateTimescaleVariable(int languages)
        {
            _TimescaleVar = new Variable();

            switch (_timeVar.TimeScale)
            {
                case TimeScaleType.Monthly:
                    // Add value for each month
                    for (int i = 0; i <= 12 - 1; i++)
                        _TimescaleVar.Values.Add(new ValueType());
                    break;
                case TimeScaleType.Quartely:
                    // Add value for each quarter
                    for (int i = 0; i <= 4 - 1; i++)
                        _TimescaleVar.Values.Add(new ValueType());
                    break;
            }
            _TimescaleVar.Values.SetFictionalCodes();
            PaxiomUtil.ResizeLanguageVariables(_TimescaleVar, languages);
            _TimescaleVar.Placement = _timeVar.Placement;
        }


        /// <summary>
        /// Sets language texts for the year variable
        /// </summary>
        /// <param name="lang">The actual language</param>
        /// <remarks></remarks>
        private void SetYearVariableLanguage(string lang)
        {
            _yearVar.Name = _resMan.GetString("PxcOpSplitTimeVarYear", lang);

            for (int i = 0, loopTo = _yearVar.Values.Count - 1; i <= loopTo; i++)
                _yearVar.Values[i].ValueString = _uniqueYears[i];
        }


        /// <summary>
        /// Sets language texts for the timescale variable.
        /// </summary>
        /// <param name="lang">The actual language</param>
        /// <remarks></remarks>
        private void SetTimescaleVariableLanguage(string lang)
        {
            switch (_timeVar.TimeScale)
            {
                case TimeScaleType.Monthly:
                    _TimescaleVar.Name = _resMan.GetString("PxcOpSplitTimeVarMonth", lang);
                    _TimescaleVar.Values[0].ValueString = _resMan.GetString("PxcOpSplitTimeVarJanuary", lang);
                    _TimescaleVar.Values[1].ValueString = _resMan.GetString("PxcOpSplitTimeVarFebruary", lang);
                    _TimescaleVar.Values[2].ValueString = _resMan.GetString("PxcOpSplitTimeVarMarch", lang);
                    _TimescaleVar.Values[3].ValueString = _resMan.GetString("PxcOpSplitTimeVarApril", lang);
                    _TimescaleVar.Values[4].ValueString = _resMan.GetString("PxcOpSplitTimeVarMay", lang);
                    _TimescaleVar.Values[5].ValueString = _resMan.GetString("PxcOpSplitTimeVarJune", lang);
                    _TimescaleVar.Values[6].ValueString = _resMan.GetString("PxcOpSplitTimeVarJuly", lang);
                    _TimescaleVar.Values[7].ValueString = _resMan.GetString("PxcOpSplitTimeVarAugust", lang);
                    _TimescaleVar.Values[8].ValueString = _resMan.GetString("PxcOpSplitTimeVarSeptember", lang);
                    _TimescaleVar.Values[9].ValueString = _resMan.GetString("PxcOpSplitTimeVarOctober", lang);
                    _TimescaleVar.Values[10].ValueString = _resMan.GetString("PxcOpSplitTimeVarNovember", lang);
                    _TimescaleVar.Values[11].ValueString = _resMan.GetString("PxcOpSplitTimeVarDecember", lang);
                    break;
                case TimeScaleType.Quartely:
                    _TimescaleVar.Name = _resMan.GetString("PxcOpSplitTimeVarQuarter", lang);
                    _TimescaleVar.Values[0].ValueString = _resMan.GetString("PxcOpSplitTimeVarQuarter1", lang);
                    _TimescaleVar.Values[1].ValueString = _resMan.GetString("PxcOpSplitTimeVarQuarter2", lang);
                    _TimescaleVar.Values[2].ValueString = _resMan.GetString("PxcOpSplitTimeVarQuarter3", lang);
                    _TimescaleVar.Values[3].ValueString = _resMan.GetString("PxcOpSplitTimeVarQuarter4", lang);
                    break;
            }
        }

        /// <summary>
        /// Get the languages in the model
        /// </summary>
        /// <returns>String array with all the language codes in the model</returns>
        /// <remarks></remarks>
        private string[] GetLanguages()
        {
            string[] langs;

            langs = _newMeta.GetAllLanguages();

            if (langs is null)
            {
                // Only default language exists - Add it to langs
                langs = new string[1];
                langs[0] = _newMeta.Language;
            }

            return langs;
        }

        /// <summary>
        /// Replace the timevariable with the new year- and timescale variables
        /// </summary>
        /// <remarks></remarks>
        private void ReplaceTimeVariable()
        {
            int index;

            // Replace the old time variable with our new variables
            if (_timeVar.Placement == PlacementType.Heading)
            {
                index = _newMeta.Heading.IndexOf(_timeVar);
            }
            else
            {
                index = _newMeta.Stub.IndexOf(_timeVar);
            }

            _newMeta.RemoveVariable(_timeVar);
            _newMeta.InsertVariable(index, _yearVar);
            _newMeta.InsertVariable(index + 1, _TimescaleVar);

            _newMeta.CreateTitle();
        }

        /// <summary>
        /// Creates a new PXData object that corresponds to the new Meta containing the
        /// Year- and timescale variables
        /// </summary>
        /// <remarks>All elements in the data is initilzed with "Data missing"</remarks>
        private void CreateNewData()
        {
            int rows = 1;
            int columns = 1;

            for (int i = 0, loopTo = _newMeta.Stub.Count - 1; i <= loopTo; i++)
                rows *= _newMeta.Stub[i].Values.Count;

            for (int i = 0, loopTo1 = _newMeta.Heading.Count - 1; i <= loopTo1; i++)
                columns *= _newMeta.Heading[i].Values.Count;

            _newData = new PXData();

            _newData.SetMatrixSize(rows, columns);

            for (int row = 0, loopTo2 = _newData.MatrixRowCount - 1; row <= loopTo2; row++)
            {
                for (int col = 0, loopTo3 = _newData.MatrixColumnCount - 1; col <= loopTo3; col++)
                    _newData.WriteElement(row, col, PXConstant.DATASYMBOL_1);
            }
        }

        /// <summary>
        /// Reads from the old PXData and writes to the new PXData.
        /// </summary>
        /// <remarks></remarks>
        private void WriteData()
        {
            double theValue;
            int row;
            int col;

            for (int rowIndex = 0, loopTo = _oldModel.Data.MatrixRowCount - 1; rowIndex <= loopTo; rowIndex++)
            {
                int valueIndex;
                string value;

                for (int colIndex = 0, loopTo1 = _oldModel.Data.MatrixColumnCount - 1; colIndex <= loopTo1; colIndex++)
                {
                    if (_timeVar.Placement == PlacementType.Heading)
                    {
                        row = rowIndex;

                        // -----------------------------
                        // Find the column to write to
                        // -----------------------------

                        // Identify heading values for this column
                        _pMatrixHelper.CalcHeadingWeights(colIndex);

                        // Identify valueindex for the time variable
                        valueIndex = _pMatrixHelper.HeadVariablesValueIndex[_timeVarIndex];

                        // Identify the value for the time variable
                        value = _timeVar.Values[valueIndex].TimeValue;
                        // Find the column to write to
                        col = GetRowColumnIndex(value);
                    }
                    else
                    {
                        col = colIndex;

                        // --------------------------
                        // Find the row to write to
                        // --------------------------

                        // Identify stub values for this row
                        _pMatrixHelper.CalcStubWeights(rowIndex);

                        // Identify valueindex for the time variable
                        valueIndex = _pMatrixHelper.StubVariablesValueIndex[_timeVarIndex];

                        // Identify the value for the time variable
                        value = _timeVar.Values[valueIndex].TimeValue;
                        // Find the row to write to
                        row = GetRowColumnIndex(value);
                    }

                    // Read from old data
                    theValue = _oldModel.Data.ReadElement(rowIndex, colIndex);

                    // Write to new data
                    _newData.WriteElement(row, col, theValue);
                }
            }
        }



        /// <summary>
        /// Calculates which row or column to write to.
        /// </summary>
        /// <param name="value">The actual TimeValue. Used to identify valueindex for the
        /// year- and timescale variables</param>
        /// <returns>Row- or columnindex</returns>
        /// <remarks></remarks>
        private int GetRowColumnIndex(string value)
        {
            string year;
            int yearIndex;
            var periodIndex = default(int);
            int index = 0;
            int j = 0;

            year = ReadYear(value);
            yearIndex = _uniqueYears.IndexOf(year);

            switch (_timeVar.TimeScale)
            {
                case TimeScaleType.Monthly:
                    periodIndex = ReadMonth(value);
                    break;
                case TimeScaleType.Quartely:
                    periodIndex = ReadQuarter(value);
                    break;
            }

            if (yearIndex == -1 | periodIndex == -1)
            {
                throw new PXOperationException("Calculation error");
            }

            if (_timeVar.Placement == PlacementType.Heading)
            {
                for (int i = 0, loopTo = _pMatrixHelper.HeadVariablesValueIndex.Length - 1; i <= loopTo; i++)
                {
                    if (i != _timeVarIndex)
                    {
                        index = index + _pMatrixHelper.NewPMHeading[j + 1] * _pMatrixHelper.HeadVariablesValueIndex[i];
                    }
                    else
                    {
                        index = index + _pMatrixHelper.NewPMHeading[j + 1] * yearIndex;
                        j = j + 1;
                        index = index + _pMatrixHelper.NewPMHeading[j + 1] * periodIndex;
                    }
                    j = j + 1;
                }
            }
            else
            {
                for (int i = 0, loopTo1 = _pMatrixHelper.StubVariablesValueIndex.Length - 1; i <= loopTo1; i++)
                {
                    if (i != _timeVarIndex)
                    {
                        index = index + _pMatrixHelper.NewPMStub[j + 1] * _pMatrixHelper.StubVariablesValueIndex[i];
                    }
                    else
                    {
                        index = index + _pMatrixHelper.NewPMStub[j + 1] * yearIndex;
                        j = j + 1;
                        index = index + _pMatrixHelper.NewPMStub[j + 1] * periodIndex;
                    }
                    j = j + 1;
                }
            }

            return index;
        }

        /// <summary>
        /// Reads the month-part of the given value
        /// </summary>
        /// <param name="value">The value to read from</param>
        /// <returns>The month index</returns>
        /// <remarks></remarks>
        private int ReadMonth(string value)
        {
            string month = "";

            if (string.IsNullOrEmpty(value))
            {
                return -1;
            }

            value = value.Trim('"');

            if (value.Length < 6)
            {
                // Must at least contain a year CCYYMM (C for Century, Y for Year, M for Month) 
                return -1;
            }

            month = value.Substring(4, 2);
            return Conversions.ToInteger(month) - 1;
        }

        /// <summary>
        /// Reads the quarter-part of the given value
        /// </summary>
        /// <param name="value">The value to read from</param>
        /// <returns>The quarter index</returns>
        /// <remarks></remarks>
        private int ReadQuarter(string value)
        {
            string quarter = "";

            if (string.IsNullOrEmpty(value))
            {
                return -1;
            }

            value = value.Trim('"');

            if (value.Length < 5)
            {
                // Must at least contain a year CCYYQ (C for Century, Y for Year, Q for Quarter) 
                return -1;
            }

            quarter = value.Substring(4, 1);
            return Conversions.ToInteger(quarter) - 1;
        }
        #endregion

    }

}