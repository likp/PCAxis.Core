
namespace PCAxis.Paxiom.Operations
{

    public class PivotDescription
    {
        public string VariableName;
        public PlacementType VariablePlacement;

        public PivotDescription()
        {

        }

        public PivotDescription(string variableName, PlacementType placement)
        {
            VariableName = variableName;
            VariablePlacement = placement;
        }
    }

}