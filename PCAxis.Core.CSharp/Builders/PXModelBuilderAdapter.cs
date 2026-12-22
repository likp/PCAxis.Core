using System;
using System.Collections.Generic;
using PCAxis.Paxiom.Extensions;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Adapter class for IPXModelAdapeter making it simpler to implement a model builder
    /// </summary>
    /// <remarks></remarks>
    public abstract class PXModelBuilderAdapter : IPXModelBuilder
    {


        private static log4net.ILog Logger = log4net.LogManager.GetLogger(typeof(PXModelBuilderAdapter));

        #region Private members

        protected string m_path;
        protected IPXModelParser m_parser;
        protected string m_selectedLanguage = null;
        protected bool m_readAllLanguages;
        protected string m_preferredLanguage;
        protected ModelBuilderStateType m_builderState = ModelBuilderStateType.Created;

        #endregion

        #region IPXModelBuilder implementation

        /// <summary>
        /// The model which is created by the builder
        /// </summary>
        /// <remarks>this could be modiefied and recreated during diffrent phases of the builder</remarks>
        protected PXModel m_model = new PXModel();

        /// <summary>
        /// The model which is created by the builder
        /// </summary>
        /// <value>The model which is created by the builder</value>
        /// <returns>The model which is created by the builder</returns>
        /// <remarks>The model object will contain diffrent amount of information during the diffrent phases of the build</remarks>
        public PXModel Model
        {
            get
            {
                return m_model;
            }
        }

        private bool _DoNotApplyCurrentValueSet = false;

        public bool DoNotApplyCurrentValueSet
        {
            get
            {
                return _DoNotApplyCurrentValueSet;
            }
            set
            {
                _DoNotApplyCurrentValueSet = value;
            }
        }

        /// <summary>
        /// Path to the table of the builder model
        /// </summary>
        /// <value>Path to the table of the builder model</value>
        /// <returns>Path to the table of the builder model</returns>
        /// <remarks></remarks>
        public string Path
        {
            get
            {
                if (string.IsNullOrEmpty(m_path))
                {
                    return "";
                }
                else
                {
                    return m_path;
                }
            }
        }

        /// <summary>
        /// Sets the path of the data cube. Implementors must override this method
        /// </summary>
        /// <param name="path">the identification/url necessary so that the builder 
        /// should be able to find the right data source</param>
        /// <remarks>The path may vary between diffrent builder implementations 
        /// because these often requier diffrent information</remarks>
        public virtual void SetPath(string path)
        {

        }

        /// <summary>
        /// Builds the model according to the specified selection. 
        /// Implementors must overrides this method
        /// </summary>
        /// <param name="selection">The selection of values that should be in the 
        /// resulting model after the build</param>
        /// <remarks></remarks>
        public abstract bool BuildForPresentation(Selection[] selection);


        // TODO: Petros Prio A _Preferred Language
        /// <summary>
        /// Reads in necessary metadata so that the user can do a selection.
        /// </summary>
        /// <remarks>This implemntation adds codes to the values if they where not 
        /// suplied by the builder</remarks>
        public virtual bool BuildForSelection()
        {
            BeginBuildForSelection();

            m_parser.ParseMeta(SetMeta, ""); // _PreferredLanguage)

            if (Errors.Count > 0)
            {
                Logger.WarnFormat("Error in file {0}, Error type = {1}", m_path, this.GetLocalizedString(Errors[0].Code));
                EndBuildForSelection();
                return false;
            }

            // TITLE or DESCRIPTION must exist
            {
                var withBlock = Model.Meta;
                if (string.IsNullOrEmpty(withBlock.Title) & string.IsNullOrEmpty(withBlock.Description))
                {
                    withBlock.CreateTitle();
                    if (string.IsNullOrEmpty(withBlock.Title))
                    {
                        Errors.Add(new BuilderMessage(ErrorCodes.TITLE_OR_DESCRIPTION_MISSING));
                    }
                }
            }

            CheckMeta();

            // Adds fictional codes for all values if codes is missing.
            for (int i = 0, loopTo = Model.Meta.Variables.Count - 1; i <= loopTo; i++)
            {
                if (!Model.Meta.Variables[i].Values.ValuesHaveCodes)
                {
                    Model.Meta.Variables[i].Values.SetFictionalCodes();
                }
            }

            EndBuildForSelection();

            if (Errors.Count > 0)
            {
                Logger.WarnFormat("Fatal error in file {0}", m_path);
                return false;
            }


            return true;

        }

        /// <summary>
        /// Performs basic checks that Meta is ok. 
        /// For fatal errors, errors are added to the builder.
        /// For non-fatal errors, warnings are added to the builder.
        /// </summary>
        /// <remarks></remarks>
        private void CheckMeta()
        {

            {
                var withBlock = Model.Meta;
                // At least one variable must exist
                if (m_model.Meta.Variables.Count == 0)
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.STUB_AND_HEADING_MISSING));
                }

                // Every variable must have at least one value
                foreach (Variable variable in withBlock.Variables)
                {
                    if (variable.Values.Count == 0)
                    {
                        Errors.Add(new BuilderMessage(ErrorCodes.VALUES));
                    }
                }

                // Check mandatory keywords...

                // TITLE + DESCRIPTION
                if (string.IsNullOrEmpty(withBlock.Title) && string.IsNullOrEmpty(withBlock.Description))
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.TITLE_OR_DESCRIPTION_MISSING));
                }

                // MATRIX
                if (string.IsNullOrEmpty(withBlock.Matrix))
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.MATRIX_MISSING));
                }

                // SUBJECT-AREA
                if (withBlock.SubjectArea is null) // "" is a valid value for SUBJECT_AREA
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.SUBJECT_AREA_MISSING));
                }

                // SUBJECT-CODE
                if (string.IsNullOrEmpty(withBlock.SubjectCode))
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.SUBJECT_CODE_MISSING));
                }

                // CONTENTS
                if (string.IsNullOrEmpty(withBlock.Contents))
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.CONTENTS_MISSING));
                }

                // DECIMALS
                if (withBlock.Decimals.Equals(-1))
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.DECIMALS_MISSING));
                }

                // UNITS
                if (withBlock.ContentInfo is null)
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.UNITS_MISSING));
                }
                else if (!withBlock.ContentInfo.CheckUnits())
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.UNITS_MISSING));
                }

                // Additional checks...

                // Cannot have DESCRIPTIONDEFAULT if there is no DESCRIPTION
                if (withBlock.DescriptionDefault & string.IsNullOrEmpty(withBlock.Description))
                {
                    withBlock.DescriptionDefault = false;
                    Warnings.Add(new BuilderMessage(ErrorCodes.DESCRIPTIONDEFAULT));
                }
            }

        }

        /// <summary>
        /// This methods is called before the parser ReadMeta methods is called.
        /// Implementors can override this method if they want to do something before 
        /// ReadMeta is called
        /// </summary>
        /// <remarks></remarks>
        protected virtual void BeginBuildForSelection()
        {
            m_builderState = ModelBuilderStateType.BuildingForSelection;
            Logger.Debug("Start BuildForSelection at " + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss.fff"));
        }

        /// <summary>
        /// This methods is called after the parser ReadMeta methods is called.
        /// Implementors can override this method if they want to do something after 
        /// ReadMeta is called
        /// </summary>
        /// <remarks></remarks>
        protected virtual void EndBuildForSelection()
        {
            if (!string.IsNullOrEmpty(m_preferredLanguage))
            {
                if (Model.Meta.HasLanguage(m_preferredLanguage))
                {
                    Model.Meta.SetLanguage(m_preferredLanguage);
                }
            }
            m_builderState = ModelBuilderStateType.BuildForSelection;
            Logger.Debug("End BuildForSelection at " + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss.fff"));
        }

        #endregion


        #region Build Meta


        /// <summary>
        /// Callback function passed to the parser
        /// </summary>
        /// <param name="keyword">The keyword</param>
        /// <param name="language">The language selector should be Nothing/null for the default language</param>
        /// <param name="subkey">The subkey. Should be Nothing/null if no subkey is present</param>
        /// <param name="values">The values for the specified key</param>
        /// <returns>True if keyword was succesfully added otherwise False.</returns>
        /// <remarks></remarks>
        private bool SetMeta(string keyword, string language, string subkey, System.Collections.Specialized.StringCollection values)
        {

            // Changes the language if 
            if ((language ?? "") != (m_selectedLanguage ?? ""))
            {
                m_selectedLanguage = language;
                if (!m_model.Meta.HasLanguage(language))
                {
                    return false;
                }
                m_model.Meta.SetLanguage(language);
            }
            bool isDefaultLanguage = language is null;
            SetMeta(keyword, subkey, values, m_model.Meta, isDefaultLanguage);

            if (Errors.Count > 0)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Creates the right data structures i the meta part of the model by using
        /// the parameters supplied
        /// </summary>
        /// <param name="keyword">The keyword where often the same keyword that also 
        /// exisit in the PX file format</param>
        /// <param name="subkey">this is often the name of the variable</param>
        /// <param name="values">the values that should be set for the given keyword</param>
        /// <param name="meta">the PXMeta object to modify</param>
        /// <param name="isDefaultLanguage"></param>
        /// <remarks></remarks>
        protected internal virtual void SetMeta(string keyword, string subkey, System.Collections.Specialized.StringCollection values, PXMeta meta, bool isDefaultLanguage)
        {

            // Covert double qoutation marks to single qoutation marks.
            // We do this because double qoutation marks are not allowed in values for PX file keywords.
            for (int index = 0, loopTo = values.Count - 1; index <= loopTo; index++)
            {
                if (values[index] is not null && values[index].Contains("\""))
                {
                    values[index] = values[index].Replace("\"", "'");
                }
            }

            // TODO Check some of the keywords
            // They should only be set if it is the default language.
            if (Logger.IsDebugEnabled)
            {
                Logger.Debug(string.Format("KEYWORD={0}, SUBKEY={1}", keyword, subkey));
            }
            switch (keyword ?? "")
            {
                case PXKeywords.HEADING:
                    CreateHeadingVariables(values, meta);
                    break;
                case PXKeywords.STUB:
                    CreateStubVariables(values, meta, isDefaultLanguage);
                    break;
                case PXKeywords.VALUES:
                    CreateValues(subkey, values, meta);
                    break;
                case PXKeywords.CODES:
                    SetValueCodes(subkey, values, meta);
                    break;
                case PXKeywords.DOMAIN:
                    SetDomain(subkey, values[0], meta);
                    break;
                case PXKeywords.MAP:
                    SetMap(subkey, values[0], meta);
                    break;
                case PXKeywords.ELIMINATION:
                    SetElimination(subkey, values[0], meta);
                    break;
                case PXKeywords.CHARSET:
                    meta.Charset = values[0];
                    break;
                case PXKeywords.AXIS_VERSION:
                    meta.AxisVersion = values[0];
                    break;
                case PXKeywords.COPYRIGHT:
                    bool localGetBoolean() { bool argresult = meta.Copyright; var ret = GetBoolean(values[0], ref argresult); meta.Copyright = argresult; return ret; }

                    if (!localGetBoolean())
                    {
                        // Optional keyword - Add warning
                        Warnings.Add(new BuilderMessage(ErrorCodes.COPYRIGHT_IS_WRONG));
                    }

                    break;
                case PXKeywords.CREATION_DATE:
                    meta.CreationDate = values[0];
                    break;
                case PXKeywords.SUBJECT_AREA:
                    if (values[0] is not null) // "" is a valid value for SUBJECT_AREA 
                    {
                        meta.SubjectArea = values[0];
                    }
                    else
                    {
                        // Mandatory keyword - Add error
                        Errors.Add(new BuilderMessage(ErrorCodes.SUBJECT_AREA_MISSING));
                    }

                    break;
                case PXKeywords.SUBJECT_CODE:
                    if (!string.IsNullOrEmpty(values[0]))
                    {
                        meta.SubjectCode = values[0];
                    }
                    else
                    {
                        // Mandatory keyword - Add error
                        Errors.Add(new BuilderMessage(ErrorCodes.SUBJECT_CODE_MISSING));
                    }

                    break;
                case PXKeywords.MATRIX:
                    if (!string.IsNullOrEmpty(values[0]))
                    {
                        meta.Matrix = values[0];
                    }
                    else
                    {
                        // Mandatory keyword - Add error
                        Errors.Add(new BuilderMessage(ErrorCodes.MATRIX_MISSING));
                    }

                    break;
                case PXKeywords.DESCRIPTION:
                    meta.Description = values[0];
                    break;
                case PXKeywords.DESCRIPTIONDEFAULT:
                    bool localGetBoolean1() { bool argresult1 = meta.DescriptionDefault; var ret = GetBoolean(values[0], ref argresult1); meta.DescriptionDefault = argresult1; return ret; }

                    if (!localGetBoolean1())
                    {
                        // Optional keyword - Add warning
                        Warnings.Add(new BuilderMessage(ErrorCodes.DESCRIPTIONDEFAULT));
                    }

                    break;
                case PXKeywords.TITLE:
                    meta.Title = values[0];
                    break;
                case PXKeywords.CONTENTS:
                    if (!string.IsNullOrEmpty(values[0]))
                    {
                        meta.Contents = values[0];
                    }
                    else
                    {
                        // Mandatory keyword - Add error
                        Errors.Add(new BuilderMessage(ErrorCodes.CONTENTS_MISSING));
                    }

                    break;
                case PXKeywords.UNITS:
                    if (values[0] is not null)
                    {
                        CreateContentInfo(subkey, keyword, values[0], meta);
                    }
                    else
                    {
                        // Mandatory keyword - Add error
                        Errors.Add(new BuilderMessage(ErrorCodes.UNITS_MISSING));
                    }

                    break;
                case PXKeywords.DECIMALS:
                    bool localTryParse() { int argresult2 = meta.Decimals; var ret = int.TryParse(values[0], out argresult2); meta.Decimals = argresult2; return ret; }

                    if (!localTryParse())
                    {
                        // Mandatory keyword - Add error
                        Errors.Add(new BuilderMessage(ErrorCodes.DECIMALS_MISSING));
                    }

                    break;
                case PXKeywords.SHOWDECIMALS:
                    {
                        int decimals;

                        if (!int.TryParse(values[0], out decimals))
                        {
                            // Optional keyword - Add warning
                            Warnings.Add(new BuilderMessage(ErrorCodes.SHOWDECIMALS));
                        }
                        else if (decimals < 0 | decimals > 6)
                        {
                            Warnings.Add(new BuilderMessage(ErrorCodes.SHOWDECIMALS));
                        }
                        else if (meta.Decimals < decimals)
                        {
                            // SHOWDECIMALS cannot be bigger than DECIMALS
                            Warnings.Add(new BuilderMessage(ErrorCodes.SHOWDECIMALS));
                        }
                        else
                        {
                            meta.ShowDecimals = decimals;
                        }

                        break;
                    }
                case PXKeywords.SOURCE:
                    meta.Source = values[0];
                    break;
                case PXKeywords.DATABASE:
                    meta.Database = values[0];
                    break;
                case PXKeywords.DOUBLECOLUMN:
                    SetDoubleColumn(subkey, values[0], meta);
                    break;
                case PXKeywords.AUTOPEN:
                    bool localGetBoolean2() { bool argresult3 = meta.AutoOpen; var ret = GetBoolean(values[0], ref argresult3); meta.AutoOpen = argresult3; return ret; }

                    if (!localGetBoolean2())
                    {
                        // Optional keyword - Add warning
                        Warnings.Add(new BuilderMessage(ErrorCodes.AUTOPEN));
                    }

                    break;
                case PXKeywords.INFOFILE:
                    meta.InfoFile = values[0];
                    break;
                case PXKeywords.FIRST_PUBLISHED:
                    meta.FirstPublished = values[0];
                    break;
                case PXKeywords.BASEPERIOD:
                case PXKeywords.CFPRICES:
                case PXKeywords.CONTACT:
                case PXKeywords.LAST_UPDATED:
                case PXKeywords.REFPERIOD:
                case PXKeywords.SEASADJ:
                case PXKeywords.DAYADJ:
                case PXKeywords.STOCKFA:
                case var @case when @case == PXKeywords.UNITS:
                case PXKeywords.REFRENCE_ID:
                case PXKeywords.CNMM_ALTERNATIVE_CONTENTS_TEXT:
                    CreateContentInfo(subkey, keyword, values[0], meta);
                    break;
                case PXKeywords.DATANOTE:
                    SetDatanote(subkey, values[0], meta);
                    break;
                case PXKeywords.META_ID:
                    SetMetaId(subkey, values[0], meta);
                    break;
                case PXKeywords.NOTE:
                    foreach (string footnote in HandleFootnotes(values[0]))
                        CreateNote(subkey, footnote, false, meta);
                    break;
                case PXKeywords.NOTEX:
                    foreach (string footnote in HandleFootnotes(values[0]))
                        CreateNote(subkey, footnote, true, meta);
                    break;
                case PXKeywords.VALUENOTE:
                    foreach (string footnote in HandleFootnotes(values[0]))
                        CreateValueNote(subkey, footnote, false, meta);
                    break;
                case PXKeywords.VALUENOTEX:
                    foreach (string footnote in HandleFootnotes(values[0]))
                        CreateValueNote(subkey, footnote, true, meta);
                    break;
                case PXKeywords.CELLNOTE:
                    foreach (string footnote in HandleFootnotes(values[0]))
                        SetCellNote(subkey, footnote, false, meta);
                    break;
                case PXKeywords.CELLNOTEX:
                    foreach (string footnote in HandleFootnotes(values[0]))
                        SetCellNote(subkey, footnote, true, meta);
                    break;
                case PXKeywords.CONTVARIABLE:
                    SetContentVariable(values[0], meta);
                    break;
                case PXKeywords.PRECISION:
                    SetPrecision(subkey, values[0], meta);
                    break;
                case PXKeywords.KEYS:
                    SetKeys(subkey, values[0], meta);
                    break;
                case PXKeywords.TIMEVAL:
                    if (isDefaultLanguage)
                    {
                        SetTimeValue(subkey, values, meta);
                    }
                    CreateTimeValues(subkey, values, meta);
                    break;
                case PXKeywords.DATASYMBOL1:
                    meta.DataSymbol1 = values[0];
                    break;
                case PXKeywords.DATASYMBOL2:
                    meta.DataSymbol2 = values[0];
                    break;
                case PXKeywords.DATASYMBOL3:
                    meta.DataSymbol3 = values[0];
                    break;
                case PXKeywords.DATASYMBOL4:
                    meta.DataSymbol4 = values[0];
                    break;
                case PXKeywords.DATASYMBOL5:
                    meta.DataSymbol5 = values[0];
                    break;
                case PXKeywords.DATASYMBOL6:
                    meta.DataSymbol6 = values[0];
                    break;
                // Case PXKeywords.DATASYMBOL7
                // meta.DataSymbol7 = values(0)
                case PXKeywords.DATASYMBOLNIL:
                    meta.DataSymbolNIL = values[0];
                    break;
                case PXKeywords.DATASYMBOLSUM:
                    meta.DataSymbolSum = values[0];
                    break;
                case PXKeywords.UPDATE_FREQUENCY:
                    meta.UpdateFrequency = values[0];
                    break;
                case PXKeywords.NEXT_UPDATE:
                    meta.NextUpdate = values[0];
                    break;
                case PXKeywords.PX_SERVER:
                    meta.PXServer = values[0];
                    break;
                case PXKeywords.DIRECTORY_PATH:
                    meta.DirectoryPath = values[0];
                    break;
                case PXKeywords.INFO:
                    meta.Information = values[0];
                    break;
                case PXKeywords.LINK:
                    meta.Link = values[0];
                    break;
                case PXKeywords.SURVEY:
                    meta.Survey = values[0];
                    break;
                case PXKeywords.TABLEID:
                    meta.TableID = values[0];
                    break;
                case PXKeywords.DEFAULT_GRAPH:
                    {
                        int graph;
                        if (int.TryParse(values[0], out graph))
                        {
                            meta.DefaultGraph = graph;
                        }

                        break;
                    }
                case PXKeywords.PRESTEXT:
                    SetPresentationText(subkey, values[0], meta);
                    break;
                case PXKeywords.VARIABLE_TYPE:
                    SetVariableType(subkey, values[0], meta);
                    break;
                case PXKeywords.DATANOTESUM:
                    meta.DataNoteSum = values[0];
                    break;
                case PXKeywords.LANGUAGE:
                    meta.Language = values[0];
                    break;
                case PXKeywords.AGGREGALLOWED:
                    bool localGetBoolean3() { bool argresult4 = meta.AggregAllowed; var ret = GetBoolean(values[0], ref argresult4); meta.AggregAllowed = argresult4; return ret; }

                    if (!localGetBoolean3())
                    {
                        // Optional keyword - Add warning
                        Warnings.Add(new BuilderMessage(ErrorCodes.AGGREGALLOWED));
                    }

                    break;
                case PXKeywords.PARTITIONED:
                    SetPartitioned(subkey, values, meta, isDefaultLanguage);
                    break;
                case PXKeywords.CONFIDENTIAL:
                    bool localTryParse1() { int argresult5 = meta.Confidential; var ret = int.TryParse(values[0], out argresult5); meta.Confidential = argresult5; return ret; }

                    if (!localTryParse1())
                    {
                        meta.Confidential = 0;
                    }

                    break;
                case PXKeywords.LANGUAGES:
                    {
                        var langs = new string[values.Count];
                        values.CopyTo(langs, 0);
                        meta.AddLanguages(langs);
                        break;
                    }
                case PXKeywords.HIERARCHYLEVELSOPEN:
                    SetHierarchyLevelOpen(subkey, values[0], meta, isDefaultLanguage);
                    break;
                case PXKeywords.HIERARCHIES:
                    SetHierarchy(subkey, values, meta, isDefaultLanguage);
                    break;
                case PXKeywords.HIERARCHYNAMES:
                    SetHierarchyNames(subkey, values, meta);
                    break;
                case PXKeywords.HIERARCHYLEVELS:
                    SetHierarchyLevels(subkey, values[0], meta, isDefaultLanguage);
                    break;
                case PXKeywords.DATANOTECELL:
                    SetDataNoteCell(subkey, values[0], meta);
                    break;
                case PXKeywords.VARIABLE_CODE:
                    SetVariableCode(subkey, values[0], meta);
                    break;
                case PXKeywords.CODEPAGE:
                    meta.CodePage = values[0];
                    break;
                case PXKeywords.VALUESET_ID:
                    CreateValueSets(values, subkey, meta);
                    break;
                case PXKeywords.VALUESET_NAME:
                    SetValueSetNames(values, subkey, meta);
                    break;
                case PXKeywords.ROUNDING:
                    SetRounding(values[0], meta);
                    break;
                case PXKeywords.SYNONYMS:
                    meta.Synonyms = values[0];
                    break;
                case PXKeywords.VALUE_TEXT_OPTION:
                    SetValueTextOption(subkey, values[0], meta);
                    break;
                case PXKeywords.MAINTABLE:
                    meta.MainTable = values[0];
                    break;
                case PXKeywords.OFFICIAL_STATISTICS:
                    bool localGetBoolean4() { bool argresult6 = meta.OfficialStatistics; var ret = GetBoolean(values[0], ref argresult6); meta.OfficialStatistics = argresult6; return ret; }

                    if (!localGetBoolean4())
                    {
                        // Optional keyword - Add warning
                        Warnings.Add(new BuilderMessage(ErrorCodes.OFFICIAL_STATISTICS));
                    }

                    break;
                case PXKeywords.ATTRIBUTE_ID:
                    CreateAttributeIDs(values, meta);
                    break;
                case PXKeywords.ATTRIBUTE_TEXT:
                    CreateAttributeNames(values, meta);
                    break;
                case PXKeywords.ATTRIBUTES:
                    SetAttributes(subkey, values, meta);
                    break;
                case "KEYWORD_ERROR":
                    // Something was wrong with the keyword
                    HandleKeywordError(values[0]);
                    break;
                default:
                    Logger.Debug("Unknown keyword: " + keyword + " created extended property");
                    CreateExtendedProperty(keyword, values[0], subkey, meta);
                    break;

            }

        }

        /// <summary>
        /// Splits a footnote text containing ## into two different footnotes. The character # is translated to CrLf.
        /// </summary>
        /// <param name="inputString">The input footnote string</param>
        /// <returns>A list of footnote string</returns>
        /// <remarks>Mars 2021: Changed to let links with href="foo#bar" pass.</remarks>
        private List<string> HandleFootnotes(string inputString)
        {
            string[] separator = new[] { "##" };

            string[] arrFootnotes = inputString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            var footnotes = new List<string>();

            string tempText1;

            foreach (string footnote in arrFootnotes)
            {

                string[] arrLessThan = footnote.Split(new char[] { '<' });
                for (int nCount = 0, loopTo = arrLessThan.Length - 1; nCount <= loopTo; nCount++)
                {
                    tempText1 = arrLessThan[nCount];
                    if (tempText1.Contains(">"))
                    {
                        string[] arrGreaterThan = tempText1.Split(new char[] { '>' }, 2);
                        arrLessThan[nCount] = arrGreaterThan[0] + ">" + arrGreaterThan[1].Replace("#", ControlChars.CrLf);
                    }
                    else
                    {
                        arrLessThan[nCount] = tempText1.Replace("#", ControlChars.CrLf);
                    }
                }


                footnotes.Add(string.Join("<", arrLessThan));
            }

            return footnotes;
        }

        /// <summary>
        /// Handles the error when "KEYWORD_ERROR is returned from the parser"
        /// Adds a Error- or warning message depending on the the type of error.
        /// </summary>
        /// <param name="keyword">
        /// The keyword 
        /// </param>
        /// <remarks></remarks>
        private void HandleKeywordError(string keyword)
        {
            PXKeywords.KeywordInfo info;

            if (!string.IsNullOrEmpty(keyword))
            {
                info = PXKeywords.get_Keywords(keyword);

                if (info is null)
                {
                    // Unknown keyword...
                    Errors.Add(new BuilderMessage("PxcKeywordError", new object[] { keyword }));
                    return;
                }

                if (info.IsMandantory)
                {
                    switch (keyword ?? "")
                    {
                        case PXKeywords.DESCRIPTION:
                            Warnings.Add(new BuilderMessage("PxcKeywordError", new object[] { keyword }));
                            break;
                        default:
                            // Mandatory keyword - Add error
                            Errors.Add(new BuilderMessage("PxcKeywordError", new object[] { keyword }));
                            break;
                    }
                }
                else
                {
                    switch (keyword ?? "")
                    {
                        case PXKeywords.CODES:
                            Errors.Add(new BuilderMessage("PxcKeywordError", new object[] { keyword }));
                            break;
                        default:
                            // Optional keyword - Add warning
                            Warnings.Add(new BuilderMessage("PxcKeywordError", new object[] { keyword }));
                            break;
                    }
                }

            }
        }

        /// <summary>
        /// Helper function to convert YES and NO values to booleans
        /// </summary>
        /// <param name="value">the value to convert</param>
        /// <param name="defaultValue">the default value to return if value is not YES or NO</param>
        /// <returns>Returns True if value is YES and False if value is NO</returns>
        /// <remarks>the comparison ignores case</remarks>
        public static bool ConvertToBoolean(string value, bool defaultValue)
        {
            if (string.Compare(value, "YES", true) == 0)
            {
                return true;
            }

            if (string.Compare(value, "NO", true) == 0)
            {
                return true;
            }

            return defaultValue;
        }


        #region Set stuff
        /// <summary>
        /// Sets the rounding rule for the cube
        /// </summary>
        /// <param name="value">the rounding rule</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetRounding(string value, PXMeta meta)
        {
            int i;

            if (int.TryParse(value, out i))
            {
                if (i == 0 | i == 1)
                {
                    meta.Rounding = (RoundingType)i;
                }
                else
                {
                    Logger.Warn(value + ", No such rounding rule using default rule");
                    meta.Rounding = RoundingType.None;
                }
            }

            else
            {
                Logger.Warn(value + ", No such rounding rule using default rule");
                meta.Rounding = RoundingType.None;
            }
        }

        /// <summary>
        /// Creates the variables in the Heading collection
        /// </summary>
        /// <param name="variableNames">A collection of variable names that will be created and placed in the Heading</param>
        /// <param name="meta"></param>
        /// <remarks>If there already is variables created in the stub no variables will be created only there names will be set.</remarks>
        private void CreateHeadingVariables(System.Collections.Specialized.StringCollection variableNames, PXMeta meta)
        {
            Variable v;
            if (variableNames.Count == meta.Heading.Count)
            {
                for (int i = 0, loopTo = meta.Heading.Count - 1; i <= loopTo; i++)
                {
                    if (variableNames[i].Equals(PXConstant.SORTVARIABLE))
                    {
                        // Sortvariable - Get name from languagemanager
                        meta.Heading[i].Name = meta.GetLocalizedSortVariableName(m_selectedLanguage);
                    }
                    else
                    {
                        meta.Heading[i].Name = variableNames[i];
                    }
                }
            }
            else if (meta.Heading.Count > 0)
            {
                // Variable exists probably a diffrent language
                Logger.Error("Number of variables do not match existing amount");
            }
            else
            {
                foreach (string n in variableNames)
                {
                    if (string.IsNullOrEmpty(n))
                    {
                        // Invalid HEADING - Add error
                        Errors.Add(new BuilderMessage(ErrorCodes.HEADING));
                    }

                    if (n.Equals(PXConstant.SORTVARIABLE))
                    {
                        // Sortvariable - Get name from languagemanager
                        v = new Variable(meta.GetLocalizedSortVariableName(m_model.Meta.Language), PXConstant.SORTVARIABLE, PlacementType.Heading, m_model.Meta.NumberOfLanguages - 1);
                        v.SortVariable = true;
                    }
                    else
                    {
                        v = new Variable(n, PlacementType.Heading, m_model.Meta.NumberOfLanguages - 1);
                    }
                    meta.AddVariable(v);
                }
            }

        }

        /// <summary>
        /// Creates the variables in the Stub collection 
        /// </summary>
        /// <param name="variableNames">A collection of variable names that will be created and placed in the Heading</param>
        /// <param name="meta"></param>
        /// <remarks>If there already is variables created in the stub no variables will be created only there names will be set.</remarks>
        private void CreateStubVariables(System.Collections.Specialized.StringCollection variableNames, PXMeta meta, bool isDefaultLanguage)
        {
            Variable v;

            if (variableNames.Count == meta.Stub.Count & !isDefaultLanguage)
            {
                for (int i = 0, loopTo = meta.Stub.Count - 1; i <= loopTo; i++)
                {
                    if (variableNames[i].Equals(PXConstant.SORTVARIABLE))
                    {
                        // Sortvariable - Get name from languagemanager
                        meta.Stub[i].Name = meta.GetLocalizedSortVariableName(m_selectedLanguage);
                    }
                    else
                    {
                        meta.Stub[i].Name = variableNames[i];
                    }
                }
            }
            else
            {
                foreach (string n in variableNames)
                {
                    if (string.IsNullOrEmpty(n))
                    {
                        // Invalid STUB - Add error
                        Errors.Add(new BuilderMessage(ErrorCodes.STUB));
                    }

                    if (n.Equals(PXConstant.SORTVARIABLE))
                    {
                        // Sortvariable - Get name from languagemanager
                        v = new Variable(meta.GetLocalizedSortVariableName(m_model.Meta.Language), PXConstant.SORTVARIABLE, PlacementType.Stub, m_model.Meta.NumberOfLanguages - 1);
                        v.SortVariable = true;
                    }
                    else
                    {
                        v = new Variable(n, PlacementType.Stub, m_model.Meta.NumberOfLanguages - 1);
                    }
                    meta.AddVariable(v);
                }
            }
        }

        protected abstract Variable FindVariable(PXMeta meta, string findId);
        protected abstract Variable FindVariable(PXMeta meta, string findId, int lang);
        protected abstract ValueType FindValue(Variable variable, string findId);


        // TODO Multilang handeling
        /// <summary>
        /// Adds a extended property to the rigth property collection
        /// </summary>
        /// <param name="prop">The name of the extended property</param>
        /// <param name="value">The value of the extended property</param>
        /// <param name="variablename">The variable that the extenden property is connected to. If the property is for the hole table then this value should be set to null or a empty string</param>
        /// <param name="meta"></param>
        /// <remarks>The property is added either on a ExtendedProperties collection on a variable or in the Extended Properties collection of the model depending if a valid variablename was passed as a argument</remarks>
        private void CreateExtendedProperty(string prop, string value, string variablename, PXMeta meta)
        {
            if (string.IsNullOrEmpty(variablename))
            {
                meta.ExtendedProperties.Add(prop, value);
            }
            else
            {
                Variable v;
                v = FindVariable(meta, variablename);
                if (v is null)
                {
                    return;
                }

                v.ExtendedProperties.Add(prop, value);
            }

        }

        /// <summary>
        /// Sets the variable code for a existing variable placed in the stub or the heading
        /// </summary>
        /// <param name="variablename">name of the variable</param>
        /// <param name="code">the code of the variable</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        protected void SetVariableCode(string variablename, string code, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                return;
            }

            v.SetCode(code);

        }

        /// <summary>
        /// Sets the variable keys for a existing variable placed in the stub or the heading
        /// </summary>
        /// <param name="variablename">name of the variable</param>
        /// <param name="keys">the code of the variable</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetKeys(string variablename, string keys, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Errors.Add(new BuilderMessage(ErrorCodes.KEYS));
                return;
            }

            if (string.Compare("VALUES", keys) == 0)
            {
                v.Keys = KeysTypes.Value;
            }
            else if (string.Compare("CODES", keys) == 0)
            {
                v.Keys = KeysTypes.Code;
            }
            else
            {
                v.Keys = KeysTypes.None;
            }

        }

        /// <summary>
        /// Sets the variable code for a existing variable placed in the stub or the heading
        /// </summary>
        /// <param name="variablename">name of the variable</param>
        /// <param name="doubleColumn">the code of the variable</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetDoubleColumn(string variablename, string doubleColumn, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.DOUBLECOLUMN));
                return;
            }

            v.DoubleColumn = ConvertToBoolean(doubleColumn, false);

        }

        /// <summary>
        /// Creates values for an existing variable.
        /// </summary>
        /// <param name="variablename">The name of the variable</param>
        /// <param name="valueNames">A collection of value names</param>
        /// <param name="meta"></param>
        /// <remarks>If the variable already have values it will only change there names according to the new names provided</remarks>
        private void CreateValues(string variablename, System.Collections.Specialized.StringCollection valueNames, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Errors.Add(new BuilderMessage(ErrorCodes.VALUES));
                return;
            }

            // Check value names
            foreach (string name in valueNames)
            {
                if (string.IsNullOrEmpty(name))
                {
                    // Invalid VALUE - Add error
                    Errors.Add(new BuilderMessage(ErrorCodes.VALUES));
                }
            }

            var vs = new string[valueNames.Count];
            valueNames.CopyTo(vs, 0);
            v.SetValues(vs);

        }

        /// <summary>
        /// Set valuecodes for an existing variable
        /// </summary>
        /// <param name="variablename">Name of the variable</param>
        /// <param name="codes">Collection of codes</param>
        /// <param name="meta">Meta part of the model</param>
        /// <remarks></remarks>
        private void SetValueCodes(string variablename, System.Collections.Specialized.StringCollection codes, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Errors.Add(new BuilderMessage(ErrorCodes.CODES));
                return;
            }

            var vs = new string[codes.Count];
            codes.CopyTo(vs, 0);
            v.SetValueCodes(vs);

        }

        /// <summary>
        /// Sets the domain for a selected variable
        /// </summary>
        /// <param name="variablename">Name of the variable that the domain will be set for</param>
        /// <param name="domain">The domain of the variable</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetDomain(string variablename, string domain, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.DOMAIN));
                return;
            }
            v.Domain = domain;

        }

        /// <summary>
        /// Sets the Map for a existing variable
        /// </summary>
        /// <param name="variablename">The name of the variable</param>
        /// <param name="map">The Map</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetMap(string variablename, string map, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.MAP));
                return;
            }
            v.Map = map;

        }

        /// <summary>
        /// Sets the presentation text for a existing variable
        /// </summary>
        /// <param name="variablename">The variable name</param>
        /// <param name="presentationText">the presentation text for the variable</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetPresentationText(string variablename, string presentationText, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.PRESTEXT));
                return;
            }

            int i = 1;
            if (int.TryParse(presentationText, out i))
            {
                v.PresentationText = i;
            }
            else
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.PRESTEXT));
                Logger.Warn("No prestext conversion error");
            }
        }

        /// <summary>
        /// Sets the variable type for a exisiting variable
        /// </summary>
        /// <param name="variablename">the variable name</param>
        /// <param name="variableType">the variable type for the variable</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetVariableType(string variablename, string variableType, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                return;
            }
            v.VariableType = variableType;
        }

        /// <summary>
        /// Set the elimination value for a existing variable
        /// </summary>
        /// <param name="variablename"></param>
        /// <param name="elimination"></param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetElimination(string variablename, string elimination, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.ELIMINATION));
                return;
            }
            v.SetElimination(elimination);

        }


        /// <summary>
        /// Creates the content info for the table or for the contentvariable values
        /// </summary>
        /// <param name="valuename">name of the value in the content variable</param>
        /// <param name="key">content info variable name</param>
        /// <param name="value">content info variable value</param>
        /// <param name="meta"></param>
        /// <remarks>If the content info already exisit then the conentent info will not be created instead the content info variable will be set to the value provided</remarks>
        public void CreateContentInfo(string valuename, string key, string value, PXMeta meta)
        {
            if (valuename is null) // ContInfo f�r PX-filen
            {
                if (meta.ContentInfo is null)
                {
                    meta.ContentInfo = new ContInfo(m_model.Meta.NumberOfLanguages - 1);
                }
                meta.ContentInfo.SetProperty(key, value, m_model.Meta.GetLanguageIndex(m_selectedLanguage));
            }
            // If key = PXKeywords.UNITS Then
            // meta.Units = value
            // End If
            // TODO(Fixa)
            else // ContInfo f�r ett visst v�rde f�r inneh�llsvariabeln
            {
                if (meta.ContentVariable is null)
                {
                    Errors.Add(new BuilderMessage(ErrorCodes.KEYWORD_DEPENDENT_ON_CONTVARIABLE_FOUND_BUT_NO_CONTENSTS_VARIABLE));
                    return;
                }

                ValueType v;
                v = FindValue(meta.ContentVariable, valuename);

                if (v is null)
                {
                    switch (key ?? "")
                    {
                        case "LAST-UPDATED":
                            Warnings.Add(new BuilderMessage(ErrorCodes.LAST_UPDATED_IS_WRONG));
                            break;
                        case "STOCKFA":
                            Warnings.Add(new BuilderMessage(ErrorCodes.STOCKFA_IS_WRONG));
                            break;
                        case "CFPRICES":
                            Warnings.Add(new BuilderMessage(ErrorCodes.CFPRICES_IS_WRONG));
                            break;
                        case "DAYADJ":
                            Warnings.Add(new BuilderMessage(ErrorCodes.DAYADJ_IS_WRONG));
                            break;
                        case "SEASADJ":
                            Warnings.Add(new BuilderMessage(ErrorCodes.SEASADJ_IS_WRONG));
                            break;
                        case "UNITS":
                            Warnings.Add(new BuilderMessage(ErrorCodes.UNITS));
                            break;
                        case "REFPERIOD":
                            Warnings.Add(new BuilderMessage(ErrorCodes.REFPERIOD_IS_WRONG));
                            break;
                        case "BASEPERIOD":
                            Warnings.Add(new BuilderMessage(ErrorCodes.BASEPERIOD_IS_WRONG));
                            break;
                        case "CONTACT":
                            Warnings.Add(new BuilderMessage(ErrorCodes.CONTACT_IS_WRONG));
                            break;
                    }
                    return;
                }
                else
                {
                    v.SetContentInfo(key, value);
                }
            }
        }

        /// <summary>
        /// Creates a table or variable note
        /// </summary>
        /// <param name="variabelname">the name of the variable</param>
        /// <param name="text">the note</param>
        /// <param name="mandatory">if the note is mandatory</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void CreateNote(string variabelname, string text, bool mandatory, PXMeta meta)
        {
            Note n;

            if (variabelname is null) // Table note
            {
                n = new Note(text, NoteType.Table, mandatory);
                meta.Notes.Add(n);
            }
            else // Variabel note
            {
                Variable variable;

                variable = FindVariable(meta, variabelname);

                if (variable is null)
                {
                    Warnings.Add(new BuilderMessage(ErrorCodes.NOTE_OR_NOTEX_FOR_VARIABLE));
                }
                else
                {
                    n = new Note(text, NoteType.Variable, mandatory);
                    variable.AddNote(n);
                }
            }

        }

        /// <summary>
        /// Create a value note or value notex
        /// </summary>
        /// <param name="variableValueString">String containing variable and value</param>
        /// <param name="text">Text of the note</param>
        /// <param name="mandantory">If the note is mandatory</param>
        /// <param name="meta">Meta part of the model</param>
        /// <remarks></remarks>
        private void CreateValueNote(string variableValueString, string text, bool mandantory, PXMeta meta)
        {
            System.Collections.Specialized.StringCollection sc;
            sc = SplittString(variableValueString);
            if (sc.Count != 2)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.VALUENOTE));
                return;
            }
            CreateValueNote(sc[0], sc[1], text, mandantory, meta);
        }

        /// <summary>
        /// Creates a value note or value notex
        /// </summary>
        /// <param name="variableName">The variable name for the value</param>
        /// <param name="valueName">The name of the variable</param>
        /// <param name="text">The note</param>
        /// <param name="mandantory">If the note is mandantory</param>
        /// <param name="meta">Meta part of the model</param>
        /// <remarks></remarks>
        private void CreateValueNote(string variableName, string valueName, string text, bool mandantory, PXMeta meta)
        {
            var note = new Note(text, NoteType.Value, mandantory);
            Variable variable;
            ValueType value;

            variable = FindVariable(meta, variableName);

            if (variable is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.VALUENOTE));
            }
            else
            {
                value = FindValue(variable, valueName);
                if (value is null)
                {
                    Warnings.Add(new BuilderMessage(ErrorCodes.VALUENOTE));
                }
                else
                {
                    value.AddNote(note);
                }
            }
        }

        /// <summary>
        /// Set the content variable
        /// </summary>
        /// <param name="name">The name of the variable which will be set as contentvariable</param>
        /// <param name="meta"></param>
        /// <remarks>The variable with the given name must exist</remarks>
        private void SetContentVariable(string name, PXMeta meta)
        {
            Variable variable;

            variable = FindVariable(meta, name);

            if (variable is null)
            {
                meta.ContentVariable = null;
                Errors.Add(new BuilderMessage(ErrorCodes.CONTVARIABLE_OR_DEPENDAENT_KEYWORD_ERROR));
            }
            else
            {
                meta.ContentVariable = variable;
                meta.ContentVariable.SetAsContentVariable(true);
            }
        }

        /// <summary>
        /// Set precision for a specifik value
        /// </summary>
        /// <param name="subkey">String identifying variable and value</param>
        /// <param name="precision">Number of decimals wanted</param>
        /// <param name="meta">The meta part of the model</param>
        /// <remarks></remarks>
        private void SetPrecision(string subkey, string precision, PXMeta meta)
        {
            int p = 0;
            System.Collections.Specialized.StringCollection sc;
            Variable variable;
            ValueType value;

            if (!int.TryParse(precision, out p))
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.PRECISION));
                return;
            }

            sc = SplittString(subkey);
            if (sc.Count != 2)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.PRECISION));
                return;
            }

            variable = FindVariable(meta, sc[0]);
            if (variable is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.PRECISION));
                return;
            }

            value = FindValue(variable, sc[1]);
            if (value is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.PRECISION));
                return;
            }

            value.Precision = p;

        }


        /// <summary>
        /// Set the time value for the time variable
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="values"></param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetTimeValue(string variableName, System.Collections.Specialized.StringCollection values, PXMeta meta)
        {
            var sb = new System.Text.StringBuilder();
            Variable variable;

            // If values.Count = 2 AndAlso values(1).Contains("""-""") Then
            if (values.Count == 2 && values[1].Contains("-"))
            {
                string startYear;
                string endYear;
                int index = values[1].IndexOf("-");

                // startYear = values(1).Substring(index - 4, 4)
                startYear = values[1].Substring(0, 4);
                endYear = values[1].Substring(index + 1, 4);

                // TIMEVAL in interval format
                sb.Append(values[0]);
                sb.Append(",");
                sb.Append("\"");
                sb.Append(startYear);
                sb.Append("\"-\"");
                sb.Append(endYear);
                sb.Append("\"");
                sb.Append(")");
            }
            else
            {
                sb.Append(values[0]);
                for (int i = 1, loopTo = values.Count - 1; i <= loopTo; i++)
                {
                    sb.Append(",\"");
                    sb.Append(values[i]);
                    sb.Append("\"");
                }
            }

            variable = FindVariable(meta, variableName);

            if (variable is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.TIMEVAL_IS_WRONG));
            }
            else
            {
                variable.TimeValue = sb.ToString();
                variable.IsTime = true;
            }
        }

        private void CreateTimeValues(string variablename, System.Collections.Specialized.StringCollection valueNames, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                return;
            }

            if (valueNames.Count > 1)
            {
                var vs = new string[valueNames.Count];
                valueNames.CopyTo(vs, 0);
                v.SetTimeValues(vs);
            }

        }

        /// <summary>
        /// Sets the CellNotes
        /// </summary>
        /// <param name="region">a string representation for the region that the cellnote is
        /// applicable for see PX file format</param>
        /// <param name="text">the note</param>
        /// <param name="mandantory">if the note should be mandantory</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetCellNote(string region, string text, bool mandantory, PXMeta meta)
        {
            var regions = SplittString(region);
            string value;
            Variable @var;
            ValueType val;
            CellNote note;
            var conds = new VariableValuePairs();
            VariableValuePair cond;

            if (regions.Count != m_model.Meta.Variables.Count)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.CELLNOTE));
                return;
            }

            for (int i = 0, loopTo = regions.Count - 1; i <= loopTo; i++)
            {
                value = regions[i].Trim();
                if (value != "*")
                {
                    if (i < meta.Stub.Count)
                    {
                        @var = meta.Stub[i];
                    }
                    else
                    {
                        @var = meta.Heading[i - meta.Stub.Count];
                    }
                    // If not codes create fictional
                    if (!@var.Values.ValuesHaveCodes)
                    {
                        @var.Values.SetFictionalCodes();
                    }
                    val = FindValue(@var, value);

                    if (val is null)
                    {
                        // Value does not exist - do not add cellnote
                        // Warnings.Add(New WarningMessage("PxcErrCellNoteValueMissing", New Object() {value}))
                        Warnings.Add(new BuilderMessage(ErrorCodes.CELLNOTE));
                        return;
                    }
                    else
                    {
                        cond = new VariableValuePair(@var.Code, val.Code);
                        conds.Add(cond);
                    }
                }
            }
            note = new CellNote(conds);
            note.Text = text;
            note.Mandatory = mandantory;
            meta.CellNotes.Add(note);
        }

        /// <summary>
        /// Sets the datanotecell
        /// </summary>
        /// <param name="dimensionValues">a string containing the variable values that identifies the cell</param>
        /// <param name="text">the note</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetDataNoteCell(string dimensionValues, string text, PXMeta meta)
        {
            // 'Dim regions() As String
            // 'regions = region.Split(New Char() {","c}, 17, StringSplitOptions.RemoveEmptyEntries)
            // Dim regions As System.Collections.Specialized.StringCollection = SplittString(region)
            // Dim value As String
            // Dim var As Variable
            // Dim val As Value
            DataNoteCell note;
            // Dim conds As New VariableValuePairs
            // Dim cond As VariableValuePair
            // Dim byCode As Boolean = True
            // 'For i As Integer = 0 To regions.Length - 1
            // For i As Integer = 0 To regions.Count - 1
            // value = regions(i).Trim()
            // If value <> "*" Then
            // If i < meta.Stub.Count Then
            // var = meta.Stub(i)
            // Else
            // var = meta.Heading(i - meta.Stub.Count)
            // End If
            // 'If not codes create fictional
            // If Not var.Values.ValuesHaveCodes Then
            // var.Values.SetFictionalCodes()
            // End If
            // If var.Values.IsCodesFictional Then
            // val = var.Values.GetByName(value)
            // Else
            // val = var.Values.GetByCode(value)
            // 'Some times the rule that if a code exisit the code is used is ignored
            // If val Is Nothing Then
            // val = var.Values.GetByName(value)
            // End If
            // End If

            // If val Is Nothing Then
            // 'Value dose not exist - do not add cellnote
            // Warnings.Add(New BuilderMessage(ErrorCodes.DATANOTE))
            // Exit Sub
            // Else
            // cond = New VariableValuePair(var.Code, val.Code)
            // conds.Add(cond)
            // End If
            // End If
            // Next
            VariableValuePairs conds;

            conds = GetVariableValuePairs(dimensionValues, meta, ErrorCodes.DATANOTE);

            if (conds is not null)
            {
                note = new DataNoteCell(conds);
                note.Text = text;
                meta.DataNoteCells.Add(note);
            }

            // Dim note As CellNote = New CellNote
            // note.SetText(text)
            // note.SetMandantory(mandantory)
            // 'note.SetRegion(region)
            // meta.CellNotes.Add(note)
        }

        /// <summary>
        /// Get Variable-Value pairs for identifying a cell
        /// </summary>
        /// <param name="dimensionValues">
        /// String containing the values identifying the cell. 
        /// Example: '"0126","2","2007"'
        /// </param>
        /// <param name="meta">PXMeta object</param>
        /// <param name="strErrorCode">The error code to display if something goes wrong</param>
        /// <returns>The VariableValuePairs collection identifying the cell</returns>
        /// <remarks></remarks>
        private VariableValuePairs GetVariableValuePairs(string dimensionValues, PXMeta meta, string strErrorCode)
        {
            var dimensions = SplittString(dimensionValues);
            string value;
            Variable @var;
            ValueType val;
            var conds = new VariableValuePairs();
            VariableValuePair cond;
            bool byCode = true;

            for (int i = 0, loopTo = dimensions.Count - 1; i <= loopTo; i++)
            {
                value = dimensions[i].Trim();
                if (value != "*")
                {
                    if (i < meta.Stub.Count)
                    {
                        @var = meta.Stub[i];
                    }
                    else
                    {
                        @var = meta.Heading[i - meta.Stub.Count];
                    }
                    // If not codes create fictional
                    if (!@var.Values.ValuesHaveCodes)
                    {
                        @var.Values.SetFictionalCodes();
                    }
                    if (@var.Values.IsCodesFictional)
                    {
                        val = @var.Values.GetByName(value);
                    }
                    else
                    {
                        val = @var.Values.GetByCode(value);
                        // Some times the rule that if a code exisit the code is used is ignored
                        if (val is null)
                        {
                            val = @var.Values.GetByName(value);
                        }
                    }

                    if (val is null)
                    {
                        // Value dose not exist - return nothing
                        Warnings.Add(new BuilderMessage(strErrorCode));
                        return null;
                    }
                    else
                    {
                        cond = new VariableValuePair(@var.Code, val.Code);
                        conds.Add(cond);
                    }
                }
            }

            return conds;
        }

        /// <summary>
        /// Sets the variable partion information
        /// </summary>
        /// <param name="variablename">name of the variable</param>
        /// <param name="partition">partition iformation</param>
        /// <param name="meta"></param>
        /// <param name="isDafultLanguage"></param>
        /// <remarks></remarks>
        private void SetPartitioned(string variablename, System.Collections.Specialized.StringCollection partition, PXMeta meta, bool isDafultLanguage)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.PARTITION));
                return;
            }

            // Check that name and startindex is given
            if (partition.Count < 2)
            {
                Warnings.Add(new BuilderMessage(ErrorCodes.PARTITION));
                return;
            }

            int value;
            var startIndex = default(int);
            var length = default(int);
            if (int.TryParse(partition[1], out value))
            {
                startIndex = value;
                if (partition.Count == 3)
                {
                    if (int.TryParse(partition[2], out value))
                    {
                        length = value;
                    }
                }
                else
                {
                    length = int.MaxValue;
                }
            }

            Partition p;
            if (isDafultLanguage)
            {
                // TODO check if it already contains more then 3 partionons 
                p = new Partition(m_model.Meta.NumberOfLanguages - 1);
                p.StartIndex = startIndex;
                p.Length = length;
                v.Partitions.Add(p);
            }
            else
            {
                p = v.Partitions.FindByValues(startIndex, length);
                if (p is null)
                {
                    // TODO check if it already contains more then 3 partionons 
                    p = new Partition(m_model.Meta.NumberOfLanguages - 1);
                    p.StartIndex = startIndex;
                    p.Length = length;
                    v.Partitions.Add(p);
                }
            }

            p.Name = partition[0];

        }

        /// <summary>
        /// Sets the information about the open leveels of a hierarchy
        /// </summary>
        /// <param name="variablename">name of the hierarcical variable</param>
        /// <param name="level">the level number that should be opened</param>
        /// <param name="meta"></param>
        /// <param name="isDefaultLanguage"></param>
        /// <remarks></remarks>
        private void SetHierarchyLevelOpen(string variablename, string level, PXMeta meta, bool isDefaultLanguage)
        {
            // Only sets it for the default language
            if (!isDefaultLanguage)
            {
                return;
            }

            // Get the variable 
            Variable v;
            v = FindVariable(meta, variablename, 0);
            if (v is null)
            {
                Errors.Add(new BuilderMessage(ErrorCodes.HIERARCHYLEVELSOPEN));
                return;
            }

            int levelNo;
            if (!int.TryParse(level, out levelNo))
            {
                levelNo = 0;
            }

            v.Hierarchy.OpenLevel = levelNo;
        }

        /// <summary>
        /// Sets the hierarchy of a variable
        /// </summary>
        /// <param name="variablename">name of the variable</param>
        /// <param name="codes">codes of the hierarchy</param>
        /// <param name="meta"></param>
        /// <param name="isDafultLanguage"></param>
        /// <remarks></remarks>
        private void SetHierarchy(string variablename, System.Collections.Specialized.StringCollection codes, PXMeta meta, bool isDafultLanguage)
        {
            // Only sets it for the default language
            if (!isDafultLanguage)
            {
                return;
            }

            // Get the variable 
            Variable v;
            v = FindVariable(meta, variablename, 0);
            if (v is null)
            {
                Errors.Add(new BuilderMessage(ErrorCodes.HIERARCHIES));
                return;
            }

            var levels = new Dictionary<string, HierarchyLevel>();
            var rootLevels = new List<HierarchyLevel>();

            string parent;
            string child;
            string[] pc;
            char[] delimiters = new char[] { ':' };
            HierarchyLevel level;
            HierarchyLevel parentLevel;

            for (int i = 0, loopTo = codes.Count - 1; i <= loopTo; i++)
            {
                pc = codes[i].Split(delimiters);

                if (pc.Length == 1)
                {
                    parent = pc[0];
                    if (parent.StartsWith("\""))
                    {
                        parent = parent.Substring(1, parent.Length - 2);
                    }
                    level = new HierarchyLevel(parent);
                    rootLevels.Add(level);
                    levels.Add(parent, level);
                }
                else if (pc.Length == 2)
                {
                    parent = pc[0];
                    if (parent.StartsWith("\""))
                    {
                        parent = parent.Substring(1, parent.Length - 2);
                    }
                    child = pc[1];
                    if (child.StartsWith("\""))
                    {
                        child = child.Substring(1, child.Length - 2);
                    }
                    if (levels.ContainsKey(parent))
                    {
                        parentLevel = levels[parent];
                    }
                    else
                    {
                        // parent level dose not exist exit
                        return;
                    }
                    level = new HierarchyLevel(child);
                    parentLevel.Children.Add(level);
                    levels.Add(child, level);
                }
                else
                {
                    // Somthing is wrong exit 
                    Errors.Add(new BuilderMessage(ErrorCodes.HIERARCHIES));
                    return;
                }

            }

            // There should be exactly one rootlevel
            if (rootLevels.Count == 1)
            {
                v.Hierarchy.RootLevel = rootLevels[0];
            }
        }

        /// <summary>
        /// Set names for the hierarchies levels
        /// </summary>
        /// <param name="variablename">name of the hierarchical variables</param>
        /// <param name="names">names of the hierarchies</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetHierarchyNames(string variablename, System.Collections.Specialized.StringCollection names, PXMeta meta)
        {
            // Get the variable 
            Variable v;
            v = FindVariable(meta, variablename, 0);
            if (v is null)
            {
                Errors.Add(new BuilderMessage(ErrorCodes.HIERARCHYNAMES));
                return;
            }

            if (v.Hierarchy is not null)
            {
                CreateHierarchyNames(v.Hierarchy, names);
            }
        }

        // Set number of hierarchy levels in a symmetrical tree
        private void SetHierarchyLevels(string variablename, string levels, PXMeta meta, bool isDefaultLanguage)
        {
            // Only sets it for the default language (only needs to be set once)
            if (!isDefaultLanguage)
            {
                return;
            }

            // Get the variable 
            Variable v;
            v = FindVariable(meta, variablename, 0);
            if (v is null)
            {
                Errors.Add(new BuilderMessage(ErrorCodes.HIERARCHYLEVELS));
                return;
            }

            if (v.Hierarchy is not null)
            {
                int levelsNo;
                if (!int.TryParse(levels, out levelsNo))
                {
                    levelsNo = 0;
                }

                // Check if HIERARCHYNAMES has been set. If so the number of levels must match
                if (v.Hierarchy.Names.Count > 0)
                {
                    if (v.Hierarchy.Names.Count != levelsNo)
                    {
                        Warnings.Add(new BuilderMessage(ErrorCodes.HIERARCHYLEVELS));
                    }
                }

                v.Hierarchy.Levels = levelsNo;
            }
        }

        /// <summary>
        /// Set names for the levels in a symmetrical tree
        /// </summary>
        /// <param name="hierarchy">Hierarchy object</param>
        /// <param name="names">String collection containing the names</param>
        /// <remarks></remarks>
        protected virtual void CreateHierarchyNames(Hierarchy hierarchy, System.Collections.Specialized.StringCollection names)
        {
            // check if HIEARARCHYLEVELS has been set. If so the number of levels must match.
            if (hierarchy.Levels > -1)
            {
                if (hierarchy.Levels != names.Count)
                {
                    Warnings.Add(new BuilderMessage(ErrorCodes.HIERARCHYNAMES));
                }
            }

            hierarchy.Names.Clear();
            foreach (string name in names)
                hierarchy.Names.Add(name);
        }

        /// <summary>
        /// Creates ValuesSetInfo's for the cube
        /// </summary>
        /// <param name="valueSetIDs">id for the valueset</param>
        /// <param name="variablename">name of the variable that has 
        /// the given valueset</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void CreateValueSets(System.Collections.Specialized.StringCollection valueSetIDs, string variablename, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename, 0);
            if (v is null)
            {
                return;
            }

            ValueSetInfo vs;
            for (int i = 0, loopTo = valueSetIDs.Count - 1; i <= loopTo; i++)
            {
                vs = new ValueSetInfo(valueSetIDs[i], m_model.Meta.NumberOfLanguages - 1);
                v.ValueSets.Add(vs);
            }

        }

        /// <summary>
        /// Sets the valueset names for a variable
        /// </summary>
        /// <param name="valueSetNames">names of the value sets</param>
        /// <param name="variablename">name of the variable that has 
        /// the given valueset</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetValueSetNames(System.Collections.Specialized.StringCollection valueSetNames, string variablename, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename, 0);
            if (v is null)
            {
                return;
            }

            if (v.ValueSets.Count != valueSetNames.Count)
            {
                Logger.Debug("Number of names differ from number of value sets");
                return;
            }

            for (int i = 0, loopTo = valueSetNames.Count - 1; i <= loopTo; i++)
                v.ValueSets[i].Name = valueSetNames[i];

        }

        /// <summary>
        /// Sets the value-text-option for a existing variable placed in the stub or the heading
        /// </summary>
        /// <param name="variablename">name of the variable</param>
        /// <param name="valueTextOption">the value text option of the variable</param>
        /// <param name="meta"></param>
        /// <remarks></remarks>
        private void SetValueTextOption(string variablename, string valueTextOption, PXMeta meta)
        {
            Variable v;
            v = FindVariable(meta, variablename);
            if (v is null)
            {
                Errors.Add(new BuilderMessage(ErrorCodes.VALUETEXTOPTION));
                return;
            }

            if (string.Compare(PXConstant.VALUETEXTOPTION_NOTEXT, valueTextOption) == 0)
            {
                v.ValueTextOption = ValueTextOptionType.ValueTextMissing;
            }
            else if (string.Compare(PXConstant.VALUETEXTOPTION_TOOLONG, valueTextOption) == 0)
            {
                v.ValueTextOption = ValueTextOptionType.VardeExtra;
            }
            else
            {
                v.ValueTextOption = ValueTextOptionType.NormalText;
            }

        }

        /// <summary>
        /// Create id:s for attributes at cell level
        /// </summary>
        /// <param name="attributeIDs">A collection of attribute ids</param>
        /// <param name="meta">PXMeta object</param>
        /// <remarks></remarks>
        private void CreateAttributeIDs(System.Collections.Specialized.StringCollection attributeIDs, PXMeta meta)
        {
            foreach (string id in attributeIDs)
            {
                if (string.IsNullOrEmpty(id))
                {
                    // Invalid ATTRIBUTE-ID - Add Warning (not mandatory keyword)
                    Warnings.Add(new BuilderMessage(ErrorCodes.ATTRIBUTE_ID));
                    return;
                }

                meta.Attributes.Identities.Add(id);
            }
        }

        /// <summary>
        /// Create names for the attributes at cell level
        /// </summary>
        /// <param name="attributeNames">Collection of attribute names</param>
        /// <param name="meta">PXMeta object</param>
        /// <remarks></remarks>
        private void CreateAttributeNames(System.Collections.Specialized.StringCollection attributeNames, PXMeta meta)
        {

            if (meta.Attributes.Identities.Count != attributeNames.Count)
            {
                // Number of attribute names must equal the number of attribute identities - Add Warning (not mandatory keyword)
                Warnings.Add(new BuilderMessage(ErrorCodes.ATTRIBUTE_TEXT));
                return;
            }

            foreach (string name in attributeNames)
            {
                if (string.IsNullOrEmpty(name))
                {
                    // Invalid ATTRIBUTE-TEXT - Add Warning (not mandatory keyword)
                    Warnings.Add(new BuilderMessage(ErrorCodes.ATTRIBUTE_TEXT));
                    return;
                }

                meta.Attributes.AddName(name);
            }
        }

        /// <summary>
        /// Set attributes at cell level
        /// </summary>
        /// <param name="dimensions">Dimension values identifying the cell</param>
        /// <param name="attributeValues">The attribute values</param>
        /// <param name="meta">PXMeta object</param>
        /// <remarks>dimensions = Nothing means it is the default attributes</remarks>
        private void SetAttributes(string dimensions, System.Collections.Specialized.StringCollection attributeValues, PXMeta meta)
        {
            VariableValuePairs dimensionValues;
            var attributeValuesArray = new string[attributeValues.Count];

            // The number of attribute values must equal the number of attribute identifiers
            if (attributeValues.Count == 0 | meta.Attributes.Identities.Count == 0 | attributeValues.Count != meta.Attributes.Identities.Count)
            {
                // Invalid ATTRIBUTES - Add Warning (not mandatory keyword)
                Warnings.Add(new BuilderMessage(ErrorCodes.ATTRIBUTES));
                return;
            }

            if (dimensions is null)
            {
                // If no dimensions are defined the attributes are the default attributes
                if (!meta.Attributes.SetDefaultAttributes(attributeValues))
                {
                    // Invalid ATTRIBUTES - Add Warning (not mandatory keyword)
                    Warnings.Add(new BuilderMessage(ErrorCodes.ATTRIBUTES));
                    return;
                }
            }
            else
            {
                // Set attributes at cell level
                dimensionValues = GetVariableValuePairs(dimensions, meta, ErrorCodes.ATTRIBUTES);
                if (dimensionValues is not null)
                {
                    attributeValues.CopyTo(attributeValuesArray, 0);
                    if (!meta.Attributes.CellAttributes.ContainsKey(dimensionValues))
                    {
                        meta.Attributes.CellAttributes.Add(dimensionValues, attributeValuesArray);
                    }
                }
            }

        }

        #endregion

        #endregion

        #region Helper functions

        /// <summary>
        /// Splitts a string in the PX file format into multiple values. Uses comma character as a separator
        /// </summary>
        /// <param name="s">The string to splitt</param>
        /// <returns>A collection of strings</returns>
        /// <remarks>quotation marks and white spaces surrounding the strings/tokens will be removed</remarks>
        protected static System.Collections.Specialized.StringCollection SplittString(string s)
        {
            var sc = new System.Collections.Specialized.StringCollection();
            // Dim strs As String() = s.Split(New Char() {","c})
            // Dim ws As String
            // For i As Integer = 0 To strs.Length - 1
            // ws = strs(i).Trim()
            // If ws.StartsWith("""") And ws.EndsWith("""") Then
            // ws = ws.Substring(1)
            // ws = ws.Substring(0, ws.Length - 2)
            // End If
            // sc.Add(ws)
            // Next

            // Loop characters in string and parse
            string previousCharacter = string.Empty;
            string currentCharacter = string.Empty;
            var anItem = new System.Text.StringBuilder();
            bool inString = true;
            bool addCharacter = true;
            bool addToCollection = false;
            for (int i = 0, loopTo = s.Length - 1; i <= loopTo; i++)
            {
                currentCharacter = s.Substring(i, 1);


                switch (currentCharacter ?? "")
                {
                    case "\"":
                        // Change status of inString
                        inString = !inString;
                        addCharacter = false; // we do not add these characters
                        break;
                    case ",":
                        // If we are in a string the comma is part of it and not a separator
                        addCharacter = inString;
                        break;
                    default:
                        addCharacter = true;
                        break;
                }

                // If we are at the last character we are not in a string anymore and we should add to collection
                if (i == s.Length - 1)
                {
                    inString = false;
                    addToCollection = true;
                }
                else if (previousCharacter == "\"" & !inString)
                {
                    addToCollection = true;
                }

                if (addCharacter)
                {
                    anItem.Append(currentCharacter);
                }

                if (addToCollection)
                {
                    // Add an item to the collection
                    sc.Add(anItem.ToString());
                    // Clear anItem for next round
                    anItem = new System.Text.StringBuilder();

                    // A comma is expected to be the current character
                    // If not treat as garbage - keep previousCharacter as is to get back in this code
                    if (currentCharacter == ",")
                    {
                        previousCharacter = currentCharacter;
                    }

                    // Reset
                    addToCollection = false;
                }
                else
                {
                    previousCharacter = currentCharacter;
                }
            }

            return sc;
        }

        /// <summary>
        /// Function that converts PX File booleans to .NET booleans i.e. YES and NO to True and False
        /// </summary>
        /// <param name="value">The value to convert</param>
        /// <param name="result">Out parameter for the converted boolean</param>
        /// <returns>True if convertion succeeded, else false</returns>
        /// <remarks></remarks>
        protected static bool GetBoolean(string value, ref bool result)
        {
            if (string.Compare(value, "YES", true) == 0)
            {
                result = true;
                return true;
            }
            else if (string.Compare(value, "NO", true) == 0)
            {
                result = false;
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        /// <summary>
        /// If all languages should be read into the PXModel
        /// </summary>
        /// <value>True if all language should be read into the PXModel object otherwise False</value>
        /// <returns>True if all language should be read into the PXModel object otherwise False</returns>
        /// <remarks></remarks>
        public virtual bool ReadAllLanguages
        {
            get
            {
                return m_readAllLanguages;
            }
            set
            {
                m_readAllLanguages = value;
            }
        }

        /// <summary>
        /// Sets the preferred language to read from the data source
        /// </summary>
        /// <param name="language">id of the language</param>
        /// <remarks>if not all language should be read then preferred language should be read 
        /// is it exist otherwise the default language should be read</remarks>
        public virtual void SetPreferredLanguage(string language)
        {
            m_preferredLanguage = language;
        }

        /// <summary>
        /// Sets the user credentials if they are needed
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <remarks></remarks>
        public virtual void SetUserCredentials(string userName, string password)
        {

        }

        /// <summary>
        /// Applies the values set to a given variable
        /// </summary>
        /// <param name="variableCode">the code of the variable which the value set
        /// will be applied to</param>
        /// <param name="valueSet">the value set to apply</param>
        /// <remarks></remarks>
        public virtual void ApplyValueSet(string variableCode, ValueSetInfo valueSet)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Applies the valuesets for a given subtable
        /// </summary>
        /// <param name="subTable">the subtable for which the valuesets will be applied
        /// </param>
        /// <remarks></remarks>
        public virtual void ApplyValueSet(string subTable)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Applies a grouping to a given variable
        /// </summary>
        /// <param name="variableCode">the code of the variable</param>
        /// <param name="groupingInfo">the grouing to apply</param>
        /// <param name="include"></param>
        /// <remarks></remarks>
        public virtual void ApplyGrouping(string variableCode, GroupingInfo groupingInfo, GroupingIncludesType include)
        {
            throw new NotImplementedException();
        }

        protected List<BuilderMessage> m_warnings = new List<BuilderMessage>();
        /// <summary>
        /// A list of warnings that occured when building the model and that
        /// should be shown to the user when displaying the cube.
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public List<BuilderMessage> Warnings
        {
            get
            {
                return m_warnings;
            }
        }

        private List<BuilderMessage> _errors = new List<BuilderMessage>();
        /// <summary>
        /// A list of fatal errors that occured when building the model. 
        /// These errors are of the kind the cube cannot be displayed.
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public List<BuilderMessage> Errors
        {
            get
            {
                return _errors;
            }
        }

        /// <summary>
        /// State of the model builder
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public ModelBuilderStateType BuilderState
        {
            get
            {
                return m_builderState;
            }
        }

        private void SetDatanote(string subkey, string datanote, PXMeta meta)
        {
            if (string.IsNullOrEmpty(subkey))
            {
                meta.Datanote = datanote;
            }
            else
            {
                System.Collections.Specialized.StringCollection sc;
                sc = SplittString(subkey);
                if (sc.Count == 1)
                {
                    // TODO find variable
                    Variable @var;
                    @var = FindVariable(meta, sc[0]);
                    if (@var is not null)
                    {
                        @var.Datanote = datanote;
                    }
                    else
                    {
                        // TODO Log warning
                    }
                }
                else if (sc.Count == 2)
                {
                    Variable @var;
                    @var = FindVariable(meta, sc[0]);
                    if (@var is not null)
                    {
                        ValueType val;
                        val = FindValue(@var, sc[1]);
                        if (val is not null)
                        {
                            val.Datanote = datanote;
                        }
                        else
                        {
                            // TODO log warning
                        }
                    }
                    else
                    {
                        // TODO Log warning
                    }
                }
                else
                {
                    // TODO Log warning
                }

            }

        }

        private void SetMetaId(string subkey, string metaId, PXMeta meta)
        {
            if (string.IsNullOrEmpty(subkey))
            {
                meta.MetaId = metaId;
            }
            else
            {
                System.Collections.Specialized.StringCollection sc;
                sc = SplittString(subkey);
                if (sc.Count == 1)
                {
                    // TODO find variable
                    Variable @var;
                    @var = FindVariable(meta, sc[0]);
                    if (@var is not null)
                    {
                        @var.MetaId = metaId;
                    }
                    else
                    {
                        // TODO Log warning
                    }
                }
                else if (sc.Count == 2)
                {
                    Variable @var;
                    @var = FindVariable(meta, sc[0]);
                    if (@var is not null)
                    {
                        ValueType val;
                        val = FindValue(@var, sc[1]);
                        if (val is not null)
                        {
                            val.MetaId = metaId;
                            @var.HasValueMetaId = true;
                        }
                        else
                        {
                            // TODO log warning
                        }
                    }
                    else
                    {
                        // TODO Log warning
                    }
                }
                else
                {
                    // TODO Log warning
                }

            }

        }
    }

}