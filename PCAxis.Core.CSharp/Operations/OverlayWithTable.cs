
namespace PCAxis.Paxiom.Operations
{
    public class OverlayWithTable : IPXOperation
    {

        private OperationsHelper _operationsHelper = new OperationsHelper();

        /// <summary>
        /// Implementation of IPXOperation Execute function
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is OverlayWithTableDescription))
            {
                throw new PXOperationException("Parameter is not supported");
            }

            return Execute(lhs, (OverlayWithTableDescription)rhs);
        }

        /// <summary>
        /// Execute function handling the typecasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, OverlayWithTableDescription rhs)
        {
            PXModel overlayModel;

            var newModel = oldModel.CreateCopy();
            var newMeta = newModel.Meta;
            var newData = newModel.Data;

            string[] variableCodesToChangeValueOrder;

            if (rhs.OverlayModel is null)
            {
                throw new PXOperationException("Overlay Model is missing.");
            }
            if (rhs.OverlayVariable is null)
            {
                throw new PXOperationException("Overlay Variable is missing.");
            }
            if (rhs.OverlayCode1 is null | rhs.OverlayCode2 is null)
            {
                throw new PXOperationException("Overlay variable Code is missing.");
            }
            if (rhs.OverlayValue1 is null | rhs.OverlayValue2 is null)
            {
                throw new PXOperationException("Overlay variable Value is missing.");
            }

            // Codes and values should be different
            if ((rhs.OverlayCode1 ?? "") == (rhs.OverlayCode2 ?? "") | (rhs.OverlayValue1 ?? "") == (rhs.OverlayValue2 ?? ""))
            {
                throw new PXOperationException("The new Values cannot have the same codes or values.");
            }

            overlayModel = rhs.OverlayModel;

            // Verify that we have the same variables and values in both models
            variableCodesToChangeValueOrder = _operationsHelper.EnsureSameVariablesAndValues(ref oldModel, ref overlayModel);

            // Change value order for any variable code present in the array
            overlayModel = _operationsHelper.ChangeValueOrders(oldModel, overlayModel, variableCodesToChangeValueOrder);

            // Pivot the overlaymodel to match oldmodel
            overlayModel = _operationsHelper.PivotModelToMatch(oldModel, overlayModel);

            // REM Insert new variable in meta - first in Stub
            var newVar = new Variable(rhs.OverlayVariable, PlacementType.Stub);
            var value1 = new ValueType(rhs.OverlayValue1);
            var value2 = new ValueType(rhs.OverlayValue2);
            PaxiomUtil.SetCode(value1, rhs.OverlayCode1);
            PaxiomUtil.SetCode(value2, rhs.OverlayCode2);
            newVar.Values.Add(value1);
            newVar.Values.Add(value2);
            newMeta.InsertVariable(0, newVar);

            // Create space for the new data
            newData.SetMatrixSize(newMeta.GetRowCount(), newMeta.GetRowLength());

            // Insert data from oldModel in new matrix
            int newMatrixRowIndex = 0;
            for (int rowIndex = 0, loopTo = oldModel.Data.MatrixRowCount - 1; rowIndex <= loopTo; rowIndex++)
            {
                for (int columnIndex = 0, loopTo1 = oldModel.Data.MatrixColumnCount - 1; columnIndex <= loopTo1; columnIndex++)
                    newData.WriteElement(newMatrixRowIndex, columnIndex, oldModel.Data.ReadElement(rowIndex, columnIndex));
                newMatrixRowIndex += 1;
            }
            // And now insert data from the overlay model
            for (int rowIndex = 0, loopTo2 = overlayModel.Data.MatrixRowCount - 1; rowIndex <= loopTo2; rowIndex++)
            {
                for (int columnIndex = 0, loopTo3 = overlayModel.Data.MatrixColumnCount - 1; columnIndex <= loopTo3; columnIndex++)
                    newData.WriteElement(newMatrixRowIndex, columnIndex, overlayModel.Data.ReadElement(rowIndex, columnIndex));
                newMatrixRowIndex += 1;
            }

            // Create new model, its title and set as complete.
            newModel.Meta.CreateTitle();
            newModel.IsComplete = true;

            return newModel;
        }
    }
}