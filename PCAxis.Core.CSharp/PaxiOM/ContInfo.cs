using System;
using System.Collections.Generic;
using System.Linq;
using PCAxis.Paxiom.ClassAttributes;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Contentinfo
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class ContInfo : System.Runtime.Serialization.ISerializable
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public ContInfo()
        {
            mContact = new string[1];
            mUnits = new string[1];
            mAlternativeText = new string[1];
            mBaseperiod = new string[1];
            mContact[0] = "";
            mContactInfo = new List<Contact>[1];
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="internalBufferSize">number of languages</param>
        /// <remarks></remarks>
        public ContInfo(int internalBufferSize)
        {
            mContact = new string[internalBufferSize + 1];
            mUnits = new string[internalBufferSize + 1];
            mAlternativeText = new string[internalBufferSize + 1];
            mBaseperiod = new string[internalBufferSize + 1];
            mContactInfo = new List<Contact>[internalBufferSize + 1];
        }

        #region Public methods
        /// <summary>
        /// Creates a copy of the object instance
        /// </summary>
        /// <returns>Returns a copy of the object instance</returns>
        /// <remarks></remarks>
        public ContInfo CreateCopy()
        {
            ContInfo ci;
            int numberOfLanguages = mUnits.Length;

            ci = (ContInfo)MemberwiseClone();
            ci.mContact = new string[numberOfLanguages];
            ci.mUnits = new string[numberOfLanguages];
            ci.mBaseperiod = new string[numberOfLanguages];

            if (mContact.Count() == ci.mContact.Count() && mContact.Count() == numberOfLanguages)
            {
                for (int i = 0, loopTo = numberOfLanguages - 1; i <= loopTo; i++)
                {
                    ci.mContact[i] = mContact[i];
                    ci.mUnits[i] = mUnits[i];
                    ci.mAlternativeText[i] = mAlternativeText[i];
                    ci.mContactInfo[i] = mContactInfo[i];
                    ci.mBaseperiod[i] = mBaseperiod[i];
                }
            }

            return ci;
        }

        /// <summary>
        /// Verifies that the mandatory keyword string UNITS has been set for all languages
        /// </summary>
        /// <returns>True if all UNITS strings have been set, else false</returns>
        /// <remarks>"" is a legal value for UNITS</remarks>
        public bool CheckUnits()
        {
            foreach (string units in mUnits)
            {
                if (units is null)
                {
                    // If the units-string is nothing it means it hasn�t been set - Return false
                    return false;
                }
            }

            return true;
        }
        #endregion

        #region Private fields
        // <value>The name of value that the ContInfo is connectet to</value>
        private string mValue;
        [LanguageDependent()]
        private string[] mBaseperiod;
        private string mCFPrices;
        [LanguageDependent()]
        private string[] mContact;
        [LanguageDependent()]
        private List<Contact>[] mContactInfo;
        private string mLastUpdated;
        private string mRefPeriod;
        private string mSeasAdj;
        private string mDayAdj;
        private string mStockFa;
        [LanguageDependent()]
        private string[] mUnits;
        private string mReferenceId;
        protected internal int mLanguageIndex = 0;
        [LanguageDependent()]
        private string[] mAlternativeText;

        #endregion

        #region Public Properties
        /// <summary>
        /// The value 
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Value
        {
            get
            {
                return mValue;
            }
            set
            {
                mValue = value;
            }
        }

        /// <summary>
        /// Base period
        /// </summary>
        /// <value>Base period</value>
        /// <returns>Base period</returns>
        /// <remarks></remarks>
        public string Baseperiod
        {
            get
            {
                return mBaseperiod[mLanguageIndex];
            }
            set
            {
                mBaseperiod[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// If current or fixed prices
        /// </summary>
        /// <value>If current or fixed prices</value>
        /// <returns>
        /// PXConstant.CFPRICES_CURRENT if current and 
        /// PXConstants.CFPRICES_FIXED if fixed
        /// </returns>
        /// <remarks></remarks>
        public string CFPrices
        {
            get
            {
                return mCFPrices;
            }
            set
            {
                mCFPrices = value;
            }
        }

        /// <summary>
        /// Contact information
        /// </summary>
        /// <value>Contact information</value>
        /// <returns>Contact information</returns>
        /// <remarks></remarks>
        public string Contact
        {
            get
            {
                // Return Me.mContact.Replace("#", System.Environment.NewLine)
                if (mContactInfo[mLanguageIndex] is not null)
                {
                    return FormatContact(mLanguageIndex);
                }
                else
                {
                    return mContact[mLanguageIndex];
                }
            }
            set
            {
                mContact[mLanguageIndex] = value;
            }
        }
        /// <summary>
        /// Contact information
        /// </summary>
        /// <value>Contact information</value>
        /// <returns>Contact information</returns>
        /// <remarks></remarks>
        public List<Contact> ContactInfo
        {
            get
            {
                // Return Me.mContact.Replace("#", System.Environment.NewLine)
                return mContactInfo[mLanguageIndex];
            }
            set
            {
                mContactInfo[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Last updated
        /// </summary>
        /// <value>Last updated</value>
        /// <returns>Last updated</returns>
        /// <remarks></remarks>
        public string LastUpdated
        {
            get
            {
                return mLastUpdated;
            }
            set
            {
                mLastUpdated = value;
            }
        }

        /// <summary>
        /// Refrence period
        /// </summary>
        /// <value>Refrence period</value>
        /// <returns>Refrence period</returns>
        /// <remarks></remarks>
        public string RefPeriod
        {
            get
            {
                return mRefPeriod;
            }
            set
            {
                mRefPeriod = value;
            }
        }

        /// <summary>
        /// If Season adjusted
        /// </summary>
        /// <value>If Season adjusted</value>
        /// <returns>If Season adjusted</returns>
        /// <remarks></remarks>
        public string SeasAdj
        {
            get
            {
                return mSeasAdj;
            }
            set
            {
                mSeasAdj = value;
            }
        }

        /// <summary>
        /// If day adjusted
        /// </summary>
        /// <value>If day adjusted</value>
        /// <returns>If day adjusted</returns>
        /// <remarks></remarks>
        public string DayAdj
        {
            get
            {
                return mDayAdj;
            }
            set
            {
                mDayAdj = value;
            }
        }

        /// <summary>
        /// If Stock, Flow or Average
        /// </summary>
        /// <value>Stock, Flow or Average</value>
        /// <returns>Stock, Flow, Average or Other</returns>
        /// <remarks></remarks>
        public string StockFa
        {
            get
            {
                return mStockFa;
            }
            set
            {
                mStockFa = value;
            }
        }

        /// <summary>
        /// The unit
        /// </summary>
        /// <value>The unit</value>
        /// <returns>The unit</returns>
        /// <remarks></remarks>
        public string Units
        {
            get
            {
                return mUnits[mLanguageIndex];
            }
            set
            {
                mUnits[mLanguageIndex] = value;
            }
        }


        /// <summary>
        /// Alternative text for the content
        /// </summary>
        /// <value>The alternativ text for the content</value>
        /// <returns>The alternative text for the content</returns>
        /// <remarks></remarks>
        public string AlternativeText
        {
            get
            {
                return mAlternativeText[mLanguageIndex];
            }
            set
            {
                mAlternativeText[mLanguageIndex] = value;
            }
        }

        /// <summary>
        /// Optinal refrence id could be anything
        /// </summary>
        /// <remarks></remarks>
        public string RefrenceID
        {
            get
            {
                return mReferenceId;
            }
            set
            {
                mReferenceId = value;
            }
        }
        #endregion

        #region Protected Set-methods

        protected internal void ResizeLanguageVariables(int size)
        {
            Util.ResizeLanguageDependentFields(this, size);
        }

        /// <summary>
        /// Make the current language the default language
        /// </summary>
        /// <remarks></remarks>
        protected internal void SetCurrentLanguageDefault()
        {
            if (mLanguageIndex > 0)
            {
                // Switch text values between current language and the old default language
                Util.SwitchLanguages(this, 0, mLanguageIndex);
            }
        }

        protected internal void SetLanguage(int languageIndex)
        {
            mLanguageIndex = languageIndex;
        }

        /// <summary>
        /// This function should only be invoked by internal methods and is not for use by the programmer
        /// </summary>
        /// <param name="name">name of the property <see cref="PXKeywords">PXKeywords</see></param>
        /// <param name="value">the value of the property</param>
        /// <remarks></remarks>
        protected internal void SetProperty(string name, string value, int languageIndex)
        {
            switch (name ?? "")
            {
                case PXKeywords.BASEPERIOD:
                    mBaseperiod[languageIndex] = value;
                    break;
                case PXKeywords.CFPRICES:
                    mCFPrices = value;
                    break;
                case PXKeywords.CONTACT:
                    if (value.Contains("||"))
                    {
                        mContactInfo[languageIndex] = HandleContacts(value);
                    }
                    else
                    {
                        mContact[languageIndex] = value;
                    }

                    break;
                case PXKeywords.LAST_UPDATED:
                    mLastUpdated = value;
                    break;
                case PXKeywords.REFPERIOD:
                    mRefPeriod = value;
                    break;
                case PXKeywords.SEASADJ:
                    mSeasAdj = value;
                    break;
                case PXKeywords.DAYADJ:
                    mDayAdj = value;
                    break;
                case PXKeywords.STOCKFA:
                    mStockFa = value;
                    break;
                case PXKeywords.UNITS:
                    mUnits[languageIndex] = value;
                    break;
                case PXKeywords.REFRENCE_ID:
                    mReferenceId = value;
                    break;
                case PXKeywords.CNMM_ALTERNATIVE_CONTENTS_TEXT:
                    mAlternativeText[languageIndex] = value;
                    break;
            }
        }

        #endregion

        /// <summary>
        /// Splits a Contactinfo containing ## into multiple contacts. 
        /// </summary>
        /// <param name="inputString">The input contact string</param>
        /// <returns>A list of contact objects</returns>
        /// <remarks></remarks>
        private List<Contact> HandleContacts(string inputString)
        {
            string[] separator = new[] { "||" };
            string[] arrContacts = inputString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            var contacts = new List<Contact>();
            mContactInfo[mLanguageIndex] = new List<Contact>();

            separator = new[] { "#" };
            foreach (string contact in arrContacts)
            {
                string[] arrContact = contact.Split(separator, StringSplitOptions.None);
                var mContact = new Contact();
                mContact.Forname = arrContact[0];
                mContact.Surname = arrContact[1];
                mContact.PhonePrefix = arrContact[2];
                mContact.PhoneNo = arrContact[3];
                mContact.Email = arrContact[4];
                mContact.OrganizationName = arrContact[5];
                mContact.Department = arrContact[6];
                mContact.Unit = arrContact[7];
                mContactInfo[mLanguageIndex].Add(mContact);

            }

            return mContactInfo[mLanguageIndex];

        }
        /// <summary>
        /// Formats Contacts as String 
        /// </summary>
        /// <returns>Stirn containing formatted contactinfo</returns>
        /// <remarks></remarks>
        private string FormatContact(int languageIndex)
        {
            var builder = new System.Text.StringBuilder();
            foreach (Contact contact in mContactInfo[languageIndex])
            {
                builder.Append(contact.Forname + " " + contact.Surname + ", " + contact.OrganizationName + "#");
                builder.Append(contact.PhonePrefix + " " + contact.PhoneNo + "#");
                builder.Append(contact.Email + "#");
                // builder.Append(PCAxis.Paxiom.Localization.PxResourceManager.GetResourceManager().GetString("PxcContactPhone") + " " + contact.PhonePrefix + " " + contact.PhoneNo + "#")
                // builder.Append(PCAxis.Paxiom.Localization.PxResourceManager.GetResourceManager().GetString("PxcContactEMail") + " " + contact.Email + "#")
                builder.Append("#");
            }
            return builder.ToString();
        }

        /// <summary>
        /// Custom serializer
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            info.AddValue("Contact", mContact);
            info.AddValue("Baseperiod", mBaseperiod);
            info.AddValue("mCFPrices", mCFPrices);
            info.AddValue("mLastUpdated", mLastUpdated);
            info.AddValue("mRefPeriod", mRefPeriod);
            info.AddValue("mSeasAdj", mSeasAdj);
            info.AddValue("mDayAdj", mDayAdj);
            info.AddValue("mStockFa", mStockFa);
            info.AddValue("mUnits", mUnits);
            info.AddValue("mAlternativeText", mAlternativeText);
        }

        /// <summary>
        /// Constructor for custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContext</param>
        /// <remarks></remarks>
        protected internal ContInfo(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            mContact = (string[])info.GetValue("Contact", typeof(string[]));
            mBaseperiod = (string[])info.GetValue("Baseperiod", typeof(string[]));
            mCFPrices = info.GetString("mCFPrices");
            mLastUpdated = info.GetString("mLastUpdated");
            mRefPeriod = info.GetString("mRefPeriod");
            mSeasAdj = info.GetString("mSeasAdj");
            mDayAdj = info.GetString("mDayAdj");
            mStockFa = info.GetString("mStockFa");
            mUnits = (string[])info.GetValue("mUnits", typeof(string[]));
            mAlternativeText = (string[])info.GetValue("mAlternativeText", typeof(string[]));
        }

    }
}