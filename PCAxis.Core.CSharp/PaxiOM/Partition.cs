using System;
using System.Linq;

namespace PCAxis.Paxiom
{

    [Serializable()]
    public class Partition : System.Runtime.Serialization.ISerializable
    {


        #region Private fields
        private int mLanguageIndex = 0;

        private string[] _name;
        private int _startIndex;
        private int _length;

        #endregion

        #region Public properties

        public string Name // Implements IPXItem.Name
        {
            get
            {
                return _name[mLanguageIndex];
            }
            set
            {
                _name[mLanguageIndex] = value;
            }
        }

        public int StartIndex
        {
            get
            {
                return _startIndex;
            }
            set
            {
                _startIndex = value;
            }
        }


        public int Length
        {
            get
            {
                return _length;
            }
            set
            {
                _length = value;
            }
        }

        #endregion

        /// <summary>
        /// Empty constructor
        /// </summary>
        /// <remarks></remarks>
        public Partition()
        {
            _name = new string[1];
        }

        /// <summary>
        /// Constructor for initializing the _name array with internalBufferSize
        /// </summary>
        /// <param name="internalBufferSize"></param>
        /// <remarks></remarks>
        public Partition(int internalBufferSize)
        {
            _name = new string[internalBufferSize + 1];
        }

        /// <summary>
        /// Constructor used by Serialization
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        private Partition(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            _name = (string[])info.GetValue("Name", typeof(string[]));
            _startIndex = info.GetInt32("StartIndex");
            _length = info.GetInt32("Length");
        }

        /// <summary>
        /// Functionality used by Serialization
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("Name", _name); // array
            info.AddValue("StartIndex", _startIndex);
            info.AddValue("Length", _length);
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public Partition CreateCopy()
        {
            Partition newObject;

            newObject = (Partition)MemberwiseClone();

            // Handle reference types
            newObject._name = null;
            if (_name is not null)
            {
                newObject._name = new string[(_name.Count())];
                for (int i = 0, loopTo = _name.Count() - 1; i <= loopTo; i++)
                    newObject._name[i] = _name[i];
            }
            return newObject;
        }
    }

}