using System;
using System.Collections.Generic;
using Microsoft.VisualBasic;

namespace PCAxis.Paxiom
{
    public class PXFileSerializer : IPXModelStreamSerializer
    {

        // The serializer allways produces a px-file of the 2010 axis-version
        private const string AXIS_VERSION = "2010";

        private bool _SerializeInKeysFormat = false;
        /// <summary>
        /// Controls if the model will be serialized in KEYS format or not
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool SerializeInKeysFormat
        {
            get
            {
                return _SerializeInKeysFormat;
            }
            set
            {
                _SerializeInKeysFormat = value;
            }
        }


        public void Serialize(PXModel model, string path)
        {
            using (var fs = new System.IO.FileStream(path, System.IO.FileMode.Create))
            {
                Serialize(model, fs);
            }

        }


        public void Serialize(PXModel model, System.IO.Stream stream)
        {
            var meta = model.Meta;

            Variable @var;
            ValueType val;
            ContInfo info = null;
            PXFileWriter writer = null;
            string lang = null;
            int selectedLanguageIndex;

            // Get selected language index so we can restore it after serialization
            selectedLanguageIndex = model.Meta.CurrentLanguageIndex;

            model.Meta.SetLanguage("default");

            try
            {
                writer = new PXFileWriter(stream, EncodingUtil.GetEncoding(model.Meta.CodePage));
                // CHARSET
                writer.PXWrite(PXKeywords.CHARSET, "ANSI", lang);
                // AXIS-VERSION
                if (!string.IsNullOrEmpty(AXIS_VERSION))
                {
                    writer.PXWrite(PXKeywords.AXIS_VERSION, AXIS_VERSION, lang);
                }
                // CODEPAGE
                if (!string.IsNullOrEmpty(writer.Encoding.WebName))
                {
                    writer.PXWrite(PXKeywords.CODEPAGE, writer.Encoding.WebName, lang);
                }
                // LANGUAGE
                if (!string.IsNullOrEmpty(meta.Language))
                {
                    writer.PXWrite(PXKeywords.LANGUAGE, meta.Language, lang);
                }
                // LANGUAGES
                // Saves all other languages
                string[] langs = model.Meta.GetAllLanguages();
                if (langs is not null)
                {
                    writer.BeginPXLine(PXKeywords.LANGUAGES, lang);
                    writer.WriteValue(meta.Language);

                    for (int i = 0, loopTo = langs.Length - 1; i <= loopTo; i++)
                    {
                        if (!langs[i].Equals(meta.Language))
                        {
                            writer.Write(",");
                            writer.WriteValue(langs[i]);
                        }
                    }

                    writer.EndPXLine();
                }
                // CREATION-DATE
                if (!string.IsNullOrEmpty(meta.CreationDate))
                {
                    writer.PXWrite(PXKeywords.CREATION_DATE, meta.CreationDate, lang);
                }
                // DECIMALS
                writer.PXWrite(PXKeywords.DECIMALS, meta.Decimals, lang);
                // SHOWDECIMALS
                if (meta.ShowDecimals != -1)
                {
                    writer.PXWrite(PXKeywords.SHOWDECIMALS, meta.ShowDecimals, lang);
                }
                // ROUNDING
                if (meta.Rounding != RoundingType.None)
                {
                    writer.PXWrite(PXKeywords.ROUNDING, (int)meta.Rounding, lang);
                }
                // MATRIX
                writer.PXWrite(PXKeywords.MATRIX, meta.Matrix, lang);
                // AGGREGALLOWED
                if (!meta.AggregAllowed)
                {
                    writer.PXWrite(PXKeywords.AGGREGALLOWED, meta.AggregAllowed, lang);
                }
                // AUTOOPEN
                if (meta.AutoOpen)
                {
                    writer.PXWrite(PXKeywords.AUTOPEN, meta.AutoOpen, lang);
                }
                // CONFIDENTIAL
                if (meta.Confidential != 0)
                {
                    writer.PXWrite(PXKeywords.CONFIDENTIAL, meta.Confidential, lang);
                }
                // COPYRIGHT
                writer.PXWrite(PXKeywords.COPYRIGHT, meta.Copyright, lang);

                // SUBJECT-CODE
                writer.PXWrite(PXKeywords.SUBJECT_CODE, meta.SubjectCode, lang);
                // *SUBJECT-AREA
                writer.PXWrite(PXKeywords.SUBJECT_AREA, meta.SubjectArea, lang);
                // *DESCRIPTION
                if (!string.IsNullOrEmpty(meta.Description))
                {
                    writer.PXWrite(PXKeywords.DESCRIPTION, meta.Description, lang);
                    // DESCRIPTIONDEFAULT 
                    // TODO Check with Louise that it is ok to change place between DecriptionDefault and Title
                    // If meta.DescriptionDefault Then
                    // writer.PXWrite(PXKeywords.DESCRIPTIONDEFAULT, meta.DescriptionDefault, lang)
                    // End If
                }
                // *TITLE
                if (string.IsNullOrEmpty(meta.Title))
                {
                    meta.CreateTitle();
                }
                writer.PXWrite(PXKeywords.TITLE, meta.Title, lang);
                // *CONTENTS
                writer.PXWrite(PXKeywords.CONTENTS, meta.Contents, lang);
                // '*UNITS
                // writer.WriteLine(String.Format("{0}=""{1}"";", PXKeywords.UNITS, meta.Units))
                // *STUB
                if (meta.Stub.Count > 0)
                {


                    writer.BeginPXLine(PXKeywords.STUB, lang);

                    for (int i = 0, loopTo1 = meta.Stub.Count - 2; i <= loopTo1; i++)
                    {
                        writer.WriteValue(GetVariableName(meta.Stub[i]));
                        writer.WriteNextValue(GetVariableName(meta.Stub[i + 1]).Length);
                    }
                    writer.WriteValue(GetVariableName(meta.Stub[meta.Stub.Count - 1]));
                    writer.EndPXLine();
                }


                // *HEADING
                if (meta.Heading.Count > 0)
                {
                    writer.BeginPXLine(PXKeywords.HEADING, lang);

                    for (int i = 0, loopTo2 = meta.Heading.Count - 2; i <= loopTo2; i++)
                    {
                        writer.WriteValue(GetVariableName(meta.Heading[i]));
                        writer.WriteNextValue(GetVariableName(meta.Heading[i + 1]).Length);
                    }
                    writer.WriteValue(GetVariableName(meta.Heading[meta.Heading.Count - 1]));
                    writer.EndPXLine();
                }

                // *CONTENTVARIABLE
                if (meta.ContentVariable is not null)
                {
                    writer.PXWrite(PXKeywords.CONTVARIABLE, GetVariableName(meta.ContentVariable), lang);
                }
                // *VALUES
                for (int j = 0, loopTo3 = meta.Variables.Count - 1; j <= loopTo3; j++)
                {
                    @var = meta.Variables[j];

                    // Added by Statistics Denmark - Support for variable codes in PX file - START'
                    writer.BeginPXLine(PXKeywords.VARIABLE_CODE, GetVariableName(@var), lang);
                    writer.WriteValue(@var.Code);
                    writer.EndPXLine();
                    // Added by Statistics Denmark - Support for variable codes in PX file - END'

                    writer.BeginPXLine(PXKeywords.VALUES, GetVariableName(@var), lang);

                    for (int i = 0, loopTo4 = @var.Values.Count - 2; i <= loopTo4; i++)
                    {
                        writer.WriteValue(@var.Values[i].ValueString);
                        writer.WriteNextValue(@var.Values[i + 1].ValueString.Length);
                    }
                    writer.WriteValue(@var.Values[@var.Values.Count - 1].ValueString);
                    writer.EndPXLine();

                }
                // *TIMEVAL
                for (int i = 0, loopTo5 = meta.Variables.Count - 1; i <= loopTo5; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.HasTimeValue)
                    {
                        writer.BeginPXLine(PXKeywords.TIMEVAL, GetVariableName(@var), lang);
                        writer.Write(@var.TimeValue);
                        writer.EndPXLine();
                        break;
                    }
                }

                // *CODES
                for (int j = 0, loopTo6 = meta.Variables.Count - 1; j <= loopTo6; j++)
                {
                    @var = meta.Variables[j];
                    if (!@var.Values.ValuesHaveCodes)
                    {
                        continue;
                    }

                    writer.BeginPXLine(PXKeywords.CODES, GetVariableName(@var), lang);

                    for (int i = 0, loopTo7 = @var.Values.Count - 2; i <= loopTo7; i++)
                    {
                        writer.WriteValue(@var.Values[i].Code);
                        writer.WriteNextValue(@var.Values[i + 1].Code.Length);
                    }
                    writer.WriteValue(@var.Values[@var.Values.Count - 1].Code);
                    writer.EndPXLine();
                }

                // *HIERARCHYLEVELSOPEN
                for (int i = 0, loopTo8 = meta.Variables.Count - 1; i <= loopTo8; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.Hierarchy is null)
                    {
                        continue;
                    }
                    if (!@var.Hierarchy.IsHierarchy)
                    {
                        continue;
                    }

                    writer.BeginPXLine(PXKeywords.HIERARCHYLEVELSOPEN, GetVariableName(@var), lang);
                    writer.Write(@var.Hierarchy.OpenLevel.ToString());
                    writer.EndPXLine();
                }

                // *HIERARCHYLEVELS
                for (int i = 0, loopTo9 = meta.Variables.Count - 1; i <= loopTo9; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.Hierarchy is null)
                    {
                        continue;
                    }
                    if (!@var.Hierarchy.IsHierarchy)
                    {
                        continue;
                    }

                    if (@var.Hierarchy.Levels != -1)
                    {
                        writer.BeginPXLine(PXKeywords.HIERARCHYLEVELS, GetVariableName(@var), lang);
                        writer.Write(@var.Hierarchy.Levels.ToString());
                        writer.EndPXLine();
                    }
                }

                // *HIERARCHYNAMES
                for (int i = 0, loopTo10 = meta.Variables.Count - 1; i <= loopTo10; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.Hierarchy is null)
                    {
                        continue;
                    }
                    if (!@var.Hierarchy.IsHierarchy)
                    {
                        continue;
                    }

                    if (@var.Hierarchy.Names.Count > 0)
                    {
                        bool first = true;
                        writer.BeginPXLine(PXKeywords.HIERARCHYNAMES, GetVariableName(@var), lang);
                        foreach (string name in @var.Hierarchy.Names)
                        {
                            if (first)
                            {
                                writer.WriteValue(name);
                                first = false;
                            }
                            else
                            {
                                writer.Write(",");
                                writer.WriteValue(name);
                            }
                        }
                        writer.EndPXLine();
                    }
                }

                // *HIERARCHIES
                for (int j = 0, loopTo11 = meta.Variables.Count - 1; j <= loopTo11; j++)
                {
                    @var = meta.Variables[j];
                    if (@var.Hierarchy is null)
                    {
                        continue;
                    }
                    if (!@var.Hierarchy.IsHierarchy)
                    {
                        continue;
                    }

                    writer.BeginPXLine(PXKeywords.HIERARCHIES, GetVariableName(@var), lang);
                    writer.WriteValue(@var.Hierarchy.RootLevel.Code);
                    WriteHieararchiesChildren(writer, @var.Hierarchy.RootLevel);
                    writer.EndPXLine();
                }

                // *DOUBLECOLUMN
                for (int i = 0, loopTo12 = meta.Variables.Count - 1; i <= loopTo12; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.DoubleColumn)
                    {
                        writer.PXWrite(PXKeywords.DOUBLECOLUMN, GetVariableName(@var), @var.DoubleColumn, lang);
                    }
                }
                // *PRESTEXT
                for (int i = 0, loopTo13 = meta.Variables.Count - 1; i <= loopTo13; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.PresentationText != -1 & @var.PresentationText != 1)
                    {
                        writer.PXWrite(PXKeywords.PRESTEXT, GetVariableName(@var), @var.PresentationText, lang);
                    }
                }
                // *DOMAIN
                for (int i = 0, loopTo14 = meta.Variables.Count - 1; i <= loopTo14; i++)
                {
                    @var = meta.Variables[i];
                    if (!string.IsNullOrEmpty(@var.Domain))
                    {
                        writer.PXWrite(PXKeywords.DOMAIN, GetVariableName(@var), @var.Domain, lang);
                    }
                }
                // *MAP
                for (int i = 0, loopTo15 = meta.Variables.Count - 1; i <= loopTo15; i++)
                {
                    @var = meta.Variables[i];
                    if (!string.IsNullOrEmpty(@var.Map))
                    {
                        writer.PXWrite(PXKeywords.MAP, GetVariableName(@var), @var.Map, lang);
                    }
                }
                // *PARTITIONED
                Partition part;
                for (int i = 0, loopTo16 = meta.Variables.Count - 1; i <= loopTo16; i++)
                {
                    @var = meta.Variables[i];
                    for (int j = 0, loopTo17 = @var.Partitions.Count - 1; j <= loopTo17; j++)
                    {
                        part = @var.Partitions[j];
                        if (part.Length == int.MaxValue)
                        {
                            writer.PXWrite(PXKeywords.PARTITIONED, GetVariableName(@var), "\" & part.Name&\"," + part.StartIndex, lang);
                        }
                        else
                        {
                            writer.PXWrite(PXKeywords.PARTITIONED, GetVariableName(@var), "\" & part.Name&\"," + part.StartIndex + "," + part.Length, lang);
                        }
                    }

                }
                // *ELIMINATION
                for (int i = 0, loopTo18 = meta.Variables.Count - 1; i <= loopTo18; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.Elimination)
                    {
                        if (@var.EliminationValue is null)
                        {
                            writer.PXWrite(PXKeywords.ELIMINATION, GetVariableName(@var), true, lang);
                        }
                        else
                        {
                            writer.PXWrite(PXKeywords.ELIMINATION, GetVariableName(@var), @var.EliminationValue.ValueString, lang);
                        }
                    }
                }
                // *PRECISION
                for (int i = 0, loopTo19 = meta.Variables.Count - 1; i <= loopTo19; i++)
                {
                    @var = meta.Variables[i];
                    for (int j = 0, loopTo20 = @var.Values.Count - 1; j <= loopTo20; j++)
                    {
                        val = @var.Values[j];
                        if (val.Precision != 0)
                        {
                            writer.PXWrite(PXKeywords.PRECISION, GetVariableName(@var), val.ValueString, val.Precision, lang);
                        }
                    }
                }
                if (meta.ContentInfo is not null)
                {
                    info = meta.ContentInfo;
                    // *LAST-UPDATED
                    if (!string.IsNullOrEmpty(info.LastUpdated))
                    {
                        writer.PXWrite(PXKeywords.LAST_UPDATED, info.LastUpdated, lang);
                    }
                    // STOCKFA
                    if (!string.IsNullOrEmpty(info.StockFa))
                    {
                        writer.PXWrite(PXKeywords.STOCKFA, info.StockFa, lang);
                    }
                    // *CFPRICES
                    if (!string.IsNullOrEmpty(info.CFPrices))
                    {
                        writer.PXWrite(PXKeywords.CFPRICES, info.CFPrices, lang);
                    }
                    // *DAYADJ
                    if (!string.IsNullOrEmpty(info.DayAdj))
                    {
                        writer.PXWrite(PXKeywords.DAYADJ, info.DayAdj, lang, false);
                    }
                    // *SEASADJ
                    if (!string.IsNullOrEmpty(info.SeasAdj))
                    {
                        writer.PXWrite(PXKeywords.SEASADJ, info.SeasAdj, lang, false);
                    }
                    // UNITS
                    // TODO Ask Louise about the correct placment of Units
                    if (!string.IsNullOrEmpty(info.Units))
                    {
                        writer.PXWrite(PXKeywords.UNITS, info.Units, lang);
                    }
                    else
                    {
                        writer.PXWrite(PXKeywords.UNITS, "", lang);
                    }
                    // *REFPERIOD
                    if (!string.IsNullOrEmpty(info.RefPeriod))
                    {
                        writer.PXWrite(PXKeywords.REFPERIOD, info.RefPeriod, lang);
                    }
                }
                else
                {
                    writer.PXWrite(PXKeywords.UNITS, "", lang);
                }

                if (info is not null)
                {
                    // *CONTACT
                    if (!string.IsNullOrEmpty(info.Contact))
                    {
                        writer.PXWrite(PXKeywords.CONTACT, info.Contact, lang);
                    }
                    // *BASEPERIOD
                    if (!string.IsNullOrEmpty(info.Baseperiod))
                    {
                        writer.PXWrite(PXKeywords.BASEPERIOD, info.Baseperiod, lang);
                    }

                }

                if (meta.ContentVariable is not null)
                {
                    @var = meta.ContentVariable;
                    for (int i = 0, loopTo21 = @var.Values.Count - 1; i <= loopTo21; i++)
                    {
                        info = @var.Values[i].ContentInfo;
                        string value = @var.Values[i].ValueString;

                        if (info is not null)
                        {
                            // LAST-UPDATED
                            if (!string.IsNullOrEmpty(info.LastUpdated))
                            {
                                writer.PXWrite(PXKeywords.LAST_UPDATED, value, info.LastUpdated, lang);
                            }
                            // *STOCKFA
                            if (!string.IsNullOrEmpty(info.StockFa))
                            {
                                writer.PXWrite(PXKeywords.STOCKFA, value, info.StockFa, lang);
                            }
                            // CFPRICES
                            if (!string.IsNullOrEmpty(info.CFPrices))
                            {
                                writer.PXWrite(PXKeywords.CFPRICES, value, info.CFPrices, lang);
                            }
                            // DAYADJ
                            if (!string.IsNullOrEmpty(info.DayAdj))
                            {
                                writer.PXWrite(PXKeywords.DAYADJ, value, info.DayAdj, lang, false);
                            }
                            // SEASADJ
                            if (!string.IsNullOrEmpty(info.SeasAdj))
                            {
                                writer.PXWrite(PXKeywords.SEASADJ, value, info.SeasAdj, lang, false);
                            }
                            // REFPERIOD
                            if (!string.IsNullOrEmpty(info.RefPeriod))
                            {
                                writer.PXWrite(PXKeywords.REFPERIOD, value, info.RefPeriod, lang);
                            }
                            // UNITS
                            // TODO Ask Louise about the correct placment of Units
                            if (!string.IsNullOrEmpty(info.Units))
                            {
                                writer.PXWrite(PXKeywords.UNITS, value, info.Units, lang);
                            }
                            else
                            {
                                writer.PXWrite(PXKeywords.UNITS, value, "?", lang);
                            }
                            // CONTACT
                            if (!string.IsNullOrEmpty(info.Contact))
                            {
                                writer.PXWrite(PXKeywords.CONTACT, value, info.Contact, lang);
                            }
                            // BASEPERIOD
                            if (!string.IsNullOrEmpty(info.Baseperiod))
                            {
                                writer.PXWrite(PXKeywords.BASEPERIOD, value, info.Baseperiod, lang);
                            }

                        }
                    }
                }
                // *FIRST-PUBLISHED
                if (!string.IsNullOrEmpty(meta.FirstPublished))
                {
                    writer.PXWrite(PXKeywords.FIRST_PUBLISHED, meta.FirstPublished, lang);
                }
                // *DATABASE
                if (!string.IsNullOrEmpty(meta.Database))
                {
                    writer.PXWrite(PXKeywords.DATABASE, meta.Database, lang);
                }
                // *SOURCE
                if (!string.IsNullOrEmpty(meta.Source))
                {
                    writer.PXWrite(PXKeywords.SOURCE, meta.Source, lang);
                }
                // *INFOFILE
                if (!string.IsNullOrEmpty(meta.InfoFile))
                {
                    writer.PXWrite(PXKeywords.INFOFILE, meta.InfoFile, lang);
                }
                // *NOTEX
                string note;
                note = meta.Notes.GetMandatoryNotesString("##");
                if (!string.IsNullOrEmpty(note))
                {
                    writer.PXWrite(PXKeywords.NOTEX, note, lang);
                }
                for (int i = 0, loopTo22 = meta.Variables.Count - 1; i <= loopTo22; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.Notes is null)
                    {
                        continue;
                    }
                    note = @var.Notes.GetMandatoryNotesString("##");
                    if (!string.IsNullOrEmpty(note))
                    {
                        writer.PXWrite(PXKeywords.NOTEX, GetVariableName(@var), note, lang);
                    }
                }
                // For i As Integer = 0 To meta.Notes.Count - 1
                // If meta.Notes(i).Mandantory Then
                // writer.PXWrite(PXKeywords.NOTEX, meta.Notes(i).Text, lang)
                // End If
                // Next
                // For i As Integer = 0 To meta.Variables.Count - 1
                // var = meta.Variables(i)
                // If var.Notes Is Nothing Then
                // Continue For
                // End If
                // For j As Integer = 0 To var.Notes.Count - 1
                // If var.Notes(j).Mandantory Then
                // writer.PXWrite(PXKeywords.NOTEX, GetVariableName(var), var.Notes(j).Text, lang)
                // End If
                // Next
                // Next

                // *NOTE
                note = meta.Notes.GetNonMandatoryNotesString("##");
                if (!string.IsNullOrEmpty(note))
                {
                    writer.PXWrite(PXKeywords.NOTE, note, lang);
                }

                for (int i = 0, loopTo23 = meta.Variables.Count - 1; i <= loopTo23; i++)
                {
                    @var = meta.Variables[i];
                    if (@var.Notes is null)
                    {
                        continue;
                    }
                    note = @var.Notes.GetNonMandatoryNotesString("##");
                    if (!string.IsNullOrEmpty(note))
                    {
                        writer.PXWrite(PXKeywords.NOTE, GetVariableName(@var), note, lang);
                    }
                }
                // For i As Integer = 0 To meta.Notes.Count - 1
                // If Not meta.Notes(i).Mandantory Then
                // writer.PXWrite(PXKeywords.NOTE, meta.Notes(i).Text, lang)
                // End If
                // Next
                // For i As Integer = 0 To meta.Variables.Count - 1
                // var = meta.Variables(i)
                // If var.Notes Is Nothing Then
                // Continue For
                // End If
                // For j As Integer = 0 To var.Notes.Count - 1
                // If Not var.Notes(j).Mandantory Then
                // writer.PXWrite(PXKeywords.NOTE, GetVariableName(var), var.Notes(j).Text, lang)
                // End If
                // Next
                // Next
                // *VALUENOTEX
                for (int i = 0, loopTo24 = meta.Variables.Count - 1; i <= loopTo24; i++)
                {
                    @var = meta.Variables[i];
                    for (int k = 0, loopTo25 = @var.Values.Count - 1; k <= loopTo25; k++)
                    {
                        val = @var.Values[k];
                        if (val.Notes is null)
                        {
                            continue;
                        }
                        note = val.Notes.GetMandatoryNotesString("##");
                        if (!string.IsNullOrEmpty(note))
                        {
                            writer.PXWrite(PXKeywords.VALUENOTEX, GetVariableName(@var), val.ValueString, note, lang);
                        }
                    }
                }
                // For i As Integer = 0 To meta.Variables.Count - 1
                // var = meta.Variables(i)
                // For k As Integer = 0 To var.Values.Count - 1
                // val = var.Values(k)
                // If val.Notes Is Nothing Then
                // Continue For
                // End If
                // For j As Integer = 0 To val.Notes.Count - 1
                // If val.Notes(j).Mandantory Then
                // writer.PXWrite(PXKeywords.VALUENOTEX, GetVariableName(var), val.Value, val.Notes(j).Text, lang)
                // End If
                // Next
                // Next
                // Next
                // *VALUENOTE
                for (int i = 0, loopTo26 = meta.Variables.Count - 1; i <= loopTo26; i++)
                {
                    @var = meta.Variables[i];
                    for (int k = 0, loopTo27 = @var.Values.Count - 1; k <= loopTo27; k++)
                    {
                        val = @var.Values[k];
                        if (val.Notes is null)
                        {
                            continue;
                        }
                        note = val.Notes.GetNonMandatoryNotesString("##");
                        if (!string.IsNullOrEmpty(note))
                        {
                            writer.PXWrite(PXKeywords.VALUENOTE, GetVariableName(@var), val.ValueString, note, lang);
                        }
                    }
                }
                // For i As Integer = 0 To meta.Variables.Count - 1
                // var = meta.Variables(i)
                // For k As Integer = 0 To var.Values.Count - 1
                // val = var.Values(k)
                // If val.Notes Is Nothing Then
                // Continue For
                // End If
                // For j As Integer = 0 To val.Notes.Count - 1
                // If Not val.Notes(j).Mandantory Then
                // writer.PXWrite(PXKeywords.VALUENOTE, GetVariableName(var), val.Value, val.Notes(j).Text, lang)
                // End If
                // Next
                // Next
                // Next
                // *META-ID
                if (!string.IsNullOrEmpty(meta.MetaId))
                {
                    writer.PXWrite(PXKeywords.META_ID, meta.MetaId, lang);
                }
                foreach (var currentVar in meta.Variables)
                {
                    @var = currentVar;
                    if (!string.IsNullOrEmpty(@var.MetaId))
                    {
                        writer.PXWrite(PXKeywords.META_ID, @var.Name, @var.MetaId, lang);
                    }
                }
                foreach (var currentVar1 in meta.Variables)
                {
                    @var = currentVar1;
                    foreach (var currentVal in @var.Values)
                    {
                        val = currentVal;
                        if (!string.IsNullOrEmpty(val.MetaId))
                        {
                            writer.PXWrite(PXKeywords.META_ID, @var.Name, val.ValueString, val.MetaId, lang);
                        }
                    }
                }
                // *DATANOTE
                if (!string.IsNullOrEmpty(meta.Datanote))
                {
                    writer.PXWrite(PXKeywords.DATANOTE, meta.Datanote, lang);
                }
                foreach (var currentVar2 in meta.Variables)
                {
                    @var = currentVar2;
                    if (!string.IsNullOrEmpty(@var.Datanote))
                    {
                        writer.PXWrite(PXKeywords.DATANOTE, @var.Name, @var.Datanote, lang);
                    }
                }
                foreach (var currentVar3 in meta.Variables)
                {
                    @var = currentVar3;
                    foreach (var currentVal1 in @var.Values)
                    {
                        val = currentVal1;
                        if (!string.IsNullOrEmpty(val.Datanote))
                        {
                            writer.PXWrite(PXKeywords.DATANOTE, @var.Name, val.ValueString, val.Datanote, lang);
                        }
                    }
                }
                // *CELLNOTEEX
                SerializeCellNotes(meta, true, null, writer);
                // *CELLNOTE
                SerializeCellNotes(meta, false, null, writer);
                // *DATASYMBOL1
                if (!string.IsNullOrEmpty(meta.DataSymbol1))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL1, meta.DataSymbol1, lang);
                }
                // *DATASYMBOL2
                if (!string.IsNullOrEmpty(meta.DataSymbol2))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL2, meta.DataSymbol2, lang);
                }
                // *DATASYMBOL3
                if (!string.IsNullOrEmpty(meta.DataSymbol3))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL3, meta.DataSymbol3, lang);
                }
                // *DATASYMBOL4
                if (!string.IsNullOrEmpty(meta.DataSymbol4))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL4, meta.DataSymbol4, lang);
                }
                // *DATASYMBOL5
                if (!string.IsNullOrEmpty(meta.DataSymbol5))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL5, meta.DataSymbol5, lang);
                }
                // *DATASYMBOL6
                if (!string.IsNullOrEmpty(meta.DataSymbol6))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL6, meta.DataSymbol6, lang);
                }
                // '*DATASYMBOL7
                // If Not String.IsNullOrEmpty(meta.DataSymbol7) Then
                // writer.PXWrite(PXKeywords.DATASYMBOL7, meta.DataSymbol7, lang)
                // End If
                // *DATASYMBOLSUM
                if (!string.IsNullOrEmpty(meta.DataSymbolSum))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOLSUM, meta.DataSymbolSum, lang);
                }
                // *DATASYMBOLNIL
                if (!string.IsNullOrEmpty(meta.DataSymbolNIL))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOLNIL, meta.DataSymbolNIL, lang);
                }
                // *DATANOTECELL
                SerializeDataNoteCell(meta, null, writer);
                // *DATANOTESUM
                if (!string.IsNullOrEmpty(meta.DataNoteSum))
                {
                    writer.PXWrite(PXKeywords.DATANOTESUM, meta.DataNoteSum, lang);
                }
                // DEFAULT-GRAPH
                if (meta.DefaultGraph != int.MinValue)
                {
                    writer.PXWrite(PXKeywords.DEFAULT_GRAPH, meta.DefaultGraph, lang);
                }
                // DIRECTORY-PATH
                if (!string.IsNullOrEmpty(meta.DirectoryPath))
                {
                    writer.PXWrite(PXKeywords.DIRECTORY_PATH, meta.DirectoryPath, lang);
                }
                // *INFO
                if (!string.IsNullOrEmpty(meta.Information))
                {
                    writer.PXWrite(PXKeywords.INFO, meta.Information, lang);
                }
                // *LINK
                if (!string.IsNullOrEmpty(meta.Link))
                {
                    writer.PXWrite(PXKeywords.LINK, meta.Link, lang);
                }
                // NEXT-UPDATE
                if (!string.IsNullOrEmpty(meta.NextUpdate))
                {
                    writer.PXWrite(PXKeywords.NEXT_UPDATE, meta.NextUpdate, lang);
                }
                // PX-SERVER
                if (!string.IsNullOrEmpty(meta.PXServer))
                {
                    writer.PXWrite(PXKeywords.PX_SERVER, meta.PXServer, lang);
                }
                // *SURVEY
                if (!string.IsNullOrEmpty(meta.Survey))
                {
                    writer.PXWrite(PXKeywords.SURVEY, meta.Survey, lang);
                }
                // TABLEID
                if (!string.IsNullOrEmpty(meta.TableID))
                {
                    writer.PXWrite(PXKeywords.TABLEID, meta.TableID, lang);
                }
                // UPDATE_FREQUENCY
                if (!string.IsNullOrEmpty(meta.UpdateFrequency))
                {
                    writer.PXWrite(PXKeywords.UPDATE_FREQUENCY, meta.UpdateFrequency, lang);
                }
                // *VARIABLE-TYPE
                for (int i = 0, loopTo28 = meta.Variables.Count - 1; i <= loopTo28; i++)
                {
                    string @type;
                    type = meta.Variables[i].VariableType;
                    if (!string.IsNullOrEmpty(type))
                    {
                        // writer.PXWrite(PXKeywords.VARIABLE_TYPE, GetVariableName(meta.Variables(i)), meta.UpdateFrequency, lang)
                        writer.PXWrite(PXKeywords.VARIABLE_TYPE, GetVariableName(meta.Variables[i]), type, lang);
                    }
                }

                // ATTRIBUTE-ID
                if (meta.Attributes.Identities.Count > 0)
                {
                    writer.BeginPXLine(PXKeywords.ATTRIBUTE_ID, lang);

                    for (int i = 0, loopTo29 = meta.Attributes.Identities.Count - 2; i <= loopTo29; i++)
                    {
                        writer.WriteValue(meta.Attributes.Identities[i]);
                        writer.WriteNextValue(meta.Attributes.Identities[i + 1].Length);
                    }
                    writer.WriteValue(meta.Attributes.Identities[meta.Attributes.Identities.Count - 1]);
                    writer.EndPXLine();
                }

                // ATTRIBUTE-TEXT
                if (meta.Attributes.Names is not null)
                {
                    if (meta.Attributes.Names.Count > 0)
                    {
                        writer.BeginPXLine(PXKeywords.ATTRIBUTE_TEXT, lang);

                        for (int i = 0, loopTo30 = meta.Attributes.Names.Count - 2; i <= loopTo30; i++)
                        {
                            writer.WriteValue(meta.Attributes.Names[i]);
                            writer.WriteNextValue(meta.Attributes.Names[i + 1].Length);
                        }
                        writer.WriteValue(meta.Attributes.Names[meta.Attributes.Names.Count - 1]);
                        writer.EndPXLine();
                    }
                }

                // ATTRIBUTES

                // Default attributes
                var defLst = meta.Attributes.GetDefaultAttributes();
                if (defLst.Count > 0)
                {
                    writer.BeginPXLine(PXKeywords.ATTRIBUTES, lang);
                    for (int i = 0, loopTo31 = defLst.Count - 2; i <= loopTo31; i++)
                    {
                        writer.WriteValue(defLst[i].Value);
                        writer.WriteNextValue(defLst[i + 1].Value.Length);
                    }
                    writer.WriteValue(defLst[defLst.Count - 1].Value);
                    writer.EndPXLine();
                }

                // Cell attributes
                SerializeCellAttributes(meta, writer);

                if (langs is not null)
                {
                    for (int langIndex = 0, loopTo32 = langs.Length - 1; langIndex <= loopTo32; langIndex++)
                    {
                        if (!langs[langIndex].Equals(meta.Language))
                        {
                            SerializeLanguage(model, langs[langIndex], writer);
                        }
                    }
                }

                // *DESCRIPTION
                if (!string.IsNullOrEmpty(meta.Description))
                {
                    // DESCRIPTIONDEFAULT 
                    if (meta.DescriptionDefault)
                    {
                        writer.PXWrite(PXKeywords.DESCRIPTIONDEFAULT, meta.DescriptionDefault, lang);
                    }
                }

                // DATA
                var nfi = new System.Globalization.NumberFormatInfo();
                nfi.NumberDecimalSeparator = ".";
                nfi.NumberDecimalDigits = Math.Max(meta.Decimals, 0);
                nfi.NumberGroupSeparator = "";

                var variablesInKeysFormat = GetVariablesInKeysFormat(model);
                // Dim headVariablesInKeysFormat As New List(Of Variable)
                var stubVariablesInKeysFormat = new List<Variable>();

                if (variablesInKeysFormat.Count > 0)
                {
                    // Write the KEYS info
                    foreach (Variable checkVar in variablesInKeysFormat)
                    {
                        // Only stub variables is to be handled in keys format
                        if (checkVar.Placement == PlacementType.Stub)
                        {
                            if (checkVar.Keys == KeysTypes.Code)
                            {
                                writer.WriteLine(PXKeywords.KEYS + "(\"" + checkVar.Code + "\")=CODES;");
                            }
                            else if (checkVar.Keys == KeysTypes.Value)
                            {
                                writer.WriteLine(PXKeywords.KEYS + "(\"" + checkVar.Name + "\")=VALUES;");
                            }

                            // If checkVar.Placement = PlacementType.Heading Then
                            // headVariablesInKeysFormat.Add(checkVar)
                            // Else
                            stubVariablesInKeysFormat.Add(checkVar);
                            // End If
                        }
                    }
                }

                writer.WriteLine("DATA=");
                // Dim data As PCAxis.Paxiom.PXData
                // data = model.Data

                var dfmt = new DataFormatter(model);

                dfmt.DataSymbolNIL = PXConstant.DATASYMBOL_NIL_STRING;
                dfmt.set_DataSymbols(1, PXConstant.DATASYMBOL_1_STRING);
                dfmt.set_DataSymbols(2, PXConstant.DATASYMBOL_2_STRING);
                dfmt.set_DataSymbols(3, PXConstant.DATASYMBOL_3_STRING);
                dfmt.set_DataSymbols(4, PXConstant.DATASYMBOL_4_STRING);
                dfmt.set_DataSymbols(5, PXConstant.DATASYMBOL_5_STRING);
                dfmt.set_DataSymbols(6, PXConstant.DATASYMBOL_6_STRING);
                dfmt.set_DataSymbols(7, PXConstant.DATASYMBOL_7_STRING);

                dfmt.DecimalSeparator = ".";
                dfmt.ThousandSeparator = "";
                dfmt.DataNotePlacment = DataNotePlacementType.None;
                dfmt.DecimalPrecision = GetNumberOfDecimals(meta);
                dfmt.ZeroOption = ZeroOptionType.NoZero;


                double theValue;
                int protectedValuesIndex;
                if (variablesInKeysFormat.Count > 0)
                {
                    // Keys format
                    // loop over and select values marked as keys
                    var matrixHelper = new Operations.PMatrixHelper(model);

                    for (int row = 0, loopTo33 = model.Data.MatrixRowCount - 1; row <= loopTo33; row++)
                    {
                        matrixHelper.CalcStubWeights(row);

                        // Only rows with data shall be written
                        if (dfmt.IsZeroRow(row) == false)
                        {
                            for (int col = 0, loopTo34 = model.Data.MatrixColumnCount - 1; col <= loopTo34; col++)
                            {
                                matrixHelper.CalcHeadingWeights(col);

                                theValue = model.Data.ReadElement(row, col);
                                // write the stub variable(s) code or value
                                if (stubVariablesInKeysFormat.Count > 0 & col == 0)
                                {
                                    for (int i = 0, loopTo35 = matrixHelper.StubVariablesValueIndex.Length - 1; i <= loopTo35; i++)
                                    {
                                        if (stubVariablesInKeysFormat[i].Keys == KeysTypes.Code)
                                        {
                                            writer.Write("\"" + stubVariablesInKeysFormat[i].Values[matrixHelper.StubVariablesValueIndex[i]].Code + "\"");
                                        }
                                        else
                                        {
                                            writer.Write("\"" + stubVariablesInKeysFormat[i].Values[matrixHelper.StubVariablesValueIndex[i]].ValueString + "\"");
                                        }

                                        if (i < matrixHelper.StubVariablesValueIndex.Length - 1)
                                        {
                                            writer.Write(", ");
                                        }
                                    }

                                    writer.Write(",");
                                }
                                // write the formatted data value
                                protectedValuesIndex = Array.IndexOf(PXConstant.ProtectedValues, theValue);
                                if (protectedValuesIndex >= 0)
                                {
                                    // Its a protected value - the displayvalue needs to be wrapped with "
                                    writer.Write(" \"" + dfmt.ReadElement(row, col) + "\"");
                                }
                                else
                                {
                                    writer.Write(" " + dfmt.ReadElement(row, col));
                                }
                            }
                            writer.WriteLine("");
                        }
                    }
                }
                else
                {
                    // Std px file format
                    for (int rowIndex = 0, loopTo36 = model.Data.MatrixRowCount - 1; rowIndex <= loopTo36; rowIndex++)
                    {
                        for (int columnIndex = 0, loopTo37 = model.Data.MatrixColumnCount - 1; columnIndex <= loopTo37; columnIndex++)
                        {
                            theValue = model.Data.ReadElement(rowIndex, columnIndex);
                            protectedValuesIndex = Array.IndexOf(PXConstant.ProtectedValues, theValue);
                            // writer.Write(dfmt.ReadElement(rowIndex, columnIndex))
                            if (protectedValuesIndex >= 0)
                            {
                                // Its a protected value - the displayvalue needs to be wrapped with "
                                writer.Write("\"" + dfmt.ReadElement(rowIndex, columnIndex) + "\"");
                            }
                            else
                            {
                                writer.Write(dfmt.ReadElement(rowIndex, columnIndex));
                            }

                            // If columnIndex <> (model.Data.MatrixColumnCount - 1) Then
                            writer.Write(" ");
                            // End If
                        }
                        writer.WriteLine("");
                    }
                }

                writer.Write(";");
            }
            finally
            {
                if (writer is not null)
                {
                    writer.Flush();
                }

                // Restore selected language
                model.Meta.SetLanguage(selectedLanguageIndex);
            }
        }

        /// <summary>
        /// Writes the children of the given hiearchy-level to the file
        /// </summary>
        /// <param name="writer">Writer-object</param>
        /// <param name="level">Level to write children for</param>
        /// <remarks>WriteHieararchiesChildren is called recursively for each of the children of the given level</remarks>
        private void WriteHieararchiesChildren(PXFileWriter writer, HierarchyLevel level)
        {
            if (level.Children.Count > 0)
            {
                foreach (HierarchyLevel child in level.Children)
                {
                    writer.Write(",");
                    writer.WriteValue(level.Code);
                    writer.Write(":");
                    writer.WriteValue(child.Code);
                    WriteHieararchiesChildren(writer, child);
                }
            }
        }

        /// <summary>
        /// Check the Stub for Variables in Keys format
        /// </summary>
        /// <param name="model"></param>
        /// <returns>List of variables that are in Keys format</returns>
        /// <remarks>Only Stub variables are checked</remarks>
        private List<Variable> GetVariablesInKeysFormat(PXModel model)
        {
            var variables = new List<Variable>();

            if (SerializeInKeysFormat)
            {
                foreach (Variable v in model.Meta.Stub) // should only be present in stub
                {
                    if (v.Values.IsCodesFictional)
                    {
                        v.Keys = KeysTypes.Value;
                    }
                    // Only set the type if it is not allready set
                    else if (v.Keys == KeysTypes.None)
                        v.Keys = KeysTypes.Code;
                    // If v.Keys <> KeysTypes.None Then variables.Add(v)
                    variables.Add(v);
                }
            }
            return variables;
        }


        private void SerializeLanguage(PXModel model, string lang, PXFileWriter writer)
        {
            var meta = model.Meta;

            Variable @var;
            ValueType val;
            ContInfo info = null;
            // Sets the language to the specific language
            model.Meta.SetLanguage(lang);

            // *SUBJECT-AREA
            writer.PXWrite(PXKeywords.SUBJECT_AREA, meta.SubjectArea, lang);
            // *DESCRIPTION
            if (!string.IsNullOrEmpty(meta.Description))
            {
                writer.PXWrite(PXKeywords.DESCRIPTION, meta.Description, lang);
            }
            // *TITLE
            writer.PXWrite(PXKeywords.TITLE, meta.Title, lang);
            // *CONTENTS
            writer.PXWrite(PXKeywords.CONTENTS, meta.Contents, lang);
            // '*UNITS
            // writer.WriteLine(String.Format("{0}[{2}]=""{1}"";", PXKeywords.UNITS, meta.Units, lang))
            // *STUB
            if (meta.Stub.Count > 0)
            {
                writer.BeginPXLine(PXKeywords.STUB, lang);

                for (int i = 0, loopTo = meta.Stub.Count - 2; i <= loopTo; i++)
                {
                    writer.WriteValue(GetVariableName(meta.Stub[i]));
                    writer.WriteNextValue(GetVariableName(meta.Stub[i + 1]).Length);
                }
                writer.WriteValue(GetVariableName(meta.Stub[meta.Stub.Count - 1]));
                writer.EndPXLine();
            }

            // *HEADING
            if (meta.Heading.Count > 0)
            {
                writer.BeginPXLine(PXKeywords.HEADING, lang);

                for (int i = 0, loopTo1 = meta.Heading.Count - 2; i <= loopTo1; i++)
                {
                    writer.WriteValue(GetVariableName(meta.Heading[i]));
                    writer.WriteNextValue(GetVariableName(meta.Heading[i + 1]).Length);
                }
                writer.WriteValue(GetVariableName(meta.Heading[meta.Heading.Count - 1]));
                writer.EndPXLine();
            }

            // *CONTENTVARIABLE
            if (meta.ContentVariable is not null)
            {
                writer.PXWrite(PXKeywords.CONTVARIABLE, GetVariableName(meta.ContentVariable), lang);
            }
            // *VALUES
            for (int j = 0, loopTo2 = meta.Variables.Count - 1; j <= loopTo2; j++)
            {
                @var = meta.Variables[j];

                // Added by Statistics Denmark - Support for variable codes in PX file - START'
                writer.BeginPXLine(PXKeywords.VARIABLE_CODE, GetVariableName(@var), lang);
                writer.WriteValue(@var.Code);
                writer.EndPXLine();
                // Added by Statistics Denmark - Support for variable codes in PX file - END'

                writer.BeginPXLine(PXKeywords.VALUES, GetVariableName(@var), lang);

                for (int i = 0, loopTo3 = @var.Values.Count - 2; i <= loopTo3; i++)
                {
                    writer.WriteValue(@var.Values[i].ValueString);
                    writer.WriteNextValue(@var.Values[i + 1].ValueString.Length);
                }
                writer.WriteValue(@var.Values[@var.Values.Count - 1].ValueString);
                writer.EndPXLine();

            }

            // *TIMEVAL
            for (int i = 0, loopTo4 = meta.Variables.Count - 1; i <= loopTo4; i++)
            {
                @var = meta.Variables[i];
                if (@var.HasTimeValue)
                {
                    writer.BeginPXLine(PXKeywords.TIMEVAL, GetVariableName(@var), lang);
                    writer.Write(@var.TimeValue);
                    writer.EndPXLine();
                    break;
                }
            }
            // *CODES
            for (int j = 0, loopTo5 = meta.Variables.Count - 1; j <= loopTo5; j++)
            {
                @var = meta.Variables[j];
                if (!@var.Values.ValuesHaveCodes | @var.IsTime)
                {
                    continue;
                }

                writer.BeginPXLine(PXKeywords.CODES, GetVariableName(@var), lang);

                for (int i = 0, loopTo6 = @var.Values.Count - 2; i <= loopTo6; i++)
                {
                    writer.WriteValue(@var.Values[i].Code);
                    writer.WriteNextValue(@var.Values[i].Code.Length);
                }
                writer.WriteValue(@var.Values[@var.Values.Count - 1].Code);
                writer.EndPXLine();
            }

            // *HIERARCHYLEVELSOPEN
            for (int j = 0, loopTo7 = meta.Variables.Count - 1; j <= loopTo7; j++)
            {
                @var = meta.Variables[j];
                if (@var.Hierarchy is null)
                {
                    continue;
                }
                if (!@var.Hierarchy.IsHierarchy)
                {
                    continue;
                }

                writer.BeginPXLine(PXKeywords.HIERARCHYLEVELSOPEN, GetVariableName(@var), lang);
                writer.Write(@var.Hierarchy.OpenLevel.ToString());
                writer.EndPXLine();
            }

            // *HIERARCHYLEVELS
            for (int i = 0, loopTo8 = meta.Variables.Count - 1; i <= loopTo8; i++)
            {
                @var = meta.Variables[i];
                if (@var.Hierarchy is null)
                {
                    continue;
                }
                if (!@var.Hierarchy.IsHierarchy)
                {
                    continue;
                }

                if (@var.Hierarchy.Levels != -1)
                {
                    writer.BeginPXLine(PXKeywords.HIERARCHYLEVELS, GetVariableName(@var), lang);
                    writer.Write(@var.Hierarchy.Levels.ToString());
                    writer.EndPXLine();
                }
            }

            // *HIERARCHYNAMES
            for (int i = 0, loopTo9 = meta.Variables.Count - 1; i <= loopTo9; i++)
            {
                @var = meta.Variables[i];
                if (@var.Hierarchy is null)
                {
                    continue;
                }
                if (!@var.Hierarchy.IsHierarchy)
                {
                    continue;
                }

                if (@var.Hierarchy.Names.Count > 0)
                {
                    bool first = true;
                    writer.BeginPXLine(PXKeywords.HIERARCHYNAMES, GetVariableName(@var), lang);
                    foreach (string name in @var.Hierarchy.Names)
                    {
                        if (first)
                        {
                            writer.WriteValue(name);
                            first = false;
                        }
                        else
                        {
                            writer.Write(",");
                            writer.WriteValue(name);
                        }
                    }
                    writer.EndPXLine();
                }
            }

            // *HIERARCHIES
            for (int j = 0, loopTo10 = meta.Variables.Count - 1; j <= loopTo10; j++)
            {
                @var = meta.Variables[j];
                if (@var.Hierarchy is null)
                {
                    continue;
                }
                if (!@var.Hierarchy.IsHierarchy)
                {
                    continue;
                }

                writer.BeginPXLine(PXKeywords.HIERARCHIES, GetVariableName(@var), lang);
                writer.WriteValue(@var.Hierarchy.RootLevel.Code);
                WriteHieararchiesChildren(writer, @var.Hierarchy.RootLevel);
                writer.EndPXLine();
            }

            // *DOUBLECOLUMN
            for (int i = 0, loopTo11 = meta.Variables.Count - 1; i <= loopTo11; i++)
            {
                @var = meta.Variables[i];
                if (@var.DoubleColumn)
                {
                    writer.PXWrite(PXKeywords.DOUBLECOLUMN, GetVariableName(@var), @var.DoubleColumn, lang);
                }
            }
            // *PRESTEXT
            for (int i = 0, loopTo12 = meta.Variables.Count - 1; i <= loopTo12; i++)
            {
                @var = meta.Variables[i];
                if (@var.PresentationText != -1 & @var.PresentationText != 1)
                {
                    writer.PXWrite(PXKeywords.PRESTEXT, GetVariableName(@var), @var.PresentationText, lang);
                }
            }
            // *DOMAIN
            for (int i = 0, loopTo13 = meta.Variables.Count - 1; i <= loopTo13; i++)
            {
                @var = meta.Variables[i];
                if (!string.IsNullOrEmpty(@var.Domain))
                {
                    writer.PXWrite(PXKeywords.DOMAIN, GetVariableName(@var), @var.Domain, lang);
                }
            }
            // *MAP
            for (int i = 0, loopTo14 = meta.Variables.Count - 1; i <= loopTo14; i++)
            {
                @var = meta.Variables[i];
                if (!string.IsNullOrEmpty(@var.Map))
                {
                    writer.PXWrite(PXKeywords.MAP, GetVariableName(@var), @var.Map, lang);
                }
            }
            // *PARTITIONED
            Partition part;
            for (int i = 0, loopTo15 = meta.Variables.Count - 1; i <= loopTo15; i++)
            {
                @var = meta.Variables[i];
                for (int j = 0, loopTo16 = @var.Partitions.Count - 1; j <= loopTo16; j++)
                {
                    part = @var.Partitions[j];
                    if (part.Length == int.MaxValue)
                    {
                        writer.PXWrite(PXKeywords.PARTITIONED, GetVariableName(@var), "\" & part.Name&\"," + part.StartIndex, lang);
                    }
                    else
                    {
                        writer.PXWrite(PXKeywords.PARTITIONED, GetVariableName(@var), "\" & part.Name&\"," + part.StartIndex + "," + part.Length, lang);
                    }
                }

            }
            // *ELIMINATION
            for (int i = 0, loopTo17 = meta.Variables.Count - 1; i <= loopTo17; i++)
            {
                @var = meta.Variables[i];
                if (@var.Elimination)
                {
                    if (@var.EliminationValue is null)
                    {
                        writer.PXWrite(PXKeywords.ELIMINATION, GetVariableName(@var), true, lang);
                    }
                    else
                    {
                        writer.PXWrite(PXKeywords.ELIMINATION, GetVariableName(@var), @var.EliminationValue.ValueString, lang);
                    }
                }
            }
            // *PRECISION
            for (int i = 0, loopTo18 = meta.Variables.Count - 1; i <= loopTo18; i++)
            {
                @var = meta.Variables[i];
                for (int j = 0, loopTo19 = @var.Values.Count - 1; j <= loopTo19; j++)
                {
                    val = @var.Values[j];
                    if (val.Precision != 0)
                    {
                        writer.PXWrite(PXKeywords.PRECISION, GetVariableName(@var), val.ValueString, val.Precision, lang);
                    }
                }
            }
            if (meta.ContentInfo is not null)
            {
                info = meta.ContentInfo;
                // *LAST-UPDATED
                if (!string.IsNullOrEmpty(info.LastUpdated))
                {
                    writer.PXWrite(PXKeywords.LAST_UPDATED, info.LastUpdated, lang);
                }
                // STOCKFA
                if (!string.IsNullOrEmpty(info.StockFa))
                {
                    writer.PXWrite(PXKeywords.STOCKFA, info.StockFa, lang);
                }
                // *CFPRICES
                if (!string.IsNullOrEmpty(info.CFPrices))
                {
                    writer.PXWrite(PXKeywords.CFPRICES, info.CFPrices, lang);
                }
                // *DAYADJ
                if (!string.IsNullOrEmpty(info.DayAdj))
                {
                    writer.PXWrite(PXKeywords.DAYADJ, info.DayAdj, lang, false);
                }
                // *SEASADJ
                if (!string.IsNullOrEmpty(info.SeasAdj))
                {
                    writer.PXWrite(PXKeywords.SEASADJ, info.SeasAdj, lang, false);
                }
                // *UNITS
                // TODO Ask Louise about the correct placment of Units
                if (!string.IsNullOrEmpty(info.Units))
                {
                    writer.PXWrite(PXKeywords.UNITS, info.Units, lang);
                }
                else
                {
                    writer.PXWrite(PXKeywords.UNITS, "?", lang);
                }
                // *REFPERIOD
                if (!string.IsNullOrEmpty(info.RefPeriod))
                {
                    writer.PXWrite(PXKeywords.REFPERIOD, info.RefPeriod, lang);
                }
            }
            else
            {
                writer.PXWrite(PXKeywords.UNITS, "?", lang);
            }

            if (info is not null)
            {
                // *CONTACT
                if (!string.IsNullOrEmpty(info.Contact))
                {
                    writer.PXWrite(PXKeywords.CONTACT, info.Contact, lang);
                }
                // *BASEPERIOD
                if (!string.IsNullOrEmpty(info.Baseperiod))
                {
                    writer.PXWrite(PXKeywords.BASEPERIOD, info.Baseperiod, lang);
                }

            }

            if (meta.ContentVariable is not null)
            {
                @var = meta.ContentVariable;
                for (int i = 0, loopTo20 = @var.Values.Count - 1; i <= loopTo20; i++)
                {
                    info = @var.Values[i].ContentInfo;
                    string value = @var.Values[i].ValueString;

                    if (info is not null)
                    {
                        // *LAST-UPDATED
                        if (!string.IsNullOrEmpty(info.LastUpdated))
                        {
                            writer.PXWrite(PXKeywords.LAST_UPDATED, value, info.LastUpdated, lang);
                        }
                        // *STOCKFA
                        if (!string.IsNullOrEmpty(info.StockFa))
                        {
                            writer.PXWrite(PXKeywords.STOCKFA, value, info.StockFa, lang);
                        }
                        // *CFPRICES
                        if (!string.IsNullOrEmpty(info.CFPrices))
                        {
                            writer.PXWrite(PXKeywords.CFPRICES, value, info.CFPrices, lang);
                        }
                        // *DAYADJ
                        if (!string.IsNullOrEmpty(info.DayAdj))
                        {
                            writer.PXWrite(PXKeywords.DAYADJ, value, info.DayAdj, lang, false);
                        }
                        // *SEASADJ
                        if (!string.IsNullOrEmpty(info.SeasAdj))
                        {
                            writer.PXWrite(PXKeywords.SEASADJ, value, info.SeasAdj, lang, false);
                        }
                        // *REFPERIOD
                        if (!string.IsNullOrEmpty(info.RefPeriod))
                        {
                            writer.PXWrite(PXKeywords.REFPERIOD, value, info.RefPeriod, lang);
                        }
                        // *UNITS
                        // TODO Ask Louise about the correct placment of Units
                        if (!string.IsNullOrEmpty(info.Units))
                        {
                            writer.PXWrite(PXKeywords.UNITS, value, info.Units, lang);
                        }
                        else
                        {
                            writer.PXWrite(PXKeywords.UNITS, value, "?", lang);
                        }
                        // *CONTACT
                        if (!string.IsNullOrEmpty(info.Contact))
                        {
                            writer.PXWrite(PXKeywords.CONTACT, value, info.Contact, lang);
                        }
                        // *BASEPERIOD
                        if (!string.IsNullOrEmpty(info.Baseperiod))
                        {
                            writer.PXWrite(PXKeywords.BASEPERIOD, value, info.Baseperiod, lang);
                        }

                    }
                }
            }
            // *META-ID
            if (!string.IsNullOrEmpty(meta.MetaId))
            {
                writer.PXWrite(PXKeywords.META_ID, meta.MetaId, lang);
            }
            foreach (var currentVar in meta.Variables)
            {
                @var = currentVar;
                if (!string.IsNullOrEmpty(@var.MetaId))
                {
                    writer.PXWrite(PXKeywords.META_ID, @var.Name, @var.MetaId, lang);
                }
            }
            foreach (var currentVar1 in meta.Variables)
            {
                @var = currentVar1;
                foreach (var currentVal in @var.Values)
                {
                    val = currentVal;
                    if (!string.IsNullOrEmpty(val.MetaId))
                    {
                        writer.PXWrite(PXKeywords.META_ID, @var.Name, val.ValueString, val.MetaId, lang);
                    }
                }
            }
            // *DATANOTE
            if (!string.IsNullOrEmpty(meta.Datanote))
            {
                writer.PXWrite(PXKeywords.DATANOTE, meta.Datanote, lang);
            }
            foreach (var currentVar2 in meta.Variables)
            {
                @var = currentVar2;
                if (!string.IsNullOrEmpty(@var.Datanote))
                {
                    writer.PXWrite(PXKeywords.DATANOTE, @var.Name, @var.Datanote, lang);
                }
            }
            foreach (var currentVar3 in meta.Variables)
            {
                @var = currentVar3;
                foreach (var currentVal1 in @var.Values)
                {
                    val = currentVal1;
                    if (!string.IsNullOrEmpty(val.Datanote))
                    {
                        writer.PXWrite(PXKeywords.DATANOTE, @var.Name, val.ValueString, val.Datanote, lang);
                    }
                }
            }
            // *DATABASE
            if (!string.IsNullOrEmpty(meta.Database))
            {
                writer.PXWrite(PXKeywords.DATABASE, meta.Database, lang);
            }
            // *SOURCE
            if (!string.IsNullOrEmpty(meta.Source))
            {
                writer.PXWrite(PXKeywords.SOURCE, meta.Source, lang);
            }
            // *INFOFILE
            if (!string.IsNullOrEmpty(meta.InfoFile))
            {
                writer.PXWrite(PXKeywords.INFOFILE, meta.InfoFile, lang);
            }
            // *NOTEX
            string note;
            note = meta.Notes.GetMandatoryNotesString("##");
            if (!string.IsNullOrEmpty(note))
            {
                writer.PXWrite(PXKeywords.NOTEX, note, lang);
            }
            // For i As Integer = 0 To meta.Notes.Count - 1
            // If meta.Notes(i).Mandantory Then
            // writer.PXWrite(PXKeywords.NOTEX, meta.Notes(i).Text, lang)
            // End If
            // Next
            for (int i = 0, loopTo21 = meta.Variables.Count - 1; i <= loopTo21; i++)
            {
                @var = meta.Variables[i];
                if (@var.Notes is null)
                {
                    continue;
                }
                note = @var.Notes.GetMandatoryNotesString("##");
                if (!string.IsNullOrEmpty(note))
                {
                    writer.PXWrite(PXKeywords.NOTEX, GetVariableName(@var), note, lang);
                }
            }
            // For i As Integer = 0 To meta.Variables.Count - 1
            // var = meta.Variables(i)
            // If var.Notes Is Nothing Then
            // Continue For
            // End If
            // For j As Integer = 0 To var.Notes.Count - 1
            // If var.Notes(j).Mandantory Then
            // writer.PXWrite(PXKeywords.NOTEX, GetVariableName(var), var.Notes(j).Text, lang)
            // End If
            // Next
            // Next
            // *NOTE
            note = meta.Notes.GetNonMandatoryNotesString("##");
            if (!string.IsNullOrEmpty(note))
            {
                writer.PXWrite(PXKeywords.NOTE, note, lang);
            }
            // For i As Integer = 0 To meta.Notes.Count - 1
            // If Not meta.Notes(i).Mandantory Then
            // writer.PXWrite(PXKeywords.NOTE, meta.Notes(i).Text, lang)
            // End If
            // Next
            for (int i = 0, loopTo22 = meta.Variables.Count - 1; i <= loopTo22; i++)
            {
                @var = meta.Variables[i];
                if (@var.Notes is null)
                {
                    continue;
                }
                note = @var.Notes.GetNonMandatoryNotesString("##");
                if (!string.IsNullOrEmpty(note))
                {
                    writer.PXWrite(PXKeywords.NOTE, GetVariableName(@var), note, lang);
                }
            }
            // For i As Integer = 0 To meta.Variables.Count - 1
            // var = meta.Variables(i)
            // If var.Notes Is Nothing Then
            // Continue For
            // End If
            // For j As Integer = 0 To var.Notes.Count - 1
            // If Not var.Notes(j).Mandantory Then
            // writer.PXWrite(PXKeywords.NOTE, GetVariableName(var), var.Notes(j).Text, lang)
            // End If
            // Next
            // Next
            // *VALUENOTEX
            for (int i = 0, loopTo23 = meta.Variables.Count - 1; i <= loopTo23; i++)
            {
                @var = meta.Variables[i];
                for (int k = 0, loopTo24 = @var.Values.Count - 1; k <= loopTo24; k++)
                {
                    val = @var.Values[k];
                    if (val.Notes is null)
                    {
                        continue;
                    }
                    note = val.Notes.GetMandatoryNotesString("##");
                    if (!string.IsNullOrEmpty(note))
                    {
                        writer.PXWrite(PXKeywords.VALUENOTEX, GetVariableName(@var), val.ValueString, note, lang);
                    }
                }
            }
            // For i As Integer = 0 To meta.Variables.Count - 1
            // var = meta.Variables(i)
            // For k As Integer = 0 To var.Values.Count - 1
            // val = var.Values(k)
            // If val.Notes Is Nothing Then
            // Continue For
            // End If
            // For j As Integer = 0 To val.Notes.Count - 1
            // If val.Notes(j).Mandantory Then
            // writer.PXWrite(PXKeywords.VALUENOTEX, GetVariableName(var), val.Value, val.Notes(j).Text, lang)
            // End If
            // Next
            // Next
            // Next
            // *VALUENOTE
            for (int i = 0, loopTo25 = meta.Variables.Count - 1; i <= loopTo25; i++)
            {
                @var = meta.Variables[i];
                for (int k = 0, loopTo26 = @var.Values.Count - 1; k <= loopTo26; k++)
                {
                    val = @var.Values[k];
                    if (val.Notes is null)
                    {
                        continue;
                    }
                    note = val.Notes.GetNonMandatoryNotesString("##");
                    if (!string.IsNullOrEmpty(note))
                    {
                        writer.PXWrite(PXKeywords.VALUENOTE, GetVariableName(@var), val.ValueString, note, lang);
                    }
                }
            }
            // For i As Integer = 0 To meta.Variables.Count - 1
            // var = meta.Variables(i)
            // For k As Integer = 0 To var.Values.Count - 1
            // val = var.Values(k)
            // If val.Notes Is Nothing Then
            // Continue For
            // End If
            // For j As Integer = 0 To val.Notes.Count - 1
            // If Not val.Notes(j).Mandantory Then
            // writer.PXWrite(PXKeywords.VALUENOTE, GetVariableName(var), val.Value, val.Notes(j).Text, lang)
            // End If
            // Next
            // Next
            // Next
            // *CELLNOTEEX
            SerializeCellNotes(meta, true, lang, writer);
            // *CELLNOTE
            SerializeCellNotes(meta, false, lang, writer);
            // *DATASYMBOL1
            if (!string.IsNullOrEmpty(meta.DataSymbol1))
            {
                if (!((meta.DataSymbol1 ?? "") == PXConstant.DATASYMBOL_1_STRING))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL1, meta.DataSymbol1, lang);
                }
            }
            // *DATASYMBOL2
            if (!string.IsNullOrEmpty(meta.DataSymbol2))
            {
                if (!((meta.DataSymbol2 ?? "") == PXConstant.DATASYMBOL_2_STRING))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL2, meta.DataSymbol2, lang);
                }
            }
            // *DATASYMBOL3
            if (!string.IsNullOrEmpty(meta.DataSymbol3))
            {
                if (!((meta.DataSymbol3 ?? "") == PXConstant.DATASYMBOL_3_STRING))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL3, meta.DataSymbol3, lang);
                }
            }
            // *DATASYMBOL4
            if (!string.IsNullOrEmpty(meta.DataSymbol4))
            {
                if (!((meta.DataSymbol4 ?? "") == PXConstant.DATASYMBOL_4_STRING))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL4, meta.DataSymbol4, lang);
                }
            }
            // *DATASYMBOL5
            if (!string.IsNullOrEmpty(meta.DataSymbol5))
            {
                if (!((meta.DataSymbol5 ?? "") == PXConstant.DATASYMBOL_5_STRING))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL5, meta.DataSymbol5, lang);
                }
            }
            // *DATASYMBOL6
            if (!string.IsNullOrEmpty(meta.DataSymbol6))
            {
                if (!((meta.DataSymbol6 ?? "") == PXConstant.DATASYMBOL_6_STRING))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOL6, meta.DataSymbol6, lang);
                }
            }
            // '*DATASYMBOL7
            // If Not String.IsNullOrEmpty(meta.DataSymbol7) Then
            // If Not meta.DataSymbol7 = PCAxis.Paxiom.PXConstant.DATASYMBOL_7_STRING Then
            // writer.PXWrite(PXKeywords.DATASYMBOL7, meta.DataSymbol7, lang)
            // End If
            // End If
            // *DATASYMBOLSUM
            if (!string.IsNullOrEmpty(meta.DataSymbolSum))
            {
                writer.PXWrite(PXKeywords.DATASYMBOLSUM, meta.DataSymbolSum, lang);
            }
            // *DATASYMBOLNIL
            if (!string.IsNullOrEmpty(meta.DataSymbolNIL))
            {
                if (!((meta.DataSymbolNIL ?? "") == PXConstant.DATASYMBOL_NIL_STRING))
                {
                    writer.PXWrite(PXKeywords.DATASYMBOLNIL, meta.DataSymbolNIL, lang);
                }
            }
            // *DATANOTECELL
            SerializeDataNoteCell(meta, lang, writer);
            // *DATANOTESUM
            if (!string.IsNullOrEmpty(meta.DataNoteSum))
            {
                writer.PXWrite(PXKeywords.DATANOTESUM, meta.DataNoteSum, lang);
            }
            // DEFAULT-GRAPH
            if (meta.DefaultGraph != int.MinValue)
            {
                writer.PXWrite(PXKeywords.DEFAULT_GRAPH, meta.DefaultGraph, lang);
            }
            // DIRECTORY-PATH
            if (!string.IsNullOrEmpty(meta.DirectoryPath))
            {
                writer.PXWrite(PXKeywords.DIRECTORY_PATH, meta.DirectoryPath, lang);
            }
            // *INFO
            if (!string.IsNullOrEmpty(meta.Information))
            {
                writer.PXWrite(PXKeywords.INFO, meta.Information, lang);
            }
            // *LINK
            if (!string.IsNullOrEmpty(meta.Link))
            {
                writer.PXWrite(PXKeywords.LINK, meta.Link, lang);
            }
            // *SURVEY
            if (!string.IsNullOrEmpty(meta.Survey))
            {
                writer.PXWrite(PXKeywords.SURVEY, meta.Survey, lang);
            }
            // *VARIABLE-TYPE
            for (int i = 0, loopTo27 = meta.Variables.Count - 1; i <= loopTo27; i++)
            {
                string @type;
                type = meta.Variables[i].VariableType;
                if (!string.IsNullOrEmpty(type))
                {
                    // writer.PXWrite(PXKeywords.VARIABLE_TYPE, GetVariableName(meta.Variables(i)), meta.UpdateFrequency, lang)
                    writer.PXWrite(PXKeywords.VARIABLE_TYPE, GetVariableName(meta.Variables[i]), type, lang);
                }
            }
            // ATTRIBUTE-TEXT
            if (meta.Attributes.Names is not null)
            {
                if (meta.Attributes.Names.Count > 0)
                {
                    writer.BeginPXLine(PXKeywords.ATTRIBUTE_TEXT, lang);

                    for (int i = 0, loopTo28 = meta.Attributes.Names.Count - 2; i <= loopTo28; i++)
                    {
                        writer.WriteValue(meta.Attributes.Names[i]);
                        writer.WriteNextValue(meta.Attributes.Names[i + 1].Length);
                    }
                    writer.WriteValue(meta.Attributes.Names[meta.Attributes.Names.Count - 1]);
                    writer.EndPXLine();
                }
            }

        }

        private static void SerializeCellNotes(PXMeta meta, bool mandantory, string language, System.IO.StreamWriter writer)
        {
            CellNote n;

            VariableValuePair vvp;
            for (int i = 0, loopTo = meta.CellNotes.Count - 1; i <= loopTo; i++)
            {
                n = meta.CellNotes[i];
                if (n.Mandatory == mandantory)
                {

                    if (mandantory)
                    {
                        writer.Write(PXKeywords.CELLNOTEX);
                    }
                    else
                    {
                        writer.Write(PXKeywords.CELLNOTE);
                    }
                    if (language is not null)
                    {
                        writer.Write("[");
                        writer.Write(language);
                        writer.Write("]");
                    }

                    writer.Write("(");
                    for (int j = 0, loopTo1 = meta.Stub.Count - 1; j <= loopTo1; j++)
                    {
                        writer.Write("\"");
                        // Checks if there is a constraint for the variable
                        vvp = n.Conditions.FindByVariableCode(meta.Stub[j].Code);
                        if (vvp is null)
                        {
                            writer.Write("*"); // If no constraint for the variable
                        }
                        else
                        {
                            writer.Write(meta.Stub[j].Values.GetByCode(vvp.ValueCode).ValueString);
                        }
                        writer.Write("\"");
                        if (meta.Heading.Count > 0)
                        {
                            writer.Write(",");
                        }
                    }
                    for (int j = 0, loopTo2 = meta.Heading.Count - 1; j <= loopTo2; j++)
                    {
                        writer.Write("\"");
                        // Checks if there is a constraint for the variable
                        vvp = n.Conditions.FindByVariableCode(meta.Heading[j].Code);
                        if (vvp is null)
                        {
                            writer.Write("*"); // If no constraint for the variable
                        }
                        else
                        {
                            writer.Write(meta.Heading[j].Values.GetByCode(vvp.ValueCode).ValueString);
                        }
                        writer.Write("\"");
                        if (j != meta.Heading.Count - 1)
                        {
                            writer.Write(",");
                        }
                    }
                    writer.Write(")=");
                    writer.Write(SerializeCellNoteText(n.Text));
                    writer.WriteLine("\";");

                }
            }
        }

        /// <summary>
        /// Serialize the cellnote(x) text
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        private static string SerializeCellNoteText(string text)
        {
            string[] separator = new[] { Constants.vbCrLf };
            string[] arr = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            var sb = new System.Text.StringBuilder();
            int i = 0;

            sb.Append(Constants.vbCrLf);

            foreach (string part in arr)
            {
                sb.Append("\"");
                sb.Append(SplitLongCellnote(part));
                if (i < arr.Length - 1)
                {
                    sb.Append("#\"");
                    sb.Append(Constants.vbCrLf);
                }
                i = i + 1;
            }

            return sb.ToString();
        }

        /// <summary>
        /// Split cellnote to rows of 256 characters (start " and end " characters included)
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        private static string SplitLongCellnote(string text)
        {

            if (text.Length > 254)
            {
                var sb = new System.Text.StringBuilder();
                int index = 0;

                while (index < text.Length)
                {
                    if (index > 0)
                    {
                        sb.Append("\"");
                    }
                    if (text.Length >= index + 254)
                    {
                        sb.Append(text.Substring(index, 254));
                        sb.Append("\"");
                        sb.Append(Constants.vbCrLf);
                    }
                    else
                    {
                        sb.Append(text.Substring(index));
                    }
                    index = index + 254;
                }

                return sb.ToString();
            }
            else
            {
                return text;
            }
        }

        /// <summary>
        /// Write attributes at cell level to the stream
        /// </summary>
        /// <param name="meta">PXMeta object</param>
        /// <param name="writer">Stream writer</param>
        /// <remarks></remarks>
        private static void SerializeCellAttributes(PXMeta meta, System.IO.StreamWriter writer)
        {
            bool first;
            Variable @var;
            ValueType val;
            bool fictionalCodes;
            foreach (KeyValuePair<VariableValuePairs, string[]> kvp in meta.Attributes.CellAttributes)
            {
                first = true;
                writer.Write(PXKeywords.ATTRIBUTES);
                writer.Write("(");
                foreach (VariableValuePair vvp in kvp.Key)
                {
                    fictionalCodes = false;
                    @var = meta.Variables.GetByCode(vvp.VariableCode);

                    if (!first)
                    {
                        writer.Write(",");
                    }
                    writer.Write("\"");
                    if (@var.Values.IsCodesFictional)
                    {
                        val = @var.Values.GetByCode(vvp.ValueCode);
                        writer.Write(val.Text);
                    }
                    else
                    {
                        writer.Write(vvp.ValueCode);
                    }
                    writer.Write("\"");
                    first = false;
                }
                writer.Write(")=");
                first = true;
                foreach (string attr in kvp.Value)
                {
                    if (!first)
                    {
                        writer.Write(",");
                    }
                    writer.Write("\"");
                    writer.Write(attr);
                    writer.Write("\"");
                    first = false;
                }
                writer.WriteLine(";");
            }

        }

        private static void SerializeDataNoteCell(PXMeta meta, string language, System.IO.StreamWriter writer)
        {
            DataNoteCell n;

            VariableValuePair vvp;
            for (int i = 0, loopTo = meta.DataNoteCells.Count - 1; i <= loopTo; i++)
            {
                n = meta.DataNoteCells[i];

                writer.Write(PXKeywords.DATANOTECELL);

                if (language is not null)
                {
                    writer.Write("[");
                    writer.Write(language);
                    writer.Write("]");
                }

                writer.Write("(");
                for (int j = 0, loopTo1 = meta.Stub.Count - 1; j <= loopTo1; j++)
                {
                    writer.Write("\"");
                    // Checks if there is a constraint for the variable
                    vvp = n.Conditions.FindByVariableCode(meta.Stub[j].Code);
                    if (vvp is null)
                    {
                        writer.Write("*"); // If no constraint for the variable
                    }
                    else if (meta.Stub[j].Values.ValuesHaveCodes) // If codes exist use them otherview use value
                    {
                        writer.Write(meta.Stub[j].Values.GetByCode(vvp.ValueCode).Code);
                    }
                    else
                    {
                        writer.Write(meta.Stub[j].Values.GetByCode(vvp.ValueCode).ValueString);
                    }
                    writer.Write("\"");
                    if (meta.Heading.Count > 0)
                    {
                        writer.Write(",");
                    }
                }
                for (int j = 0, loopTo2 = meta.Heading.Count - 1; j <= loopTo2; j++)
                {
                    writer.Write("\"");
                    // Checks if there is a constraint for the variable
                    vvp = n.Conditions.FindByVariableCode(meta.Heading[j].Code);
                    if (vvp is null)
                    {
                        writer.Write("*"); // If no constraint for the variable
                    }
                    else if (meta.Heading[j].Values.ValuesHaveCodes) // If codes exist use them otherview use value
                    {
                        writer.Write(meta.Heading[j].Values.GetByCode(vvp.ValueCode).Code);
                    }
                    else
                    {
                        writer.Write(meta.Heading[j].Values.GetByCode(vvp.ValueCode).ValueString);
                    }
                    writer.Write("\"");
                    if (j != meta.Heading.Count - 1)
                    {
                        writer.Write(",");
                    }
                }
                writer.Write(")=\"");
                writer.Write(n.Text);
                writer.WriteLine("\";");
            }

        }

        private int GetNumberOfDecimals(PXMeta meta)
        {
            int dec = 0;

            dec = Math.Max(meta.Decimals, dec);

            Variable @var;
            ValueType val;
            for (int i = 0, loopTo = meta.Variables.Count - 1; i <= loopTo; i++)
            {
                @var = meta.Variables[i];
                for (int j = 0, loopTo1 = @var.Values.Count - 1; j <= loopTo1; j++)
                {
                    val = @var.Values[j];
                    dec = Math.Max(val.Precision, dec);
                }
            }

            return dec;
        }

        /// <summary>
        /// Returns the name of the variable. 
        /// </summary>
        /// <param name="variable">The variable to get the name for</param>
        /// <returns>The name of the variable. If the variable is a sortvariable $$SORT is returned.</returns>
        /// <remarks></remarks>
        private string GetVariableName(Variable variable)
        {
            if (variable.SortVariable)
            {
                return PXConstant.SORTVARIABLE;
            }
            else
            {
                return variable.Name;
            }
        }

    }


    public class PXFileWriter : System.IO.StreamWriter
    {

        #region Constructors

        public PXFileWriter(System.IO.Stream stream) : base(stream)
        {
        }

        public PXFileWriter(string path) : base(path)
        {
        }

        public PXFileWriter(string path, bool append) : base(path, append)
        {
        }

        public PXFileWriter(System.IO.Stream stream, System.Text.Encoding encoding) : base(stream, encoding)
        {
        }

        public PXFileWriter(System.IO.Stream stream, System.Text.Encoding encoding, int bufferSize) : base(stream, encoding, bufferSize)
        {
        }

        public PXFileWriter(string path, bool append, System.Text.Encoding encoding) : base(path, append, encoding)
        {
        }

        public PXFileWriter(string path, bool append, System.Text.Encoding encoding, int bufferSize) : base(path, append, encoding, bufferSize)
        {
        }

        #endregion

        // KEYWORD[LANGUAGE]="VALUE";
        public void PXWrite(string keyword, string value, string language)
        {
            PXWrite(keyword, value, language, true);
        }

        // KEYWORD[LANGUAGE](SUBKEY)="VALUE";
        public void PXWrite(string keyword, string subkey, string value, string language)
        {
            PXWrite(keyword, subkey, value, language, true);
        }

        // KEYWORD[LANGUAGE](SUBKEY, SUBKEY2)="VALUE";
        public void PXWrite(string keyword, string subkey, string subkey2, string value, string language)
        {
            PXWrite(keyword, subkey, subkey2, value, language, true);
        }

        // KEYWORD[LANGUAGE]="VALUE";
        public void PXWrite(string keyword, string value, string language, bool useQuote)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }

            Write("=");
            WriteValue(value, useQuote);
            WriteLine(";");
            _curentLineSize = 0;
        }

        // KEYWORD[LANGUAGE](SUBKEY)="VALUE";
        public void PXWrite(string keyword, string subkey, string value, string language, bool useQuote)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }
            Write("(\"");
            Write(subkey);
            Write("\")=");
            WriteValue(value, useQuote);
            WriteLine(";");
            _curentLineSize = 0;
        }

        // KEYWORD[LANGUAGE](SUBKEY, SUBKEY2)="VALUE";
        public void PXWrite(string keyword, string subkey, string subkey2, string value, string language, bool useQuote)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }

            Write("(\"");
            Write(subkey);
            Write("\",\"");
            Write(subkey2);
            Write("\")=");
            WriteValue(value, useQuote);
            WriteLine(";");
            _curentLineSize = 0;
        }

        // KEYWORD[LANGUAGE]="VALUE";
        public void PXWrite(string keyword, int value, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }

            Write("=");
            Write(value);
            WriteLine(";");
            _curentLineSize = 0;
        }

        // KEYWORD[LANGUAGE](SUBKEY)="VALUE";
        public void PXWrite(string keyword, string subkey, int value, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }
            Write("(\"");
            Write(subkey);
            Write("\")=");
            Write(value);
            WriteLine(";");
            _curentLineSize = 0;
        }

        // KEYWORD[LANGUAGE](SUBKEY, SUBKEY2)="VALUE";
        public void PXWrite(string keyword, string subkey, string subkey2, int value, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }

            Write("(\"");
            Write(subkey);
            Write("\",\"");
            Write(subkey2);
            Write("\")=");
            Write(value);
            WriteLine(";");
            _curentLineSize = 0;
        }

        // KEYWORD[LANGUAGE]="VALUE";
        public void PXWrite(string keyword, bool value, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }

            if (value)
            {
                WriteLine("=YES;");
            }
            else
            {
                WriteLine("=NO;");
            }
            _curentLineSize = 0;
        }

        // KEYWORD[LANGUAGE](SUBKEY)="VALUE";
        public void PXWrite(string keyword, string subkey, bool value, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }
            Write("(\"");
            Write(subkey);
            if (value)
            {
                WriteLine("\")=YES;");
            }
            else
            {
                WriteLine("\")=NO;");
            }
            _curentLineSize = 0;
        }

        // KEYWORD[LANGUAGE](SUBKEY, SUBKEY2)="VALUE";
        public void PXWrite(string keyword, string subkey, string subkey2, bool value, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }

            Write("(\"");
            Write(subkey);
            Write("\",\"");
            Write(subkey2);
            if (value)
            {
                Write("\")=YES;");
            }
            else
            {
                Write("\")=NO;");
            }
            _curentLineSize = 0;
        }

        private int _lineSize = 256;
        private int _curentLineSize = 0;

        public void BeginPXLine(string keyword, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }

            Write("=");
            _curentLineSize = 0;

        }

        public void BeginPXLine(string keyword, string subkey, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }
            Write("(\"");
            Write(subkey);
            Write("\")=");
            _curentLineSize = 0;

        }

        public void BeginPXLine(string keyword, string subkey, string subkey2, string language)
        {
            Write(keyword);

            if (!string.IsNullOrEmpty(language))
            {
                Write("[");
                Write(language);
                Write("]");
            }

            Write("(\"");
            Write(subkey);
            Write("\",\"");
            Write(subkey2);
            Write("\")=");
            _curentLineSize = 0;
        }

        public void WriteValue(string value)
        {
            WriteValue(value, true);
        }

        public void WriteValue(string value, bool useQuote)
        {
            string val;
            if (value.IndexOf(ControlChars.NewLine) > -1)
            {
                val = value.Replace(ControlChars.NewLine, "#");
            }
            else
            {
                val = value;
            }


            while (val.Length + _curentLineSize + 2 > _lineSize)
            {
                if (useQuote)
                {
                    Write("\"");
                }

                _curentLineSize += 1;

                int cIndex = _lineSize - (_curentLineSize + 1);
                Write(val.Substring(0, cIndex));
                val = val.Substring(cIndex);
                if (useQuote)
                {
                    WriteLine("\"");
                }
                _curentLineSize = 0;
            }

            if (useQuote)
            {
                Write("\"");
            }

            Write(val);

            if (useQuote)
            {
                Write("\"");
            }

            _curentLineSize += val.Length + 2;


        }

        public void WriteNextValue(int size)
        {
            if (_curentLineSize + size + 3 > _lineSize) // + 3 is for the " " characters and the comma
            {
                WriteLine(",");
                _curentLineSize = 0;
            }
            else
            {
                Write(",");
                _curentLineSize += 1;
            }
        }

        public void EndPXLine()
        {
            WriteLine(";");
            _curentLineSize = 0;
        }

    }

}