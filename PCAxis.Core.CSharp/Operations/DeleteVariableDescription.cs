
namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Description class for the Delete variable operation implemented in the DeleteVariable class.
    /// </summary>
    /// <remarks></remarks>
    public class DeleteVariableDescription
    {
        /// <summary>
        /// Code of the variable to delete from the model
        /// </summary>
        /// <remarks></remarks>
        public string variableCode;
        /// <summary>
        /// Code of the value to use as the elimination value for the deleted variable
        /// </summary>
        /// <remarks></remarks>
        public string valueCode;
        /// <summary>
        /// If the name of the value described by the member valueCode should be added to PXMeta.Contents or not
        /// </summary>
        /// <remarks></remarks>
        public bool addToContents;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <remarks></remarks>
        public DeleteVariableDescription()
        {

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="varCode">Code of the variable to delete</param>
        /// <param name="valCode">Code of the value to use as the elimination value for the deleted variable</param>
        /// <param name="contentsAdd">If the name of the value described by parameter valCode should be added to PXMeta.Contents or not</param>
        /// <remarks></remarks>
        public DeleteVariableDescription(string varCode, string valCode, bool contentsAdd)
        {
            variableCode = varCode;
            valueCode = valCode;
            addToContents = contentsAdd;
        }
    }

}