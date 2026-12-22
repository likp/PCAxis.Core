using System.Collections.Generic;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Represents a valueset
    /// </summary>
    /// <remarks></remarks>
    public class Valueset
    {

        private string _name;
        private string _prestext;
        private List<GroupingInfo> _groupings = new List<GroupingInfo>();
        private Dictionary<string, string> _values = new Dictionary<string, string>();

        public class ValueSetValue
        {
            private string _code;
            private string _text;

            public string Code
            {
                get
                {
                    return _code;
                }
                set
                {
                    _code = value;
                }
            }

            public string Text
            {
                get
                {
                    return _text;
                }
                set
                {
                    _text = value;
                }
            }

            /// <summary>
            /// Creates a deep copy of the ValueSetValue object instance
            /// </summary>
            /// <returns>A deep copy of the ValueSet object instance</returns>
            /// <remarks></remarks>
            public ValueSetValue CreateCopy()
            {
                ValueSetValue vsv;

                vsv = (ValueSetValue)MemberwiseClone();

                return vsv;
            }
        }

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }

        public string Prestext
        {
            get
            {
                return _prestext;
            }
            set
            {
                _prestext = value;
            }
        }

        public List<GroupingInfo> Groupings
        {
            get
            {
                return _groupings;
            }
            set
            {
                _groupings = value;
            }
        }

        public Dictionary<string, string> Values
        {
            get
            {
                return _values;
            }
            set
            {
                _values = value;
            }
        }

        /// <summary>
        /// Creates a deep copy of the Valueset object instance
        /// </summary>
        /// <returns>A deep copy of the Valueset object instance</returns>
        /// <remarks></remarks>
        public Valueset CreateCopy()
        {
            Valueset valueset;

            valueset = (Valueset)MemberwiseClone();
            valueset._groupings = new List<GroupingInfo>();
            foreach (GroupingInfo gi in Groupings)
                valueset._groupings.Add(gi.CreateCopy());

            valueset._values = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> kvp in Values)
                valueset._values.Add(kvp.Key, kvp.Value);

            return valueset;
        }
    }
}