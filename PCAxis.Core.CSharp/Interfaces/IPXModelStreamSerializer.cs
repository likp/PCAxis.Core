
namespace PCAxis.Paxiom
{
    /// <summary>
    /// Interface which presist a PXModel to a data source
    /// </summary>
    /// <remarks></remarks>
    public interface IPXModelStreamSerializer
    {

        /// <summary>
        /// Persist the model to the data storage
        /// </summary>
        /// <param name="model">model to persist</param>
        /// <param name="path">path to det data store</param>
        /// <remarks></remarks>
        void Serialize(PXModel model, string path);

        /// <summary>
        /// Persist the model to a stream
        /// </summary>
        /// <param name="model">model to persist</param>
        /// <param name="stream">stream that the model will be persisted to</param>
        /// <remarks></remarks>
        void Serialize(PXModel model, System.IO.Stream stream);
    }
}