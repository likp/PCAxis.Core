using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// List of Value
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class Values : List<ValueType>, System.Runtime.Serialization.ISerializable
    {

        private Variable _variable;


        /// <summary>
        /// Sets the varaiable that the list is attached to
        /// </summary>
        /// <param name="variable"></param>
        /// <remarks></remarks>
        protected internal void SetVariable(Variable variable)
        {
            _variable = variable;

            foreach (ValueType value in this)
                value.SetVariable(variable);
        }

        /// <summary>
        /// The variable that the list is attached to
        /// </summary>
        /// <value>The variable that the list is attached to</value>
        /// <returns>The variable that the list is attached to</returns>
        /// <remarks></remarks>
        public Variable Variable
        {
            get
            {
                return _variable;
            }
        }

        /// <summary>
        /// Adds a value to the list
        /// </summary>
        /// <param name="item">the value</param>
        /// <remarks></remarks>
        public new void Add(ValueType item)
        {
            base.Add(item);
            item.SetVariable(Variable);
        }

        /// <summary>
        /// Inserts a value to the list
        /// </summary>
        /// <param name="index">index of the position where to insert the value</param>
        /// <param name="item">the value</param>
        /// <remarks></remarks>
        public new void Insert(int index, ValueType item)
        {
            base.Insert(index, item);
            item.SetVariable(Variable);
        }

        /// <summary>
        /// inserts a values to the list
        /// </summary>
        /// <param name="index">index of the position where to insert the values</param>
        /// <param name="range">the values</param>
        /// <remarks></remarks>
        public new void InsertRange(int index, IEnumerable<ValueType> range)
        {
            base.InsertRange(index, range);
            foreach (ValueType v in range)
                v.SetVariable(Variable);
        }

        /// <summary>
        /// Removes the values from the list
        /// </summary>
        /// <param name="item">item to remove</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public new bool Remove(ValueType item)
        {
            item.SetVariable(null);
            return base.Remove(item);
        }

        /// <summary>
        /// Removes a item at a specific psosition
        /// </summary>
        /// <param name="index">the index of the item</param>
        /// <remarks></remarks>
        public new void RemoveAt(int index)
        {
            this[index].SetVariable(null);
            base.RemoveAt(index);
        }

        /// <summary>
        /// Removes a range of items
        /// </summary>
        /// <param name="index">start index of the range</param>
        /// <param name="count">number of items that should be removed</param>
        /// <remarks></remarks>
        public new void RemoveRange(int index, int count)
        {
            for (int i = index, loopTo = index + count - 1; i <= loopTo; i++)
                this[i].SetVariable(null);
            base.RemoveRange(index, count);
        }

        /// <summary>
        /// Removes all items from the list
        /// </summary>
        /// <param name="match">predicated for removal</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public new int RemoveAll(Predicate<ValueType> match)
        {
            foreach (ValueType v in this)
            {
                if (match(v))
                {
                    v.SetVariable(null);
                }
            }
            return base.RemoveAll(match);
        }

        /// <summary>
        /// Clears the list
        /// </summary>
        /// <remarks></remarks>
        public new void Clear()
        {
            foreach (ValueType v in this)
                v.SetVariable(null);
            base.Clear();
        }

        [Obsolete("Use CreateCopy")]
        public Values Clone()
        {
            var m = new MemoryStream();
            var b = new BinaryFormatter();
            b.Serialize(m, this);
            m.Position = 0L;
            return (Values)b.Deserialize(m);
        }

        /// <summary>
        /// Get a value by value name
        /// </summary>
        /// <param name="name">name of the value</param>
        /// <returns>a value</returns>
        /// <remarks>if no value is found then Nothing/null will be returned</remarks>
        public ValueType GetByName(string name)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((name ?? "") == (this[i].ValueString ?? ""))
                {
                    return this[i];
                }
            }
            return null;
        }

        public List<ValueType> SearchInValue(string stringToSearchFor)
        {
            var fw = new FindWrapper(stringToSearchFor);
            return FindAll(fw.FindInValue);
        }

        public List<ValueType> SearchInBeginningOfValue(string stringToSearchFor)
        {
            var fw = new FindWrapper(stringToSearchFor);
            return FindAll(fw.FindInBeginningOfValue);
        }

        public List<ValueType> SearchInCode(string stringToSearchFor)
        {
            var fw = new FindWrapper(stringToSearchFor);
            return FindAll(fw.FindInCode);
        }

        public List<ValueType> SearchInBeginningOfCode(string stringToSearchFor)
        {
            var fw = new FindWrapper(stringToSearchFor);
            return FindAll(fw.FindInBeginningOfCode);
        }

        /// <summary>
        /// Gets a value by code
        /// </summary>
        /// <param name="code">the code</param>
        /// <returns>a value</returns>
        /// <remarks>If no value is found Nothing/null will be returned</remarks>
        public ValueType GetByCode(string code)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((code ?? "") == (this[i].Code ?? ""))
                {
                    return this[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Gets index of value with specified code
        /// </summary>
        /// <param name="code">the code</param>
        /// <returns>the index of the value</returns>
        /// <remarks>If no value is found -1 will be returned</remarks>
        public int GetIndexByCode(string code)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((code ?? "") == (this[i].Code ?? ""))
                {
                    return i;
                }
            }
            return -1;
        }
        /// <summary>
        /// Gets index of value with specified name
        /// </summary>
        /// <param name="code">the code</param>
        /// <returns>the index of the value</returns>
        /// <remarks>If no value is found -1 will be returned</remarks>
        public int GetIndexByName(string code)
        {
            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if ((code ?? "") == (this[i].ValueString ?? ""))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Creates a deep copy of the collection
        /// </summary>
        /// <returns>a deep copy of the collection</returns>
        /// <remarks></remarks>
        public Values CreateCopy()
        {
            var newObject = new Values();

            // Cannot do this one for .NET objects
            // newObject = CType(Me.MemberwiseClone(), Values) ' Copy the value types

            // Handle value types
            newObject._CodeIsFictional = _CodeIsFictional;

            // Handle reference types
            foreach (ValueType v in this)
                newObject.Add(v.CreateCopy());

            newObject.SetVariable(null);

            return newObject;
        }

        /// <summay>
        /// Checks if the values in the collection have codes
        /// </summay>
        /// <returns>Returns True if there is codes for the values otherwise False</returns>
        /// <remark>If the codes are generated fictional then the property will return False. 
        /// The way to determine if the values have codes is by checking if the first value 
        /// in the collection have a code.
        /// </remark>
        public bool ValuesHaveCodes
        {
            get
            {
                if (_CodeIsFictional)
                {
                    return false;
                }

                if (Count > 0)
                {
                    if (string.IsNullOrEmpty(this[0].Code))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                // There is no values return false
                return false;
            }
        }

        private bool _CodeIsFictional = false;

        /// <summary>
        /// Returns if the codes are fictinal
        /// </summary>
        /// <value>If the codes are fictional/genereted</value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool IsCodesFictional
        {
            get
            {
                return _CodeIsFictional;
            }
        }

        /// <summary>
        /// Sets fictional codes to the values
        /// </summary>
        /// <remark>
        /// If the values already contains codes, even fictional nothing is done to the values
        /// </remark>
        public void SetFictionalCodes()
        {
            // The codes is already fictional
            if (_CodeIsFictional)
            {
                // Check and see if there are any new Values that need codes
                // Start new ValueCodes from Max + 1
                var valuesWithoutCode = new List<ValueType>();
                int newCode = -1;
                int tmpCode = -1;
                for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
                {
                    if (string.IsNullOrEmpty(this[i].Code))
                    {
                        // Add to list that we will loop below
                        valuesWithoutCode.Add(this[i]);
                    }
                    else
                    {
                        // Keep track of Max code
                        tmpCode = Convert.ToInt32(this[i].Code);
                        if (tmpCode > newCode)
                        {
                            newCode = tmpCode;
                        }
                    }
                }
                // Add 1 to newCode (Max code + 1 --> next code in sequence)
                newCode = newCode + 1;
                // now loop and set code(s)
                foreach (ValueType v in valuesWithoutCode)
                {
                    v.SetCode(newCode.ToString());
                    newCode = newCode + 1;
                }
            }

            // Checks to see if there is any values
            else if (Count > 0)
            {
                // Checks that there is no ordenary codes
                if (string.IsNullOrEmpty(this[0].Code))
                {
                    for (int i = 0, loopTo1 = Count - 1; i <= loopTo1; i++)
                        this[i].SetCode(i.ToString());
                    _CodeIsFictional = true;
                }
            }
        }

        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("FictionalCodes", _CodeIsFictional);
            int c = Count;
            info.AddValue("NoOfValues", c);
            for (int i = 1, loopTo = c; i <= loopTo; i++)
                info.AddValue("Value" + i, this[i - 1]);
        }

        private Values(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            _CodeIsFictional = info.GetBoolean("FictionalCodes");
            int c = info.GetInt32("NoOfValues");
            ValueType v;
            for (int i = 1, loopTo = c; i <= loopTo; i++)
            {
                v = (ValueType)info.GetValue("Value" + i, typeof(ValueType));
                Add(v);
            }
        }

        public Values()
        {
        }

        public Values(Variable @var)
        {
            _variable = @var;
        }
    }

    // TODO PETROS CHECK how this is used
    public class FindWrapper
    {
        public string StringToSearchFor;

        public FindWrapper(string stringToSearchFor)
        {
            StringToSearchFor = stringToSearchFor;
        }

        public bool FindInValue(object valueToSearchIn)
        {
            ValueType val = (ValueType)valueToSearchIn;
            return val.ValueString.IndexOf(StringToSearchFor, StringComparison.CurrentCultureIgnoreCase) > -1;
        }

        public bool FindInBeginningOfValue(object valueToSearchIn)
        {
            ValueType val = (ValueType)valueToSearchIn;
            return val.ValueString.StartsWith(StringToSearchFor, StringComparison.CurrentCultureIgnoreCase);
        }

        public bool FindInCode(object valueToSearchIn)
        {
            ValueType val = (ValueType)valueToSearchIn;
            return val.Code.IndexOf(StringToSearchFor, StringComparison.CurrentCultureIgnoreCase) > -1;
        }

        public bool FindInBeginningOfCode(object valueToSearchIn)
        {
            ValueType val = (ValueType)valueToSearchIn;
            return val.Code.StartsWith(StringToSearchFor, StringComparison.CurrentCultureIgnoreCase);
        }
    }
}