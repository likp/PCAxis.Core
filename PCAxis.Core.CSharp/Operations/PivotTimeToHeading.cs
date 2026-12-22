using System.Linq;

namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Class for handling PivotTimeToHeading Operation. After the operation has been executed the time variable will be in 
    /// the heading and all other variables in the stub
    /// </summary>
    /// <remarks></remarks>
    public class PivotTimeToHeading : IPXOperation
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
            var piv = new Pivot();

            var q = from v in lhs.Meta.Variables
                    select new PivotDescription(v.Name, v.IsTime ? PlacementType.Heading : PlacementType.Stub);

            return piv.Execute(lhs, q.ToArray());

        }
    }

}