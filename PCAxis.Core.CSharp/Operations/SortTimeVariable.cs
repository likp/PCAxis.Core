using System.Linq;

namespace PCAxis.Paxiom.Operations
{
    /// <summary>
    /// Operation that sort the timevariable ascending or descending
    /// </summary>
    /// <remarks></remarks>
    public class SortTimeVariable : IPXOperation
    {

        /// <summary>
        /// Operation for sorting time variable
        /// </summary>
        /// <param name="model">The PX model object to sort</param>
        /// <param name="rhs">Operation description object</param>
        /// <returns>A PX model with sorted time variable</returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel model, object rhs)
        {
            if (!(rhs is SortTimeVariableDescription))
            {
                throw new PXOperationException("SortTimeVariableDescription required");
            }

            return Execute(model, (SortTimeVariableDescription)rhs);
        }

        /// <summary>
        /// Operation for sorting time variable
        /// </summary>
        /// <param name="model">The PX model object to sort</param>
        /// <param name="rhs">SortTimeVariableDescription object</param>
        /// <returns>A PX model with sorted time variable</returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel model, SortTimeVariableDescription rhs)
        {
            foreach (Variable variable in model.Meta.Variables)
            {
                if (variable.IsTime)
                {
                    model = SortTimeValues(model, variable, rhs);
                    break;
                }
            }

            return model;
        }

        private PXModel SortTimeValues(PXModel model, Variable variable, SortTimeVariableDescription rhs)
        {
            IOrderedEnumerable<ValueType> vals = null;
            int[] indexes = new int[variable.Values.Count];
            int i;
            int j;
            ChangeValueOrderDescription orderDesc;
            ChangeValueOrder op;

            switch (rhs.SortOrder)
            {
                case SortTimeVariableDescription.SortOrderType.Ascending:
                    vals = from v in
                               from v in variable.Values
                               select v
                           orderby v.TimeValue
                           select v;
                    break;
                case SortTimeVariableDescription.SortOrderType.Descending:
                    vals = from v in
                               from v in variable.Values
                               select v
                           orderby v.TimeValue descending
                           select v;
                    break;
            }

            i = 0;
            foreach (ValueType val in variable.Values)
            {
                j = 0;
                foreach (ValueType v in vals)
                {
                    if (v.Equals(val))
                    {
                        indexes[i] = j;
                        break;
                    }
                    j = j + 1;
                }
                i = i + 1;
            }

            orderDesc = new ChangeValueOrderDescription(variable.Code, indexes);
            op = new ChangeValueOrder();
            model = op.Execute(model, orderDesc);

            return model;
        }

    }
}