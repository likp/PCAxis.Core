using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualBasic.CompilerServices;
using PCAxis.Paxiom.ClassAttributes;

namespace PCAxis.Paxiom
{

    // Klass som beskriver en variabel
    [Serializable()]
    public class Variable : System.Runtime.Serialization.ISerializable
    {

        #region Protected Members
        protected internal int mLanguageIndex = 0;

        private PXMeta _meta;
        [LanguageDependent()]
        protected internal string[] m_name;
        private string _time;
        private bool _timeVariable = false;
        [LanguageDependent()]
        private string[] _domain;
        private bool _elimination;
        private ValueType _eliminationValue;
        private string _map;
        private int _presentationText = 1; // Text is default (0=Code, 1=Text, 2=Code+Text, 3=Text+Code)
        private bool _doubleColumn = false;
        private Values _values = new Values();
        private PlacementType _placement;
        [LanguageDependent()]
        private Notes[] _notes;
        private bool _isContentVariable = false;
        private string _variableType;
        private Hierarchy _hierarchy;
        private Partitions _partitions = new Partitions();
        private string _code;
        private KeysTypes _keys = KeysTypes.None;
        private ExtendedPropertiesList _extendedProperties = new ExtendedPropertiesList();
        private List<ValueSetInfo> _valueSets = new List<ValueSetInfo>();
        [LanguageDependent()]
        private List<GroupingInfo>[] _groupings;
        private Grouping _currentGrouping;
        private ValueSetInfo _currentValueSet;
        private TimeScaleType _TimeScale = TimeScaleType.NotSet;
        private bool _sortVariable = false;
        private ValueTextOptionType _valueTextOption = ValueTextOptionType.NormalText;

        [LanguageDependent()]
        private string[] _datanote = new string[1];
        [LanguageDependent()]
        private string[] _metaId = new string[1];
        [LanguageDependent()]
        private string[] _hasValueMetaId = new string[1];

        #endregion

        protected internal void SetMeta(PXMeta meta)
        {
            _meta = meta;
        }

        #region Public Properties
        /// <summary>
        /// the meta object that the list is attached to 
        /// </summary>
        /// <value>the meta object that the list is attached to </value>
        /// <returns>the meta object that the list is attached to </returns>
        /// <remarks></remarks>
        public PXMeta Meta
        {
            get
            {
                return _meta;
            }
        }

        /// <summary>
        /// Check to see if the variable have any notes
        /// </summary>
        /// <returns>True if there are any notes in the Notes list</returns>
        /// <remarks></remarks>
        public bool HasNotes()
        {
            if (_notes is null)
            {
                return false;
            }

            if (_notes[mLanguageIndex] is null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Check to see if the variable have any groupings
        /// </summary>
        /// <returns>True if there are any notes in the Groupings list</returns>
        /// <remarks></remarks>
        public bool HasGroupings()
        {
            if (_groupings is null)
            {
                return false;
            }

            if (_groupings[mLanguageIndex] is null)
            {
                return false;
            }

            if (_groupings[mLanguageIndex].Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Check to see if the variable have any value sets
        /// </summary>
        /// <returns>True if there are any notes in the ValueSets list</returns>
        /// <remarks></remarks>
        public bool HasValuesets()
        {
            if (_valueSets is null)
            {
                return false;
            }

            if (_valueSets.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>Returns the variable code</summary>
        /// <value>Model unique code for the variable</value>
        /// <remarks>
        /// This keyword dosn't exisit in the PC-Axis file format.
        /// At the moment the code is the variable name of the 
        /// default language but this may change in the future
        /// </remarks>
        public string Code
        {
            get
            {
                return _code;
            }
        }

        /// <summary>Returns the variables name</summary>
        /// <value>Name of the variable</value>
        public string Name // Implements IPXItem.Name
        {
            get
            {
                // If Me.IsTime Then
                // Select Case TimeScale
                // Case TimeScaleType.Annual
                // Return PxResourceManager.GetResourceManager().GetString("PxcYear", Me.Meta.CurrentLanguage)
                // Case TimeScaleType.Halfyear
                // Return PxResourceManager.GetResourceManager().GetString("PxcHalfyear", Me.Meta.CurrentLanguage)
                // Case TimeScaleType.Quartely
                // Return PxResourceManager.GetResourceManager().GetString("PxcQuarter", Me.Meta.CurrentLanguage)
                // Case TimeScaleType.Monthly
                // Return PxResourceManager.GetResourceManager().GetString("PxcMonth", Me.Meta.CurrentLanguage)
                // Case TimeScaleType.Weekly
                // Return PxResourceManager.GetResourceManager().GetString("PxcWeek", Me.Meta.CurrentLanguage)
                // Case Else
                // Return Me.m_name(mLanguageIndex)
                // End Select
                // Else
                return m_name[mLanguageIndex];
                // End If
            }
            set
            {
                m_name[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Tells if the variable is a time variable or not
        /// </summary>
        /// <value></value>
        /// <returns>True if the variable is a time variable, else false</returns>
        /// <remarks></remarks>
        public bool IsTime
        {
            get
            {
                return _timeVariable;
            }
            set
            {
                _timeVariable = value;
            }
        }

        /// <summary>Time value of the variable</summary>
        /// <value></value>
        public string TimeValue
        {
            get
            {
                return _time;
            }
            set
            {
                // TODO: Create values if there is none
                _time = value;
            }
        }

        /// <summary>
        /// Returns what type of keys that should be used when storing the model as
        /// a PX file in the KEYS format.
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public KeysTypes Keys
        {
            get
            {
                return _keys;
            }
            set
            {
                _keys = value;
            }
        }


        /// <summary>Returns the variable domain</summary>
        /// <value>The doamin of the variable</value>
        public string Domain
        {
            get
            {
                return _domain[mLanguageIndex];
            }
            set
            {
                _domain[mLanguageIndex] = value;
            }
        }

        /// <summary>Returns is the variable can be eliminated</summary>
        /// <value>If the variable can be eliminated</value>
        public bool Elimination
        {
            get
            {
                return _elimination;
            }
            set
            {
                _elimination = value;
            }
        }

        /// <summary>Returns the values selected for elimination</summary>
        /// <value>The elimination value if one have been specified</value>
        public ValueType EliminationValue
        {
            get
            {
                return _eliminationValue;
            }
            set
            {
                _eliminationValue = value;
            }
        }

        /// <summary>Returns the variable map</summary>
        /// <value>The map recommend for the varibale</value>
        public string Map
        {
            get
            {
                return _map;
            }
            set
            {
                _map = value;
            }
        }

        // TODO check if it should be obsolete
        /// <summary>
        /// 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public int PresentationText
        {
            get
            {
                return _presentationText;
            }
            set
            {
                _presentationText = value;
            }
        }

        /// <summary>Returns if the should be separate columns for the codes and the values</summary>
        /// <value>If there should be separet columns for code and values</value>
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

        /// <summary>Returns if the variable is in the stub or in the heading</summary>
        /// <value>The placment of the variable</value>
        public PlacementType Placement
        {
            get
            {
                return _placement;
            }
            set
            {
                _placement = value;
            }
        }

        /// <summary>Returns the values for the variable</summary>
        /// <value>The variable values</value>
        public Values Values
        {
            get
            {
                return _values;
            }
        }

        /// <summary>Checks if the variable is a content variable</summary>
        /// <value>Checks if variable is a content variable</value>
        public bool IsContentVariable
        {
            get
            {
                return _isContentVariable;
            }
            set
            {
                _isContentVariable = value;
            }
        }

        /// <summary>Checks if the variable has a timevalue (TIMEVAL)</summary>
        /// <value>Checks if variable is a time variable</value>
        public bool HasTimeValue
        {
            get
            {
                return !string.IsNullOrEmpty(_time);
            }
        }

        /// <summary>Returns the variable type</summary>
        /// <value>The variable type</value>
        public string VariableType
        {
            get
            {
                return _variableType;
            }
            set
            {
                _variableType = value;
            }
        }

        /// <summary>Returns the variable hirarchy if the variable is hierarcical</summary>
        /// <value>The hierarchy of the variable</value>
        public Hierarchy Hierarchy
        {
            get
            {
                return _hierarchy;
            }
            set
            {
                _hierarchy = value;
            }
        }

        /// <summary>Returns the partiotions of the variable if it is partitioned</summary>
        /// <value>The partitions of the variable</value>
        public Partitions Partitions
        {
            get
            {
                return _partitions;
            }
        }

        /// <summary>Returns the notes for the variable</summary>
        /// <value>Notes for the variable</value>
        public Notes Notes
        {
            get
            {
                if (_notes is null)
                {
                    return null;
                }
                return _notes[mLanguageIndex];
            }
        }

        /// <summary>
        /// Extended properties for the variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public ExtendedPropertiesList ExtendedProperties
        {
            get
            {
                return _extendedProperties;
            }
        }

        /// <summary>
        /// List of available value setsfor the variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public List<ValueSetInfo> ValueSets
        {
            get
            {
                return _valueSets;
            }
        }

        /// <summary>
        /// List of groupings for the variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public List<GroupingInfo> Groupings
        {
            get
            {
                return _groupings[mLanguageIndex];
            }
        }

        /// <summary>
        /// The value set that is currently applied
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public ValueSetInfo CurrentValueSet
        {
            get
            {
                return _currentValueSet;
            }
            set
            {
                _currentValueSet = value;
            }
        }

        /// <summary>
        /// The grouping that is currently applied
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public Grouping CurrentGrouping
        {
            get
            {
                return _currentGrouping;
            }
            set
            {
                _currentGrouping = value;
            }
        }

        /// <summary>
        /// The time scale
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public TimeScaleType TimeScale
        {
            get
            {
                return _TimeScale;
            }
        }

        /// <summary>
        /// Is this a sortvariable? ($$SORT)
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool SortVariable
        {
            get
            {
                return _sortVariable;
            }
            set
            {
                _sortVariable = value;
            }
        }

        /// <summary>
        /// Describes how the value texts are created
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public ValueTextOptionType ValueTextOption
        {
            get
            {
                return _valueTextOption;
            }
            set
            {
                _valueTextOption = value;
            }
        }

        /// <summary>
        /// Datanote is used to indicate that a note exist for the variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Datanote
        {
            get
            {
                return _datanote[mLanguageIndex];
            }
            set
            {
                _datanote[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// A Metadata Id for the variable
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string MetaId
        {
            get
            {
                return _metaId[mLanguageIndex];
            }
            set
            {
                _metaId[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Shows if any of the variable values has got a MetaId
        /// </summary>
        /// <value></value>
        /// <returns>True if one or more values has got a MetaId, else false</returns>
        /// <remarks></remarks>
        public bool HasValueMetaId
        {
            get
            {
                if (string.IsNullOrEmpty(_hasValueMetaId[mLanguageIndex]))
                {
                    return false;
                }
                else
                {
                    return _hasValueMetaId[mLanguageIndex].Equals("true");
                }
            }
            set
            {
                _hasValueMetaId[mLanguageIndex] = value.ToString().ToLower();
            }
        }

        #endregion

        #region Constructor
        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public Variable()
        {
            _values.SetVariable(this);
            m_name = new string[1];
            _domain = new string[1];
            _eliminationValue = null;
            _code = Guid.NewGuid().ToString();
            _groupings = new List<GroupingInfo>[1];
            _hierarchy = new Hierarchy();
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">name of the variable</param>
        /// <param name="placment">variable placment</param>
        /// <remarks></remarks>
        public Variable(string name, PlacementType placment)
        {
            _values.SetVariable(this);
            m_name = new string[1];
            _domain = new string[1];
            _eliminationValue = null;
            m_name[mLanguageIndex] = name;
            _placement = placment;
            _code = name;
            _groupings = new List<GroupingInfo>[1];
            _hierarchy = new Hierarchy();
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">name of the variable</param>
        /// <param name="placment">variable placment</param>
        /// <param name="internalBufferSize">
        /// for how many languages that the 
        /// variable should be dimension for
        /// </param>
        /// <remarks></remarks>
        public Variable(string name, PlacementType placment, int internalBufferSize)
        {
            _values.SetVariable(this);
            m_name = new string[internalBufferSize + 1];
            _domain = new string[internalBufferSize + 1];
            _eliminationValue = null;
            m_name[mLanguageIndex] = name;
            _placement = placment;
            _code = name;
            _groupings = new List<GroupingInfo>[internalBufferSize + 1];
            _hierarchy = new Hierarchy(internalBufferSize);
            _datanote = new string[internalBufferSize + 1];
            _metaId = new string[internalBufferSize + 1];
            _hasValueMetaId = new string[internalBufferSize + 1];
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">name of the variable</param>
        /// ''' <param name="code">the variable code</param>
        /// <param name="placment">variable placment</param>
        /// <param name="internalBufferSize">
        /// for how many languages that the 
        /// variable should be dimension for
        /// </param>
        /// <remarks></remarks>
        public Variable(string name, string code, PlacementType placment, int internalBufferSize)
        {
            _values.SetVariable(this);
            m_name = new string[internalBufferSize + 1];
            _domain = new string[internalBufferSize + 1];
            _eliminationValue = null;
            m_name[mLanguageIndex] = name;
            _placement = placment;
            _code = code;
            _groupings = new List<GroupingInfo>[internalBufferSize + 1];
            _hierarchy = new Hierarchy(internalBufferSize);
            _datanote = new string[internalBufferSize + 1];
            _metaId = new string[internalBufferSize + 1];
            _hasValueMetaId = new string[internalBufferSize + 1];
        }
        #endregion

        #region SetFunctions
        /// <summary>
        /// Sets the code for the variable
        /// </summary>
        /// <param name="code">the code</param>
        /// <remarks></remarks>
        protected internal void SetCode(string code)
        {
            _code = code;
        }

        // TODO: Petros Prio A fixa else om de olika l�ngderna inte �r samma.
        /// <summary>
        /// Creates new values or just theer names if the values already exist
        /// </summary>
        /// <param name="values">name of values</param>
        /// <remarks></remarks>
        protected internal void SetValues(string[] values)
        {
            if (_values.Count == values.Length)
            {
                for (int i = 0, loopTo = _values.Count - 1; i <= loopTo; i++)
                    _values[i].ValueString = values[i];
            }
            else
            {
                int size = m_name.Length - 1;
                foreach (string s in values)
                    _values.Add(new ValueType(s, size));
            }

        }

        /// <summary>
        /// If the variable is a timevariable this method creates the timevalues for each of 
        /// the variables values. 
        /// </summary>
        /// <param name="values">
        /// Array containing the timevalues. The first value in the array shall contain the timescale
        /// type, for example: TLIST(M1). The rest of the values in the array contains the actual timevalues.
        /// </param>
        /// <remarks>
        /// Timevalues can be described in the ways:
        /// 1. Interval
        /// Example:
        /// TimeValue for the variable: TLIST(M1, 199601-200812)
        /// 2. Individual values
        /// Example:
        /// TimeValue for the variable: TLIST(M1), 200610, 200611, 200612, ...
        /// </remarks>
        protected internal void SetTimeValues(string[] values)
        {
            if (string.IsNullOrEmpty(TimeValue))
            {
                return;
            }

            if (!(values.Count() > 1))
            {
                return;
            }

            SetTimeScale(values[0]);

            // Find out in which way timevalues are described
            if (TimeValue.IndexOf("\"-\"") != -1)
            {
                // Timevalues are described as an interval
                SetTimeValuesFromInterval(values);
            }
            // Timevalues are described with individual values
            else if (_values.Count == values.Length - 1 & values.Length > 1)
            {
                for (int i = 0, loopTo = _values.Count - 1; i <= loopTo; i++)
                    _values[i].TimeValue = GetTimeValue(values[i + 1]);
            }

        }

        /// <summary>
        /// Timevalue shall only contain digits.
        /// For example January 1993 shall have the timevalue 199301 and not 1993M01
        /// This method removes any characters in the timevalue
        /// </summary>
        /// <param name="val">The timevalue to strip from characters</param>
        /// <returns>A timevalue without chracters</returns>
        /// <remarks></remarks>
        private string GetTimeValue(string val)
        {
            var timevalue = new System.Text.StringBuilder();

            for (int i = 0, loopTo = val.Length - 1; i <= loopTo; i++)
            {
                if (char.IsDigit(val[i]))
                {
                    timevalue.Append(val[i]);
                }
            }

            return timevalue.ToString();
        }

        /// <summary>
        /// Generates the timevalues when described as an interval in the px-file
        /// </summary>
        /// <param name="values">
        /// Array with the length of 2. The first value contains timescale and the second value the interval.
        /// </param>
        /// <remarks></remarks>
        private void SetTimeValuesFromInterval(string[] values)
        {
            int periods;
            string[] arrPeriods;
            int year;
            int period = 0;
            int endYear;
            int endPeriod = 0;
            var timeValues = new System.Collections.Specialized.StringCollection();
            string timeValue = "";

            // In this case there shall be only two values in the array.
            // The first one contains the timescale type and the second one the interval
            if (values.Count() == 2)
            {
                if (values[1].IndexOf("-") != -1)
                {

                    // Set number of periods for this timescale
                    switch (TimeScale)
                    {
                        case TimeScaleType.Annual:
                            periods = 0;
                            break;
                        case TimeScaleType.Halfyear:
                            periods = 2;
                            break;
                        case TimeScaleType.Monthly:
                            periods = 12;
                            break;
                        case TimeScaleType.Quartely:
                            periods = 4;
                            break;
                        case TimeScaleType.Weekly:
                            periods = 52;
                            break;
                        default:
                            return;
                    }

                    // Find interval...
                    arrPeriods = values[1].Split('-');
                    arrPeriods[1] = arrPeriods[1].TrimEnd(')');
                    year = Conversions.ToInteger(arrPeriods[0].Substring(0, 4));
                    endYear = Conversions.ToInteger(arrPeriods[1].Substring(0, 4));
                    if (TimeScale != TimeScaleType.Annual)
                    {
                        period = Conversions.ToInteger(arrPeriods[0].Substring(4));
                        endPeriod = Conversions.ToInteger(arrPeriods[1].Substring(4));
                    }

                    while (true)
                    {
                        // Continue?
                        if (year > endYear | year == endYear & period > endPeriod)
                        {
                            break;
                        }

                        // Format timevalue...
                        switch (TimeScale)
                        {
                            case TimeScaleType.Annual:
                                timeValue = year.ToString();
                                break;
                            case TimeScaleType.Halfyear:
                                timeValue = year.ToString() + period.ToString();
                                break;
                            case TimeScaleType.Quartely:
                                timeValue = year.ToString() + period.ToString();
                                break;
                            case TimeScaleType.Monthly:
                                timeValue = year.ToString() + period.ToString().PadLeft(2, '0');
                                break;
                            case TimeScaleType.Weekly:
                                timeValue = year.ToString() + period.ToString().PadLeft(2, '0');
                                break;
                        }

                        // Add to collection...
                        timeValues.Add(timeValue);

                        // Increment...
                        if (TimeScale == TimeScaleType.Annual)
                        {
                            year = year + 1;
                        }
                        else if (period == periods)
                        {
                            year = year + 1;
                            period = 1;
                        }
                        else
                        {
                            period = period + 1;
                        }
                    }

                    // Apply timevalues...
                    if (_values.Count == timeValues.Count)
                    {
                        for (int i = 0, loopTo = _values.Count - 1; i <= loopTo; i++)
                            _values[i].TimeValue = timeValues[i];
                    }

                }
            }
        }

        /// <summary>
        /// If the variable is a timevariable this method sets the timescale of the variable.
        /// </summary>
        /// <param name="timeScaleDesc">Contains the timescale part of the variables TimeValue</param>
        /// <remarks></remarks>
        protected internal void SetTimeScale(string timeScaleDesc)
        {
            int start;
            string timeScale = "";

            if (timeScaleDesc.ToLower().IndexOf("tlist(") == -1)
            {
                return;
            }

            start = timeScaleDesc.IndexOf("(") + 1;

            if (timeScaleDesc.Length < start + 2)
            {
                return;
            }

            timeScale = timeScaleDesc.Substring(start, 2);

            switch (timeScale ?? "")
            {
                case "A1":
                    _TimeScale = TimeScaleType.Annual;
                    break;
                case "H1":
                    _TimeScale = TimeScaleType.Halfyear;
                    break;
                case "Q1":
                    _TimeScale = TimeScaleType.Quartely;
                    break;
                case "M1":
                    _TimeScale = TimeScaleType.Monthly;
                    break;
                case "W1":
                    _TimeScale = TimeScaleType.Weekly;
                    break;
                default:
                    return;
            }
        }

        /// <summary>
        /// Sets value codes
        /// </summary>
        /// <param name="codes">the codes</param>
        /// <remarks></remarks>
        protected internal void SetValueCodes(string[] codes)
        {
            // BUG 316: If _values.count = 0 --> Create new values with text and code = code
            if (_values.Count == 0)
            {
                SetValues(codes);
                ValueTextOption = ValueTextOptionType.ValueTextMissing;
            }

            if (_values.Count != codes.Length)
            {
                throw new PXException("", "PxcErrToManyCodes", new object[] { Name });
            }
            for (int index = 0, loopTo = _values.Count - 1; index <= loopTo; index++)
                _values[index].SetCode(codes[index]);
        }

        /// <summary>
        /// Sets the doamin
        /// </summary>
        /// <param name="domain">the domain</param>
        /// <remarks></remarks>
        [Obsolete()]
        protected internal void SetDomain(string domain)
        {
            _domain[mLanguageIndex] = domain;
        }

        /// <summary>
        /// Sets the Elimination and the EliminationValue
        /// </summary>
        /// <param name="elimination">the type of elimination</param>
        /// <remarks>
        /// if YES is passed in as a elimination then Elmimination is set to true 
        /// but no elimination value is set.
        /// </remarks>
        public void SetElimination(string elimination)
        {
            if (string.Compare(elimination.ToUpper(), "NO") == 0)
            {
                _elimination = false;
                return;
            }

            _elimination = true;
            if (string.Compare(elimination, "YES", true) == 0)
            {
                _eliminationValue = null;
            }
            else
            {
                var v = Values.GetByName(elimination);
                _eliminationValue = v;
            }

        }

        /// <summary>
        /// Set the elemination value
        /// </summary>
        /// <param name="code">code of the value</param>
        /// <remarks></remarks>
        public void SetEliminationValue(string code)
        {
            EliminationValue = Values.GetByCode(code);
        }

        [Obsolete()]
        protected internal void SetMap(string map)
        {
            _map = map;
        }

        [Obsolete()]
        protected internal void SetPresText(int presText)
        {
            _presentationText = presText;
        }

        // TODO PETROS check builder how it is used should be done in meta.
        /// <summary>
        /// Marks the variable as a content variable
        /// </summary>
        /// <param name="b"></param>
        /// <remarks></remarks>
        protected internal void SetAsContentVariable(bool b)
        {
            _isContentVariable = b;
        }

        #endregion

        #region Add functions
        /// <summary>
        /// Adds a note to the variable
        /// </summary>
        /// <param name="note">note to add to the Notes list of the variable</param>
        /// <remarks>
        /// One should always use this function to add notes since this 
        /// function reassures that the Notes list is created.
        /// </remarks>
        protected internal void AddNote(Note note)
        {
            if (_notes is null)
            {
                // Me.mNotes = New NoteCollection
                _notes = new Notes[m_name.Length];
            }

            if (_notes[mLanguageIndex] is null)
            {
                _notes[mLanguageIndex] = new Notes();
            }

            _notes[mLanguageIndex].Add(note);
        }

        /// <summary>
        /// Adds a grouping to the variable
        /// </summary>
        /// <param name="groupingInfo">grouping to add to the Grouping list</param>
        /// <remarks>
        /// One should always use this function to add groupings since this 
        /// function reassures that the Groupings list is created.
        /// </remarks>
        public void AddGrouping(GroupingInfo groupingInfo)
        {
            if (_groupings is null)
            {
                _groupings = new List<GroupingInfo>[m_name.Length];
            }

            if (_groupings[mLanguageIndex] is null)
            {
                _groupings[mLanguageIndex] = new List<GroupingInfo>();
            }

            if (!_groupings[mLanguageIndex].Contains(groupingInfo))
            {
                _groupings[mLanguageIndex].Add(groupingInfo);
            }
        }
        #endregion

        #region Public functions

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks>Variable.Values is not included</remarks>
        public Variable CreateCopy()
        {
            Variable newObject;
            newObject = (Variable)MemberwiseClone();
            newObject.SetMeta(null);

            // Handle reference types

            // Handle Name
            newObject.m_name = null;
            if (m_name is not null)
            {
                newObject.m_name = new string[(m_name.Count())];
                for (int i = 0, loopTo = m_name.Count() - 1; i <= loopTo; i++)
                    newObject.m_name[i] = m_name[i];
            }

            // Handle Domain
            newObject._domain = null;
            if (_domain is not null)
            {
                newObject._domain = new string[(_domain.Count())];
                for (int i = 0, loopTo1 = _domain.Count() - 1; i <= loopTo1; i++)
                    newObject._domain[i] = _domain[i];
            }

            // Handle Values
            if (_values is not null)
            {
                newObject._values = _values.CreateCopy();
                newObject._values.SetVariable(newObject);
            }

            // Handle EliminationValue
            newObject._eliminationValue = null;
            if (EliminationValue is not null)
            {
                newObject.SetEliminationValue(EliminationValue.Code);
            }

            // Handle Notes
            newObject._notes = null;
            if (_notes is not null)
            {
                newObject._notes = new Notes[(_notes.Count())];
                for (int i = 0, loopTo2 = _notes.Count() - 1; i <= loopTo2; i++)
                {
                    if (_notes[i] is not null)
                    {
                        newObject._notes[i] = _notes[i].CreateCopy();
                    }
                }
            }

            // Handle Hierarchy
            newObject._hierarchy = null;
            if (_hierarchy is not null)
            {
                newObject._hierarchy = _hierarchy.CreateCopy();
            }

            // Handle Partitions
            newObject._partitions = null;
            if (_partitions is not null)
            {
                newObject._partitions = _partitions.CreateCopy();
            }

            // Handle ExtendedProperties
            newObject._extendedProperties = null;
            if (_extendedProperties is not null)
            {
                newObject._extendedProperties = _extendedProperties.CreateCopy();
            }

            // Handle ValueSets
            newObject._valueSets = null;
            if (_valueSets is not null)
            {
                newObject._valueSets = new List<ValueSetInfo>();
                foreach (ValueSetInfo vsi in _valueSets)
                    newObject._valueSets.Add(vsi.CreateCopy());
            }

            // Handle Groupings
            newObject._groupings = null;
            if (_groupings is not null)
            {
                newObject._groupings = new List<GroupingInfo>[(_groupings.Count())];
                for (int i = 0, loopTo3 = _groupings.Count() - 1; i <= loopTo3; i++)
                {
                    if (_groupings[i] is not null)
                    {
                        newObject._groupings[i] = new List<GroupingInfo>();
                        foreach (GroupingInfo gi in _groupings[i])
                            newObject._groupings[i].Add(gi.CreateCopy());
                    }
                }
            }

            // Handle CurrentGrouping
            newObject._currentGrouping = null;
            if (_currentGrouping is not null)
            {
                newObject._currentGrouping = _currentGrouping.CreateCopy();
            }

            // Handle CurrentValueSet
            newObject._currentValueSet = null;
            if (_currentValueSet is not null)
            {
                newObject._currentValueSet = _currentValueSet.CreateCopy();
            }

            return newObject;
        }

        /// <summary>
        /// Create a deep copy of Me including the Variable.Values
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public Variable CreateCopyWithValues()
        {
            var @var = CreateCopy();

            // Values are copied in the CreateCopy function
            // Dim val As Value

            // For Each value As Value In Me.Values
            // val = value.CreateCopy
            // var.Values.Add(val)
            // Next

            return @var;
        }

        /// <summary>
        /// Builds the Timevalues string
        /// </summary>
        /// <remarks></remarks>
        public void BuildTimeValuesString()
        {
            if (!HasTimeValue)
            {
                TimeValue = "";
                return;
            }

            if (!VerifyTimeValueSeries())
            {
                TimeValue = "";
                return;
            }

            if (Values.Count == 0)
            {
                TimeValue = "";
                return;
            }

            var sb = new System.Text.StringBuilder();

            sb.Append("TLIST(");

            switch (TimeScale)
            {
                case TimeScaleType.Annual:
                    sb.Append("A1");
                    break;
                case TimeScaleType.Halfyear:
                    sb.Append("H1");
                    break;
                case TimeScaleType.Quartely:
                    sb.Append("Q1");
                    break;
                case TimeScaleType.Monthly:
                    sb.Append("M1");
                    break;
                case TimeScaleType.Weekly:
                    sb.Append("W1");
                    break;
                default:
                    TimeValue = "";
                    return;
            }

            sb.Append(")");

            foreach (ValueType value in Values)
                sb.Append(",\"" + value.TimeValue + "\"");

            TimeValue = sb.ToString();
        }

        /// <summary>
        /// If the variable is a timevariable, this method verifies that the timevalues
        /// are a valid timeseries (the values must come in succuession after each other)
        /// </summary>
        /// <returns>True if timevalues are a valid timeseries, else false</returns>
        /// <remarks></remarks>
        private bool VerifyTimeValueSeries()
        {
            int year1;
            int period1;
            int year2;
            int period2;

            if (!HasTimeValue)
            {
                return false;
            }

            if (Values.Count == 0)
            {
                return false;
            }
            else if (Values.Count == 1)
            {
                return true;
            }

            if (string.IsNullOrEmpty(Values[0].TimeValue))
            {
                return false;
            }

            year1 = Conversions.ToInteger(Values[0].TimeValue.Substring(0, 4));

            if (TimeScale == TimeScaleType.NotSet)
            {
                return false;
            }
            else if (TimeScale == TimeScaleType.Annual)
            {
                for (int i = 1, loopTo1 = Values.Count - 1; i <= loopTo1; i++)
                {
                    if (string.IsNullOrEmpty(Values[1].TimeValue))
                    {
                        return false;
                    }

                    year2 = Conversions.ToInteger(Values[i].TimeValue.Substring(0, 4));
                    if (!year2.Equals(year1 + 1))
                    {
                        return false;
                    }
                    year1 = year2;
                }
            }
            else
            {
                period1 = Conversions.ToInteger(Values[0].TimeValue.Substring(4));

                for (int i = 1, loopTo = Values.Count - 1; i <= loopTo; i++)
                {
                    if (string.IsNullOrEmpty(Values[1].TimeValue))
                    {
                        return false;
                    }

                    year2 = Conversions.ToInteger(Values[i].TimeValue.Substring(0, 4));
                    period2 = Conversions.ToInteger(Values[i].TimeValue.Substring(4));

                    if (year2 < year1)
                    {
                        return false;
                    }

                    if (!period2.Equals(period1 + 1))
                    {
                        if (!year2.Equals(year1 + 1))
                        {
                            return false;
                        }

                        if (!period2.Equals(1))
                        {
                            return false;
                        }

                        switch (TimeScale)
                        {
                            case TimeScaleType.Halfyear:
                                if (!period1.Equals(2))
                                {
                                    return false;
                                }

                                break;
                            case TimeScaleType.Monthly:
                                if (!period1.Equals(12))
                                {
                                    return false;
                                }

                                break;
                            case TimeScaleType.Quartely:
                                if (!period1.Equals(4))
                                {
                                    return false;
                                }

                                break;
                            case TimeScaleType.Weekly:
                                if (!(period1.Equals(52) | period1.Equals(53)))
                                {
                                    return false;
                                }

                                break;
                        }
                    }
                    else if (!year2.Equals(year1))
                    {
                        // If periods in succession the year must be the same
                        return false;
                    }

                    year1 = year2;
                    period1 = period2;
                }
            }

            return true;
        }

        #endregion

        #region Language stuff

        protected internal void ResizeLanguageVariables(int size)
        {
            Util.ResizeLanguageDependentFields(this, size);

            for (int i = 0, loopTo = _values.Count - 1; i <= loopTo; i++)
                _values[i].ResizeLanguageVariables(size);
            for (int i = 0, loopTo1 = _valueSets.Count - 1; i <= loopTo1; i++)
                _valueSets[i].ResizeLanguageVariables(size);
            _hierarchy.ResizeLanguageVariables(size);
        }

        /// <summary>
        /// Sets the current language as the default language of the model.
        /// </summary>
        /// <remarks>
        /// </remarks>
        protected internal void SetCurrentLanguageDefault()
        {
            if (mLanguageIndex > 0)
            {
                // Switch text values between current language and the old default language
                Util.SwitchLanguages(this, 0, mLanguageIndex);

                for (int i = 0, loopTo = _values.Count - 1; i <= loopTo; i++)
                    _values[i].SetCurrentLanguageDefault();
                for (int i = 0, loopTo1 = _valueSets.Count - 1; i <= loopTo1; i++)
                    _valueSets[i].SetCurrentLanguageDefault();

                _hierarchy.SetCurrentLanguageDefault();
            }
        }

        protected internal void SetLanguage(int languageIndex)
        {
            mLanguageIndex = languageIndex;
            for (int i = 0, loopTo = _values.Count - 1; i <= loopTo; i++)
                _values[i].SetLanguage(languageIndex);

            for (int i = 0, loopTo1 = _valueSets.Count - 1; i <= loopTo1; i++)
                _valueSets[i].SetLanguage(languageIndex);

            _hierarchy.SetLanguage(languageIndex);
        }

        #endregion

        /// <summary>
        /// Gets a Valueset by the id
        /// </summary>
        /// <param name="Id">id of the valueset</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public ValueSetInfo GetValuesetById(string Id)
        {
            for (int i = 0, loopTo = ValueSets.Count - 1; i <= loopTo; i++)
            {
                if ((Id ?? "") == (ValueSets[i].ID ?? ""))
                {
                    return ValueSets[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Get a GroupingInfo object by its identifier
        /// </summary>
        /// <param name="Id">the id of the GroupingInfo object</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public GroupingInfo GetGroupingInfoById(string Id)
        {
            for (int i = 0, loopTo = Groupings.Count - 1; i <= loopTo; i++)
            {
                if ((Id ?? "") == (Groupings[i].ID ?? ""))
                {
                    return Groupings[i];
                }
            }
            return null;
        }


        /// <summary>
        /// Creates a new empty collection for the values
        /// </summary>
        /// <remarks></remarks>
        public void RecreateValues()
        {
            _values = new Values();
            _values.SetVariable(this);
        }

        /// <summary>
        /// Constructor used by Serialization
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        private Variable(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            m_name = (string[])info.GetValue("Name", typeof(string[]));
            _time = info.GetString("Time");
            _domain = (string[])info.GetValue("Domain", typeof(string[]));
            _map = info.GetString("Map");
            _presentationText = info.GetInt32("PresentationText");
            _doubleColumn = info.GetBoolean("DoubleColumn");
            _placement = (PlacementType)info.GetInt32("Placement");
            _isContentVariable = info.GetBoolean("ContentVariable");
            _variableType = info.GetString("VariableType");
            _values = (Values)info.GetValue("Values", typeof(Values));
            _values.SetVariable(this);
            _notes = (Notes[])info.GetValue("Notes", typeof(Notes[]));
            _partitions = (Partitions)info.GetValue("Partitions", typeof(Partitions));
            _hierarchy = (Hierarchy)info.GetValue("Hierarchy", typeof(Hierarchy));
            _code = info.GetString("Code");
            _elimination = info.GetBoolean("Elimination");
            string c = info.GetString("EliminationValue");
            if (!string.IsNullOrEmpty(c))
            {
                _eliminationValue = _values.GetByCode(c);
            }

        }

        /// <summary>
        /// Serialization functionality
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("Name", m_name); // array
            info.AddValue("Time", _time);
            info.AddValue("Domain", _domain); // array
            info.AddValue("Map", _map);
            info.AddValue("PresentationText", _presentationText);
            info.AddValue("DoubleColumn", _doubleColumn);
            info.AddValue("Placement", (int)_placement);
            info.AddValue("ContentVariable", _isContentVariable);
            info.AddValue("VariableType", _variableType);
            info.AddValue("Values", _values);
            info.AddValue("Notes", _notes); // array
            info.AddValue("Partitions", _partitions);
            info.AddValue("Hierarchy", _hierarchy);
            info.AddValue("Code", _code);
            info.AddValue("Elimination", _elimination);
            if (_eliminationValue is not null)
            {
                info.AddValue("EliminationValue", _eliminationValue.Code); // array
            }
            else
            {
                info.AddValue("EliminationValue", "");
            } // array

        }

    }




}