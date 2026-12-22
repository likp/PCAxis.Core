
namespace PCAxis.Paxiom
{
    public interface IDataStorage
    {

        bool DataCellMatrixIsFilled { get; }

        int Write(double[] buffer, int startIndex, int stopIndex);

        bool SupportsDataCellMatrix { get; }

        int WriteDataNoteCells(string[] buffer, int startIndex, int stopIndex);

        string ReadDataCellNoteElement(int row, int column);

        string ReadDataCellNoteElement(int index);

        void WriteDataNoteCellElement(int index, string value);

        void WriteDataNoteCellElement(int row, int column, string value);
        void WriteElement(int index, double value);
        void IncrementElement(int index, double value);
        int ReadLine(int lineNumber, double[] buffer);
        double ReadElement(int row, int column);
        double ReadElement(int index);

        void WriteElement(int row, int column, double value);
        void IncrementElement(int row, int column, double value);

        IDataStorage CreateCopy();

        int MatrixRowCount { get; }
        int MatrixColumnCount { get; }
        int MatrixSize { get; }
        int CurrentIndex { get; set; }



    }

}