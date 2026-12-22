using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Hierarcy level 
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class HierarchyLevel : System.Runtime.Serialization.ISerializable
    {

        #region Private flieds

        private string _code;
        private HierarchyLevels _children = new HierarchyLevels();

        #endregion

        #region Public properties

        /// <summary>
        /// The value code for the hierarchy level
        /// </summary>
        /// <value>The value code for the hierarchy level</value>
        /// <returns>The value code for the hierarchy level</returns>
        /// <remarks></remarks>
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

        /// <summary>
        /// list of sub hierarchies
        /// </summary>
        /// <value>list of sub hierarchies</value>
        /// <returns>list of sub hierarchies</returns>
        /// <remarks></remarks>
        public HierarchyLevels Children
        {
            get
            {
                return _children;
            }
            set
            {
                _children = value;
            }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="code">the value code for the level</param>
        /// <remarks></remarks>
        public HierarchyLevel(string code)
        {
            _code = code;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public HierarchyLevel()
        {

        }

        #endregion

        /// <summary>
        /// Constructor used by Serialization
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        private HierarchyLevel(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            _code = info.GetString("Code");
            _children = (HierarchyLevels)info.GetValue("Children", typeof(HierarchyLevels));
        }

        /// <summary>
        /// Add object data to SerializationInfo
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("Code", _code);
            info.AddValue("Children", _children);
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public HierarchyLevel CreateCopy()
        {
            HierarchyLevel newObject;

            newObject = (HierarchyLevel)MemberwiseClone();

            // Handle reference types
            newObject._children = null;
            if (_children is not null)
            {
                newObject._children = _children.CreateCopy();
            }

            return newObject;
        }
    }

}