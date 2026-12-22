using System;
using System.Collections.Generic;
using System.Text;

namespace PCAxis.Paxiom
{

    // SPECIFICATION
    // The Textfile format has the following requirements:
    // 
    // 1. The stubtext (rowheader) cannot be wider than 40 characters. Longer texts must be split into 2 or more rows.
    // 2. If a stub variable has DOUBLECOLUMN=Yes in the px-file both the code and value of the variable must be 
    // shown in the stubtext.
    // 3. The columnwidth equals the number of characters in the value width the most digits (not necessary the 
    // biggest value), or the number of characters in the longest heading-text. 
    // 4. A pagebreak can only occur on a row that has values.
    // 5. After a pagebreak all preceeding stubtexts must be written on the new page before the first value of the 
    // new page is written (A value cannot be written without the stubtexts accociated with it).

    public class TextFileSerializer : IPXModelStreamSerializer
    {

        #region Constants
        private char SPACE = ' ';
        private int STUB_INDENT = 2;  // Number of spaces for indentation of nested stubs
        private int TABLE_INDENT = 2; // Number of spaces between the longest stubvalue-text and the first heading
        private int MAX_STUBLENGTH = 40; // The maximum number of characters for stubs
        private int DOUBLECOLUMN_SPACING = 3; // Number of spaces between stub-code and stub-value if doublecolumn
        #endregion

        #region Private fields
        private PXModel _model;
        private System.IO.StreamWriter _wr;
        private int _rowLength;
        private int _pageLength;
        private int _margin;
        private CompleteInfoType _completeInfo;
        private int _pageNumber;
        private int _pageSubNumber;
        private int _stubWidth; // The length of the longest stubvalue-text
        private int _row; // Row within data
        private int _pageRow; // Row whitin the current page
        private int _columnWidth; // The columnwidth
        // Private _stubLevels As Integer
        // Private _stubTexts As New List(Of String)
        // Private _lastStubLevel As Integer
        private List<StubLevel> _stubLevels = new List<StubLevel>();
        #endregion

        private class StubLevel
        {
            public string Text;
            public int Items;
            public int CompletedItems;
        }

        #region Properties
        public int RowLength
        {
            get
            {
                return _rowLength;
            }
            set
            {
                _rowLength = value;
            }
        }

        public int PageLength
        {
            get
            {
                return _pageLength;
            }
            set
            {
                _pageLength = value;
            }
        }

        public int Margin
        {
            get
            {
                return _margin;
            }
            set
            {
                _margin = value;
            }
        }

        public CompleteInfoType CompleteInfo
        {
            get
            {
                return _completeInfo;
            }
            set
            {
                _completeInfo = value;
            }
        }
        #endregion

        #region Interface members
        /// <summary>
        /// Write a PXModel to a file.
        /// </summary>
        /// <param name="model">The PXModel to write.</param>
        /// <param name="path">The complete file path to write to. <I>path</I> can be a file name.</param>
        /// <remarks></remarks>
        public void Serialize(PXModel model, string path)
        {
            if (model is null)
                throw new ArgumentNullException("model");

            // Let the StreamWriter verify the path argument
            Encoding encoding;
            encoding = EncodingUtil.GetEncoding(model.Meta.CodePage);
            using (var writer = new System.IO.StreamWriter(path, false, encoding))
            {
                DoSerialize(model, writer);
            }
        }

        /// <summary>
        /// Write a PXModel to a stream.
        /// </summary>
        /// <param name="model">The PXModel to write.</param>
        /// <param name="stream">The stream to write to.</param>
        /// <remarks>The caller is responsible of disposing the stream.</remarks>
        public void Serialize(PXModel model, System.IO.Stream stream)
        {
            if (model is null)
                throw new ArgumentNullException("model");
            if (stream is null)
                throw new ArgumentNullException("stream");

            if (!stream.CanWrite)
                throw new ArgumentException("The stream does not support writing");

            Encoding encoding;
            encoding = EncodingUtil.GetEncoding(model.Meta.CodePage);
            var writer = new System.IO.StreamWriter(stream, encoding);
            DoSerialize(model, writer);
        }

        #endregion

        private void DoSerialize(PXModel model, System.IO.StreamWriter wr)
        {
            Initialize(model, wr);
            _wr.WriteLine();
            WritePageHead();
            WriteTable(0);
        }

        private void Initialize(PXModel model, System.IO.StreamWriter wr)
        {
            _model = model;
            _wr = wr;
            _row = 0;
            _pageRow = 1;
            _pageNumber = 1;
            _pageSubNumber = 1;
            _stubWidth = CalculateStubWidth();
            _columnWidth = CalculateColumnWidth();
            // _stubLevels = model.Meta.Stub.Count
        }

        private void WritePageHead()
        {
            _wr.WriteLine(PageNumberIndent() + _pageNumber.ToString() + "." + _pageSubNumber.ToString());
            _wr.WriteLine();
            _wr.Write(new string(SPACE, Margin));
            _wr.Write(_model.Meta.Title);
            _wr.WriteLine();
            _wr.WriteLine();
            _pageRow = 5;
            WriteHeadings();
        }

        private string PageNumberIndent()
        {
            int indent;

            indent = _rowLength - 14;

            if (indent < 31)
            {
                indent = 31;
            }

            return new string(SPACE, indent);
        }

        private int CalculateStubWidth()
        {
            var stub = _model.Meta.Stub;
            int length;
            string stubvalue = "";
            int longest = 0;

            for (int i = 0, loopTo = _model.Meta.Stub.Count - 1; i <= loopTo; i++)
            {
                var stubValues = _model.Meta.Stub[i].Values;

                for (int j = 0, loopTo1 = stubValues.Count - 1; j <= loopTo1; j++)
                {

                    if (_model.Meta.Stub[i].DoubleColumn)
                    {
                        // *****************
                        // * Requirement 2 *
                        // *****************
                        stubvalue = stubValues[j].Code + new string(SPACE, DOUBLECOLUMN_SPACING) + stubValues[j].ValueString;

                    }
                    else
                    {
                        stubvalue = stubValues[j].ValueString;
                    }

                    // *****************
                    // * Requirement 1 *
                    // *****************
                    if (stubvalue.Length > MAX_STUBLENGTH)
                    {
                        return MAX_STUBLENGTH;
                    }

                    length = stubvalue.Length + i * STUB_INDENT;

                    if (length > longest)
                    {
                        longest = length;
                    }
                }
            }

            longest = longest + TABLE_INDENT;

            return longest;
        }

        private int CalculateColumnWidth()
        {
            var buffer = new double[_model.Data.MatrixColumnCount];
            string value;
            int longestValue;

            longestValue = 0;

            // *****************
            // * Requirement 3 *
            // *****************

            // Loop through all the values and find the one with most digits...
            for (int i = 0, loopTo = _model.Data.MatrixRowCount - 1; i <= loopTo; i++)
            {
                _model.Data.ReadLine(i, buffer);

                for (int j = 0, loopTo1 = buffer.Length - 1; j <= loopTo1; j++)
                {
                    // TODO: Handle number of decimals, thousands, symbols...
                    value = buffer[j].ToString();

                    if (value.Length > longestValue)
                    {
                        longestValue = value.Length;
                    }
                }
            }

            // Loop through all headings and find if heading name is longer...
            for (int i = 0, loopTo2 = _model.Meta.Heading.Count - 1; i <= loopTo2; i++)
            {
                var headingValues = _model.Meta.Heading[i].Values;
                for (int j = 0, loopTo3 = headingValues.Count - 1; j <= loopTo3; j++)
                {
                    if (headingValues[j].ValueString.Length > longestValue)
                    {
                        longestValue = headingValues[j].ValueString.Length;
                    }
                }
            }

            longestValue = longestValue + 1;

            return longestValue;
        }

        private int CalculateSubValues(Variables vars, int level, ref int[] subValues)
        {

            if (vars.Count == 0)
            {
                subValues[level] = 1;
                return 0;
            }
            else if (vars.Count - 1 == level)
            {
                subValues[level] = 1;
                return vars[level].Values.Count;
            }
            else
            {
                int nextLevel = level + 1;
                int ret = CalculateSubValues(vars, nextLevel, ref subValues);
                subValues[level] = ret;
                return ret * vars[level].Values.Count;
            }

        }

        private void WriteHeadings()
        {
            var heading = _model.Meta.Heading;

            if (heading is not null)
            {

                var subHeadings = new int[2];

                if (heading.Count > 0)
                {
                    subHeadings = new int[heading.Count];
                }

                CalculateSubValues(heading, 0, ref subHeadings);

                int timesToWrite = 1; // This keep track of the number of times the current heading shall be written
                int timesWritten = 0; // This keep track of the number of times the current heading has been written
                for (int index = 0, loopTo = heading.Count - 1; index <= loopTo; index++)
                {

                    // Write margin
                    _wr.Write(new string(SPACE, Margin));

                    // Write spaces for the stubs
                    _wr.Write(new string(SPACE, _stubWidth));

                    // Write the heading
                    int valuesCount = heading[index].Values.Count;
                    for (int j = 0, loopTo1 = timesToWrite - 1; j <= loopTo1; j++)
                    {

                        var headingValues = heading[index].Values;
                        for (int ix = 0, loopTo2 = headingValues.Count - 1; ix <= loopTo2; ix++)
                        {
                            // Write heading text
                            _wr.Write(headingValues[ix].ValueString);
                            // Fill the rest of the column with spaces
                            _wr.Write(new string(SPACE, _columnWidth - headingValues[ix].ValueString.Length));

                            // Fill subheadings with spaces
                            for (int e = 1, loopTo3 = subHeadings[index] - 1; e <= loopTo3; e++)
                                _wr.Write(new string(SPACE, _columnWidth));

                            timesWritten = timesWritten + 1;
                        }

                    }

                    timesToWrite = timesWritten;
                    timesWritten = 0;

                    _wr.WriteLine();
                }
                _wr.WriteLine();
                _pageRow = _pageRow + heading.Count + 1;
            }

        }

        private void WriteTable(int level)
        {
            var stubValues = _model.Meta.Stub[level].Values;
            string stubText = "";
            var stubLevel = new StubLevel();

            // stubLevel.Items = stubValues.Count
            // stubLevel.CompletedItems = 0

            for (int j = 0, loopTo = stubValues.Count - 1; j <= loopTo; j++)
            {
                // Write margin
                _wr.Write(new string(SPACE, Margin));
                stubText = CreateStubText(level, stubValues[j]);

                if (Equals(level, _model.Meta.Stub.Count - 1))
                {
                    _wr.Write(stubText);
                    // Fill rest of stub with spaces
                    _wr.Write(new string(SPACE, _stubWidth - stubText.ToString().Length));
                    // Write data
                    WriteDataLine();

                    _wr.WriteLine();
                    _pageRow = _pageRow + 1;

                    if (_pageRow >= PageLength)
                    {
                        _pageNumber = _pageNumber + 1;
                        WritePageHead();

                        if (j < stubValues.Count - 1)
                        {
                            for (int i = 0, loopTo1 = _stubLevels.Count - 1; i <= loopTo1; i++)
                                _wr.WriteLine(_stubLevels[i].Text);
                            _pageRow = _pageRow + _stubLevels.Count;
                        }
                    }
                }

                else
                {
                    _wr.Write(stubText);
                    _wr.WriteLine();
                    _pageRow = _pageRow + 1;
                }

                if (!Equals(level, _model.Meta.Stub.Count - 1))
                {
                    stubLevel = new StubLevel();
                    stubLevel.Text = stubText;
                    // stubLevel.Completed = False

                    if (_stubLevels.Count == level + 1)
                    {
                        _stubLevels[level] = stubLevel;
                    }
                    else
                    {
                        _stubLevels.Add(stubLevel);
                    }
                }

                // Write stubtext recursivly
                if (level < _model.Meta.Stub.Count - 1)
                {
                    WriteTable(level + 1);
                }
            }

            if (!Equals(level, _model.Meta.Stub.Count - 1))
            {
                _stubLevels.RemoveAt(level);
            }
        }


        private string CreateStubText(int level, ValueType value)
        {
            var stubText = new StringBuilder();

            stubText.Append(new string(SPACE, level * STUB_INDENT));

            if (_model.Meta.Stub[level].DoubleColumn)
            {
                // *****************
                // * Requirement 2 *
                // *****************
                stubText.Append(value.Code + new string(SPACE, DOUBLECOLUMN_SPACING) + value.ValueString);

            }
            else
            {
                stubText.Append(value.ValueString);
            }

            return stubText.ToString();
        }


        private void WriteDataLine()
        {
            double value;
            string strValue;

            for (int c = 0, loopTo = _model.Data.MatrixColumnCount - 1; c <= loopTo; c++)
            {
                value = _model.Data.ReadElement(_row, c);

                switch (value)
                {
                    case PXConstant.DATASYMBOL_1:
                        strValue = _model.Meta.DataSymbol1 is null ? PXConstant.DATASYMBOL_1_STRING : _model.Meta.DataSymbol1;
                        break;
                    case PXConstant.DATASYMBOL_2:
                        strValue = _model.Meta.DataSymbol2 is null ? PXConstant.DATASYMBOL_2_STRING : _model.Meta.DataSymbol2;
                        break;
                    case PXConstant.DATASYMBOL_3:
                        strValue = _model.Meta.DataSymbol3 is null ? PXConstant.DATASYMBOL_3_STRING : _model.Meta.DataSymbol3;
                        break;
                    case PXConstant.DATASYMBOL_4:
                        strValue = _model.Meta.DataSymbol4 is null ? PXConstant.DATASYMBOL_4_STRING : _model.Meta.DataSymbol4;
                        break;
                    case PXConstant.DATASYMBOL_5:
                        strValue = _model.Meta.DataSymbol5 is null ? PXConstant.DATASYMBOL_5_STRING : _model.Meta.DataSymbol5;
                        break;
                    case PXConstant.DATASYMBOL_6:
                        strValue = _model.Meta.DataSymbol6 is null ? PXConstant.DATASYMBOL_6_STRING : _model.Meta.DataSymbol6;
                        break;
                    case PXConstant.DATASYMBOL_7:
                        strValue = _model.Meta.DataSymbol7 is null ? PXConstant.DATASYMBOL_7_STRING : _model.Meta.DataSymbol7;
                        break;
                    case PXConstant.DATASYMBOL_NIL:
                        strValue = _model.Meta.DataSymbolNIL is null ? PXConstant.DATASYMBOL_NIL_STRING : _model.Meta.DataSymbolNIL;
                        break;
                    default:
                        strValue = value.ToString();
                        break;
                }

                // TODO: Handle thousands, precision, decimal

                // Right-aligned values
                _wr.Write(new string(SPACE, _columnWidth - strValue.Length));
                _wr.Write(strValue);
            }

            _row = _row + 1;
        }

    }
}