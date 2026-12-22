using System;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Writes a PXModel to file or a stream in HTML format.
    /// </summary>
    /// <remarks></remarks>
    public class HtmlFileSerializer : IPXModelStreamSerializer
    {

        private bool _writeBorder = false;
        private bool _writeAlignRight = true;
        private int[] _subStubValues;
        private DataFormatter _fmt;

        // Private _cellNotes As System.Collections.Generic.List(Of String) = New System.Collections.Generic.List(Of String)()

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
            using (var writer = new System.IO.StreamWriter(path, false, System.Text.Encoding.GetEncoding(model.Meta.CodePage)))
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
            var writer = new System.IO.StreamWriter(stream, System.Text.Encoding.GetEncoding(model.Meta.CodePage));

            DoSerialize(model, writer);
        }
        #endregion

        /// <summary>
        /// Gets or sets a value indicating whether a border is to be written.
        /// </summary>
        /// <value>true write a border; false does not write a border.</value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool CanWriteBorder
        {
            get
            {
                return _writeBorder;
            }
            set
            {
                _writeBorder = value;
            }
        }

        #region Helper functions
        private void DoSerialize(PXModel model, System.IO.StreamWriter wr)
        {

            var stub = model.Meta.Stub;
            var data = model.Data;
            wr.WriteLine("<HTML>");
            wr.WriteLine("<HEAD>");
            wr.WriteLine("<META http-equiv=\"content-type\" content=\"text/html; charset=" + model.Meta.CodePage + "\">");
            wr.Write("<TITLE>");
            wr.Write(model.Meta.Title);
            wr.WriteLine("</TITLE>");
            wr.WriteLine("</HEAD>");
            wr.WriteLine("<BODY>");
            if (_writeBorder)
            {
                wr.WriteLine("<TABLE BORDER>");
            }
            else
            {
                wr.WriteLine("<TABLE>");
            }

            // Write title to the page
            wr.WriteLine("<TR ALIGN=LEFT>");
            int tableColspan = 1;

            var headings = model.Meta.Heading;

            if (headings is not null)
            {
                for (int i = 0, loopTo = model.Meta.Heading.Count - 1; i <= loopTo; i++)
                    tableColspan = tableColspan * model.Meta.Heading[i].Values.Count;
            }

            tableColspan = tableColspan + stub.Count;


            wr.Write("<TH COLSPAN=");
            wr.Write(tableColspan);
            wr.Write(">");
            wr.Write(model.Meta.Title);
            wr.WriteLine("</TH>");

            if (_writeBorder)
            {
                wr.WriteLine("</TR>");
            }

            _subStubValues = new int[stub.Count + 1];
            CalculateSubValues(stub, 0, ref _subStubValues);

            WriteHeadings(wr, model);


            int levels = stub.Count;
            int row = 0; // Start at row zero

            // Write the table
            WriteTable(wr, model, levels, 0, model.Meta.ShowDecimals, ref row);

            // Write notes
            WriteNotes(wr, model.Meta, tableColspan);

            wr.WriteLine("</TABLE>");
            wr.WriteLine("</BODY>");
            wr.WriteLine("</HTML>");
            wr.Flush();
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

                CalculateSubValues(heading, 0, ref subHeadings);

                int timesToWrite = 1; // This keep track of the number of times the current heading shall be written
                int timesWritten = 0; // This keep track of the number of times the current heading has been written
                for (int index = 0, loopTo = heading.Count - 1; index <= loopTo; index++)
                {

                    wr.WriteLine("<TR ALIGN=LEFT>");
                    if (model.Meta.Stub.Count > 0)
                    {
                        if (_writeBorder)
                        {
                            wr.Write("<TH COLSPAN=");
                            wr.Write(model.Meta.Stub.Count);
                            wr.WriteLine("> </TH>");
                        }
                        else
                        {
                            wr.WriteLine("<TH> </TH>");
                        }
                    }

                    // Write the heading
                    int valuesCount = heading[index].Values.Count;
                    for (int j = 0, loopTo1 = timesToWrite - 1; j <= loopTo1; j++)
                    {

                        var headingValues = heading[index].Values;
                        for (int ix = 0, loopTo2 = headingValues.Count - 1; ix <= loopTo2; ix++)
                        {

                            if (_writeBorder)
                            {
                                wr.Write("<TH VALIGN=TOP COLSPAN=");
                            }
                            else
                            {
                                wr.Write("<TH VALIGN COLSPAN=");
                            }

                            wr.Write(subHeadings[index]);
                            wr.Write(">");
                            wr.Write(headingValues[ix].Text);
                            wr.WriteLine("</TH>");

                            timesWritten = timesWritten + 1;
                        }

                    }

                    timesToWrite = timesWritten;
                    timesWritten = 0;

                    wr.WriteLine("</TR>");
                }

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


        private void WriteTable(System.IO.StreamWriter wr, PXModel model, int levels, int level, int precision, ref int row)
        {

            var ci = System.Globalization.CultureInfo.InvariantCulture;

            _fmt = new DataFormatter(model);

            if (level == levels)
            {
                // Time to write the data to the file
                WriteDataLine(wr, model, ci, precision, row);

                // Close this row. The closing tag is not writen if level + 1 < levels, se
                // the else clause below
                wr.WriteLine("</TR>");

                row = row + 1;
            }
            else
            {
                var values = model.Meta.Stub[level].Values;
                int nextLevel = level + 1;

                for (int i = 0, loopTo = values.Count - 1; i <= loopTo; i++)
                {

                    if (_writeBorder)
                    {

                        // Med tabellram kan "<TR ALIGN=RIGHT>" bara f�rekomma f�r den f�rsta
                        // f�spalsvariabeln (annars blir justeringen fel). Denna switch 
                        // sl�s p� igen i metoden "WriteLine", s� att "<TR ALIGN=RIGHT>"
                        // kommer att skrivas ut f�r efterf�ljande f�rspaltsvariabler.
                        if (_writeAlignRight)
                        {
                            wr.WriteLine("<TR ALIGN=RIGHT>");
                            _writeAlignRight = false;
                        }

                        if (level + 1 < levels)
                        {
                            wr.Write("<TH ALIGN=LEFT VALIGN=TOP ROWSPAN=");
                            wr.Write(_subStubValues[level]);
                            wr.Write(">");
                        }
                        else
                        {
                            wr.Write("<TH ALIGN=LEFT>");
                        }
                    }

                    else
                    {
                        wr.WriteLine("<TR ALIGN=RIGHT>");
                        wr.Write("<TH ALIGN=LEFT VALIGN=TOP>");
                    }

                    // If values(i).HasNotes Then
                    // For n As Integer = 0 To values(i).Notes.Count - 1
                    // _cellNotes.Add(values(i).Notes(n).Text)
                    // Next
                    // End If

                    wr.Write(values[i].Text);
                    wr.WriteLine("</TH>");

                    if (!_writeBorder & level + 1 < levels)
                    {
                        wr.WriteLine("</TR>");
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


        private void WriteDataLine(System.IO.StreamWriter wr, PXModel model, System.Globalization.CultureInfo ci, int precision, int row)
        {
            string value;
            string n = string.Empty;
            string dataNote = string.Empty;

            var data = model.Data;

            for (int c = 0, loopTo = data.MatrixColumnCount - 1; c <= loopTo; c++)
            {

                wr.Write("<TD>");
                value = _fmt.ReadElement(row, c, ref n, ref dataNote);
                wr.Write(value);
                wr.WriteLine("</TD>");
            }

            // Turn on the switch to write "<TR ALIGN=RIGHT>"
            _writeAlignRight = true;

        }

        private void WriteNotes(System.IO.StreamWriter wr, PXMeta meta, int tableColspan)
        {

            var stub = meta.Stub;

            wr.WriteLine("<TR ALIGN=LEFT>");
            wr.Write("<TD COLSPAN=");
            wr.Write(tableColspan);
            wr.WriteLine(">");

            for (int n = 0, loopTo = meta.Notes.Count - 1; n <= loopTo; n++)
            {
                var note = meta.Notes[n];
                wr.Write(SplitNoteText(note));
            }

            for (int sn = 0, loopTo1 = stub.Count - 1; sn <= loopTo1; sn++)
            {
                var notes = stub[sn].Notes;
                if (notes is not null)
                {
                    for (int n = 0, loopTo2 = notes.Count - 1; n <= loopTo2; n++)
                        wr.Write(SplitNoteText(notes[n]));
                }
            }

            // TODO: Write VALUENOTE and VALUENOTEX here
            for (int n = 0, loopTo3 = stub.Count - 1; n <= loopTo3; n++)
            {
                for (int v = 0, loopTo4 = stub[n].Values.Count - 1; v <= loopTo4; v++)
                {
                    var valueNotes = stub[n].Values[v].Notes;

                    if (valueNotes is not null)
                    {
                        for (int vn = 0, loopTo5 = valueNotes.Count - 1; vn <= loopTo5; vn++)
                            wr.Write(SplitNoteText(valueNotes[vn]));
                    }
                }
            }

            var cellNotes = meta.CellNotes;

            if (cellNotes is not null)
            {
                for (int cn = 0, loopTo6 = cellNotes.Count - 1; cn <= loopTo6; cn++)
                    wr.Write(SplitNoteText(cellNotes[cn]));

            }

            wr.WriteLine("</TD>");
            wr.WriteLine("</TR>");

        }

        /// <summary>
        /// Split a note text into several lines.
        /// </summary>
        /// <param name="note">The note.</param>
        /// <returns></returns>
        private string SplitNoteText(NoteBase note)
        {
            const char numberSign = '#';

            string noteText = note.Text;
            int rows = 1;
            int charCounter = 1;
            var sb = new System.Text.StringBuilder(noteText.Length);

            for (int i = 0, loopTo = noteText.Length - 1; i <= loopTo; i++)
            {

                if (noteText[i] == numberSign)
                {
                    sb.Append("<BR>");
                    sb.Append(Environment.NewLine);
                }
                else
                {
                    sb.Append(noteText[i]);
                }

            }

            sb.Append("<BR>");

            return sb.ToString();

        }

        #endregion

    }
}