using System;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Holds the attributes on cell level for the table
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class Contact
    {

        #region Private fields
        private string mForName;
        private string mSurName;
        private string mPhonePrefix;
        private string mPhoneNo;
        private string mEmail;



        protected internal int mLanguageIndex = 0;

        // Private mOrganizationName(0) As List(Of String)
        // Private mDepartment(0) As List(Of String)
        // Private mUnit As List(Of String)
        private string mOrganizationName;
        private string mDepartment;
        private string mUnit;



        #endregion
        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public Contact()
        {
            mForName = "";
            mSurName = "";
            mPhonePrefix = "";
            mPhoneNo = "";
            mEmail = "";
            mOrganizationName = "";
            mDepartment = "";
            mUnit = "";
        }
        #region Public properties
        /// <summary>
        /// Forname
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Forname
        {
            get
            {
                return mForName;
            }
            set
            {
                mForName = value;
            }
        }

        /// <summary>
        /// Surname
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Surname
        {
            get
            {
                return mSurName;
            }
            set
            {
                mSurName = value;
            }
        }

        /// <summary>
        /// PhonePrefix
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string PhonePrefix
        {
            get
            {
                return mPhonePrefix;
            }
            set
            {
                mPhonePrefix = value;
            }
        }

        /// <summary>
        /// PhoneNo
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string PhoneNo
        {
            get
            {
                return mPhoneNo;
            }
            set
            {
                mPhoneNo = value;
            }
        }


        /// <summary>
        /// Email
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Email
        {
            get
            {
                return mEmail;
            }
            set
            {
                mEmail = value;
            }
        }



        /// <summary>
        /// List of OrganizationName
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string OrganizationName
        {
            get
            {
                return mOrganizationName;
            }
            set
            {
                mOrganizationName = value;
            }
        }

        /// <summary>
        /// List of Department
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Department
        {
            get
            {
                return mDepartment;
            }
            set
            {
                mDepartment = value;
            }
        }
        /// <summary>
        /// List of Unit
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Unit
        {
            get
            {
                return mUnit;
            }
            set
            {
                mUnit = value;
            }
        }


        #endregion

    }
}