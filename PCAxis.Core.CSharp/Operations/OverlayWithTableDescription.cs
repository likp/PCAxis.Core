
namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Class for supporting the OverlayWithTable operation
    /// </summary>
    /// <remarks></remarks>
    public class OverlayWithTableDescription
    {
        public PXModel OverlayModel;
        public string OverlayVariable;
        public string OverlayCode1;
        public string OverlayCode2;
        public string OverlayValue1;
        public string OverlayValue2;

        /// <summary>
        /// Empty constructor
        /// </summary>
        /// <remarks></remarks>
        public OverlayWithTableDescription()
        {

        }

        /// <summary>
        /// Cunstructor for initializing all public parameters
        /// </summary>
        /// <param name="overlayModel"></param>
        /// <param name="overlayVariable"></param>
        /// <param name="overlayCode1"></param>
        /// <param name="overlayCode2"></param>
        /// <param name="overlayValue1"></param>
        /// <param name="overlayValue2"></param>
        /// <remarks></remarks>
        public OverlayWithTableDescription(PXModel overlayModel, string overlayVariable, string overlayCode1, string overlayCode2, string overlayValue1, string overlayValue2)




        {
            OverlayModel = overlayModel;
            OverlayVariable = overlayVariable;
            OverlayCode1 = overlayCode1;
            OverlayCode2 = overlayCode2;
            OverlayValue1 = overlayValue1;
            OverlayValue2 = overlayValue2;
        }

    }
}