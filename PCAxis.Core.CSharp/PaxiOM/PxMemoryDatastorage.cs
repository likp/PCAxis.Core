using System;
using System.Linq;

namespace PCAxis.Paxiom
{

    public class PxMemoryDatastorage : IDataStorage
    {


        private double[] _matrix;
        private string[] _dataNoteCellMatrix;
        private int _currentIndex;
        private int _rowSize;
        private int _rowCount;
        private int _matrixSize;
        private bool _writeDataNoteCellsHasBeenUsed = false;
        private bool _supportsDataCellMatrix;


        public PxMemoryDatastorage(int rowCount, int rowSize)
        {
            SetMatrixSize(rowCount, rowSize);
            _currentIndex = 0;
        }

        public void SetMatrixSize(int rowCount, int rowSize)
        {
            _matrix = new double[(rowCount * rowSize)];
            _dataNoteCellMatrix = new string[(rowCount * rowSize)];
            _rowSize = rowSize;
            _rowCount = rowCount;
            _matrixSize = _rowSize * _rowCount;

            _writeDataNoteCellsHasBeenUsed = false;
        }

        public void IncrementElement(int index, double value)
        {
            _matrix[index] = PXData.AddElements(_matrix[index], value);
        }

        public void IncrementElement(int row, int column, double value)
        {
            if (column >= _rowSize | row > _rowCount)
            {
                throw new IndexOutOfRangeException();
            }

            int index = row * _rowSize + column;

            _matrix[index] = PXData.AddElements(_matrix[index], value);
        }

        public double ReadElement(int index)
        {
            return _matrix[index];
        }

        public string ReadDataCellNoteElement(int index)
        {
            return _dataNoteCellMatrix[index];
        }

        public double ReadElement(int row, int column)
        {
            if (column >= _rowSize | row > _rowCount)
            {
                throw new IndexOutOfRangeException();
            }

            int index = row * _rowSize + column;

            return _matrix[index];
        }

        public string ReadDataCellNoteElement(int row, int column)
        {
            if (column >= _rowSize | row > _rowCount)
            {
                throw new IndexOutOfRangeException();
            }

            int index = row * _rowSize + column;

            return _dataNoteCellMatrix[index];
        }

        public int ReadLine(int lineNumber, double[] buffer)
        {
            // Checks that the line numbr is within the bounds 
            if (lineNumber < 0 | lineNumber > _rowCount)
            {
                throw new IndexOutOfRangeException("lineNumber differs the row count of the data matrix");
            }

            // Checks that the destination buffer has the right size
            if (buffer.Length < _rowSize)
            {
                // TODO Consider throw exception
                return 0;
            }

            // Copys the data to the buffer
            Array.Copy(_matrix, _rowSize * lineNumber, buffer, 0, _rowSize);

            return _rowSize;
        }

        private int _currentIndexBeforeLastWrite = 0;

        public int Write(double[] buffer, int startIndex, int stopIndex)
        {
            _currentIndexBeforeLastWrite = _currentIndex;
            int length = stopIndex - startIndex + 1;
            Array.Copy(buffer, startIndex, _matrix, _currentIndex, length);
            _currentIndex += length;

            return length;
        }

        public int WriteDataNoteCells(string[] buffer, int startIndex, int stopIndex)
        {
            int length = stopIndex - startIndex + 1;
            Array.Copy(buffer, startIndex, _dataNoteCellMatrix, _currentIndexBeforeLastWrite, length);
            _writeDataNoteCellsHasBeenUsed = true;

            return length;
        }

        public bool SupportsDataCellMatrix
        {
            get
            {
                return true;
            }
        }

        public bool DataCellMatrixIsFilled
        {
            get
            {
                return _writeDataNoteCellsHasBeenUsed;
            }
        }

        public void WriteElement(int index, double value)
        {
            _matrix[index] = value;
        }

        public void WriteDataNoteCellElement(int index, string value)
        {
            _dataNoteCellMatrix[index] = value;
            _writeDataNoteCellsHasBeenUsed = true;
        }

        public void WriteElement(int row, int column, double value)
        {
            if (column >= _rowSize | row > _rowCount)
            {
                throw new IndexOutOfRangeException();
            }

            int index = row * _rowSize + column;

            _matrix[index] = value;
        }




        public void WriteDataNoteCellElement(int row, int column, string value)
        {
            if (column >= _rowSize | row > _rowCount)
            {
                throw new IndexOutOfRangeException();
            }

            int index = row * _rowSize + column;
            _dataNoteCellMatrix[index] = value;
            _writeDataNoteCellsHasBeenUsed = true;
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

        public int MatrixColumnCount
        {
            get
            {
                return _rowSize;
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

        public IDataStorage CreateCopy()
        {

            PxMemoryDatastorage newObject;

            newObject = (PxMemoryDatastorage)MemberwiseClone();

            newObject._matrix = new double[(_matrix.Count())];
            Array.Copy(_matrix, newObject._matrix, _matrix.Length);
            newObject._writeDataNoteCellsHasBeenUsed = _writeDataNoteCellsHasBeenUsed;
            newObject._supportsDataCellMatrix = _supportsDataCellMatrix;

            return newObject;
        }


    }
}