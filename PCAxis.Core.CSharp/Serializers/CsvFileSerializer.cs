using System;
using System.Collections.Specialized;
using System.Linq;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Writes a PXModel to file or a stream in CSV format.
    /// </summary>
    /// <remarks></remarks>
    public class CsvFileSerializer : IPXModelStreamSerializer
    {


        #region Private fields
        private PXModel _model;
        private char _delimiter = ',';
        private char _decimalSeparator = '.';
        private bool _doubleColumn = false;
        private bool _title = false;
        private bool _thosandSeparator = false;
        private bool _wrapTextWithQuote = true;
        private bool _useShortDescription = false;
        #endregion

        #region Constructors
        public CsvFileSerializer()
        {
        }
        #endregion

        #region IPXModelStreamSerializer Interface members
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
            System.Text.Encoding encoding;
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

            System.Text.Encoding encoding;
            encoding = EncodingUtil.GetEncoding(model.Meta.CodePage);
            var writer = new System.IO.StreamWriter(stream, encoding);
            DoSerialize(model, writer);
            writer.Flush();
        }
        #endregion

        /// <summary>
        /// Serializes the model to the stream in the csv format.
        /// </summary>
        /// <param name="model">The model to serialize</param>
        /// <param name="wr">The stream to serialize to</param>
        /// <remarks></remarks>
        protected virtual void DoSerialize(PXModel model, System.IO.StreamWriter wr)
        {
            Model = model;
            WriteTitle(wr);
            WriteHeading(wr);
            WriteTable(wr);
        }

        /// <summary>
        /// Writes the title to the stream if title is set to true
        /// </summary>
        /// <param name="wr">The stream to write to</param>
        /// <remarks></remarks>
        protected void WriteTitle(System.IO.StreamWriter wr)
        {
            if (Title == true)
            {
                if (WrapTextWithQuote)
                    wr.Write(ControlChars.Quote);
                wr.Write(Util.GetModelTitle(Model));
                if (WrapTextWithQuote)
                    wr.WriteLine(ControlChars.Quote);
                wr.WriteLine();
            }
        }

        /// <summary>
        /// Writes the heading (the column namnes separated by comma) to a stream
        /// </summary>
        /// <param name="wr">A StreamWriter that encapsulates the stream</param>
        /// <remarks></remarks>
        protected void WriteHeading(System.IO.StreamWriter wr)
        {
            // Write stub variable names 
            for (int i = 0, loopTo = Model.Meta.Stub.Count - 1; i <= loopTo; i++)
            {
                if (i > 0)
                {
                    wr.Write(Delimiter);
                }

                if (DoubleColumn)
                {
                    if (Model.Meta.Stub[i].DoubleColumn)
                    {
                        if (WrapTextWithQuote)
                            wr.Write(ControlChars.Quote);
                        wr.Write(Model.Meta.Stub[i].Code);
                        if (WrapTextWithQuote)
                            wr.Write(ControlChars.Quote);
                        wr.Write(Delimiter);
                    }
                }
                if (WrapTextWithQuote)
                    wr.Write(ControlChars.Quote);
                if (!UseShortDescription)
                {
                    wr.Write(Model.Meta.Stub[i].Name);
                }
                else
                {
                    wr.Write(Model.Meta.Stub[i].Code);
                }
                if (WrapTextWithQuote)
                    wr.Write(ControlChars.Quote);
            }

            // Write concatenated heading variable values
            if (Model.Meta.Heading.Count > 0)
            {
                StringCollection sc;

                wr.Write(Delimiter);

                sc = ConcatHeadingValues(0);
                for (int i = 0, loopTo1 = sc.Count - 1; i <= loopTo1; i++)
                {
                    if (i > 0)
                    {
                        wr.Write(Delimiter);
                    }

                    if (WrapTextWithQuote)
                        wr.Write(ControlChars.Quote);
                    wr.Write(sc[i]);
                    if (WrapTextWithQuote)
                        wr.Write(ControlChars.Quote);
                }
                wr.WriteLine();
            }
            else
            {
                // All parameters are in the Stub

                // Add header for the value column
                wr.Write(Delimiter);
                if (WrapTextWithQuote)
                    wr.Write(ControlChars.Quote);

                if (!UseShortDescription)
                {
                    wr.Write(Model.Meta.Contents);
                }
                else
                {
                    wr.Write(Model.Meta.TableID);
                }

                if (WrapTextWithQuote)
                    wr.Write(ControlChars.Quote);
                // We still need a new line
                wr.WriteLine();
            }

        }

        /// <summary>
        /// Creates the heading texts by finding all the possible combinations of the heading variables.
        /// </summary>
        /// <param name="headingIndex">The index of the heading variable</param>
        /// <returns>A stringcollection representing all the concatenated heading texts for the given index</returns>
        /// <remarks></remarks>
        private StringCollection ConcatHeadingValues(int headingIndex)
        {
            var sc = new StringCollection();
            var sc2 = new StringCollection();

            if (headingIndex < Model.Meta.Heading.Count - 1)
            {
                // Call recursivly to get the combinations
                sc2 = ConcatHeadingValues(headingIndex + 1);
                for (int valueIndex = 0, loopTo = Model.Meta.Heading[headingIndex].Values.Count - 1; valueIndex <= loopTo; valueIndex++)
                {
                    for (int j = 0, loopTo1 = sc2.Count - 1; j <= loopTo1; j++)
                        sc.Add(Model.Meta.Heading[headingIndex].Values[valueIndex].Text + " " + sc2[j]);
                }
            }
            else
            {
                for (int valueIndex = 0, loopTo2 = Model.Meta.Heading[headingIndex].Values.Count - 1; valueIndex <= loopTo2; valueIndex++)
                    sc.Add(Model.Meta.Heading[headingIndex].Values[valueIndex].Text);
            }

            return sc;
        }

        /// <summary>
        /// Writes the data to a stream
        /// </summary>
        /// <param name="wr">The stream to write to</param>
        /// <remarks></remarks>
        protected void WriteTable(System.IO.StreamWriter wr)
        {
            // If _model.Meta.Stub.Count > 0 Then
            StringCollection sc;
            var df = new DataFormatter(Model);
            string value = "";
            bool containsDataCellNotes = Model.Meta.DataNoteCells.Count > 0;

            df.DecimalSeparator = DecimalSeparator.ToString();
            df.ShowDataNotes = false;
            if (!ThousandSeparator)
            {
                df.ThousandSeparator = "";
            }

            if (Model.Meta.Stub.Count > 0)
            {

                sc = ConcatStubValues(0);

                // There should be exactly as many items in the stringcollection as 
                // the number of rows in the data.
                if (sc.Count != Model.Data.MatrixRowCount)
                {
                    // TODO: Errorcode
                    throw new PXSerializationException("Stubvalues does not match the data", "");
                }

                for (int i = 0, loopTo = sc.Count - 1; i <= loopTo; i++)
                {
                    wr.Write(sc[i]);
                    for (int c = 0, loopTo1 = Model.Data.MatrixColumnCount - 1; c <= loopTo1; c++)
                    {
                        value = df.ReadElement(i, c);

                        if (containsDataCellNotes)
                        {
                            if (df.DataNotePlacment == DataNotePlacementType.After)
                            {
                                char lastDigit = value.Last();

                                if (!char.IsDigit(lastDigit))
                                {
                                    value = value.Substring(0, value.Length - 1);
                                }
                            }
                            else if (df.DataNotePlacment == DataNotePlacementType.Before)
                            {
                                char firstDigit = value.First();

                                if (!char.IsDigit(firstDigit))
                                {
                                    value = value.Substring(1);
                                }
                            }
                        }

                        wr.Write(Delimiter);
                        wr.Write(value);
                    }
                    wr.WriteLine();
                }
            }
            else if (Model.Meta.Heading.Count > 0)
            {
                for (int c = 0, loopTo2 = Model.Data.MatrixColumnCount - 1; c <= loopTo2; c++)
                {
                    value = df.ReadElement(0, c);

                    if (containsDataCellNotes)
                    {
                        if (df.DataNotePlacment == DataNotePlacementType.After)
                        {
                            char lastDigit = value.Last();

                            if (!char.IsDigit(lastDigit))
                            {
                                value = value.Substring(0, value.Length - 1);
                            }
                        }
                        else if (df.DataNotePlacment == DataNotePlacementType.Before)
                        {
                            char firstDigit = value.First();

                            if (!char.IsDigit(firstDigit))
                            {
                                value = value.Substring(1);
                            }
                        }
                    }

                    wr.Write(Delimiter);
                    wr.Write(value);
                }
            }
            // End If
        }

        /// <summary>
        /// Concatenates the stubvales 
        /// </summary>
        /// <param name="stubIndex">The index of the stub variable</param>
        /// <returns>Strincollection with all the concatenated stubcalues for the given index</returns>
        /// <remarks></remarks>
        private StringCollection ConcatStubValues(int stubIndex)
        {
            var sc = new StringCollection();
            var sc2 = new StringCollection();

            if (stubIndex < Model.Meta.Stub.Count - 1)
            {
                // Call recursivly to get the combinations
                sc2 = ConcatStubValues(stubIndex + 1);
                for (int valueIndex = 0, loopTo = Model.Meta.Stub[stubIndex].Values.Count - 1; valueIndex <= loopTo; valueIndex++)
                {
                    for (int j = 0, loopTo1 = sc2.Count - 1; j <= loopTo1; j++)
                        sc.Add(TableStub(stubIndex, valueIndex) + Delimiter + sc2[j]);
                }
            }
            else
            {
                for (int valueIndex = 0, loopTo2 = Model.Meta.Stub[stubIndex].Values.Count - 1; valueIndex <= loopTo2; valueIndex++)
                    sc.Add(TableStub(stubIndex, valueIndex));
            }

            return sc;
        }

        /// <summary>
        /// Get the stub value and code
        /// </summary>
        /// <param name="stubIndex">Index of the stubvariable</param>
        /// <param name="valueIndex">Index of the value</param>
        /// <returns>
        /// Returns the value. If the variable has code and doublecolumn is true both code
        /// and value are returned separated by the delimiter.
        /// </returns>
        /// <remarks></remarks>
        private string TableStub(int stubIndex, int valueIndex)
        {
            var sb = new System.Text.StringBuilder();

            if (DoubleColumn)
            {
                if (Model.Meta.Stub[stubIndex].DoubleColumn)
                {
                    if (Model.Meta.Stub[stubIndex].Values[valueIndex].HasCode())
                    {
                        if (WrapTextWithQuote)
                            sb.Append(ControlChars.Quote);
                        sb.Append(Model.Meta.Stub[stubIndex].Values[valueIndex].Code);
                        if (WrapTextWithQuote)
                            sb.Append(ControlChars.Quote);
                        sb.Append(Delimiter);
                    }
                }
            }
            if (WrapTextWithQuote)
                sb.Append(ControlChars.Quote);
            if (!UseShortDescription)
            {
                sb.Append(Model.Meta.Stub[stubIndex].Values[valueIndex].Text);
            }
            else
            {
                sb.Append(Model.Meta.Stub[stubIndex].Values[valueIndex].Code);
            }
            if (WrapTextWithQuote)
                sb.Append(ControlChars.Quote);

            return sb.ToString();
        }


        #region Public properties
        public char Delimiter
        {
            get
            {
                return _delimiter;
            }
            set
            {
                _delimiter = value;
            }
        }

        public char DecimalSeparator
        {
            get
            {
                return _decimalSeparator;
            }
            set
            {
                _decimalSeparator = value;
            }
        }

        public bool DoubleColumn
        {
            get
            {
                return _doubleColumn;
            }
            set
            {
                _doubleColumn = value;
            }
        }

        public bool Title
        {
            get
            {
                return _title;
            }
            set
            {
                _title = value;
            }
        }

        public bool ThousandSeparator
        {
            get
            {
                return _thosandSeparator;
            }
            set
            {
                _thosandSeparator = value;
            }
        }


        public bool WrapTextWithQuote
        {
            get
            {
                return _wrapTextWithQuote;
            }
            set
            {
                _wrapTextWithQuote = value;
            }
        }

        protected bool UseShortDescription
        {
            get
            {
                return _useShortDescription;
            }
            set
            {
                _useShortDescription = value;
            }
        }

        protected PXModel Model
        {
            get
            {
                return _model;
            }
            set
            {
                _model = value;
            }
        }

        #endregion

    }

}