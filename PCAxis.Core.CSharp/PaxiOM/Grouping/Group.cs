using System.Collections.Generic;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Represents a group within a grouping
    /// </summary>
    /// <remarks></remarks>
    public class Group
    {
        private string _groupCode;
        public string GroupCode
        {
            get
            {
                return _groupCode;
            }
            set
            {
                _groupCode = value;
            }
        }

        private string _groupName;
        public string Name
        {
            get
            {
                return _groupName;
            }
            set
            {
                _groupName = value;
            }
        }

        // Could also be the same as ValueCode
        private List<GroupChildValue> _children = new List<GroupChildValue>();
        public List<GroupChildValue> ChildCodes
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

        /// <summary>
        /// Creates a deep copy of the Group object instance
        /// </summary>
        /// <returns>A deep copy of the Group object instance</returns>
        /// <remarks></remarks>
        public Group CreateCopy()
        {
            Group @group;

            group = (Group)MemberwiseClone();
            group._children = new List<GroupChildValue>();
            foreach (GroupChildValue gcv in ChildCodes)
                group.ChildCodes.Add(gcv.CreateCopy());

            return group;
        }
    }

    /// <summary>
    /// Represents a value within a group
    /// </summary>
    /// <remarks></remarks>
    public class GroupChildValue
    {
        private string _code;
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

        private string _name;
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

        /// <summary>
        /// Creates a deep copy of the GroupChildValue object instance
        /// </summary>
        /// <returns>A deep copy of the object instance</returns>
        /// <remarks></remarks>
        public GroupChildValue CreateCopy()
        {
            GroupChildValue gcv;

            gcv = (GroupChildValue)MemberwiseClone();
            return gcv;
        }
    }
}