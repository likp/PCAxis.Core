using System;
using System.Collections.Generic;
using System.Linq;

namespace PCAxis.Paxiom
{

    public class DataFormatter
    {

        #region Private fields

        private PXModel _model;
        private MidpointRounding _roundingRule;
        private DataNotePlacementType _dataNotePlacement;
        private ZeroOptionType _zeroOption = ZeroOptionType.ShowAll;
        private InformationLevelType _infoLevel = InformationLevelType.AllFootnotes;
        private string[] _dataSymbols = new string[] { Settings.DataSymbols.SymbolNIL, Settings.DataSymbols.get_Symbol(1), Settings.DataSymbols.get_Symbol(2), Settings.DataSymbols.get_Symbol(3), Settings.DataSymbols.get_Symbol(4), Settings.DataSymbols.get_Symbol(5), Settings.DataSymbols.get_Symbol(6), Settings.DataSymbols.get_Symbol(7) };


        private bool _haveSubPrecisions;
        private Dictionary<string, Dictionary<string, int>> _subPrecisions = new Dictionary<string, Dictionary<string, int>>();
        private DataIndexer _indexer;
        private SecrecyOptionType _secrecy = SecrecyOptionType.None;
        private bool _showDataNotes = true;

        #endregion

        #region Public properties

        /// <summary>
        /// The placemnt of the datanote
        /// </summary>
        /// <value>The placemnt of the datanote</value>
        /// <returns>The placemnt of the datanote</returns>
        /// <remarks></remarks>
        public DataNotePlacementType DataNotePlacment
        {
            get
            {
                return _dataNotePlacement;
            }
            set
            {
                _dataNotePlacement = value;
            }
        }

        /// <summary>
        /// how rows of zeros should be treated
        /// </summary>
        /// <value>how rows of zeros should be treated</value>
        /// <returns>how rows of zeros should be treated</returns>
        /// <remarks></remarks>
        public ZeroOptionType ZeroOption
        {
            get
            {
                return _zeroOption;
            }
            set
            {
                _zeroOption = value;
            }
        }

        /// <summary>
        /// How much metadata information that should be included
        /// </summary>
        /// <value>How much metadata information that should be included</value>
        /// <returns>How much metadata information that should be included</returns>
        /// <remarks></remarks>
        public InformationLevelType InformationLevel
        {
            get
            {
                return _infoLevel;
            }
            set
            {
                _infoLevel = value;
            }
        }

        /// <summary>
        /// What type of data symbols that should be used when displaying the cube
        /// </summary>
        /// <param name="index">index of the datasymbol</param>
        /// <value>the symbol to use</value>
        /// <returns>the symbol to use</returns>
        /// <remarks>Use index 1 for DataSymbol1</remarks>
        public string get_DataSymbols(int index)
        {
            if (index > 0 && index < 8)
            {
                return _dataSymbols[index];
            }
            else
            {
                // TODO grive proper error code
                throw new PXException();
            }
        }
        public void set_DataSymbols(int index, string value)
        {
            if (index > 0 && index < 8)
            {
                _dataSymbols[index] = value;
            }
            else
            {
                // TODO grive proper error code
                throw new PXException();
            }
        }


        /// <summary>
        /// Rounding rule to be used for calculations
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public MidpointRounding RoundingRule
        {
            get
            {
                return _roundingRule;
            }
        }

        /// <summary>
        /// Symbol for DataSymbolNil
        /// </summary>
        /// <value>Symbol for DataSymbolNil</value>
        /// <returns>Symbol for DataSymbolNil</returns>
        /// <remarks></remarks>
        public string DataSymbolNIL
        {
            get
            {
                return _dataSymbols[0];
            }
            set
            {
                _dataSymbols[0] = value;
            }
        }

        public SecrecyOptionType Secrecy
        {
            get
            {
                return _secrecy;
            }
            set
            {
                _secrecy = value;
            }
        }

        public bool ShowDataNotes
        {
            get
            {
                return _showDataNotes;
            }
            set
            {
                _showDataNotes = value;
            }
        }


        #region NumberFormat properties

        // Uses the default numberformat for the thread
        private System.Globalization.NumberFormatInfo _defaultNumberFormat = (System.Globalization.NumberFormatInfo)System.Threading.Thread.CurrentThread.CurrentUICulture.NumberFormat.Clone();
        private System.Globalization.NumberFormatInfo _otherNumberFormat;
        private string _dataFormat = "N";

        public string DecimalSeparator
        {
            get
            {
                return _defaultNumberFormat.NumberDecimalSeparator;
            }
            set
            {
                _defaultNumberFormat.NumberDecimalSeparator = value;
            }
        }


        public string ThousandSeparator
        {
            get
            {
                return _defaultNumberFormat.NumberGroupSeparator;
            }
            set
            {
                _defaultNumberFormat.NumberGroupSeparator = value;
            }
        }

        public int DecimalPrecision
        {
            get
            {
                return _defaultNumberFormat.NumberDecimalDigits;
            }
            set
            {
                _defaultNumberFormat.NumberDecimalDigits = value;
            }
        }

        public string DataFormat
        {
            get
            {
                return _dataFormat;
            }
            set
            {
                _dataFormat = value;
            }
        }
        #endregion

        #endregion

        #region Constructor and initialization


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="model">the model containing the data</param>
        /// <remarks></remarks>
        public DataFormatter(PXModel model)
        {
            _secrecy = Settings.Numbers.SecrecyOption;
            _model = model;
            Init();
        }

        private void Init()
        {
            // Sets the default number separators
            _defaultNumberFormat.NumberGroupSeparator = Settings.GetLocale(_model.Meta.GetPreferredLanguage()).ThousandSeparator;
            _defaultNumberFormat.NumberDecimalSeparator = Settings.GetLocale(_model.Meta.GetPreferredLanguage()).DecimalSeparator;

            // Overrides the default values if datasymbols is specified in the model
            if (!string.IsNullOrEmpty(_model.Meta.DataSymbolNIL))
            {
                _dataSymbols[0] = _model.Meta.DataSymbolNIL;
            }

            if (!string.IsNullOrEmpty(_model.Meta.DataSymbol1))
            {
                _dataSymbols[1] = _model.Meta.DataSymbol1;
            }

            if (!string.IsNullOrEmpty(_model.Meta.DataSymbol2))
            {
                _dataSymbols[2] = _model.Meta.DataSymbol2;
            }

            if (!string.IsNullOrEmpty(_model.Meta.DataSymbol3))
            {
                _dataSymbols[3] = _model.Meta.DataSymbol3;
            }

            if (!string.IsNullOrEmpty(_model.Meta.DataSymbol4))
            {
                _dataSymbols[4] = _model.Meta.DataSymbol4;
            }

            if (!string.IsNullOrEmpty(_model.Meta.DataSymbol5))
            {
                _dataSymbols[5] = _model.Meta.DataSymbol5;
            }

            if (!string.IsNullOrEmpty(_model.Meta.DataSymbol6))
            {
                _dataSymbols[6] = _model.Meta.DataSymbol6;
            }

            if (!string.IsNullOrEmpty(_model.Meta.DataSymbolSum))
            {
                _dataSymbols[7] = _model.Meta.DataSymbolSum;
            }

            // Checks if there are any diffrent precision
            if (_model.Meta.ContentVariable is not null && _model.Meta.ContentVariable.Values[0].HasPrecision())
            {
                _haveSubPrecisions = true;
            }
            else
            {
                _haveSubPrecisions = false;
            }

            if (_model.Meta.ShowDecimals >= 0)
            {
                if (_model.Meta.ShowDecimals < _model.Meta.Decimals)
                {
                    DecimalPrecision = _model.Meta.ShowDecimals;
                }
                else
                {
                    // TODO Check with LOUISE
                    DecimalPrecision = _model.Meta.Decimals;
                }
            }
            else
            {
                DecimalPrecision = _model.Meta.Decimals;
            }

            Variable @var;

            for (int i = 0, loopTo = _model.Meta.Variables.Count - 1; i <= loopTo; i++)
            {
                @var = _model.Meta.Variables[i];
                for (int j = 0, loopTo1 = @var.Values.Count - 1; j <= loopTo1; j++)
                {
                    // If value has a precision and it greater than ShowDecimal
                    if (@var.Values[j].Precision >= 0 & @var.Values[j].Precision > DecimalPrecision)
                    {
                        _haveSubPrecisions = true;
                        if (!_subPrecisions.ContainsKey(@var.Code))
                        {
                            _subPrecisions.Add(@var.Code, new Dictionary<string, int>());
                        }
                        _subPrecisions[@var.Code].Add(@var.Values[j].Code, @var.Values[j].Precision);
                    }
                }
            }

            // Sets the rounding
            switch (_model.Meta.Rounding)
            {
                case RoundingType.BankersRounding:
                    _roundingRule = MidpointRounding.ToEven;
                    break;
                case RoundingType.RoundUp:
                    _roundingRule = MidpointRounding.AwayFromZero;
                    break;
                default:
                    _roundingRule = Settings.Numbers.RoundingRule;
                    break;
            }

            // Sets default value for placment of the datanote
            _dataNotePlacement = Settings.DataNotes.Placment;

            if (_model.Meta.Confidential != 0)
            {
                _secrecy = SecrecyOptionType.Simple;
            }

            _indexer = new DataIndexer(_model.Meta);
        }

        #endregion

        #region Notes functions


        /// <summary>
        /// Gets all cellnotes for the current cell of the indexer as one string
        /// according to the selected InformationLevel
        /// </summary>
        /// <returns>All cellnotes</returns>
        /// <remarks></remarks>
        private string GetCellNote()
        {
            if (!(_infoLevel > InformationLevelType.None))
            {
                return string.Empty;
            }
            if (_model.Meta.CellNotes.Count == 0)
            {
                return string.Empty;
            }

            CellNote note;

            System.Text.StringBuilder sb = null;
            bool ok;
            for (int i = 0, loopTo = _model.Meta.CellNotes.Count - 1; i <= loopTo; i++)
            {
                note = _model.Meta.CellNotes[i];
                if (_infoLevel == InformationLevelType.MandantoryFootnotesOnly & !note.Mandatory)
                {
                    continue;
                }

                ok = true;
                Variable @var;
                int varIndex;
                int valIndex;
                for (int j = 0, loopTo1 = note.Conditions.Count - 1; j <= loopTo1; j++)
                {
                    @var = _model.Meta.Variables.GetByCode(note.Conditions[j].VariableCode);

                    if (@var is null)
                    {
                        ok = false;
                        break;
                    }

                    valIndex = @var.Values.GetIndexByCode(note.Conditions[j].ValueCode);
                    if (@var.Placement == PlacementType.Heading)
                    {
                        varIndex = _model.Meta.Heading.GetIndexByCode(note.Conditions[j].VariableCode);
                        if (_indexer.HeadingIndecies[varIndex] != valIndex)
                        {
                            ok = false;
                            break;
                        }
                    }
                    else
                    {
                        varIndex = _model.Meta.Stub.GetIndexByCode(note.Conditions[j].VariableCode);
                        if (_indexer.StubIndecies[varIndex] != valIndex)
                        {
                            ok = false;
                            break;
                        }
                    }
                }
                if (ok)
                {
                    if (sb is null)
                    {
                        sb = new System.Text.StringBuilder();
                    }
                    else
                    {
                        sb.Append(ControlChars.CrLf);
                    }
                    sb.Append(note.Text);
                }
            }
            if (sb is null)
            {
                return string.Empty;
            }

            return sb.ToString();
        }

        /// <summary>
        /// Gets all datacellnotes for the current cell of the indexer as one string
        /// according to the selected InformationLevel
        /// </summary>
        /// <returns>All datacellnotes</returns>
        /// <remarks></remarks>
        private string GetDataNote()
        {
            if (_model.Meta.DataNoteCells.Count == 0)
            {
                return string.Empty;
            }

            DataNoteCell note;
            System.Text.StringBuilder sb = null;
            bool ok;
            for (int i = 0, loopTo = _model.Meta.DataNoteCells.Count - 1; i <= loopTo; i++)
            {
                note = _model.Meta.DataNoteCells[i];

                ok = true;
                Variable @var;
                int varIndex;
                int valIndex;
                for (int j = 0, loopTo1 = note.Conditions.Count - 1; j <= loopTo1; j++)
                {
                    @var = _model.Meta.Variables.GetByCode(note.Conditions[j].VariableCode);

                    if (@var is null)
                    {
                        ok = false;
                        break;
                    }

                    valIndex = @var.Values.GetIndexByCode(note.Conditions[j].ValueCode);
                    if (@var.Placement == PlacementType.Heading)
                    {
                        varIndex = _model.Meta.Heading.GetIndexByCode(note.Conditions[j].VariableCode);
                        if (_indexer.HeadingIndecies[varIndex] != valIndex)
                        {
                            ok = false;
                            break;
                        }
                    }
                    else
                    {
                        varIndex = _model.Meta.Stub.GetIndexByCode(note.Conditions[j].VariableCode);
                        if (_indexer.StubIndecies[varIndex] != valIndex)
                        {
                            ok = false;
                            break;
                        }
                    }
                }
                if (ok)
                {
                    if (sb is null)
                    {
                        sb = new System.Text.StringBuilder();
                    }
                    else
                    {
                        sb.Append(ControlChars.CrLf);
                    }
                    sb.Append(note.Text);
                }
            }
            if (sb is null)
            {
                return string.Empty;
            }

            return sb.ToString();
        }

        #endregion


        /// <summary>
        /// Gets the rigth numberformat for a specific measure in the cube
        /// </summary>
        /// <param name="rowIndex">the row index of the measure</param>
        /// <param name="columnIndex">the column index of the measure</param>
        /// <returns>the NumberFormat for the measure</returns>
        /// <remarks></remarks>
        private System.Globalization.NumberFormatInfo GetFormat(int rowIndex, int columnIndex)
        {
            if (!_haveSubPrecisions)
            {
                return _defaultNumberFormat;
            }

            if (_otherNumberFormat is null)
            {
                _otherNumberFormat = (System.Globalization.NumberFormatInfo)_defaultNumberFormat.Clone();
            }

            _indexer.SetContext(rowIndex, columnIndex);

            int prec;
            string variableCode;
            string valueCode;
            prec = _defaultNumberFormat.NumberDecimalDigits;
            if (_indexer.HeadingIndecies is not null)
            {
                for (int i = 0, loopTo = _indexer.HeadingIndecies.Length - 1; i <= loopTo; i++)
                {
                    variableCode = _model.Meta.Heading[i].Code;
                    if (_subPrecisions.ContainsKey(variableCode))
                    {
                        valueCode = _model.Meta.Heading[i].Values[_indexer.HeadingIndecies[i]].Code;
                        if (_subPrecisions[variableCode].ContainsKey(valueCode))
                        {
                            prec = Math.Max(prec, _subPrecisions[variableCode][valueCode]);
                        }
                    }
                }
            }

            if (_indexer.StubIndecies is not null)
            {
                for (int i = 0, loopTo1 = _indexer.StubIndecies.Length - 1; i <= loopTo1; i++)
                {
                    variableCode = _model.Meta.Stub[i].Code;
                    if (_subPrecisions.ContainsKey(variableCode))
                    {
                        valueCode = _model.Meta.Stub[i].Values[_indexer.StubIndecies[i]].Code;
                        if (_subPrecisions[variableCode].ContainsKey(valueCode))
                        {
                            prec = Math.Max(prec, _subPrecisions[variableCode][valueCode]);
                        }
                    }
                }
            }

            _otherNumberFormat.NumberDecimalDigits = prec;

            return _otherNumberFormat;
        }

        /// <summary>
        /// Creates a String buffer to hold a row
        /// </summary>
        /// <returns>creates a string buffer that can hold a row of measures</returns>
        /// <remarks></remarks>
        public string[] CreateRowBuffer()
        {
            var buffer = new string[_model.Data.MatrixColumnCount];
            return buffer;
        }

        /// <summary>
        /// Gets as measure from the data matrix with the rigth format
        /// </summary>
        /// <param name="row">row index of the measure</param>
        /// <param name="column">column index for the measure</param>
        /// <returns>the measure</returns>
        /// <remarks></remarks>
        public string ReadElement(int row, int column)
        {
            double value;
            string data;

            value = _model.Data.ReadElement(row, column);

            if (_secrecy == SecrecyOptionType.Simple)
            {
                if (value == 1.0d)
                {
                    value = 0.0d;
                }
                else if (value == 2.0d)
                {
                    value = 3.0d;
                }
            }

            // Check if it is a reserved value
            int index;
            index = Array.IndexOf(PXConstant.ProtectedValues, value);
            if (index >= 0)
            {
                data = _dataSymbols[index];
            }
            else
            {
                // If not reserved value convert the float value to string
                System.Globalization.NumberFormatInfo nfi;
                if (_haveSubPrecisions)
                {
                    nfi = GetFormat(row, column);
                }
                else
                {
                    nfi = _defaultNumberFormat;
                }

                data = Math.Round(value, nfi.NumberDecimalDigits, _roundingRule).ToString(_dataFormat, nfi);
            }

            // Only calc the indexes if there are datanotecells
            if (_model.Meta.DataNoteCells.Count > 0)
            {
                _indexer.SetContext(row, column);
            }
            if (ShowDataNotes)
            {
                string dataNote = "";
                if (!(_dataNotePlacement == DataNotePlacementType.None))
                {
                    if (_model.Data.UseDataCellMatrix && _model.Data.DataCellMatrixIsFilled)
                    {
                        dataNote = _model.Data.ReadDataCellNoteElement(row, column);
                    }
                    else
                    {
                        dataNote = GetDataNote();
                    }
                }
                // Adds the datanote
                switch (_dataNotePlacement)
                {
                    case DataNotePlacementType.After:
                        data = data + dataNote;
                        break;
                    case DataNotePlacementType.Before:
                        data = dataNote + data;
                        break;
                }
            }
            return data;
        }

        /// <summary>
        /// Gets as measure from the data matrix with the rigth format
        /// </summary>
        /// <param name="row">row index of the measure</param>
        /// <param name="column">column index of the measure</param>
        /// <param name="note">notes that are associated to the measure</param>
        /// <returns>the string display of the measure</returns>
        /// <remarks></remarks>
        public string ReadElement(int row, int column, ref string note)
        {
            double value;
            string data;

            value = _model.Data.ReadElement(row, column);

            if (_secrecy == SecrecyOptionType.Simple)
            {
                if (value == 1.0d)
                {
                    value = 0.0d;
                }
                else if (value == 2.0d)
                {
                    value = 3.0d;
                }
            }

            // check if NPM
            int index;
            index = Array.IndexOf(PXConstant.ProtectedValues, value);
            if (index >= 0)
            {
                data = _dataSymbols[index];
            }
            else
            {
                // Convert floeat value to string
                System.Globalization.NumberFormatInfo nfi;
                if (_haveSubPrecisions)
                {
                    nfi = GetFormat(row, column);
                }
                else
                {
                    nfi = _defaultNumberFormat;

                }

                data = Math.Round(value, nfi.NumberDecimalDigits, _roundingRule).ToString(_dataFormat, nfi);

            }

            // Only calc index if there are cellnotes or datacellnotes
            if (_model.Meta.DataNoteCells.Count > 0 || _model.Meta.CellNotes.Count > 0)
            {
                _indexer.SetContext(row, column);
            }

            // Gets cellnotes
            if (_infoLevel > InformationLevelType.None)
            {
                note = GetCellNote();
            }
            else
            {
                note = string.Empty;
            }

            if (ShowDataNotes)
            {

                string dataNote = "";

                if (!(_dataNotePlacement == DataNotePlacementType.None))
                {
                    if (_model.Data.UseDataCellMatrix && _model.Data.DataCellMatrixIsFilled)
                    {
                        dataNote = _model.Data.ReadDataCellNoteElement(row, column);
                    }
                    else
                    {
                        dataNote = GetDataNote();
                    }
                }

                // Adds the datanote
                switch (_dataNotePlacement)
                {
                    case DataNotePlacementType.After:
                        data = data + dataNote;
                        break;
                    case DataNotePlacementType.Before:
                        data = dataNote + data;
                        break;
                }
            }
            return data;
        }

        /// <summary>
        /// Returns element data only, note and dataNote reference variables are set
        /// </summary>
        /// <param name="row">row index of the measure</param>
        /// <param name="column">column index of the measure</param>
        /// <param name="note">notes associated to the measure</param>
        /// <param name="dataNote">datanote for the measure</param>
        /// <returns>the measure</returns>
        /// <remarks></remarks>
        public string ReadElement(int row, int column, ref string note, ref string dataNote)
        {
            double value;
            string data;

            value = _model.Data.ReadElement(row, column);

            if (_secrecy == SecrecyOptionType.Simple)
            {
                if (value == 1.0d)
                {
                    value = 0.0d;
                }
                else if (value == 2.0d)
                {
                    value = 3.0d;
                }
            }

            // check if NPM
            int index;
            index = Array.IndexOf(PXConstant.ProtectedValues, value);
            if (index >= 0)
            {
                data = _dataSymbols[index];
            }
            else
            {
                // Convert float to string
                System.Globalization.NumberFormatInfo nfi;
                if (_haveSubPrecisions)
                {
                    nfi = GetFormat(row, column);
                }
                else
                {
                    nfi = _defaultNumberFormat;

                }
                data = Math.Round(value, nfi.NumberDecimalDigits, _roundingRule).ToString(_dataFormat, nfi);
            }

            // Only calc index if there are cellnotes or datacellnotes
            if (_model.Meta.DataNoteCells.Count > 0 || _model.Meta.CellNotes.Count > 0)
            {
                _indexer.SetContext(row, column);
            }

            // Get notes
            if (_infoLevel > InformationLevelType.None)
            {
                note = GetCellNote();
            }
            else
            {
                note = string.Empty;
            }

            // Set the datanote depending on datanoteplacementtype

            dataNote = string.Empty;
            switch (_dataNotePlacement)
            {
                case DataNotePlacementType.After:
                case DataNotePlacementType.Before:
                    if (_dataNotePlacement != DataNotePlacementType.None)
                    {
                        if (_model.Data.UseDataCellMatrix && _model.Data.DataCellMatrixIsFilled)
                        {
                            dataNote = _model.Data.ReadDataCellNoteElement(row, column);
                        }
                        else
                        {
                            dataNote = GetDataNote();
                        }
                    }

                    break;
            }
            return data;
        }

        /// <summary>
        /// Returns element data only, note, dataNote and numberformatinfo reference variables are set
        /// </summary>
        /// <param name="row">row index of the measure</param>
        /// <param name="column">column index of the measure</param>
        /// <param name="note">notes associated to the measure</param>
        /// <param name="dataNote">datanote for the measure</param>
        /// <param name="numberFormatInfo">numberformatinfo for the measure</param>
        /// <returns>the measure</returns>
        /// <remarks></remarks>
        public string ReadElement(int row, int column, ref string note, ref string dataNote, ref System.Globalization.NumberFormatInfo numberFormatInfo)
        {
            double value;
            string data;

            value = _model.Data.ReadElement(row, column);

            if (_secrecy == SecrecyOptionType.Simple)
            {
                if (value == 1.0d)
                {
                    value = 0.0d;
                }
                else if (value == 2.0d)
                {
                    value = 3.0d;
                }
            }

            // check if NPM
            int index;
            index = Array.IndexOf(PXConstant.ProtectedValues, value);
            if (index >= 0)
            {
                data = _dataSymbols[index];
            }
            else
            {
                // Convert float to string
                System.Globalization.NumberFormatInfo nfi;
                if (_haveSubPrecisions)
                {
                    nfi = GetFormat(row, column);
                }
                else
                {
                    nfi = _defaultNumberFormat;

                }
                data = Math.Round(value, nfi.NumberDecimalDigits, _roundingRule).ToString(_dataFormat, nfi);
                numberFormatInfo = nfi;
            }

            // Only calc index if there are cellnotes or datacellnotes
            if (_model.Meta.DataNoteCells.Count > 0 || _model.Meta.CellNotes.Count > 0)
            {
                _indexer.SetContext(row, column);
            }

            // Get notes
            if (_infoLevel > InformationLevelType.None)
            {
                note = GetCellNote();
            }
            else
            {
                note = string.Empty;
            }

            // Set the datanote depending on datanoteplacementtype
            dataNote = string.Empty;
            switch (_dataNotePlacement)
            {
                case DataNotePlacementType.After:
                case DataNotePlacementType.Before:
                    if (_dataNotePlacement != DataNotePlacementType.None)
                    {
                        if (_model.Data.UseDataCellMatrix && _model.Data.DataCellMatrixIsFilled)
                        {
                            dataNote = _model.Data.ReadDataCellNoteElement(row, column);
                        }
                        else
                        {
                            dataNote = GetDataNote();
                        }
                    }

                    break;
            }

            return data;
        }

        /// <summary>
        /// Check if cell has attributes or notes
        /// </summary>
        /// <param name="row">Cell row</param>
        /// <param name="column">Cell column</param>
        /// <returns>True if the cell has attributes or notes, else false</returns>
        /// <remarks></remarks>
        public bool HasCellAttributesOrNotes(int row, int column)
        {
            bool indexCalculated = false;

            // Check if cell has attributes at cell level
            if (_model.Meta.Attributes.CellAttributes.Count > 0)
            {
                var key = GetAttributesCellKey(row, column);

                // So we don´t calculate the index again when checking for cellnotes...
                indexCalculated = true;

                if (_model.Meta.Attributes.CellAttributes.ContainsKey(key))
                {
                    return true;
                }
            }

            // Check if cell has notes
            if (_model.Meta.CellNotes.Count > 0)
            {
                if (!indexCalculated)
                {
                    _indexer.SetContext(row, column);
                }

                if (_infoLevel > InformationLevelType.None)
                {
                    if (GetCellNote().Length > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Get the attributes for the given cell
        /// </summary>
        /// <param name="row">Cell row</param>
        /// <param name="column">Cell column</param>
        /// <param name="attr">String array containing the attributes of the cell after method call has finished</param>
        /// <returns>True if the cell has attributes, else false</returns>
        /// <remarks></remarks>
        public bool GetCellAttributes(int row, int column, ref string[] attr)
        {
            var key = GetAttributesCellKey(row, column);

            if (_model.Meta.Attributes.CellAttributes.ContainsKey(key))
            {
                attr = _model.Meta.Attributes.CellAttributes[key];
                return true;
            }

            return false;
        }

        public List<string> GetCellNotes(int row, int column)
        {
            string[] separator = new[] { ControlChars.CrLf };

            _indexer.SetContext(row, column);

            return GetCellNote().Split(separator, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        /// <summary>
        /// Get a list of variable name - value name pairs for the given cell
        /// </summary>
        /// <param name="row">Cell row index</param>
        /// <param name="column">Cell column index</param>
        /// <returns>List with variable name - value name pairs</returns>
        /// <remarks></remarks>
        public List<KeyValuePair<string, string>> GetCellVariableValues(int row, int column)
        {
            Variable @var;
            ValueType val;
            var lst = new List<KeyValuePair<string, string>>();
            KeyValuePair<string, string> varval;

            _indexer.SetContext(row, column);

            // Run through all stub variables
            for (int i = 0, loopTo = _model.Meta.Stub.Count - 1; i <= loopTo; i++)
            {
                // Get the variable
                @var = _model.Meta.Stub[i];
                // Get the value connected to the row/column from the indexer
                val = @var.Values[_indexer.StubIndecies[i]];
                varval = new KeyValuePair<string, string>(@var.Name, val.ValueString);
                lst.Add(varval);
            }

            // Run through all heading variables
            for (int i = 0, loopTo1 = _model.Meta.Heading.Count - 1; i <= loopTo1; i++)
            {
                // Get the variable
                @var = _model.Meta.Heading[i];
                // Get the value connected to the row/column from the indexer
                val = @var.Values[_indexer.HeadingIndecies[i]];
                varval = new KeyValuePair<string, string>(@var.Name, val.ValueString);
                lst.Add(varval);
            }

            return lst;

        }

        /// <summary>
        /// Creates the key for identifying the attributes of the given cell
        /// </summary>
        /// <param name="row">Cell row</param>
        /// <param name="column">Cell column</param>
        /// <returns>Key identifying the attributes of the cell. The key is a VariableValuePairs object</returns>
        /// <remarks></remarks>
        private VariableValuePairs GetAttributesCellKey(int row, int column)
        {
            Variable @var;
            ValueType val;
            VariableValuePair pair;
            var pairs = new VariableValuePairs();

            _indexer.SetContext(row, column);

            // Run through all stub variables
            for (int i = 0, loopTo = _model.Meta.Stub.Count - 1; i <= loopTo; i++)
            {
                // Get the variable
                @var = _model.Meta.Stub[i];
                // Get the value connected to the row/column from the indexer
                val = @var.Values[_indexer.StubIndecies[i]];
                // Create VariableValuePair for this value
                pair = new VariableValuePair(@var.Code, val.Code);
                pairs.Add(pair);
            }

            // Run through all heading variables
            for (int i = 0, loopTo1 = _model.Meta.Heading.Count - 1; i <= loopTo1; i++)
            {
                // Get the variable
                @var = _model.Meta.Heading[i];
                // Get the value connected to the row/column from the indexer
                val = @var.Values[_indexer.HeadingIndecies[i]];
                // Create VariableValuePair for this value
                pair = new VariableValuePair(@var.Code, val.Code);
                pairs.Add(pair);
            }

            return pairs;
        }

        /// <summary>
        /// Checks if a specific row only contains zeros
        /// </summary>
        /// <param name="rowNumber">the row number in the data matrix</param>
        /// <returns>False if at least one of the data elements in the row is not zero otherwise True</returns>
        /// <remarks>If the rowNumber is outside the bounds of the data matrix true is returned</remarks>
        public bool IsZeroRow(int rowNumber)
        {
            if (rowNumber < 0 || rowNumber > _model.Data.MatrixRowCount)
            {
                return true;
            }

            double[] row = _model.Data.CreateRowBuffer();
            _model.Data.ReadLine(rowNumber, row);
            bool isZero = true;

            switch (_zeroOption)
            {
                case ZeroOptionType.ShowAll:
                    isZero = false;
                    break;
                case ZeroOptionType.NoZero:
                    isZero = CheckNoZero(row);
                    break;
                case ZeroOptionType.NoZeroAndNil:
                    isZero = CheckNoZeroAndNil(row);
                    break;
                case ZeroOptionType.NoSymbols:
                    isZero = CheckNoSymbols(row);
                    break;
                case ZeroOptionType.NoZeroNilAndSymbol:
                    isZero = CheckNoZeroNilAndSymbols(row);
                    break;
            }

            return isZero;

        }

        private bool CheckNoZero(double[] row)
        {
            bool isZero = true;
            for (int i = 0, loopTo = row.Length - 1; i <= loopTo; i++)
            {
                if (row[i] != 0.0d)
                {
                    if (!(_secrecy == SecrecyOptionType.Simple & row[i] == 1.0d))
                    {
                        isZero = false;
                        break;
                    }
                }
            }
            return isZero;
        }

        private bool CheckNoZeroAndNil(double[] row)
        {
            bool isZero = true;
            for (int i = 0, loopTo = row.Length - 1; i <= loopTo; i++)
            {
                if (row[i] != 0.0d && row[i] != PXConstant.DATASYMBOL_NIL)
                {
                    if (!(_secrecy == SecrecyOptionType.Simple & row[i] == 1.0d))
                    {
                        isZero = false;
                        break;
                    }
                }
            }
            return isZero;
        }

        private bool CheckNoSymbols(double[] row)
        {
            bool isZero = true;
            for (int i = 0, loopTo = row.Length - 1; i <= loopTo; i++)
            {
                if (row[i] != PXConstant.DATASYMBOL_1 && row[i] != PXConstant.DATASYMBOL_2 && row[i] != PXConstant.DATASYMBOL_3 && row[i] != PXConstant.DATASYMBOL_4 && row[i] != PXConstant.DATASYMBOL_5 && row[i] != PXConstant.DATASYMBOL_6 && row[i] != PXConstant.DATASYMBOL_7)





                {

                    if (!(_secrecy == SecrecyOptionType.Simple & row[i] == 1.0d))
                    {

                        isZero = false;
                        break;
                    }

                }
            }
            return isZero;
        }

        private bool CheckNoZeroNilAndSymbols(double[] row)
        {
            bool isZero = true;
            for (int i = 0, loopTo = row.Length - 1; i <= loopTo; i++)
            {
                if (row[i] != PXConstant.DATASYMBOL_1 && row[i] != PXConstant.DATASYMBOL_2 && row[i] != PXConstant.DATASYMBOL_3 && row[i] != PXConstant.DATASYMBOL_4 && row[i] != PXConstant.DATASYMBOL_5 && row[i] != PXConstant.DATASYMBOL_6 && row[i] != PXConstant.DATASYMBOL_7 && row[i] != PXConstant.DATASYMBOL_NIL && row[i] != 0.0d)







                {

                    if (!(_secrecy == SecrecyOptionType.Simple & row[i] == 1.0d))
                    {
                        isZero = false;
                        break;
                    }
                }
            }
            return isZero;
        }

        /// <summary>
        /// Utility function to get a numeric value formatted correctly (according to system settings) as a string.
        /// The returned string has the correct thousand- and decimal-separator.
        /// </summary>
        /// <param name="value">The numeric value</param>
        /// <param name="precision">Number of desired decimals</param>
        /// <returns>The numeric value formatted as a string</returns>
        /// <remarks></remarks>
        public static string NumericToString(decimal value, int precision, string language)
        {
            System.Globalization.NumberFormatInfo numberFormat = (System.Globalization.NumberFormatInfo)System.Threading.Thread.CurrentThread.CurrentUICulture.NumberFormat.Clone();
            string dataFormat = "N";
            var roundingRule = Settings.Numbers.RoundingRule;

            numberFormat.NumberGroupSeparator = Settings.GetLocale(language).ThousandSeparator;
            numberFormat.NumberDecimalSeparator = Settings.GetLocale(language).DecimalSeparator;
            numberFormat.NumberDecimalDigits = precision;

            return Math.Round(value, numberFormat.NumberDecimalDigits, roundingRule).ToString(dataFormat, numberFormat);
        }
    }

    /// <summary>
    /// Specifies the type of rows to remove when getting data
    /// </summary>
    /// <remarks></remarks>
    public enum ZeroOptionType
    {
        /// <summary>
        /// Don't remove any rows
        /// </summary>
        /// <remarks></remarks>
        ShowAll = 0,
        /// <summary>
        /// Remove rows that contain only zeros
        /// </summary>
        /// <remarks></remarks>
        NoZero = 1,
        /// <summary>
        /// Remove rows that contain only zeros or nils
        /// </summary>
        /// <remarks></remarks>
        NoZeroAndNil = 2,
        /// <summary>
        /// remove rows that contain only symbols
        /// </summary>
        /// <remarks></remarks>
        NoSymbols = 3,
        /// <summary>
        /// Remove rows that contain only zeros,nils or symbols
        /// </summary>
        /// <remarks></remarks>
        NoZeroNilAndSymbol = 4
    }

}