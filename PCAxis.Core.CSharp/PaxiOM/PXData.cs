using System;

namespace PCAxis.Paxiom
{

    [Serializable()]
    public class PXData : System.Runtime.Serialization.ISerializable, IDisposable
    {


        #region Private fields

        // The internal DataBuffer
        // Private _matrix As Double()
        // Private _currentIndex As Integer
        // Private _maxMatrixSize As Integer
        // Private _rowSize As Integer
        // Private _rowCount As Integer
        // Private _matrixSize As Integer
        private PXModel _model;

        private IDataStorage _dataStorage;
        private bool _useDataCellMatrix = false;

        #endregion

        #region Properties
        /// <summary>
        /// The model that the data belongs to 
        /// </summary>
        /// <value>The model that the data belongs to </value>
        /// <returns>The model that the data belongs to </returns>
        /// <remarks></remarks>
        public PXModel Model
        {
            get
            {
                return _model;
            }
            set
            {
                _model = value;
            }
        }

        /// <summary>
        /// Number of rows in the data matrix
        /// </summary>
        /// <value>Number of rows in the data matrix</value>
        /// <returns>Number of rows in the data matrix</returns>
        /// <remarks></remarks>
        public int MatrixRowCount
        {
            get
            {
                return _dataStorage.MatrixRowCount;
            }
        }

        /// <summary>
        /// Number of columns in the data matrix
        /// </summary>
        /// <value>Number of columns in the data matrix</value>
        /// <returns>Number of columns in the data matrix</returns>
        /// <remarks></remarks>
        public int MatrixColumnCount
        {
            get
            {
                return _dataStorage.MatrixColumnCount;
            }
        }

        /// <summary>
        /// The size of the data matrix
        /// </summary>
        /// <value>The size of the data matrix</value>
        /// <returns>The size of the data matrix</returns>
        /// <remarks></remarks>
        public int MatrixSize
        {
            get
            {
                return _dataStorage.MatrixSize;
            }
        }




        /// <summary>
        /// Check to see if all the data ahve been loaded
        /// </summary>
        /// <value></value>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool IsMatrixLoaded
        {
            get
            {
                if (_dataStorage.MatrixSize == _dataStorage.CurrentIndex)
                {
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// One dimensional representation of the matrix
        /// </summary>
        /// <returns>The matrix</returns>
        public double[] Matrix
        {
            get
            {
                return new double[] { 1d }; // _matrix
            }
        }
        #endregion

        #region Constructor(s)

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public PXData()
        {
            // _currentIndex = 0
            // TODO REMOVE just for test
            SetMatrixSize(4, 4);
        }

        #endregion


        #region Public functions
        /// <summary>
        /// Sets the model property 
        /// </summary>
        /// <param name="model">The model that the data should belong to</param>
        /// <remarks></remarks>
        protected internal void SetModel(PXModel model)
        {
            _model = model;
        }

        public int CurrentIndex
        {
            get
            {
                return _dataStorage.CurrentIndex;
            }
            set
            {
                _dataStorage.CurrentIndex = value;
            }
        }

        /// <summary>
        /// Create a deep copy of me
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXData CreateCopy()
        {
            PXData newObject;

            newObject = (PXData)MemberwiseClone();
            newObject._model = null;

            // TODO fix
            // newObject._matrix = New Double(Me._matrix.Count - 1) {}
            // System.Array.Copy(Me._matrix, newObject._matrix, Me._matrix.Length)
            newObject._dataStorage = _dataStorage.CreateCopy();
            return newObject;
        }

        /// <summary>
        /// Writes data sequentially to the date note cells matrix
        /// </summary>
        /// <param name="buffer">data buffer to write</param>
        /// <param name="startIndex">start index of the data in the buffer</param>
        /// <param name="stopIndex">stop index of the data in the buffer</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public int WriteDataNoteCells(string[] buffer, int startIndex, int stopIndex)
        {
            return _dataStorage.WriteDataNoteCells(buffer, startIndex, stopIndex);
        }

        /// <summary>
        /// Writes data sequentially to the matrix
        /// </summary>
        /// <param name="buffer">data buffer to write</param>
        /// <param name="startIndex">start index of the data in the buffer</param>
        /// <param name="stopIndex">stop index of the data in the buffer</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public int Write(double[] buffer, int startIndex, int stopIndex)
        {
            return _dataStorage.Write(buffer, startIndex, stopIndex);

        }

        /// <summary>
        /// Writes a singel value into the the data matrix
        /// </summary>
        /// <param name="index">index of the value in the data matrix</param>
        /// <param name="value">the value</param>
        /// <remarks></remarks>
        public void WriteElement(int index, double value)
        {
            _dataStorage.WriteElement(index, value);
        }

        public void WriteDataNoteCellElement(int index, string value)
        {
            if (_dataStorage.SupportsDataCellMatrix)
            {
                _dataStorage.WriteDataNoteCellElement(index, value);
            }
        }

        public void WriteDataNoteCellElement(int row, int column, string value)
        {
            if (_dataStorage.SupportsDataCellMatrix)
            {
                _dataStorage.WriteDataNoteCellElement(row, column, value);
            }
        }

        /// <summary>
        /// Increments a value in the datamatrix by the amount specified in value
        /// </summary>
        /// <param name="index">the index of the value</param>
        /// <param name="value">the amount</param>
        /// <remarks></remarks>
        public void IncrementElement(int index, double value)
        {
            _dataStorage.IncrementElement(index, value);
        }

        /// <summary>
        /// Re-dimensions the data matrix
        /// </summary>
        /// <param name="rowCount">the new number of rows</param>
        /// <param name="rowSize">the new number of columns</param>
        /// <remarks></remarks>
        public void SetMatrixSize(int rowCount, int rowSize)
        {
            int size = rowCount * rowSize;
            int memoryTreshold = int.MaxValue;
            int memSetting;

            // Is the MaxCellsInMemory threshold value specified?
            if (!string.IsNullOrWhiteSpace(System.Configuration.ConfigurationManager.AppSettings["MaxCellsInMemory"]))
            {
                if (int.TryParse(System.Configuration.ConfigurationManager.AppSettings["MaxCellsInMemory"], out memSetting))
                {
                    memoryTreshold = memSetting;
                }
            }


            if (_dataStorage is not null & _dataStorage is IDisposable)
            {
                ((IDisposable)_dataStorage).Dispose();
            }

            if (size < memoryTreshold)
            {
                _dataStorage = new PxMemoryDatastorage(rowCount, rowSize);
            }

            else
            {
                _dataStorage = new PxFileDatastorage(rowCount, rowSize);
            }

        }

        /// <summary>
        /// Reads a row into a buffer
        /// </summary>
        /// <param name="lineNumber">the row that should be read</param>
        /// <param name="buffer">the buffer that will store the values</param>
        /// <returns>the number of elements read</returns>
        /// <remarks>Make sure that the buffer is equla or larger then the row size</remarks>
        public int ReadLine(int lineNumber, double[] buffer)
        {
            return _dataStorage.ReadLine(lineNumber, buffer);
        }


        /// <summary>
        /// Reads a element in the data matrix
        /// </summary>
        /// <param name="row">the row position</param>
        /// <param name="column">the column position</param>
        /// <returns>the value of the specified position</returns>
        /// <remarks></remarks>
        public double ReadElement(int row, int column)
        {
            return _dataStorage.ReadElement(row, column);
        }

        public string ReadDataCellNoteElement(int row, int column)
        {
            return _dataStorage.ReadDataCellNoteElement(row, column);
        }

        public bool UseDataCellMatrix
        {
            get
            {
                return _dataStorage.SupportsDataCellMatrix & _useDataCellMatrix;
            }
            set
            {
                _useDataCellMatrix = value;
            }
        }

        public bool DataCellMatrixIsFilled
        {
            get
            {
                return _dataStorage.DataCellMatrixIsFilled;
            }
        }

        /// <summary>
        /// Reads a element in the data matrix
        /// </summary>
        /// <param name="index">the index of the value</param>
        /// <returns>the value of the specified index</returns>
        /// <remarks></remarks>
        public double ReadElement(int index)
        {
            return _dataStorage.ReadElement(index);
        }


        public string ReadDataCellNoteElement(int index)
        {
            if (_dataStorage.SupportsDataCellMatrix)
            {
                return _dataStorage.ReadDataCellNoteElement(index);
            }

            return "";
        }

        /// <summary>
        /// Writes to a element in the data matrix
        /// </summary>
        /// <param name="row">row position</param>
        /// <param name="column">column position</param>
        /// <param name="value">value that should be written</param>
        /// <remarks></remarks>
        public void WriteElement(int row, int column, double value)
        {
            _dataStorage.WriteElement(row, column, value);
        }

        /// <summary>
        /// Increments a value in the datamatrix by the amount specified in value
        /// </summary>
        /// <param name="row">row position</param>
        /// <param name="column">column position</param>
        /// <param name="value">the amount</param>
        /// <remarks></remarks>
        public void IncrementElement(int row, int column, double value)
        {
            _dataStorage.IncrementElement(row, column, value);
        }

        /// <summary>
        /// Cleanup method that removes temporary files that have been created by PX and for some reasons have not been deleted before
        /// </summary>
        /// <remarks></remarks>
        public static void RemovePxTempFiles()
        {
            PxFileDatastorage.RemoveOldPxTempFiles();
        }

        #endregion

        /// <summary>
        /// Constructor for serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContex</param>
        /// <remarks></remarks>
        private PXData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            // _rowSize = info.GetInt32("RowSize")
            // _rowCount = info.GetInt32("RowCount")
            // _matrixSize = info.GetInt32("MatrixSize")
            // _matrix = CType(info.GetValue("Matrix", GetType(Double())), Double())
        }

        /// <summary>
        /// for custom serialization
        /// </summary>
        /// <param name="info">SerializationInfo</param>
        /// <param name="context">StreamingContex</param>
        /// <remarks></remarks>
        public void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            // info.AddValue("RowSize", _rowSize)
            // info.AddValue("RowCount", _rowCount)
            // info.AddValue("MatrixSize", _matrixSize)
            // info.AddValue("Matrix", _matrix)
        }

        // ''' <summary>
        // ''' Adds a element with a value using the addiative rulze of PC-Axis
        // ''' </summary>
        // ''' <param name="lhs">left hand side</param>
        // ''' <param name="rhs">right hand side</param>
        // ''' <returns>the sum of lhs and rhs</returns>
        // ''' <remarks></remarks>


        /// <summary>
        /// Hepler function to create a row buffer with the rigth size
        /// that can be used to read rows.
        /// </summary>
        /// <returns>A row buffer</returns>
        /// <remarks></remarks>
        public double[] CreateRowBuffer()
        {
            return new double[_dataStorage.MatrixColumnCount];
        }

        public static double AddElements(double lhs, double rhs)
        {
            if (Array.IndexOf(PXConstant.ProtectedValues, lhs) >= 0 & Array.IndexOf(PXConstant.ProtectedValues, rhs) >= 0)
            {
                if (Equals(lhs, rhs))
                {
                    return lhs;
                }
                else if (Array.IndexOf(PXConstant.ProtectedNullValues, lhs) >= 0)
                {
                    return rhs;
                }
                else if (Array.IndexOf(PXConstant.ProtectedNullValues, rhs) >= 0)
                {
                    return lhs;
                }
                else
                {
                    return PXConstant.DATASYMBOL_7;
                }
            }
            else if (Array.IndexOf(PXConstant.ProtectedValues, lhs) >= 0)
            {
                if (lhs == PXConstant.DATASYMBOL_NIL)
                {
                    return rhs;
                }
                else
                {
                    return lhs;
                }
            }

            else if (Array.IndexOf(PXConstant.ProtectedValues, rhs) >= 0)
            {
                if (rhs == PXConstant.DATASYMBOL_NIL)
                {
                    return lhs;
                }
                else
                {
                    return rhs;
                }
            }
            else
            {
                return lhs + rhs;
            }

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
                    // Dispose managed state (managed objects).
                    if (_dataStorage is IDisposable)
                    {
                        ((IDisposable)_dataStorage).Dispose();
                    }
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