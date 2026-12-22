
namespace PCAxis.Paxiom
{
    /// <summary>
    /// Writes a PXModel to file or a stream in CSV format.
    /// </summary>
    /// <remarks></remarks>
    public class Csv2FileSerializer : CsvFileSerializer, IPXModelStreamSerializer
    {

        #region Constructors
        public Csv2FileSerializer()
        {
        }
        #endregion

        /// <summary>
        /// Serializes the model to the stream in the csv format.
        /// </summary>
        /// <param name="model">The model to serialize</param>
        /// <param name="wr">The stream to serialize to</param>
        /// <remarks></remarks>
        protected override void DoSerialize(PXModel model, System.IO.StreamWriter wr)
        {
            Model = PivotUtil.GetPivotedModelAllStub(model);
            WriteTitle(wr);
            WriteHeading(wr);
            WriteTable(wr);
        }

    }

}