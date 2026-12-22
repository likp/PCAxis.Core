
namespace PCAxis.Paxiom.Operations
{
    public class LinkWithTableDescription
    {
        /// <summary>
        /// PXModel to link into the existing model.
        /// </summary>
        /// <remarks></remarks>
        public PXModel LinkWithTableModel;

        /// <summary>
        /// Empty constructor
        /// </summary>
        /// <remarks></remarks>
        public LinkWithTableDescription()
        {

        }
        /// <summary>
        /// Constructor for sent linkmodel
        /// </summary>
        /// <remarks></remarks>
        public LinkWithTableDescription(PXModel linkModel)
        {
            LinkWithTableModel = linkModel;
        }

    }
}