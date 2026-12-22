using System.Collections.Generic;
using System.Linq;

namespace PCAxis.Paxiom
{

    /// <summary>
    /// Utility class for handling pivoting 
    /// </summary>
    /// <remarks></remarks>
    public class PivotUtil
    {

        /// <summary>
        /// Gets the object model pivoted with all variables in stub
        /// </summary>
        /// <param name="oldModel">The model to be pivoted</param>
        /// <returns>pivoted model</returns>

        public static PXModel GetPivotedModelAllStub(PXModel oldModel)
        {
            var pd = new List<Operations.PivotDescription>();

            var nonContentVariables = oldModel.Meta.Variables.Where(v => v.IsTime == false & v.IsContentVariable == false);
            var timeVariable = oldModel.Meta.Variables.Where(v => v.IsTime == true).FirstOrDefault();
            var contentVariable = oldModel.Meta.Variables.Where(v => v.IsContentVariable == true).FirstOrDefault();

            foreach (var variable in nonContentVariables)
                pd.Add(new Operations.PivotDescription(variable.Name, PlacementType.Stub));

            if (timeVariable is not null)
            {
                pd.Add(new Operations.PivotDescription(timeVariable.Name, PlacementType.Stub));
            }

            if (contentVariable is not null)
            {
                pd.Add(new Operations.PivotDescription(contentVariable.Name, PlacementType.Stub));
            }

            var pivot = new Operations.Pivot();

            return pivot.Execute(oldModel, pd.ToArray());
        }
    }

}