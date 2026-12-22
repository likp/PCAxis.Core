using System;
using System.Collections;
using System.Collections.Generic;

namespace PCAxis.Paxiom.Localization
{

    [Serializable()]
    public class Language : ICollection<Sentence>
    {

        private Dictionary<string, Sentence> _sentenceDictionary = new Dictionary<string, Sentence>();
        private string _languageName;
        private List<string> _definedSentencesList = new List<string>();


        /// <summary>
        /// Name of the language
        /// </summary>
        /// <value>Language name</value>
        /// <returns>Language name</returns>
        /// <remarks></remarks>
        public string Name
        {
            get
            {
                return _languageName;
            }
            set
            {
                _languageName = value;
            }
        }

        /// <summary>
        /// Creates a new Language without a name
        /// </summary>
        /// <remarks></remarks>
        public Language()
        {
            Name = string.Empty;
        }

        /// <summary>
        /// Creates a new Langugae with the included name
        /// </summary>
        /// <param name="name">Name of the language</param>
        /// <remarks></remarks>
        public Language(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Create a new Language with the included name and sentences
        /// </summary>
        /// <param name="name">Name of the language</param>
        /// <param name="sentences">Array of sentences</param>
        /// <remarks></remarks>
        public Language(string name, Sentence[] sentences)
        {
            Name = name;

            foreach (Sentence newSentance in sentences)
            {
                if (string.IsNullOrEmpty(newSentance.Name))
                {
                    throw new ArgumentNullException("sentences", "One Sentence.Name is null or empty");
                }
                Add(newSentance);
                _definedSentencesList.Add(newSentance.Name);
            }

        }

        public Sentence this[string sentenceName]
        {
            get
            {
                return _sentenceDictionary[sentenceName];
            }
            set
            {
                if (string.IsNullOrEmpty(value.Name))
                {
                    throw new ArgumentNullException("value.Name", "Sentence.Name is null or empty");
                }
                if (!((value.Name ?? "") == (sentenceName ?? "")))
                {
                    throw new ArgumentException("Sentence.Name and sentenceName does not match", "sentenceName");
                }
                else if (!_sentenceDictionary.ContainsKey(sentenceName))
                {
                    Add(value);
                }
                else
                {
                    _sentenceDictionary[sentenceName] = value;
                }
            }
        }

        public List<string> DefinedSentences
        {
            get
            {
                return _definedSentencesList;
            }
        }

        public void Add(Sentence item)
        {
            if (string.IsNullOrEmpty(item.Name))
            {
                throw new ArgumentNullException("item.Name", "Sentence.Name is null or empty");
            }
            if (!_sentenceDictionary.ContainsKey(item.Name))
            {
                item.Parent = this;
                _definedSentencesList.Add(item.Name);
                _sentenceDictionary.Add(item.Name, item);
            }
            else
            {
                throw new ArgumentException("Sentence is already defined in language", "item");
            }
        }

        public void Clear()
        {
            _sentenceDictionary.Clear();
        }

        public bool Contains(Sentence item)
        {
            return _sentenceDictionary.ContainsKey(item.Name);
        }

        public void CopyTo(Sentence[] array, int arrayIndex)
        {
            throw new NotImplementedException("Will be implemented");
        }

        public int Count
        {
            get
            {
                return _sentenceDictionary.Count;
            }
        }

        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        public bool Remove(Sentence item)
        {
            if (string.IsNullOrEmpty(item.Name))
            {
                throw new ArgumentNullException("item.Name", "Sentence.Name is null or empty");
            }
            if (_sentenceDictionary.ContainsKey(item.Name))
            {
                _sentenceDictionary.Remove(item.Name);
                _definedSentencesList.Remove(item.Name);
                return true;
            }

            return false;
        }

        public IEnumerator<Sentence> GetEnumerator()
        {
            return _sentenceDictionary.Values.GetEnumerator();
        }

        private IEnumerator GetEnumeratorObject()
        {
            return _sentenceDictionary.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumeratorObject();
    }
}