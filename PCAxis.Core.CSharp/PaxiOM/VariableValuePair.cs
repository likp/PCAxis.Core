using System;

namespace PCAxis.Paxiom
{

    [Serializable()]
    public class VariableValuePair : System.Runtime.Serialization.ISerializable
    {

        #region Private fields

        private string _variable;
        private string _value;

        #endregion

        #region Constructors

        public VariableValuePair()
        {

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="variableCode">The variable code</param>
        /// <param name="valueCode">The value code</param>
        /// <remarks></remarks>
        public VariableValuePair(string variableCode, string valueCode)
        {
            _variable = variableCode;
            _value = valueCode;
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// The variable code
        /// </summary>
        /// <value>The variable code</value>
        /// <returns>The variable code</returns>
        /// <remarks></remarks>
        public string VariableCode
        {
            get
            {
                return _variable;
            }
            set
            {
                _variable = value;
            }
        }

        /// <summary>
        /// The value code
        /// </summary>
        /// <value>The value code</value>
        /// <returns>The value code</returns>
        /// <remarks></remarks>
        public string ValueCode
        {
            get
            {
                return _value;
            }
            set
            {
                _value = value;
            }
        }

        #endregion

        protected internal VariableValuePair(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            _variable = info.GetString("Variable");
            _value = info.GetString("Value");
        }

        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("Variable", _variable);
            info.AddValue("Value", _value);
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public VariableValuePair CreateCopy()
        {
            VariableValuePair vp;

            // Only Value types right now
            vp = (VariableValuePair)MemberwiseClone();

            // Handle Reference types
            // None at this moment

            return vp;
        }
    }
}