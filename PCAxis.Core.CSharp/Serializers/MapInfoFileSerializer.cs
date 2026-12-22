using System;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Writes a PXModel to file or a stream in CSV format suitable for MapInfo.
    /// </summary>
    /// <remarks></remarks>
    public class MapInfoFileSerializer : IPXModelStreamSerializer
    {

        #region Private fields
        private CsvFileSerializer csvSerializer;
        private bool _originalDoubleColumn;
        #endregion

        #region Constructors
        public MapInfoFileSerializer()
        {
            csvSerializer = new CsvFileSerializer();
            csvSerializer.Delimiter = ',';
            csvSerializer.DoubleColumn = true;
            csvSerializer.Title = false;
            csvSerializer.ThousandSeparator = false;
        }
        #endregion

        #region IPXModelStreamSerializer Interface members
        /// <summary>
        /// Write a PXModel to a file.
        /// </summary>
        /// <param name="model">The PXModel to write.</param>
        /// <param name="path">The complete file path to write to. <I>path</I> can be a file name.</param>
        /// <remarks></remarks>
        public void Serialize(PXModel model, string path)
        {
            CheckModel(model);
            SetDoubleColumn(model);
            csvSerializer.Serialize(model, path);
            RestoreDoubleColumn(model);
        }

        /// <summary>
        /// Write a PXModel to a stream.
        /// </summary>
        /// <param name="model">The PXModel to write.</param>
        /// <param name="stream">The stream to write to.</param>
        /// <remarks>The caller is responsible of disposing the stream.</remarks>
        public void Serialize(PXModel model, System.IO.Stream stream)
        {
            CheckModel(model);
            SetDoubleColumn(model);
            csvSerializer.Serialize(model, stream);
            RestoreDoubleColumn(model);
        }

        #endregion

        /// <summary>
        /// Verifies that it is possible to create a MapInfo-file from the model
        /// </summary>
        /// <param name="model">The PXModel to verify</param>
        /// <remarks></remarks>
        private void CheckModel(PXModel model)
        {
            if (model is null)
                throw new ArgumentNullException("model");

            CheckMap(model);
        }

        /// <summary>
        /// Verifies that the MAP-variable is ok
        /// </summary>
        /// <param name="model">The PXModel to verify</param>
        /// <remarks>
        /// Three requirements must be fulfilled:
        /// 1. A MAP-variable must exist
        /// 2. The MAP-variable must be in the stub
        /// 3. The MAP-variable must be the only variable in the stub
        /// </remarks>
        private void CheckMap(PXModel model)
        {

            foreach (Variable @var in model.Meta.Variables)
            {
                // 1. Verify that a map-variable exists
                if (!string.IsNullOrEmpty(@var.Map))
                {

                    // 2. Verify that the stub only contains one variable
                    if (model.Meta.Stub.Count > 1)
                    {
                        // TODO: Errorcode
                        throw new PXSerializationException("Export to MapInfo-file requires that the map-variable is the only stubvariable", "");
                    }

                    // 3. Verify that map-variable is the variable in the stub
                    if (!model.Meta.Stub[0].Equals(@var))
                    {
                        // TODO: Errorcode
                        throw new PXSerializationException("Export to MapInfo-file requires that the map-variable is the only stubvariable", "");
                    }

                    // Map ok!
                    return;
                }
            }

            // TODO: Errorcode
            throw new PXSerializationException("Export to MapInfo-file requires a map-variable", "");
        }

        /// <summary>
        /// The MapInfo file format requires that the mapvariable (the only stubvariable) is doublecolumn.
        /// This method explicitly sets doublecolumn = true for this variable.
        /// </summary>
        /// <param name="model">The PX-model</param>
        /// <remarks></remarks>
        private void SetDoubleColumn(PXModel model)
        {
            if (model.Meta.Stub.Count != 1)
            {
                throw new PXSerializationException("Export to MapInfo-file requires that there are only one stubvariable", "");
            }

            _originalDoubleColumn = model.Meta.Stub[0].DoubleColumn;

            if (model.Meta.Stub[0].Values.Count == 0)
            {
                throw new PXSerializationException("Export to MapInfo-file requires that there are at least one value for the stubvariable", "");
            }

            if (!model.Meta.Stub[0].Values[0].HasCode())
            {
                throw new PXSerializationException("Export to MapInfo-file requires that the values for the stubvariable has codes", "");
            }

            if (!model.Meta.Stub[0].Values.ValuesHaveCodes)
            {
                throw new PXSerializationException("Export to MapInfo-file requires that the values for the stubvariable has codes", "");
            }

            model.Meta.Stub[0].DoubleColumn = true;
        }

        /// <summary>
        /// When exporting to MapInfo file format doublecolumn is explicitly set to true in the model
        /// for the stubvariable.
        /// This metod restores the doublecolumn value for the stubvariable after export.
        /// </summary>
        /// <param name="model">The PX-model</param>
        /// <remarks></remarks>
        private void RestoreDoubleColumn(PXModel model)
        {
            model.Meta.Stub[0].DoubleColumn = _originalDoubleColumn;
        }
    }

}