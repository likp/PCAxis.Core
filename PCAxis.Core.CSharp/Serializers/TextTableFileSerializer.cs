using System;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Writes a PXModel to file or a stream in a simple TXT format.
    /// </summary>
    /// <remarks></remarks>
    public class TextTableFileSerializer : IPXModelStreamSerializer
    {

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

        }
        #endregion

        #region Helper functions
        private void DoSerialize(PXModel model, System.IO.StreamWriter wr)
        {

            // Start with the headings
            WriteHeadings(wr, model);

            int levels = model.Meta.Stub.Count;

            // Write the table
            if (levels > 0)
            {
                int row = 0; // Start at row zero
                WriteTable(wr, model, levels, 0, model.Meta.ShowDecimals, ref row, string.Empty);
            }
            else
            {
                WriteTable(wr, model);
            }

            // No notes are written for this type...

        }

        private void WriteHeadings(System.IO.StreamWriter wr, PXModel model)
        {

            const string space = " ";
            var heading = model.Meta.Heading;
            bool first = true;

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

                    if (first)
                    {
                        // Write stub names
                        for (int e = 0, loopTo1 = model.Meta.Stub.Count - 1; e <= loopTo1; e++)
                        {
                            wr.Write(model.Meta.Stub[e].Name);
                            wr.Write(ControlChars.Tab);
                            if (model.Meta.Stub[e].DoubleColumn)
                            {
                                wr.Write(ControlChars.Tab);
                            }
                        }
                        first = false;
                    }
                    else
                    {
                        // Write space for stubs...
                        for (int e = 0, loopTo2 = model.Meta.Stub.Count - 1; e <= loopTo2; e++)
                        {
                            wr.Write(ControlChars.Tab);
                            if (model.Meta.Stub[e].DoubleColumn)
                            {
                                wr.Write(ControlChars.Tab);
                            }
                        }
                    }

                    // Write the heading
                    int valuesCount = heading[index].Values.Count;
                    for (int j = 0, loopTo3 = timesToWrite - 1; j <= loopTo3; j++)
                    {

                        var headingValues = heading[index].Values;
                        for (int ix = 0, loopTo4 = headingValues.Count - 1; ix <= loopTo4; ix++)
                        {
                            wr.Write(space);
                            wr.Write(space);
                            wr.Write(headingValues[ix].ValueString);
                            wr.Write(space);

                            // Write space after heading (subtract one for this heading)
                            for (int e = 1, loopTo5 = subHeadings[index] - 1; e <= loopTo5; e++)
                                wr.Write(ControlChars.Tab);

                            if (ix < headingValues.Count - 1)
                            {
                                wr.Write(ControlChars.Tab);
                            }

                            timesWritten = timesWritten + 1;
                        }

                        if (j < timesToWrite - 1)
                        {
                            wr.Write(ControlChars.Tab);
                        }

                    }

                    timesToWrite = timesWritten;
                    timesWritten = 0;

                    wr.WriteLine();
                }
            }

        }


        /// <summary>
        /// Writes the data in a Paxiom model to a stream.
        /// </summary>
        /// <param name="wr">A StreamWriter that encapsulates the stream.</param>
        /// <param name="model">The Paxiom model to be written.</param>
        /// <param name="currentStubValue">The current aggregated stub value.</param>
        /// <param name="levels">The number of stub levels.</param>
        /// <param name="level">The current level.</param>
        /// <param name="row">The curent row.</param>
        /// <remarks>This method handle the case when the model contains stubs.</remarks>
        private void WriteTable(System.IO.StreamWriter wr, PXModel model, int levels, int level, int precision, ref int row, string currentStubValue)
        {

            var ci = System.Globalization.CultureInfo.GetCultureInfo(0x41D); // Swedish culture for writing "," as decimal separator
            var doubleColumn = default(bool);
            if (level != levels)
            {
                doubleColumn = model.Meta.Stub[level].DoubleColumn;
            }

            if (level == 0)
            {
                // This is here for cosmetic and performanse reasons. This avoid a space as a first character.
                // You could trim the newValue variable in the else clause below, but that would be a rather
                // expensive solution, I think.
                var values = model.Meta.Stub[0].Values;

                for (int i = 0, loopTo = values.Count - 1; i <= loopTo; i++)
                {
                    string stubValue = values[i].ValueString;

                    if (doubleColumn)
                    {
                        stubValue = values[i].Code + ControlChars.Tab + stubValue;
                    }

                    if (values[i].HasPrecision())
                    {
                        precision = values[i].Precision;
                    }

                    WriteTable(wr, model, levels, 1, precision, ref row, stubValue);
                }
            }

            else if (level == levels)
            {
                // Write the "stubs" before the corresponding data
                wr.Write(currentStubValue);
                // Time to write the data to the file
                WriteDataLine(wr, model, ci, precision, row);

                wr.WriteLine();
                row = row + 1;
            }
            else
            {
                var values = model.Meta.Stub[level].Values;
                int nextLevel = level + 1;

                for (int i = 0, loopTo1 = values.Count - 1; i <= loopTo1; i++)
                {

                    // Dim newValue As String = (currentValue + " " + values(i).Value).TrimStart() ' Alternative solution to get rid of the leading space (only relevant one time)
                    string newValue;
                    if (doubleColumn)
                    {
                        newValue = currentStubValue + ControlChars.Tab + values[i].Code + ControlChars.Tab + values[i].ValueString;
                    }
                    else
                    {
                        newValue = currentStubValue + ControlChars.Tab + values[i].ValueString;
                    }


                    int currentPrecision = model.Meta.ShowDecimals;
                    if (values[i].HasPrecision())
                    {
                        currentPrecision = values[i].Precision;
                    }

                    WriteTable(wr, model, levels, nextLevel, currentPrecision, ref row, newValue);
                }
            }

        }


        /// <summary>
        /// Writes the data in a Paxiom model to a stream.
        /// </summary>
        /// <param name="wr">A StreamWriter that encapsulates the stream.</param>
        /// <param name="model">The Paxiom model to be written.</param>
        /// <remarks>This method handels the case when the model does not contains any stubs.</remarks>
        private void WriteTable(System.IO.StreamWriter wr, PXModel model)
        {

            var ci = System.Globalization.CultureInfo.GetCultureInfo(0x41D); // Swedish culture for writing "," as decimal separator

            var data = model.Data;
            string contents = model.Meta.Contents;

            for (int rowIdx = 0, loopTo = data.MatrixRowCount - 1; rowIdx <= loopTo; rowIdx++)
            {

                wr.Write(contents);
                WriteDataLine(wr, model, ci, model.Meta.ShowDecimals, rowIdx);

            }

        }


        private DataFormatter _dataFormatter = null;
        private void WriteDataLine(System.IO.StreamWriter wr, PXModel model, System.Globalization.CultureInfo ci, int precision, int row)
        {

            var meta = model.Meta;
            var data = model.Data;

            if (_dataFormatter is null)
            {
                _dataFormatter = new DataFormatter(model);
                _dataFormatter.DecimalSeparator = ".";
            }

            // ' Create the the string for format value output
            // Dim formatString As String = New String("0"c, 1)
            // If precision > 0 Then
            // formatString = formatString + "."
            // formatString = String.Concat(formatString, New String("0"c, precision))
            // End If

            string value;
            for (int c = 0, loopTo = data.MatrixColumnCount - 1; c <= loopTo; c++)
            {
                wr.Write(ControlChars.Tab);
                value = _dataFormatter.ReadElement(row, c);
                wr.Write(value);
            }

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

        #endregion

    }
}