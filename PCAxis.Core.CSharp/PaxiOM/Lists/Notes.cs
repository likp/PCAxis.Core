using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom
{

    [Serializable()]
    public class Notes : List<Note>, System.Runtime.Serialization.ISerializable
    {

        public Notes()
        {

        }

        /// <summary>
        /// Constructor used by Serialization
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        private Notes(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            int c;
            Note n;
            c = info.GetInt32("NoOfNotes");
            for (int i = 1, loopTo = c; i <= loopTo; i++)
            {
                n = (Note)info.GetValue("Note" + c, typeof(Note));
                Add(n);
            }
        }

        /// <summary>
        /// Functionality used by Serialization
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            int c = Count;
            info.AddValue("NoOfNotes", c);

            for (int i = 1, loopTo = c; i <= loopTo; i++)
                info.AddValue("Note" + i, this[i - 1]);
        }

        /// <summary>
        /// Get info from all Notes in Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public string GetAllNotes()
        {
            if (Count > 0)
            {
                var builder = new System.Text.StringBuilder();

                for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
                {
                    builder.Append(this[i].Text);
                    builder.Append(ControlChars.NewLine);
                }

                return builder.ToString();
            }

            return string.Empty;
        }


        /// <summary>
        /// Get information from all mandatory Notes in Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public string GetAllMandantoryNotes()
        {
            if (Count > 0)
            {
                var builder = new System.Text.StringBuilder();

                for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
                {
                    if (this[i].Mandantory)
                    {
                        builder.Append(this[i].Text);
                        builder.Append(ControlChars.NewLine);
                    }
                }

                return builder.ToString();
            }

            return string.Empty;
        }

        /// <summary>
        /// Create a deep copy of Me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public Notes CreateCopy()
        {
            var newObject = new Notes();

            foreach (Note note in this)
                newObject.Add(note.CreateCopy());

            return newObject;
        }

        public string GetMandatoryNotesString(string separator)
        {
            var builder = new System.Text.StringBuilder();
            bool first = true;

            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if (this[i].Mandantory)
                {
                    if (!first)
                    {
                        builder.Append(separator);
                    }
                    else
                    {
                        first = false;
                    }
                    builder.Append(this[i].Text);
                }
            }

            return builder.ToString();

        }

        public string GetNonMandatoryNotesString(string separator)
        {
            var builder = new System.Text.StringBuilder();
            bool first = true;

            for (int i = 0, loopTo = Count - 1; i <= loopTo; i++)
            {
                if (!this[i].Mandantory)
                {
                    if (!first)
                    {
                        builder.Append(separator);
                    }
                    else
                    {
                        first = false;
                    }
                    builder.Append(this[i].Text);
                }
            }

            return builder.ToString();
        }

    }

}