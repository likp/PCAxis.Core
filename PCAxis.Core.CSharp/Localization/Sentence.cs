using System;

namespace PCAxis.Paxiom.Localization
{
    public class Sentence : ICloneable
    {

        private string _sentenceName;
        private string _sentenceValue;
        private Language _sentenceParent;

        /// <summary>
      /// Gets or sets the name of the sentence
      /// </summary>
      /// <value>The new name for sentence</value>
      /// <returns>The name of the sentence</returns>
      /// <remarks></remarks>
        public string Name
        {
            get
            {
                return _sentenceName;
            }
            set
            {
                _sentenceName = value;
            }
        }

        /// <summary>
      /// Gets or sets the value of the sentence
      /// </summary>
      /// <value>The new value for the sentence</value>
      /// <returns>The value of the sentence</returns>
      /// <remarks></remarks>
        public string Value
        {
            get
            {
                return _sentenceValue;
            }
            set
            {

                _sentenceValue = value;

            }
        }

        /// <summary>
      /// Used to mapp a sentence to its containing language
      /// </summary>
      /// <value>The language that is the sentences parent</value>
      /// <returns>The sentences parent</returns>
      /// <remarks></remarks>
        internal Language Parent
        {
            get
            {
                return _sentenceParent;
            }
            set
            {
                _sentenceParent = value;
            }
        }

        /// <summary>
      /// Creates a new sentence with the supplied name and value
      /// </summary>
      /// <param name="name">Name of the sentence</param>
      /// <param name="value">Value of the sentence</param>
      /// <remarks></remarks>
        public Sentence(string name, string value)
        {
            Name = name;
            Value = value;
        }

        /// <summary>
      /// Creates a new empty sentence
      /// </summary>
      /// <remarks></remarks>
        public Sentence()
        {
            Name = string.Empty;
            Value = string.Empty;
        }

        public object Clone()
        {
            return new Sentence(Name, Value);
        }
    }

}