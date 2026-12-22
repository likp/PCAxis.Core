using System;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Class for handling the Aremos file format
    /// </summary>
    /// <remarks></remarks>
    public class AremosFileSerializer : IPXModelStreamSerializer
    {

        private PXModel _model;
        private int[] _weightHeading;
        private int[] _weightStub;
        private int[] _oldPMHeading;
        private int[] _oldPMStub;

        /// <summary>
        /// Implementation of IPXModelStreamSerializer function
        /// </summary>
        /// <param name="model"></param>
        /// <param name="path"></param>
        /// <remarks></remarks>
        public void Serialize(PXModel model, string path)
        {
            if (model is null)
                throw new ArgumentNullException("model");

            using (var writer = new System.IO.StreamWriter(path, false, EncodingUtil.GetEncoding(model.Meta.CodePage)))
            {
                var argwr = writer;
                WriteModelToStream(model, ref argwr);
            }
        }

        /// <summary>
        /// Implementation of IPXModelStreamSerializer function
        /// </summary>
        /// <param name="model"></param>
        /// <param name="stream"></param>
        /// <remarks></remarks>
        public void Serialize(PXModel model, System.IO.Stream stream)
        {
            if (model is null)
                throw new ArgumentNullException("model");
            if (stream is null)
                throw new ArgumentNullException("stream");

            if (!stream.CanWrite)
                throw new ArgumentException("The stream does not support writing");

            System.Text.Encoding encoding;
            encoding = EncodingUtil.GetEncoding(model.Meta.CodePage);
            var writer = new System.IO.StreamWriter(stream, encoding);
            WriteModelToStream(model, ref writer);
        }

        private void WriteModelToStream(PXModel model, ref System.IO.StreamWriter wr)
        {
            _model = model;

            WriteMatrix(wr);
        }


        /// <summary>
        /// Writes information for the stub
        /// </summary>
        /// <param name="rowNumber">Number of the row</param>
        /// <param name="wr">The writer</param>
        /// <remarks></remarks>
        private void WriteStubInfo(int rowNumber, ref System.IO.StreamWriter wr)
        {
            var sb = new System.Text.StringBuilder();
            string str;
            int varLength;
            int valLength;

            str = CutString(_model.Meta.Contents, 20);
            sb.Append(string.Format("{0,-20}", str));
            sb.Append("  ");
            // Loop stub variables and write variable/value info
            for (int i = 0, loopTo = _model.Meta.Stub.Count - 1; i <= loopTo; i++)
            {
                if (i > 0)
                {
                    sb.Append(" "); // variable/value separator
                }
                sb.Append(CutString(_model.Meta.Stub[i].Code + "=" + _model.Meta.Stub[i].Values[_weightStub[i]].ValueString, 42));
            }

            if (sb.ToString().Length <= 64)
            {
                // The string is not to long, write it!
                wr.Write(string.Format("{0,-16}", _model.Meta.Matrix + rowNumber.ToString()));
                wr.WriteLine(sb.ToString());
                return;
            }

            // The string is to long! Rebuild it...
            // ------------------------------------
            if (_model.Meta.Stub.Count < 3)
            {
                // Dont cut names if less than 3 variables in the stub
                varLength = 0;
                valLength = 0;
            }
            else if (_model.Meta.Stub.Count == 3)
            {
                // 10 chars when 3 variables in the stub
                varLength = 10;
                valLength = 10;
            }
            else
            {
                // More than 3 variables in the stub...
                varLength = 6;
                valLength = 7;
            }

            sb = new System.Text.StringBuilder();
            // Contents max 11 chars
            sb.Append(CutString(_model.Meta.Contents, 11));
            sb.Append(" ");
            // Loop stub variables and write variable/value info
            for (int i = 0, loopTo1 = _model.Meta.Stub.Count - 1; i <= loopTo1; i++)
            {
                if (i > 0)
                {
                    sb.Append(" "); // variable/value separator
                }
                if (_model.Meta.Stub.Count < 3)
                {
                    // Don´t cut names of variables and values
                    sb.Append(_model.Meta.Stub[i].Code);
                    sb.Append("=");
                    sb.Append(_model.Meta.Stub[i].Values[_weightStub[i]].ValueString);
                }
                else
                {
                    // Cut the names...
                    sb.Append(CutString(_model.Meta.Stub[i].Code, varLength));
                    sb.Append("=");
                    sb.Append(CutString(_model.Meta.Stub[i].Values[_weightStub[i]].ValueString, valLength));
                }
            }

            wr.Write(string.Format("{0,-16}", _model.Meta.Matrix + rowNumber.ToString()));
            // Total string max 64 chars
            wr.WriteLine(CutString(sb.ToString(), 64));

        }

        /// <summary>
        /// Writes information for the heading
        /// </summary>
        /// <param name="wr">The writer</param>
        /// <remarks></remarks>
        private void WriteHeadInfo(ref System.IO.StreamWriter wr)
        {
            string firstValue = string.Empty;
            string lastValue = string.Empty;
            string timescale = string.Empty;

            if (_model.Meta.Heading.Count > 1)
            {
                throw new PXOperationException("Only the timevariable can be in the heading when saving to aremos file format");
            }

            if (!_model.Meta.Heading[0].HasTimeValue)
            {
                throw new PXOperationException("", "ERROR_MISSING_TIMEVALUE");
            }

            wr.Write(string.Format("{0,-16}", ""));
            wr.Write(string.Format("{0,-28}", CutString(_model.Meta.Source, 16)));

            // Only one variable is allowed in head for aremos format
            firstValue = FormatTimeVal(_model.Meta.Heading[0].Values[0].TimeValue, _model.Meta.Heading[0].TimeScale);
            lastValue = FormatTimeVal(_model.Meta.Heading[0].Values[_model.Meta.Heading[0].Values.Count - 1].TimeValue, _model.Meta.Heading[0].TimeScale);

            switch (_model.Meta.Heading[0].TimeScale)
            {
                case TimeScaleType.Annual:
                    timescale = "A";
                    break;
                case TimeScaleType.Halfyear:
                    timescale = "H";
                    break;
                case TimeScaleType.Monthly:
                    timescale = "M";
                    break;
                case TimeScaleType.Quartely:
                    timescale = "Q";
                    break;
                case TimeScaleType.Weekly:
                    timescale = "W";
                    break;
                default:
                    throw new PXOperationException("Timescale not set");
            }

            timescale = timescale + _model.Meta.ShowDecimals.ToString();

            wr.WriteLine(firstValue + "  " + lastValue + "  " + timescale);

        }

        /// <summary>
        /// Cuts a string
        /// </summary>
        /// <param name="str">The string to cut</param>
        /// <param name="length">The maximum length of the string</param>
        /// <returns>The new cutted string</returns>
        /// <remarks></remarks>
        private string CutString(string str, int length)
        {
            string ret;

            if (string.IsNullOrEmpty(str))
            {
                return "";
            }

            if (str.Length > length)
            {
                ret = str.Substring(0, length);
            }
            else
            {
                ret = str;
            }

            return ret;
        }

        private string FormatTimeVal(string value, TimeScaleType timeScaleType)
        {
            string year = "";
            string timescale = "";

            year = value.Substring(0, 4);

            if (timeScaleType == TimeScaleType.Annual)
            {
                timescale = "01";
            }
            else
            {
                timescale = value.Substring(4);
                timescale = timescale.PadLeft(2, '0');
            }

            return string.Concat(year, timescale);
        }

        private void WriteMatrix(System.IO.StreamWriter wr)
        {
            if (_model.Meta.Stub.Count > 0)
            {
                string value;
                var df = new DataFormatter(_model);

                // Creates pMatrix
                _oldPMHeading = CreatePMatrix(_model.Meta.Heading);
                _oldPMStub = CreatePMatrix(_model.Meta.Stub);

                // Init _weight arrays
                if (_model.Meta.Heading.Count == 0)
                {
                    _weightHeading = null;
                }
                else
                {
                    _weightHeading = new int[_model.Meta.Heading.Count];
                }
                if (_model.Meta.Stub.Count == 0)
                {
                    _weightStub = null;
                }
                else
                {
                    _weightStub = new int[_model.Meta.Stub.Count];
                }


                for (int row = 0, loopTo = _model.Data.MatrixRowCount - 1; row <= loopTo; row++)
                {
                    CalcStubWeights(row, _model.Meta.Stub);
                    WriteStubInfo(row + 1, ref wr);
                    WriteHeadInfo(ref wr);
                    // Only five columns per row
                    int colCounter = 0;
                    for (int col = 0, loopTo1 = _model.Data.MatrixColumnCount - 1; col <= loopTo1; col++)
                    {
                        if (colCounter == 5)
                        {
                            wr.WriteLine();
                            colCounter = 0;
                        }

                        df.DecimalSeparator = ".";
                        df.DataFormat = "0.000000e+00";
                        value = df.ReadElement(row, col);

                        wr.Write("   ");
                        wr.Write(value);

                        colCounter += 1;
                    }
                    wr.WriteLine();
                }
            }
        }

        /// <summary>
        /// Creates the helpmatrixes that are used to identify which variable values that corresponds
        /// to a given row or column in the datamatrix
        /// </summary>
        /// <param name="variables">The variables (Stub or Heading)</param>
        /// <returns>An Integer array</returns>
        /// <remarks></remarks>
        private int[] CreatePMatrix(Variables variables)
        {
            int size = variables.Count;

            int[] pMatrix;
            // Check that there is at least one variable in the Heading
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
        /// <param name="headingVariables"></param>
        /// <remarks></remarks>
        private void CalcHeadingWeights(int columnIndex, Variables headingVariables)
        {
            int size = _weightHeading.Length;

            for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                _weightHeading[index] = Convert.ToInt32(Math.Floor(columnIndex / (double)_oldPMHeading[index + 1])) % headingVariables[index].Values.Count;
        }

        /// <summary>
        /// Identifies value position in the stub variables for the incoming rowIndex
        /// </summary>
        /// <param name="rowIndex"></param>
        /// <param name="stubVariables"></param>
        /// <remarks></remarks>
        private void CalcStubWeights(int rowIndex, Variables stubVariables)
        {
            int size = _weightStub.Length;

            for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                _weightStub[index] = Convert.ToInt32(Math.Floor(rowIndex / (double)_oldPMStub[index + 1])) % stubVariables[index].Values.Count;
        }

    }


}