using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Class for handling the Relationtable file format (dBase rel)
    /// </summary>
    /// <remarks></remarks>
    public class RelationtableFileSerializer : IPXModelStreamSerializer
    {

        /// <summary>
        /// Implementation of IPXModelStreamSerializer function
        /// </summary>
        /// <param name="model"></param>
        /// <param name="path"></param>
        /// <remarks></remarks>
        public void Serialize(PXModel model, string path)
        {
            var csvFileSerializer = new CsvFileSerializer();
            PXModel preparedModel;

            preparedModel = PrepareModel(model);

            SetupCSVSerializer(csvFileSerializer);

            csvFileSerializer.Serialize(preparedModel, path);
        }

        /// <summary>
        /// Implementation of IPXModelStreamSerializer function
        /// </summary>
        /// <param name="model"></param>
        /// <param name="stream"></param>
        /// <remarks></remarks>
        public void Serialize(PXModel model, System.IO.Stream stream)
        {
            var csvFileSerializer = new CsvFileSerializer();
            PXModel preparedModel;

            preparedModel = PrepareModel(model);

            SetupCSVSerializer(csvFileSerializer);

            csvFileSerializer.Serialize(preparedModel, stream);
        }

        #region Private functionality
        /// <summary>
        /// Setup the csv serializer with correct property values for the dBase rel export format
        /// </summary>
        /// <param name="csvFileSerializer"></param>
        /// <remarks></remarks>
        private void SetupCSVSerializer(CsvFileSerializer csvFileSerializer)
        {
            csvFileSerializer.Delimiter = Conversions.ToChar(Constants.vbTab);
            csvFileSerializer.DoubleColumn = false;
            csvFileSerializer.WrapTextWithQuote = false;
            csvFileSerializer.ThousandSeparator = false;
        }
        /// <summary>
        /// Prepare a model for export by pivoting the model to have all variables in the Stub
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        private PXModel PrepareModel(PXModel model)
        {
            var pivotOperation = new Operations.Pivot();
            Operations.PivotDescription[] pivotDescriptions;
            Operations.PivotDescription pv;
            PXModel preparedModel;

            pivotDescriptions = new Operations.PivotDescription[model.Meta.Variables.Count];

            // REM Loop Stub and Heading variables and add to pivotDescription
            // REM All variables are placed in the Stub to match the export format to use.
            int pivotDescriptionIndex = -1;
            for (int i = 0, loopTo = model.Meta.Stub.Count - 1; i <= loopTo; i++)
            {
                pivotDescriptionIndex += 1;
                pv = new Operations.PivotDescription();
                pv.VariableName = model.Meta.Stub[i].Name;
                pv.VariablePlacement = PlacementType.Stub;
                pivotDescriptions[pivotDescriptionIndex] = pv;
            }
            for (int i = 0, loopTo1 = model.Meta.Heading.Count - 1; i <= loopTo1; i++)
            {
                pivotDescriptionIndex += 1;
                pv = new Operations.PivotDescription();
                pv.VariableName = model.Meta.Heading[i].Name;
                pv.VariablePlacement = PlacementType.Stub; // Place all variables in stub
                pivotDescriptions[pivotDescriptionIndex] = pv;
            }

            preparedModel = pivotOperation.Execute(model, pivotDescriptions);

            // Also ensure that rounding is in the std format
            preparedModel.Meta.Rounding = RoundingType.BankersRounding;

            return preparedModel;
        }
        #endregion
    }
}