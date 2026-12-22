using System;
using System.Runtime.Serialization;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// A model representation of a statistical cube
    /// </summary>
    /// <remarks></remarks>
    [Serializable()]
    public class PXModel : ISerializable, IDisposable
    {


        #region Private fields

        private PXMeta _meta;
        private PXData _data;
        private bool _complete = false;

        #endregion

        #region Constructor
        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public PXModel()
        {
            _meta = new PXMeta();
            _data = new PXData();
            _meta.SetModel(this);
            _data.SetModel(this);
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="meta">the metadata part</param>
        /// <param name="data">the data part</param>
        /// <remarks></remarks>
        public PXModel(PXMeta meta, PXData data)
        {
            _meta = meta;
            _data = data;
            _meta.SetModel(this);
            _data.SetModel(this);
            IsComplete = true;
        }

        #endregion

        #region Properties
        /// <summary>
        /// The metadata part of the cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXMeta Meta
        {
            get
            {
                return _meta;
            }
            set
            {
                _meta = value;
            }
        }

        /// <summary>
        /// The data part of the data cube
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXData Data
        {
            get
            {
                return _data;
            }
        }

        /// <summary>
        /// Check if the mode is completely build
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool IsComplete
        {
            get
            {
                return _complete;
            }
            set
            {
                _complete = value;
            }
        }
        #endregion

        private PXModel(SerializationInfo info, StreamingContext context)
        {
            _meta = (PXMeta)info.GetValue("Meta", typeof(PXMeta));
            _data = (PXData)info.GetValue("Data", typeof(PXData));
            _meta.SetModel(this);
            _data.SetModel(this);
            IsComplete = true;
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Meta", _meta);
            info.AddValue("Data", _data);
        }

        /// <summary>
        /// Validates that all the mandatory data has been set for the PxModel object
        /// </summary>
        /// <returns>
        /// A list with the names of the properties that has not been set.
        /// If the list is empty everything is ok.
        /// </returns>
        /// <remarks></remarks>
        public System.Collections.Specialized.StringCollection Validate()
        {
            var missingList = new System.Collections.Specialized.StringCollection();

            if (string.IsNullOrEmpty(Meta.Matrix))
            {
                missingList.Add("Matrix");
            }

            if (string.IsNullOrEmpty(Meta.SubjectCode))
            {
                missingList.Add("SubjectCode");
            }

            if (string.IsNullOrEmpty(Meta.SubjectArea))
            {
                missingList.Add("SubjectArea");
            }

            if (string.IsNullOrEmpty(Meta.Contents))
            {
                missingList.Add("Contents");
            }

            if (string.IsNullOrEmpty(Meta.ContentInfo.Units))
            {
                missingList.Add("Units");
            }

            // TODO: Decimals

            if (string.IsNullOrEmpty(Meta.Title))
            {
                missingList.Add("Title");
            }

            if (string.IsNullOrEmpty(Meta.Description))
            {
                missingList.Add("Description");
            }

            if (Meta.Stub.Count == 0 & Meta.Heading.Count == 0)
            {
                missingList.Add("Stub/Heading");
            }

            foreach (Variable v in Meta.Stub)
            {
                if (v.Values.Count == 0)
                {
                    missingList.Add("Values(" + v.Name + ")");
                }
            }

            foreach (Variable v in Meta.Heading)
            {
                if (v.Values.Count == 0)
                {
                    missingList.Add("Values(" + v.Name + ")");
                }
            }

            // TODO: Data

            return missingList;
        }

        /// <summary>
        /// Create a deep copy of me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel CreateCopy()
        {
            PXModel newObject;

            newObject = (PXModel)MemberwiseClone();

            newObject.Meta.SetModel(newObject);

            // Handle reference types
            newObject.Meta = Meta.CreateCopy();
            newObject._data = new PXData();
            newObject.Data.SetModel(newObject);
            newObject.Data.UseDataCellMatrix = Data.UseDataCellMatrix;
            return newObject;
        }

        /// <summary>
        /// Sets the data object
        /// </summary>
        /// <param name="data">The PXData object</param>
        /// <remarks></remarks>
        protected internal void SetData(PXData data)
        {
            _data = data;
            _data.SetModel(this);
        }

        #region IDisposable Support
        private bool disposedValue; // To detect redundant calls

        // IDisposable
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects).
                    _data.Dispose();
                }

                // TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
                // TODO: set large fields to null.
            }
            disposedValue = true;
        }

        // TODO: override Finalize() only if Dispose(ByVal disposing As Boolean) above has code to free unmanaged resources.
        // Protected Overrides Sub Finalize()
        // ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
        // Dispose(False)
        // MyBase.Finalize()
        // End Sub

        // This code added by Visual Basic to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion

    }
}