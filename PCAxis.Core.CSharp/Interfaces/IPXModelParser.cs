
namespace PCAxis.Paxiom
{

    // <summary>
    // Interface which ...TODO
    // </summary>
    public interface IPXModelParser
    {
        // <summary>
        // The PXModel will call this function to retrieve all the meta information for the PXFile
        // The implementor should call the MetaHandler for each new metadata
        // <seealso cref="MetaHandler">See the NewMeta Event for more information</seealso>
        // </summary>
        void ParseMeta(MetaHandler handler, string preferredLanguage);

        // <summary>
        // The PXModel will call this function to retrieve all the data for the PXFile.
        // The implementor should call the DataHandler delegate function for all the data.
        // </summary>
        void ParseData(DataHandler handler, int preferredBufferSize);

        // <summary>
        // Delegate function that should be invoked for each data value and in the same order as the metadata was fetched. 
        // The data value should be in a string format.
        // </summary>
        // </remark>
        // If the datamatrix contains NPM-values then the proper constant should be returned.
        // </remark>
        public delegate void DataHandler(double[] dataBuffer, int startIndex, int stopIndex, ref bool stopReading);

        // <summary>
        // Delegate which must be called for each new metadata value.
        // <example>
        // This example show how to set the PC-Axis version value for the default language
        // <code>
        // Dim values As New System.Collections.Specialized.StringCollection
        // values.Add("2000")
        // NewMeta("AXIS-VERSION", nothing, nothing, values)
        // </code>
        // </example>
        // </summary>
        public delegate bool MetaHandler(string keyword, string language, string subkey, System.Collections.Specialized.StringCollection values);

    }

}