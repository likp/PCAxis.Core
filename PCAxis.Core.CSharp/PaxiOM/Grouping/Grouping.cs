using System.Collections.Generic;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Represents a grouping within a valueset.
    /// </summary>
    /// <remarks></remarks>
    public class Grouping
    {
        private string _id;
        private string _name;
        private string _map;
        private List<Group> _groups = new List<Group>();
        private GroupingIncludesType _groupPres;

        public string ID
        {
            get
            {
                return _id;
            }
            set
            {
                _id = value;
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

        public List<Group> Groups
        {
            get
            {
                return _groups;
            }
            set
            {
                _groups = value;
            }
        }

        /// <summary>
        /// How the grouping shall be displayed (aggregated values, single values or both) 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public GroupingIncludesType GroupPres
        {
            get
            {
                return _groupPres;
            }
            set
            {
                _groupPres = value;
            }
        }


        /// <summary>
        /// Creates a deep copy of the Grouping object instance
        /// </summary>
        /// <returns>A deep copy of the Grouping object instance</returns>
        /// <remarks></remarks>
        public Grouping CreateCopy()
        {
            Grouping grouping;

            grouping = (Grouping)MemberwiseClone();
            grouping._groups = new List<Group>();
            foreach (Group @group in Groups)
                grouping.Groups.Add(group.CreateCopy());

            return grouping;
        }
    }
}