using System;
using Microsoft.VisualBasic.CompilerServices;


namespace PCAxis.Paxiom
{
    /// <summary>
    /// Writes a PXModel to file or a stream in PRN format.
    /// </summary>
    /// <remarks></remarks>
    public class PrnFileSerializer : IPXModelStreamSerializer
    {

        private const string _space = "\" \"";

        private bool _writeTitle = true;
        private char _delimiter = ',';
        private bool _writeDataOnly = false;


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
            writer.Flush();
        }
        #endregion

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


        public bool CanWriteTitle
        {
            get
            {
                return _writeTitle;
            }
            set
            {
                _writeTitle = value;
            }

        }

        public bool CanWriteDataOnly
        {
            get
            {
                return _writeDataOnly;
            }
            set
            {
                _writeDataOnly = value;
            }

        }
        #endregion

        private void DoSerialize(PXModel model, System.IO.StreamWriter wr)
        {
            var stub = model.Meta.Stub;
            var data = model.Data;
            int level = 0;
            int levels = stub.Count;
            int row = 0; // Start at row zero

            if (_writeDataOnly)
            {
                WriteTable(wr, model);
                return;
            }

            if (!_writeTitle)
            {
                if (stub.Count > 0)
                {
                    WriteTable(wr, model, levels, 0, model.Meta.ShowDecimals, ref row, string.Empty);
                }
                else
                {
                    WriteTable(wr, model);
                }
                // Notes are not written in this case
                return;
            }


            wr.Write(ControlChars.Quote);
            wr.Write(Util.GetModelTitle(model));
            wr.WriteLine(ControlChars.Quote);
            wr.WriteLine();


            // Write headings
            WriteHeadings(wr, model);

            // Write the table
            WriteTable(wr, model, levels, 0, model.Meta.ShowDecimals, ref row);


            wr.WriteLine(); // Put some space between the table and the notes

            // Write notes
            WriteNotes(wr, model.Meta);

        }

        private void WriteTable(System.IO.StreamWriter wr, PXModel model)
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture;

            var data = model.Data;

            for (int rowIdx = 0, loopTo = data.MatrixRowCount - 1; rowIdx <= loopTo; rowIdx++)


                WriteDataLine(wr, model, ci, model.Meta.ShowDecimals, rowIdx);

        }

        /// <summary>
        /// Funktion f�r utskrift av rad i tabellfil. Funktionen �r rekursiv med en rekursion per 
        /// f�rspaltsvariabel. Om sista f�rspaltvariabel behandlas skrivs ocks� siffrorna ut.
        /// </summary>
        /// <param name="wr"></param>
        /// <param name="model"></param>
        /// <param name="levels"></param>
        /// <param name="level"></param>
        /// <param name="row"></param>
        /// <remarks></remarks>
        private void WriteTable(System.IO.StreamWriter wr, PXModel model, int levels, int level, int precision, ref int row)
        {

            var ci = System.Globalization.CultureInfo.InvariantCulture;

            if (level == levels)
            {
                // If we have some "stubs", we must write a delimiter to separate 
                // the last "stub" from its values
                if (levels > 0)
                {
                    wr.Write(_delimiter);
                }

                // Time to write the data to the file
                WriteDataLine(wr, model, ci, precision, row);

                row = row + 1;
            }
            else
            {
                var values = model.Meta.Stub[level].Values;
                int nextLevel = level + 1;

                for (int i = 0, loopTo = values.Count - 1; i <= loopTo; i++)
                {
                    // Write empty for "stubs"
                    for (int l = 0, loopTo1 = level - 1; l <= loopTo1; l++)
                    {
                        wr.Write(_space);
                        wr.Write(_delimiter);
                    }

                    wr.Write(ControlChars.Quote);
                    wr.Write(values[i].Text);

                    if (level == levels - 1)
                    {
                        // The data must be on the same line as the "stub"
                        wr.Write(ControlChars.Quote);
                    }
                    else
                    {
                        wr.WriteLine(ControlChars.Quote);
                    }

                    int decimals = model.Meta.ShowDecimals;
                    if (values[i].HasPrecision())
                    {
                        decimals = values[i].Precision;
                    }

                    WriteTable(wr, model, levels, nextLevel, decimals, ref row);
                }
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="wr"></param>
        /// <param name="model"></param>
        /// <param name="currentStubValue"></param>
        /// <param name="levels"></param>
        /// <param name="level"></param>
        /// <param name="row"></param>
        /// <remarks>Without headings the stubs are written on the same row as the data.</remarks>
        private void WriteTable(System.IO.StreamWriter wr, PXModel model, int levels, int level, int precision, ref int row, string currentStubValue)
        {

            var ci = System.Globalization.CultureInfo.InvariantCulture;

            if (level == 0)
            {
                // This is here for cosmetic and performanse reasons. This avoid a space as a first character.
                // You could trim the newValue variable in the else clause below, but that would be a rather
                // expensive solution, I think.
                var values = model.Meta.Stub[0].Values;

                for (int i = 0, loopTo = values.Count - 1; i <= loopTo; i++)
                {
                    string stubValue = Conversions.ToString(ControlChars.Quote) + values[i].Text + Conversions.ToString(ControlChars.Quote);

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
                // If we have some "stubs", we must write a delimiter to separate 
                // the last "stub" from its values
                if (levels > 0)
                {
                    wr.Write(_delimiter);
                }

                // Time to write the data to the file
                WriteDataLine(wr, model, ci, precision, row);

                row = row + 1;
            }
            else
            {
                var values = model.Meta.Stub[level].Values;
                int nextLevel = level + 1;

                for (int i = 0, loopTo1 = values.Count - 1; i <= loopTo1; i++)
                {

                    string newValue = currentStubValue + _delimiter + ControlChars.Quote + values[i].Text + ControlChars.Quote;
                    int decimals = model.Meta.ShowDecimals;
                    if (values[i].HasPrecision())
                    {
                        decimals = values[i].Precision;
                    }

                    WriteTable(wr, model, levels, nextLevel, decimals, ref row, newValue);
                }
            }

        }

        /// <summary>
        /// Split a note text into several lines.
        /// </summary>
        /// <param name="note">The note.</param>
        /// <param name="lineLength">The length of the line.</param>
        /// <returns></returns>
        /// <remarks>This algoritm is much simpler than the original.</remarks>
        private string SplitNoteText(NoteBase note, int lineLength)
        {
            const char space = ' ';

            string noteText = note.Text;
            int charCounter = 1;
            var sb = new System.Text.StringBuilder(noteText.Length);

            sb.Append(ControlChars.Quote);

            for (int i = 0, loopTo = noteText.Length - 1; i <= loopTo; i++)
            {

                if (Equals(noteText[i], ControlChars.Cr))
                {
                    // Explicit new line
                    sb.Append(space);
                    sb.Append(ControlChars.Quote);
                    sb.Append(Environment.NewLine);
                    sb.Append(ControlChars.Quote);
                    charCounter = 0;
                }
                else if (charCounter >= lineLength & noteText[i] == space)
                {
                    sb.Append(noteText[i]);
                    sb.Append(ControlChars.Quote);
                    sb.Append(Environment.NewLine);
                    sb.Append(ControlChars.Quote);
                    charCounter = 0;
                }
                else if (!Equals(noteText[i], ControlChars.Lf))
                {
                    sb.Append(noteText[i]);
                }

                charCounter = charCounter + 1;
            }

            sb.Append(ControlChars.Quote);

            return sb.ToString();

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
                _dataFormatter.ThousandSeparator = "";
            }

            for (int c = 0, loopTo = data.MatrixColumnCount - 1; c <= loopTo; c++)
            {

                string value = _dataFormatter.ReadElement(row, c);

                wr.Write(value);

                if (c < data.MatrixColumnCount - 1)
                {
                    wr.Write(_delimiter);
                }
            }

            wr.WriteLine();

        }

        private int CalculateSubHeadings(Variables vars, int level, ref int[] subHeadings)
        {

            if (vars.Count == 0)
            {
                subHeadings[level] = 0;
                return 0;
            }
            else if (vars.Count - 1 == level)
            {
                subHeadings[level] = 0;
                return vars[level].Values.Count;
            }
            else
            {
                int nextLevel = level + 1;
                int ret = CalculateSubHeadings(vars, nextLevel, ref subHeadings);
                subHeadings[level] = ret;
                return ret * vars[level].Values.Count;
            }

        }

        private void WriteHeadings(System.IO.StreamWriter wr, PXModel model)
        {

            var heading = model.Meta.Heading;

            if (heading is not null)
            {

                var subHeadings = new int[2];

                if (heading.Count > 0)
                {
                    subHeadings = new int[heading.Count];
                }

                CalculateSubHeadings(heading, 0, ref subHeadings);

                int timesToWrite = 1; // This keep track of the number of times the current heading shall be written
                int timesWritten = 0; // This keep track of the number of times the current heading has been written
                for (int index = 0, loopTo = heading.Count - 1; index <= loopTo; index++)
                {

                    // First write space for stubs...
                    for (int e = 0, loopTo1 = model.Meta.Stub.Count - 1; e <= loopTo1; e++)
                    {
                        wr.Write(_space);
                        wr.Write(_delimiter);
                    }

                    // Write the heading
                    int valuesCount = heading[index].Values.Count;
                    for (int j = 0, loopTo2 = timesToWrite - 1; j <= loopTo2; j++)
                    {

                        var headingValues = heading[index].Values;
                        for (int ix = 0, loopTo3 = headingValues.Count - 1; ix <= loopTo3; ix++)
                        {
                            wr.Write(ControlChars.Quote);
                            wr.Write(headingValues[ix].Text);
                            wr.Write(ControlChars.Quote);

                            // Write space after heading (subtract one for this heading)
                            for (int e = 1, loopTo4 = subHeadings[index] - 1; e <= loopTo4; e++)
                            {
                                wr.Write(_delimiter);
                                wr.Write(_space);
                            }

                            if (ix < headingValues.Count - 1)
                            {
                                wr.Write(_delimiter);
                            }

                            timesWritten = timesWritten + 1;
                        }

                        if (j < timesToWrite - 1)
                        {
                            wr.Write(_delimiter);
                        }

                    }

                    timesToWrite = timesWritten;
                    timesWritten = 0;

                    wr.WriteLine();
                }
            }

        }

        private void WriteNotes(System.IO.StreamWriter wr, PXMeta meta)
        {
            const int NOTE_ROW_LENTH = 60; // This value is taken from the original code

            var vars = meta.Variables;

            for (int n = 0, loopTo = meta.Notes.Count - 1; n <= loopTo; n++)
            {
                var note = meta.Notes[n];

                wr.Write(SplitNoteText(note, NOTE_ROW_LENTH));
                wr.WriteLine();
                wr.WriteLine();
            }

            for (int sn = 0, loopTo1 = vars.Count - 1; sn <= loopTo1; sn++)
            {
                var notes = vars[sn].Notes;
                if (notes is not null)
                {
                    for (int n = 0, loopTo2 = notes.Count - 1; n <= loopTo2; n++)
                    {
                        wr.Write(SplitNoteText(notes[n], NOTE_ROW_LENTH));
                        wr.WriteLine();
                        wr.WriteLine();
                    }
                }
            }

            // VALUENOTE and VALUENOTEX
            for (int n = 0, loopTo3 = vars.Count - 1; n <= loopTo3; n++)
            {
                for (int v = 0, loopTo4 = vars[n].Values.Count - 1; v <= loopTo4; v++)
                {
                    var valueNotes = vars[n].Values[v].Notes;

                    if (valueNotes is not null)
                    {
                        for (int vn = 0, loopTo5 = valueNotes.Count - 1; vn <= loopTo5; vn++)
                        {
                            wr.Write(SplitNoteText(valueNotes[vn], NOTE_ROW_LENTH));
                            wr.WriteLine();
                            wr.WriteLine();
                        }
                    }
                }
            }

            var cellNotes = meta.CellNotes;

            if (cellNotes is not null)
            {
                for (int cn = 0, loopTo6 = cellNotes.Count - 1; cn <= loopTo6; cn++)
                {
                    wr.Write(SplitNoteText(cellNotes[cn], NOTE_ROW_LENTH));
                    wr.WriteLine();
                    wr.WriteLine();
                }

            }
        }

    }

}