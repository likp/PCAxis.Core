using System;
using System.Collections.Generic;
using PCAxis.Paxiom.Parsers;

namespace PCAxis.Paxiom
{

    public class PXFileBuilder : PXFileModelBuilderAdpater, PlugIn.IPlugIn
    {

        private static log4net.ILog Logger = log4net.LogManager.GetLogger(typeof(PXFileBuilder));

        #region Private members
        private PlugIn.IPlugInHost _host;
        private Dictionary<string, Variable> _originalGroupedVariables;
        private Dictionary<string, GroupingIncludesType> _groupingIncludes;
        private IPXFileParserFactory m_parserFactory;

        public PXFileBuilder()
        {
            m_parserFactory = new PXFileParserFactory();
        }

        public PXFileBuilder(IPXFileParserFactory parserFactory)
        {
            m_parserFactory = parserFactory;
        }


        // Private _groupingInclude As GroupingIncludesType
        #endregion

        /// <summary>
        /// Set the path to the PX-file to build PX-model from
        /// </summary>
        /// <param name="path">The path to the PX-file</param>
        /// <remarks></remarks>
        public override void SetPath(string path)
        {
            if (Logger.IsDebugEnabled)
            {
                Logger.Debug("SetPath=" + path.ToString());
            }

            m_path = path;

            PXFileParser parser;
            parser = m_parserFactory.Create();

            parser.SetPath(path.ToString());
            m_parser = parser;

        }

        protected internal override void SetMeta(string keyword, string subkey, System.Collections.Specialized.StringCollection values, PXMeta meta, bool isDefaultLanguage)
        {
            switch (keyword ?? "")
            {
                // Case PXKeywords.NOTE, _
                // PXKeywords.NOTEX, _
                // PXKeywords.VALUENOTE, _
                // PXKeywords.VALUENOTEX, _
                // PXKeywords.CELLNOTE, _
                // PXKeywords.CELLNOTEX
                // 
                // Dim val As String = values(0).Replace("#", ControlChars.CrLf)
                // values.Clear()
                // values.Add(val)
                // MyBase.SetMeta(keyword, subkey, values, meta, isDefaultLanguage)
                case PXKeywords.PRESTEXT:
                    // Only allow PRESTEXT=0, PRESTEXT=2 and PRESTEXT=3 when AXIS-VERSION is 2010 or higher
                    if (values[0].Equals("0") | values[0].Equals("2") | values[0].Equals("3"))
                    {
                        int version;

                        if (!int.TryParse(meta.AxisVersion, out version))
                        {
                            Errors.Add(new BuilderMessage("PxcErr162"));
                            return;
                        }
                        else if (version < 2010)
                        {
                            Errors.Add(new BuilderMessage("PxcErr162"));
                            return;
                        }
                    }

                    base.SetMeta(keyword, subkey, values, meta, isDefaultLanguage);
                    break;
                default:
                    base.SetMeta(keyword, subkey, values, meta, isDefaultLanguage);
                    break;
            }

        }

        /// <summary>
        /// Build PX model meta part
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public override bool BuildForSelection()
        {
            m_builderState = ModelBuilderStateType.BuildingForSelection;

            try
            {
                if (!base.BuildForSelection())
                {
                    return false;
                }
            }
            catch (PXModelParserException ex)
            {
                Errors.Add(new BuilderMessage(ex.Message));
                return false;
            }


            m_model.Meta.MainTable = m_path;

            var f = new System.IO.FileInfo(m_path);
            string dirPath = System.IO.Path.GetDirectoryName(m_path);

            // Load groupings for variables
            var groupReg = GroupRegistry.GetRegistry();
            if (groupReg.GroupingsLoaded)
            {

                int currentLanguageIndex = Model.Meta.CurrentLanguageIndex;

                for (int i = 0, loopTo = Model.Meta.NumberOfLanguages - 1; i <= loopTo; i++)
                {
                    Model.Meta.SetLanguage(i);

                    foreach (Variable variable in Model.Meta.Variables)
                    {
                        // Load groupings from this directory to the Group registry
                        groupReg.LoadGroupingsForPathAndDomain(f.DirectoryName, variable.Domain);

                        // Add groupings from this directory to the variable
                        foreach (GroupingInfo groupInfo in groupReg.GetGroupingsFromPath(variable.Domain, dirPath))
                            variable.AddGrouping(groupInfo);

                        // Groupings from the local directory overrides groupings from the default directory
                        // ==> Only add groupings from the default directory if no groupings are previously
                        // added to the variable
                        if (!variable.HasGroupings())
                        {
                            // Add default groupings to the variable
                            foreach (GroupingInfo groupInfo in groupReg.GetDefaultGroupings(variable.Domain))
                                variable.AddGrouping(groupInfo);
                        }
                    }
                }

                Model.Meta.SetLanguage(currentLanguageIndex);

            }

            if (m_preferredLanguage is not null)
            {
                Model.Meta.SetPreferredLanguage(m_preferredLanguage);
            }

            m_builderState = ModelBuilderStateType.BuildForSelection;
            return true;
        }

        /// <summary>
        /// PXFileBuilder only supports one valueset and that is _ALL_ which means that the variable
        /// values shall be restored to the original ones
        /// </summary>
        /// <param name="variableCode"></param>
        /// <param name="valueSet"></param>
        public override void ApplyValueSet(string variableCode, ValueSetInfo valueSet)
        {

            if (!valueSet.ID.Equals("_ALL_"))
            {
                throw new PXException("Cannot apply valueset for PX-file table");
            }

            if (_originalGroupedVariables is not null && _originalGroupedVariables.ContainsKey(variableCode))
            {

                // Get the variable to restore values for
                var @var = Model.Meta.Variables.GetByCode(variableCode);
                // Get the stored original variable 
                var varOriginal = _originalGroupedVariables[variableCode];

                @var.CurrentGrouping = null;
                @var.CurrentValueSet = null;

                // Create the new values
                @var.RecreateValues();

                foreach (ValueType val in varOriginal.Values)
                {
                    var orgVal = val.CreateCopy();
                    @var.Values.Add(val);
                }

                // Variable is no longer grouped
                _originalGroupedVariables.Remove(variableCode);
            }
        }

        /// <summary>
        /// Applies the selected grouping on the selected variable
        /// </summary>
        /// <param name="variableCode">Code of the variable</param>
        /// <param name="groupingInfo">Grouping to apply</param>
        /// <param name="include">Type of values that will be included (grouped values, single values)</param>
        /// <remarks></remarks>
        public override void ApplyGrouping(string variableCode, GroupingInfo groupingInfo, GroupingIncludesType include)
        {
            var grouping = GroupRegistry.GetRegistry().GetGrouping(groupingInfo);

            // Set how the grouping shall be displayed (always aggregated values for PX-file groupings) 
            grouping.GroupPres = include;

            var @var = Model.Meta.Variables.GetByCode(variableCode);
            var valueCodes = new List<string>(); // List of added values. Asserts that two values with the same code is not added. All value codes must be unique!

            if (grouping is null)
            {
                return;
            }

            // If var.CurrentGrouping Is Nothing Then


            // Create a copy of the original variable and store it. It will be used when the aggregated 
            // values are calculated in BuildForPresentation.
            var varOriginal = @var.CreateCopyWithValues();
            StoreOriginalGroupedVariable(varOriginal, include);

            @var.CurrentGrouping = grouping;

            // Create the new values
            @var.RecreateValues();
            foreach (Group @group in grouping.Groups)
            {
                ValueType val;

                if (include == GroupingIncludesType.AggregatedValues | include == GroupingIncludesType.All)
                {
                    if (!valueCodes.Contains(group.GroupCode))
                    {
                        valueCodes.Add(group.GroupCode);
                        val = new ValueType();
                        PaxiomUtil.SetCode(val, group.GroupCode);
                        val.ValueString = group.Name;
                        @var.Values.Add(val);
                    }
                }

                if (include == GroupingIncludesType.SingleValues | include == GroupingIncludesType.All)
                {
                    foreach (GroupChildValue child in group.ChildCodes)
                    {
                        if (!valueCodes.Contains(child.Code))
                        {
                            valueCodes.Add(child.Code);
                            val = new ValueType();
                            PaxiomUtil.SetCode(val, child.Code);
                            val.ValueString = child.Name;
                            @var.Values.Add(val);
                        }
                    }
                }

            }
            // Remove hiearchy after grouping
            if (@var.Hierarchy.IsHierarchy)
            {
                @var.Hierarchy.RootLevel = null;
            }

            // Remove elimination for variable 
            @var.Elimination = false;
            @var.EliminationValue = null;


            // End If

            if (Model.Meta.NumberOfLanguages > 1)
            {
                // Model no longer multilingual after grouping has been selected

                int lang = Model.Meta.CurrentLanguageIndex;

                // Remove languages from model
                Model.Meta.DeleteAllLanguagesExceptCurrent();

                // Also remove languages from original variables stored in builder
                foreach (Variable v in _originalGroupedVariables.Values)
                    VariableHelper.DeleteAllLanguagesExceptOne(v, lang);
            }

        }

        public override bool BuildForPresentation(Selection[] selection)
        {
            bool performGrouping = false;
            Variable variable;
            Variables groupedVariables = null;
            Variable varOriginal;
            System.Collections.Specialized.StringCollection selectedValues;
            Grouping grouping;
            Selection sel = null;
            int missingValues = 0;

            m_builderState = ModelBuilderStateType.BuildingForPresentation;

            // Contains the values for the grouped variables
            // Key = variable code
            // Value list of values
            var groupingValues = new Dictionary<string, List<ValueType>>();

            Errors.Clear();
            Warnings.Clear();

            if (Model.Meta.Variables.HasGroupingsApplied())
            {
                // Grouping is applied to at least one of the variables.
                performGrouping = true;

                groupedVariables = new Variables();

                for (int i = 0, loopTo = Model.Meta.Variables.Count - 1; i <= loopTo; i++)
                {
                    variable = Model.Meta.Variables[i];

                    if (variable.CurrentGrouping is not null)
                    {

                        // 1. Substitue the grouped variable with the stored original variable
                        // -------------------------------------------------------------------

                        // Get the stored original variable - This object instance is the resulting variable object
                        varOriginal = _originalGroupedVariables[variable.Code];

                        // Apply some grouping rules on the variable:
                        // 1. Remove DOMAIN for the variable - cannot be grouped as before
                        varOriginal.Domain = null;
                        // 2. Remove/change MAP
                        if (!string.IsNullOrEmpty(variable.CurrentGrouping.Map))
                        {
                            varOriginal.Map = variable.CurrentGrouping.Map;
                        }
                        else
                        {
                            varOriginal.Map = null;
                        }

                        // Substitute variables
                        SubstituteVariablesInModel(variable, varOriginal);

                        // Add the substituted grouped variable to the collection
                        groupedVariables.Add(variable);


                        // 2. Remove unused values in the grouped variable 
                        // (have to do this to get the SumGrouping-operation to work correctly)
                        // -----------------------------------------------------------------------

                        // Find selection for the variable
                        foreach (Selection s in selection)
                        {
                            if (s.VariableCode.Equals(variable.Code))
                            {
                                sel = s;
                                break;
                            }
                        }

                        if (sel is null)
                        {
                            throw new PXException("Selection missing for variable");
                        }

                        // Save values so we can restore them to the variable if somethings goes wrong during grouping
                        var lst = new List<ValueType>();
                        for (int j = 0, loopTo1 = variable.Values.Count - 1; j <= loopTo1; j++)
                            // originalValues.Add(variable.Values(j))
                            lst.Add(variable.Values[j]);
                        groupingValues.Add(variable.Code, lst);

                        bool usedValue;
                        for (int j = variable.Values.Count - 1; j >= 0; j -= 1)
                        {
                            usedValue = false;
                            foreach (string selectedValue in sel.ValueCodes)
                            {
                                if (variable.Values[j].Code.Equals(selectedValue))
                                {
                                    usedValue = true;
                                    break;
                                }
                            }

                            if (!usedValue)
                            {
                                variable.Values.RemoveAt(j);
                            }
                        }

                        // 3. Rebuild the selection to contain all the childcodes for the selected groups
                        // plus all the single values
                        // ------------------------------------------------------------------------------

                        if (sel.VariableCode.Equals(variable.Code))
                        {
                            selectedValues = new System.Collections.Specialized.StringCollection();
                            grouping = variable.CurrentGrouping;

                            bool added;
                            foreach (string selectedValue in sel.ValueCodes)
                            {
                                added = false;

                                // Is it a group?
                                foreach (Group @group in grouping.Groups)
                                {
                                    if (selectedValue.Equals(group.GroupCode))
                                    {
                                        foreach (GroupChildValue child in group.ChildCodes)
                                        {
                                            if (!varOriginal.Values.IsCodesFictional)
                                            {
                                                if (!selectedValues.Contains(child.Code))
                                                {
                                                    // Check that the childvalue really exist in the original variable
                                                    if (varOriginal.Values.GetByCode(child.Code) is not null)
                                                    {
                                                        selectedValues.Add(child.Code);
                                                    }
                                                    else
                                                    {
                                                        missingValues = missingValues + 1;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                // Translate codes of values in the group to the fictional codes of the variable
                                                var tmpVal = varOriginal.Values.GetByName(child.Code);
                                                if (tmpVal is not null)
                                                {
                                                    selectedValues.Add(tmpVal.Code);
                                                }
                                                else
                                                {
                                                    missingValues = missingValues + 1;
                                                }
                                            }
                                            added = true;
                                        }
                                        break;
                                    }
                                }

                                // Not a group - add a single value
                                if (!added)
                                {
                                    if (!selectedValues.Contains(selectedValue))
                                    {
                                        selectedValues.Add(selectedValue);
                                    }
                                }
                            }

                            sel.ValueCodes.Clear();
                            foreach (string selectedValue in selectedValues)
                                sel.ValueCodes.Add(selectedValue);

                            if (sel.ValueCodes.Count == 0)
                            {
                                // The grouped variable contains no values 
                                // Restore values for all grouped variables and create error message
                                foreach (Variable @var in groupedVariables)
                                {
                                    // Substitute variables
                                    SubstituteVariablesInModel(_originalGroupedVariables[@var.Code], @var);

                                    // Restore the grouped values to the variable
                                    @var.Values.Clear();
                                    for (int j = 0, loopTo2 = groupingValues[@var.Code].Count - 1; j <= loopTo2; j++)
                                        @var.Values.Add(groupingValues[@var.Code][j]);
                                }

                                Errors.Add(new BuilderMessage("PxcGroupingVariableWithNoValues", new object[] { variable.Name }));
                                break;
                            }
                        }
                    }
                }

                if (missingValues > 0)
                {
                    Warnings.Add(new BuilderMessage("PxcGroupedValuesMissing", new object[] { missingValues }));
                }
            }

            if (Errors.Count > 0)
            {
                Logger.WarnFormat("Fatal error when building for presentation");
                m_builderState = ModelBuilderStateType.BuildForSelection;
                return false;
            }

            if (!base.BuildForPresentation(selection))
            {
                m_builderState = ModelBuilderStateType.BuildForSelection;
                return false;
            }

            // Execute grouping
            if (performGrouping)
            {
                var sumGroupOp = new Operations.SumGrouping();
                var sumGroupDescription = new Operations.SumGroupingDescription();
                var groupingIncludes = new List<GroupingIncludesType>();

                sumGroupDescription.GroupVariables = groupedVariables;

                foreach (Variable @var in groupedVariables)
                    groupingIncludes.Add(_groupingIncludes[@var.Code]);

                sumGroupDescription.KeepValues = groupingIncludes;
                m_model = sumGroupOp.Execute(Model, sumGroupDescription);
            }

            m_builderState = ModelBuilderStateType.BuildForPresentation;

            if (m_parser is not null && typeof(IDisposable).IsAssignableFrom(m_parser.GetType()))
            {
                ((IDisposable)m_parser).Dispose();
            }

            return true;
        }


        /// <summary>
        /// Substitutes variables in variables collection
        /// </summary>
        /// <param name="variables">The variable collection</param>
        /// <param name="oldVar">The old variable in the collection that will be replaced</param>
        /// <param name="newVar">The new variable</param>
        /// <remarks></remarks>
        private void SubstituteVariables(Variables variables, Variable oldVar, Variable newVar)
        {
            int index;

            index = variables.IndexOf(oldVar);
            variables.RemoveAt(index);
            variables.Insert(index, newVar);
        }

        private void SubstituteVariablesInModel(Variable oldVar, Variable newVar)
        {
            // Substitute variables
            if (oldVar.Placement == PlacementType.Heading)
            {
                SubstituteVariables(Model.Meta.Heading, oldVar, newVar);
            }
            else
            {
                SubstituteVariables(Model.Meta.Stub, oldVar, newVar);
            }

            SubstituteVariables(Model.Meta.Variables, oldVar, newVar);
        }

        /// <summary>
        /// Adds the variable to the internal dictionary containing the original versions 
        /// (before they where grouped) of the grouped variables.
        /// </summary>
        /// <param name="variable">The original variable</param>
        /// <remarks></remarks>
        private void StoreOriginalGroupedVariable(Variable variable, GroupingIncludesType include)
        {
            if (_originalGroupedVariables is null)
            {
                _originalGroupedVariables = new Dictionary<string, Variable>();
            }
            if (!_originalGroupedVariables.ContainsKey(variable.Code))
            {
                _originalGroupedVariables.Add(variable.Code, variable);
            }

            if (_groupingIncludes is null)
            {
                _groupingIncludes = new Dictionary<string, GroupingIncludesType>();
            }
            if (!_groupingIncludes.ContainsKey(variable.Code))
            {
                _groupingIncludes.Add(variable.Code, include);
            }
        }

        #region Plugin implementation

        public string Description
        {
            get
            {
                return "Model builder from the PX-file format";
            }
        }

        public Guid Id
        {
            get
            {
                return new Guid("B8ACBF13-4512-48a0-981B-B55A25A46E80");
            }
        }

        public void Initialize(PlugIn.IPlugInHost host, Dictionary<string, string> configuration)
        {
            _host = host;
        }

        public string Name
        {
            get
            {
                return "PXFileBuilder";
            }
        }

        public void Terminate()
        {

        }

        #endregion

        ~PXFileBuilder()
        {
        }
    }

}