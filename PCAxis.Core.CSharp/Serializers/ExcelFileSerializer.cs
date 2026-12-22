using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using PCAxis.Paxiom.Extensions;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Serializer that stores the model as a xml file that 
    /// Excel 2003 and later versions understand
    /// </summary>
    /// <remarks></remarks>
    public class ExcelFileSerializer : IPXModelStreamSerializer
    {

        #region Private fields
        private PXModel model;

        private InformationLevelType _infoLevel = InformationLevelType.None;
        private PXExcelTextWriter writer;
        private bool _showDataNoteCells = false;
        private DataNotePlacementType _modelDataNotePlacement;
        private DoubleColumnType _doubleColumn = DoubleColumnType.NoDoubleColumns;

        #endregion

        #region Public properties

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
        /// Show code and text in separate columns?
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public DoubleColumnType DoubleColumn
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
        #endregion

        public void Serialize(PXModel model, string path)
        {
            using (var stream = new System.IO.FileStream(path, System.IO.FileMode.Create))
            {
                Serialize(model, stream);
            }
        }


        public void Serialize(PXModel model, System.IO.Stream stream)
        {
            this.model = model;
            var w = new PXExcelTextWriter(stream, EncodingUtil.GetEncoding(model.Meta.CodePage));
            writer = w;

            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If DEBUG Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                        writer.Indentation = 1
                        writer.Formatting = Xml.Formatting.Indented
            *//* TODO ERROR: Skipped ElseDirectiveTrivia
            #Else
            */
            writer.Formatting = System.Xml.Formatting.None;
            /* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
            // XML <?xml version="1.0"?>
            writer.WriteAllNecessaryStartElements(model.Meta.Matrix);
            // WriteTable(writer)
            WriteTable();

            writer.WriteEndDocument();
            writer.Flush();
        }

        private void WriteTable()
        {

            Cell cell;
            List<Cell> cells;

            // TITLE
            cells = new List<Cell>();
            cell = new Cell();
            cell.Value = model.Meta.Title;
            cell.DataType = "String";
            cells.Add(cell);
            WriteRow(cells);

            // SPACE ROWS
            WriteRow(null);
            WriteRow(null);

            var fmt = new DataFormatter(model);
            fmt.ThousandSeparator = "";
            fmt.InformationLevel = _infoLevel;

            // Keep track of if the model has datanotecells
            _showDataNoteCells = model.Meta.DataNoteCells.Count > 0;
            _modelDataNotePlacement = fmt.DataNotePlacment;

            if (_modelDataNotePlacement == DataNotePlacementType.None)
            {
                // Make sure we do not show any datanotecells
                _showDataNoteCells = false;
            }

            // HEADING
            WriteHeading();


            // DATA
            // Dim buffer(model.Data.MatrixColumnCount - 1) As Double
            string n = string.Empty;
            string dataNote = string.Empty;
            Cell dataNoteCell;
            long valL;
            double valD;

            for (int i = 0, loopTo = model.Data.MatrixRowCount - 1; i <= loopTo; i++)
            {
                cells.Clear();
                // model.Data.ReadLine(i, buffer)
                for (int k = 0, loopTo1 = model.Meta.Stub.Count - 1; k <= loopTo1; k++)
                {
                    if (DoubleColumn == DoubleColumnType.AlwaysDoubleColumns)
                    {
                        if (!model.Meta.Stub[k].Values.IsCodesFictional)
                        {
                            cells.Add(GetStubCell(k, i, true));
                        }
                    }
                    else if (DoubleColumn == DoubleColumnType.OnlyDoubleColumnsWhenSpecified)
                    {
                        if (!model.Meta.Stub[k].Values.IsCodesFictional)
                        {
                            if (model.Meta.Stub[k].DoubleColumn == true)
                            {
                                cells.Add(GetStubCell(k, i, true));
                            }
                        }
                    }
                    cells.Add(GetStubCell(k, i));
                }
                for (int j = 0, loopTo2 = model.Data.MatrixColumnCount - 1; j <= loopTo2; j++)
                {
                    cell = new Cell();
                    cell.Value = fmt.ReadElement(i, j, ref n, ref dataNote);
                    if (long.TryParse(cell.Value, out valL))
                    {
                        cell.DataType = "Number";
                    }
                    else if (double.TryParse(cell.Value, out valD))
                    {
                        cell.Value = cell.Value.Replace(",", "."); // Must use . as decimal separator in Excel...
                        cell.DataType = "Number";
                    }
                    else
                    {
                        cell.DataType = "String";
                    }
                    cell.Comment = n;
                    cell.StyleName = "d1";

                    dataNoteCell = new Cell();
                    dataNoteCell.Value = dataNote;
                    dataNoteCell.DataType = "String";
                    if (_showDataNoteCells && _modelDataNotePlacement == DataNotePlacementType.Before)
                    {
                        cells.Add(dataNoteCell);
                    }
                    cells.Add(cell);
                    if (_showDataNoteCells && _modelDataNotePlacement == DataNotePlacementType.After)
                    {
                        cells.Add(dataNoteCell);
                    }
                }
                WriteRow(cells);
            }

            // Writes the information
            if (_infoLevel > InformationLevelType.None)
            {
                WriteFootnotes();
                if (_infoLevel == InformationLevelType.AllInformation)
                {
                    WriteTableInformation();
                }
            }

        }

        #region WriteFootnotes

        private void WriteFootnotes()
        {
            if (!(_infoLevel > InformationLevelType.None))
            {
                return;
            }

            writer.WriteEmptyRow();

            Note n;
            // Writes mandantory table notes
            for (int i = 0, loopTo = model.Meta.Notes.Count - 1; i <= loopTo; i++)
            {
                n = model.Meta.Notes[i];
                if (n.Mandantory & _infoLevel == InformationLevelType.MandantoryFootnotesOnly | _infoLevel > InformationLevelType.MandantoryFootnotesOnly)
                {

                    writer.WriteEmptyRow();
                    writer.WriteRowString(n.Text);
                }
            }

            // Writes mandantory variable notes
            Variable @var;
            for (int i = 0, loopTo1 = model.Meta.Variables.Count - 1; i <= loopTo1; i++)
            {
                @var = model.Meta.Variables[i];
                if (@var.HasNotes())
                {
                    for (int j = 0, loopTo2 = @var.Notes.Count - 1; j <= loopTo2; j++)
                    {
                        n = @var.Notes[j];
                        if (n.Mandantory & _infoLevel == InformationLevelType.MandantoryFootnotesOnly | _infoLevel > InformationLevelType.MandantoryFootnotesOnly)
                        {

                            writer.WriteRowString("");
                            writer.WriteRowString(@var.Name + ":");
                            writer.WriteRowString(n.Text);
                        }
                    }
                }
            }

            // Writes mandantory value notes
            ValueType val;
            for (int i = 0, loopTo3 = model.Meta.Variables.Count - 1; i <= loopTo3; i++)
            {
                @var = model.Meta.Variables[i];
                for (int j = 0, loopTo4 = @var.Values.Count - 1; j <= loopTo4; j++)
                {
                    val = @var.Values[j];
                    if (val.HasNotes())
                    {
                        for (int k = 0, loopTo5 = val.Notes.Count - 1; k <= loopTo5; k++)
                        {
                            n = val.Notes[k];
                            if (n.Mandantory & _infoLevel == InformationLevelType.MandantoryFootnotesOnly | _infoLevel > InformationLevelType.MandantoryFootnotesOnly)
                            {

                                writer.WriteEmptyRow();
                                writer.WriteRowString(@var.Name + ":");
                                writer.WriteRowString(val.ValueString + ":");
                                writer.WriteRowString(n.Text);
                            }
                        }
                    }
                }
            }

            // Writes mandantory cellnotes 
            CellNote cn;
            VariableValuePair vvp;
            for (int i = 0, loopTo6 = model.Meta.CellNotes.Count - 1; i <= loopTo6; i++)
            {
                cn = model.Meta.CellNotes[i];
                if (cn.Mandatory & _infoLevel == InformationLevelType.MandantoryFootnotesOnly | _infoLevel > InformationLevelType.MandantoryFootnotesOnly)
                {

                    writer.WriteEmptyRow();
                    for (int j = 0, loopTo7 = cn.Conditions.Count - 1; j <= loopTo7; j++)
                    {
                        vvp = cn.Conditions[j];
                        @var = model.Meta.Variables.GetByCode(vvp.VariableCode);
                        val = @var.Values.GetByCode(vvp.ValueCode);
                        writer.WriteRowString(@var.Name + ":");
                        writer.WriteRowString(val.ValueString + ":");
                    }
                    writer.WriteRowString(cn.Text);
                }
            }

        }

        #endregion

        /// <summary>
        /// Writes table information to the file. If a content variable exist information are 
        /// written for all the values of the content variable. �f no content variable exists
        /// information is taken directlty from PXMeta.
        /// </summary>
        /// <remarks></remarks>
        private void WriteTableInformation()
        {
            bool contvar = false;
            Variable @var;
            ContInfo info;
            string value;
            var lastUpdated = new Dictionary<string, string>();
            var contact = new Dictionary<string, string>();
            var units = new Dictionary<string, string>();
            var stockfa = new Dictionary<string, string>();
            var refperiod = new Dictionary<string, string>();
            var baseperiod = new Dictionary<string, string>();
            var cfprices = new Dictionary<string, string>();
            var dayadj = new Dictionary<string, string>();
            var seasadj = new Dictionary<string, string>();

            {
                var withBlock = model.Meta;
                if (withBlock.ContentVariable is not null && withBlock.ContentVariable.Values.Count > 0)
                {
                    contvar = true;
                    @var = model.Meta.ContentVariable;

                    // 1. Collect information for all the values
                    // -----------------------------------------
                    for (int i = 0, loopTo = @var.Values.Count - 1; i <= loopTo; i++)
                    {
                        info = @var.Values[i].ContentInfo;
                        value = @var.Values[i].Text;

                        if (info is not null)
                        {
                            // LAST-UPDATED
                            if (!string.IsNullOrEmpty(info.LastUpdated))
                            {
                                lastUpdated.Add(value, info.LastUpdated);
                            }

                            // CONTACT
                            if (!string.IsNullOrEmpty(info.Contact))
                            {
                                contact.Add(value, info.Contact);
                            }

                            // UNITS
                            if (!string.IsNullOrEmpty(info.Units))
                            {
                                units.Add(value, info.Units);
                            }

                            // STOCKFA
                            if (!string.IsNullOrEmpty(info.StockFa))
                            {
                                stockfa.Add(value, info.StockFa);
                            }

                            // REFPERIOD
                            if (!string.IsNullOrEmpty(info.RefPeriod))
                            {
                                refperiod.Add(value, info.RefPeriod);
                            }

                            // BASEPERIOD
                            if (!string.IsNullOrEmpty(info.Baseperiod))
                            {
                                baseperiod.Add(value, info.Baseperiod);
                            }

                            // CFPRICES
                            if (!string.IsNullOrEmpty(info.CFPrices))
                            {
                                cfprices.Add(value, info.CFPrices);
                            }

                            // DAYADJ
                            if (!string.IsNullOrEmpty(info.DayAdj))
                            {
                                if (info.DayAdj.ToUpper().Equals("YES"))
                                {
                                    dayadj.Add(value, info.DayAdj);
                                }
                            }

                            // SEASADJ
                            if (!string.IsNullOrEmpty(info.SeasAdj))
                            {
                                if (info.SeasAdj.ToUpper().Equals("YES"))
                                {
                                    seasadj.Add(value, info.SeasAdj);
                                }
                            }
                        }
                    }
                }

                // 2. Write the collected information
                // ----------------------------------

                // LAST-UPDATED
                if (contvar)
                {
                    if (lastUpdated.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordLastUpdated") + ":");

                        foreach (KeyValuePair<string, string> kvp in lastUpdated)
                            writer.WriteKeyValueRowString(kvp.Key + ":", kvp.Value);
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.LastUpdated))
                    {
                        writer.WriteEmptyRow();
                        writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordLastUpdated") + ":", withBlock.ContentInfo.LastUpdated);
                    }
                }

                // SOURCE
                if (!string.IsNullOrEmpty(withBlock.Source))
                {
                    writer.WriteEmptyRow();
                    writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordSource") + ":", withBlock.Source);
                }

                // CONTACT
                if (contvar)
                {
                    if (contact.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordContact") + ":");
                        foreach (KeyValuePair<string, string> kvp in contact)
                        {
                            string[] str;

                            writer.WriteRowString(kvp.Key + ":");
                            str = kvp.Value.Split('#');

                            for (int i = 0, loopTo1 = str.Length - 1; i <= loopTo1; i++)
                                writer.WriteRowString(str[i]);
                        }
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.Contact))
                    {
                        string[] str;

                        writer.WriteEmptyRow();
                        writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordContact") + ":");

                        str = withBlock.ContentInfo.Contact.Split('#');
                        for (int i = 0, loopTo2 = str.Length - 1; i <= loopTo2; i++)
                            writer.WriteRowString(str[i]);
                    }
                }

                // COPYRIGHT
                if (withBlock.Copyright)
                {
                    writer.WriteEmptyRow();
                    writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordCopyright"));
                }

                // UNITS
                if (contvar)
                {
                    if (units.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordUnits") + ":");
                        foreach (KeyValuePair<string, string> kvp in units)
                            writer.WriteKeyValueRowString(kvp.Key + ":", kvp.Value);
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.Units))
                    {
                        writer.WriteEmptyRow();
                        writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordUnits") + ":", withBlock.ContentInfo.Units);
                    }
                }

                // STOCKFA
                if (contvar)
                {
                    if (stockfa.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordStockfa") + ":");

                        foreach (KeyValuePair<string, string> kvp in stockfa)
                        {
                            switch (kvp.Value.ToUpper() ?? "")
                            {
                                case "S":
                                    writer.WriteKeyValueRowString(kvp.Key + ":", model.Meta.GetLocalizedString("PxcKeywordStockfaValueStock"));
                                    break;
                                case "F":
                                    writer.WriteKeyValueRowString(kvp.Key + ":", model.Meta.GetLocalizedString("PxcKeywordStockfaValueFlow"));
                                    break;
                                case "A":
                                    writer.WriteKeyValueRowString(kvp.Key + ":", model.Meta.GetLocalizedString("PxcKeywordStockfaValueAverage"));
                                    break;
                            }
                        }
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.StockFa))
                    {
                        writer.WriteEmptyRow();
                        switch (withBlock.ContentInfo.StockFa.ToUpper() ?? "")
                        {
                            case "S":
                                writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordStockfa") + ":", model.Meta.GetLocalizedString("PxcKeywordStockfaValueStock"));
                                break;
                            case "F":
                                writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordStockfa") + ":", model.Meta.GetLocalizedString("PxcKeywordStockfaValueFlow"));
                                break;
                            case "A":
                                writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordStockfa") + ":", model.Meta.GetLocalizedString("PxcKeywordStockfaValueAverage"));
                                break;
                        }
                    }
                }

                // REFPERIOD
                if (contvar)
                {
                    if (refperiod.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordRefPeriod") + ":");
                        foreach (KeyValuePair<string, string> kvp in refperiod)
                            writer.WriteKeyValueRowString(kvp.Key + ":", kvp.Value);
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.RefPeriod))
                    {
                        writer.WriteEmptyRow();
                        writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordRefPeriod") + ":", withBlock.ContentInfo.RefPeriod);
                    }
                }

                // BASEPERIOD
                if (contvar)
                {
                    if (baseperiod.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordBasePeriod") + ":");
                        foreach (KeyValuePair<string, string> kvp in baseperiod)
                            writer.WriteKeyValueRowString(kvp.Key + ":", kvp.Value);
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.Baseperiod))
                    {
                        writer.WriteEmptyRow();
                        writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordBasePeriod") + ":", withBlock.ContentInfo.Baseperiod);
                    }
                }

                // CFPRICES
                if (contvar)
                {
                    if (cfprices.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        foreach (KeyValuePair<string, string> kvp in cfprices)
                        {
                            switch (kvp.Value.ToUpper() ?? "")
                            {
                                case "C":
                                    writer.WriteKeyValueRowString(kvp.Key + ":", model.Meta.GetLocalizedString("PxcKeywordCFPricesValueCurrent"));
                                    break;
                                case "F":
                                    writer.WriteKeyValueRowString(kvp.Key + ":", model.Meta.GetLocalizedString("PxcKeywordCFPricesValueFixed"));
                                    break;
                            }
                        }
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.CFPrices))
                    {
                        writer.WriteEmptyRow();
                        switch (withBlock.ContentInfo.CFPrices.ToUpper() ?? "")
                        {
                            case "C":
                                writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordCFPricesValueCurrent"));
                                break;
                            case "F":
                                writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordCFPricesValueFixed"));
                                break;
                        }
                    }
                }

                // DAYADJ
                if (contvar)
                {
                    if (dayadj.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        foreach (KeyValuePair<string, string> kvp in dayadj)
                            writer.WriteKeyValueRowString(kvp.Key + ":", model.Meta.GetLocalizedString("PxcKeywordDayAdj"));
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.DayAdj))
                    {
                        if (withBlock.ContentInfo.DayAdj.ToUpper().Equals("YES"))
                        {
                            writer.WriteEmptyRow();
                            writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordDayAdj"));
                        }
                    }
                }

                // SEASADJ
                if (contvar)
                {
                    if (seasadj.Count > 0)
                    {
                        writer.WriteEmptyRow();
                        foreach (KeyValuePair<string, string> kvp in seasadj)
                            writer.WriteKeyValueRowString(kvp.Key + ":", model.Meta.GetLocalizedString("PxcKeywordSeasAdj"));
                    }
                }
                else if (withBlock.ContentInfo is not null)
                {
                    if (!string.IsNullOrEmpty(withBlock.ContentInfo.SeasAdj))
                    {
                        if (withBlock.ContentInfo.SeasAdj.ToUpper().Equals("YES"))
                        {
                            writer.WriteEmptyRow();
                            writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordSeasAdj"));
                        }
                    }
                }

                // OFFICIAL STATISTICS
                // If the statistics are official, insert information about that in the file 
                // Reqtest error report #406
                if (!string.IsNullOrEmpty(Conversions.ToString(withBlock.OfficialStatistics)))
                {
                    writer.WriteEmptyRow();
                    writer.WriteRowString(model.Meta.GetLocalizedString("PxcKeywordOfficialStatistics"));

                }

                // DATABASE
                if (!string.IsNullOrEmpty(withBlock.Database))
                {
                    writer.WriteEmptyRow();
                    writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordDatabase") + ":", withBlock.Database);
                }

                // MATRIX
                if (!string.IsNullOrEmpty(withBlock.Matrix))
                {
                    writer.WriteEmptyRow();
                    writer.WriteKeyValueRowString(model.Meta.GetLocalizedString("PxcKeywordMatrix") + ":", withBlock.Matrix);
                }
            }

        }

        private void WriteHeading()
        {
            Cell Cell;
            List<Cell> cells;
            var si = new List<Cell>();
            var intv = new List<Cell>();
            int p;

            // Calc left indention
            for (int k = 0, loopTo = model.Meta.Stub.Count - 1; k <= loopTo; k++)
            {
                if (DoubleColumn == DoubleColumnType.AlwaysDoubleColumns)
                {
                    if (!model.Meta.Stub[k].Values.IsCodesFictional)
                    {
                        si.Add(new Cell());
                    }
                }
                else if (DoubleColumn == DoubleColumnType.OnlyDoubleColumnsWhenSpecified)
                {
                    if (!model.Meta.Stub[k].Values.IsCodesFictional)
                    {
                        if (model.Meta.Stub[k].DoubleColumn == true)
                        {
                            si.Add(new Cell());
                        }
                    }
                }
                si.Add(new Cell());
            }

            // HEADING
            for (int i = 0, loopTo1 = model.Meta.Heading.Count - 1; i <= loopTo1; i++)
            {
                cells = new List<Cell>();
                // STUB INDENTION
                cells.AddRange(si);

                // INTERVAL
                intv.Clear();
                for (int k = 0, loopTo2 = CalcHeadingInterval(i) - 1; k <= loopTo2; k++)
                    intv.Add(new Cell());

                // HEADING
                if (i > 0)
                {
                    p = model.Meta.Heading[i - 1].Values.Count - 1;
                }
                else
                {
                    p = 0;
                }

                for (int l = 0, loopTo3 = p; l <= loopTo3; l++)
                {
                    for (int j = 0, loopTo4 = model.Meta.Heading[i].Values.Count - 1; j <= loopTo4; j++)
                    {
                        Cell = new Cell();
                        Cell.Value = model.Meta.Heading[i].Values[j].Text;
                        Cell.DataType = "String";

                        cells.Add(Cell);
                        cells.AddRange(intv);
                        if (_showDataNoteCells)
                        {
                            // Add empty cells to get the aligning correct
                            for (int ii = 0, loopTo5 = CalcHeadingInterval(i); ii <= loopTo5; ii++)
                                cells.Add(new Cell());
                        }
                    }
                }

                WriteRow(cells);
            }
        }



        private void WriteRow(List<Cell> cells)
        {
            writer.WriteStartRow(); // Row
            if (cells is not null)
            {
                Cell cell;
                for (int i = 0, loopTo = cells.Count - 1; i <= loopTo; i++)
                {
                    cell = cells[i];
                    writer.WriteDataCell(cell.Value, cell.Comment, cell.StyleName, cell.DataType);
                }
            }
            writer.WriteEndElement(); // Row
        }

        private int CalcHeadingInterval(int headingLevel)
        {
            int interv = 1;
            // Intervall
            if (headingLevel < model.Meta.Heading.Count - 1)
            {
                for (int i = model.Meta.Heading.Count - 1, loopTo = headingLevel + 1; i >= loopTo; i -= 1)
                    interv *= model.Meta.Heading[i].Values.Count;
                interv -= 1;
            }
            else
            {
                interv = 0;
            }

            return interv;
        }


        /// <summary>
        /// Returns a cell containing the value (or code) for the given stub-variable and row
        /// </summary>
        /// <param name="StubNr">Ordernumber for the variable in the stub</param>
        /// <param name="RowNr">Row number</param>
        /// <param name="Code">If true return code, else return value</param>
        /// <returns>A cell containing the value or code</returns>
        /// <remarks></remarks>
        private Cell GetStubCell(int StubNr, int RowNr, bool Code = false)

        {
            int Interval;
            int count = model.Meta.Stub[StubNr].Values.Count;

            if (StubNr < model.Meta.Stub.Count - 1)
            {
                Interval = CalcStubInterval(StubNr + 1);
            }
            else
            {
                Interval = 1;
            }

            ValueType val;
            if (RowNr % Interval == 0)
            {
                var Cell = new Cell();

                val = model.Meta.Stub[StubNr].Values[RowNr / Interval % count];
                if (Code == true)
                {
                    Cell.Value = val.Code;
                }
                else
                {
                    Cell.Value = val.Text;
                }
                if (_infoLevel > InformationLevelType.None & val.HasNotes())
                {
                    if (_infoLevel == InformationLevelType.MandantoryFootnotesOnly)
                    {
                        Cell.Comment = val.Notes.GetAllMandantoryNotes();
                    }
                    else
                    {
                        Cell.Comment = val.Notes.GetAllNotes();
                    }
                }

                Cell.DataType = "String";
                return Cell;
            }
            else
            {
                return new Cell();
            }
        }

        private int CalcStubInterval(int StubChildNr)
        {
            int interv = 1;
            // Intervall
            for (int i = model.Meta.Stub.Count - 1, loopTo = StubChildNr; i >= loopTo; i -= 1)
                interv *= model.Meta.Stub[i].Values.Count;
            return interv;
        }


        private struct Cell
        {
            public string Value;
            public string DataType;
            public string StyleName;
            public string Comment;
        }
    }



    internal class PXExcelTextWriter : System.Xml.XmlTextWriter
    {

        #region Constructors

        public PXExcelTextWriter(System.IO.TextWriter writer) : base(writer)
        {

        }

        public PXExcelTextWriter(System.IO.Stream stream, System.Text.Encoding encoding) : base(stream, encoding)
        {

        }

        public PXExcelTextWriter(string path, System.Text.Encoding encoding) : base(path, encoding)
        {

        }

        #endregion

        public void WriteAllNecessaryStartElements(string worksheetName)
        {
            WriteStartDocument();
            WriteStartWorkbook();
            WriteDocumentProperties();
            WriteStyles();
            WriteStartWorksheet(worksheetName);
            WriteStartTable();
        }


        public override void WriteStartDocument()
        {
            base.WriteStartDocument();
            // XML PROCESSINSRTUCTIONS <?mso-application progid="Excel.Sheet"?>
            WriteProcessingInstruction("mso-application", "progid=\"Excel.Sheet\"");
        }

        public void WriteStartWorkbook()
        {
            WriteStartElement("Workbook");
            // Writes namespaces
            WriteAttributeString("xmlns", null, "urn:schemas-microsoft-com:office:spreadsheet");
            WriteAttributeString("xmlns", "o", null, "urn:schemas-microsoft-com:office:office");
            WriteAttributeString("xmlns", "x", null, "urn:schemas-microsoft-com:office:excel");
            WriteAttributeString("xmlns", "ss", null, "urn:schemas-microsoft-com:office:spreadsheet");
            WriteAttributeString("xmlns", "html", null, "http://www.w3.org/TR/REC-html40");
        }

        private void WriteDocumentProperties()
        {
            WriteStartElement("DocumentProperties", "urn:schemas-microsoft-com:office:office");
            WriteElementString("Author", "");
            WriteElementString("LastAuthor", "");
            WriteElementString("Created", "");
            WriteElementString("LastSaved", "");
            WriteElementString("Company", "");
            WriteElementString("Version", "");
            WriteEndElement(); // DocumentProperties
        }

        private void WriteStyles()
        {
            WriteStartElement("Styles");
            // Default style
            WriteStartElement("Style");
            WriteAttributeString("ss", "ID", null, "Default");
            WriteAttributeString("ss", "Name", null, "Normal");
            WriteElementString("Alignment", "");
            WriteElementString("Borders", "");
            WriteElementString("Font", "");
            WriteElementString("Interior", "");
            WriteElementString("NumberFormat", "");
            WriteElementString("Protection", "");
            WriteEndElement(); // Default style
            // Data style
            WriteStartElement("Style");
            WriteAttributeString("ss", "ID", null, "d1");
            WriteStartElement("Alignment");
            WriteAttributeString("ss", "Horizontal", null, "Right");
            WriteAttributeString("ss", "Vertical", null, "Bottom");
            WriteEndElement(); // Alignment
            WriteEndElement(); // Data style
            WriteEndElement(); // Styles
        }


        public void WriteStartWorksheet(string name)
        {
            WriteStartElement("Worksheet");
            WriteAttributeString("ss", "Name", null, name);
        }

        public void WriteStartTable()
        {
            WriteStartElement("Table");
        }

        public void WriteStartRow()
        {
            WriteStartElement("Row");
        }

        public void WriteStringCell(string data, string comment, string styleID)
        {
            WriteStartElement("Cell");
            if (!string.IsNullOrEmpty(styleID))
            {
                WriteAttributeString("ss", "StyleID", null, styleID);
            }
            if (!string.IsNullOrEmpty(data))
            {
                WriteStartElement("Data");
                WriteAttributeString("ss", "Type", null, "String");
                WriteString(data);
                WriteEndElement(); // Data
                if (!string.IsNullOrEmpty(comment))
                {
                    WriteStartElement("Comment");
                    WriteStartElement("ss", "Data", null);
                    WriteString(comment);
                    WriteEndElement(); // ss:Data
                    WriteEndElement(); // Comment
                }
            }
            WriteEndElement(); // Cell
        }

        public void WriteDataCell(string data, string comment, string styleID, string dataType)
        {
            WriteStartElement("Cell");
            if (!string.IsNullOrEmpty(styleID))
            {
                WriteAttributeString("ss", "StyleID", null, styleID);
            }
            if (!string.IsNullOrEmpty(data))
            {
                WriteStartElement("Data");
                WriteAttributeString("ss", "Type", null, dataType);
                WriteString(data);
                WriteEndElement(); // Data
                if (!string.IsNullOrEmpty(comment))
                {
                    WriteStartElement("Comment");
                    WriteStartElement("ss", "Data", null);
                    WriteString(comment);
                    WriteEndElement(); // ss:Data
                    WriteEndElement(); // Comment
                }
            }
            WriteEndElement(); // Cell
        }

        public void WriteEmptyCell()
        {
            WriteStartElement("Cell");
            WriteStartElement("Data");
            WriteAttributeString("ss", "Type", null, "String");
            WriteString("");
            WriteEndElement(); // Data
            WriteEndElement(); // Cell
        }

        public void WriteEmptyRow()
        {
            WriteStartRow();
            WriteEmptyCell();
            WriteEndElement(); // Row
        }

        public void WriteRowString(string row)
        {
            WriteStartElement("Row");
            WriteStartElement("Cell");
            WriteStartElement("Data");
            WriteAttributeString("ss", "Type", null, "String");
            WriteString(row);
            WriteEndElement(); // Data
            WriteEndElement(); // Cell
            WriteEndElement(); // Row
        }

        public void WriteKeyValueRowString(string key, string value)
        {
            WriteStartElement("Row");
            WriteStartElement("Cell");
            WriteStartElement("Data");
            WriteAttributeString("ss", "Type", null, "String");
            WriteString(key);
            WriteEndElement(); // Data
            WriteEndElement(); // Cell
            WriteStartElement("Cell");
            WriteStartElement("Data");
            WriteAttributeString("ss", "Type", null, "String");
            WriteString(value);
            WriteEndElement(); // Data
            WriteEndElement(); // Cell
            WriteEndElement(); // Row
        }

    }
}