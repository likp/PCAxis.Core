using System;
using System.IO;
using System.Runtime.InteropServices;

namespace PCAxis.Paxiom
{

    public class PxFileDatastorage : IDataStorage, IDisposable
    {

        private int _rowCount;
        private int _columnCount;
        private int _matrixSize;
        private BinaryWriter _writer;
        private BinaryReader _reader;
        private int _currentIndex;

        private static int DOUBLE_SIZE = Marshal.SizeOf(typeof(double));

        private string _filename;

        public PxFileDatastorage(int rowCount, int columnCount)
        {
            _rowCount = rowCount;
            _columnCount = columnCount;
            _matrixSize = _rowCount * _columnCount;

            _filename = GeneratePxTempFileName();

            var fs = new FileStream(_filename, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);

            fs.SetLength(MatrixSize * DOUBLE_SIZE);

            _writer = new BinaryWriter(fs);
            _reader = new BinaryReader(fs);
        }

        /// <summary>
        /// Generate a filename for a temporary file that can be identified as used by a PX-program.
        /// </summary>
        /// <returns>The generated filename</returns>
        /// <remarks>The filename will have the 'px_' prefix</remarks>
        private string GeneratePxTempFileName()
        {
            string tmp;
            string dir;
            string filename;
            string tmpReturn;

            tmp = Path.GetTempFileName();
            dir = Path.GetDirectoryName(tmp);
            filename = Path.GetFileName(tmp);
            filename = "px_" + filename;
            tmpReturn = Path.Combine(dir, filename);

            try
            {
                File.Move(tmp, tmpReturn);
                return tmpReturn;
            }
            catch (Exception ex)
            {
                return tmp;
            }

        }

        /// <summary>
        /// Cleanup function that will remove old px-tempfiles that for some reason was not removed in a proper way.
        /// </summary>
        /// <remarks></remarks>
        internal static void RemoveOldPxTempFiles()
        {
            var dir = new DirectoryInfo(Path.GetTempPath());

            foreach (FileInfo f in dir.GetFiles("px_*"))
            {
                var diff = DateTime.Now - f.LastWriteTime;

                // Try to remove file if it is older than one day
                if (diff.Days >= 1)
                {
                    try
                    {
                        File.Delete(f.FullName);
                    }
                    catch (Exception ex)
                    {
                        // Do nothing
                    }
                }
            }

        }


        public IDataStorage CreateCopy()
        {

            _writer.Flush();

            PxFileDatastorage newObject;

            newObject = (PxFileDatastorage)MemberwiseClone();

            newObject._filename = GeneratePxTempFileName();

            File.Copy(_filename, newObject._filename, true);

            var fs = new FileStream(newObject._filename, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);

            newObject._writer = new BinaryWriter(fs);
            newObject._reader = new BinaryReader(fs);

            return newObject;
        }

        public int CurrentIndex
        {
            get
            {
                return _currentIndex;
            }
            set
            {
                _currentIndex = value;
            }
        }

        public void IncrementElement(int index, double value)
        {
            WriteElement(index, PXData.AddElements(ReadElement(index), value));
        }

        public void IncrementElement(int row, int column, double value)
        {
            WriteElement(row, column, PXData.AddElements(ReadElement(row, column), value));
        }

        public int MatrixColumnCount
        {
            get
            {
                return _columnCount;

            }
        }

        public int MatrixRowCount
        {
            get
            {
                return _rowCount;

            }
        }

        public int MatrixSize
        {
            get
            {
                return _matrixSize;

            }
        }

        public double ReadElement(int index)
        {
            int offset = index * DOUBLE_SIZE;

            _reader.BaseStream.Seek(offset, SeekOrigin.Begin);
            return _reader.ReadDouble();

        }

        public double ReadElement(int row, int column)
        {
            // Check that the index ar in the 
            if (row >= _rowCount | column >= _columnCount)
                throw new Exception("Index of of bounds");

            return ReadElement(row * _columnCount + column);
        }

        public string ReadDataCellNoteElement(int row, int column)
        {
            throw new NotSupportedException();
        }

        public int ReadLine(int row, double[] buffer)
        {
            // Check that the index ar in the 
            if (row >= _rowCount)
                throw new Exception("Index of of bounds");

            byte[] rowBuffer;
            rowBuffer = new byte[_columnCount * DOUBLE_SIZE + 1];

            int offset = row * _columnCount * DOUBLE_SIZE;

            _reader.BaseStream.Seek(offset, SeekOrigin.Begin);
            _reader.Read(rowBuffer, 0, rowBuffer.Length);
            Buffer.BlockCopy(rowBuffer, 0, buffer, 0, buffer.Length);
            return _columnCount;

        }

        public int Write(double[] buffer, int startIndex, int stopIndex)
        {
            int length = stopIndex - startIndex;
            _writer.Write(GetBytes(buffer, startIndex, stopIndex));
            _currentIndex += startIndex - stopIndex;

            return length;
        }

        public int WriteDataNoteCells(string[] buffer, int startIndex, int stopIndex)
        {
            throw new NotSupportedException();
        }

        public bool SupportsDataCellMatrix
        {
            get
            {
                return false;
            }
        }

        public bool DataCellMatrixIsFilled
        {
            get
            {
                throw new NotSupportedException();
            }
        }

        public void WriteElement(int index, double value)
        {
            int offset = index * DOUBLE_SIZE;

            _writer.Seek(offset, SeekOrigin.Begin);
            _writer.Write(value);

        }

        public void WriteElement(int row, int column, double value)
        {
            // Check that the index ar in the 
            if (row >= _rowCount | column >= _columnCount)
                throw new Exception("Index of of bounds");

            WriteElement(row * _columnCount + column, value);

        }

        public static byte[] GetBytes(double[] values, int startIndex, int stopIndex)
        {
            byte[] result;
            int length = stopIndex - startIndex;
            result = new byte[((length + 1) * DOUBLE_SIZE)];
            Buffer.BlockCopy(values, startIndex, result, 0, result.Length);
            return result;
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
                    if (_writer is not null)
                    {
                        _writer.Close();
                    }

                    if (_reader is not null)
                    {
                        _reader.Close();
                    }
                }

                // Free unmanaged resources (unmanaged objects) and override Finalize() below.
                // TODO: set large fields to null.

                if (File.Exists(_filename))
                {
                    try
                    {
                        File.Delete(_filename);
                    }
                    catch (Exception ex)
                    {
                        // Do nothing
                    }
                }

            }
            disposedValue = true;
        }

        // TODO: override Finalize() only if Dispose(ByVal disposing As Boolean) above has code to free unmanaged resources.
        ~PxFileDatastorage()
        {
            // Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
            Dispose(false);
        }

        // This code added by Visual Basic to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public string ReadDataCellNoteElement(int index)
        {
            throw new NotSupportedException();
        }

        public void WriteDataNoteCellElement(int index, string value)
        {
            throw new NotSupportedException();
        }
        public void WriteDataNoteCellElement(int row, int column, string value)
        {
            throw new NotSupportedException();
        }
        #endregion

    }

}