
namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Class for handling ChangeDecimals Operation
    /// </summary>
    /// <remarks></remarks>
    public class ChangeDecimals : IPXOperation
    {

        /// <summary>
        /// Implementation of IPXOperation Execute function
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is ChangeDecimalsDescription))
            {
                throw new PXOperationException("Parameter is not supported");
            }

            return Execute(lhs, (ChangeDecimalsDescription)rhs);
        }

        /// <summary>
        /// Local Execute function handling the typeCasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, ChangeDecimalsDescription rhs)
        {
            var newMeta = oldModel.Meta.CreateCopy();
            var newData = oldModel.Data.CreateCopy();
            var newModel = new PXModel(newMeta, newData);

            newModel.Meta.Decimals = rhs.Decimals;
            newModel.Meta.ShowDecimals = rhs.Decimals;

            return newModel;
        }

    }

}