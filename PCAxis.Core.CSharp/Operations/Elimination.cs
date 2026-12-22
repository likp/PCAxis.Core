using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{

    public class Elimination : IPXOperation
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
            if (!(rhs is EliminationDescription[]))
            {
                throw new PXOperationException("Paramater not suported");
            }

            return Execute(lhs, (EliminationDescription[])rhs);
        }

        /// <summary>
        /// Local Execute function handling the typeCasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="eliminations"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, EliminationDescription[] eliminations)
        {
            var newModel = oldModel.CreateCopy();
            var newMeta = newModel.Meta;
            var newData = oldModel.Data.CreateCopy();
            var selectionList = new List<Selection>();
            Selection selection;
            Variable variable;

            PaxiomUtil.SetData(newModel, newData);

            // Delete values so the new PXData has the right matrix size
            foreach (EliminationDescription elim in eliminations)
            {
                if (elim.EliminationByValue)
                {
                    variable = newModel.Meta.Variables.GetByCode(elim.VariableCode);
                    if (variable is not null && variable.EliminationValue is not null)
                    {
                        // Create a selection with all the values that shall be deleted (all values except the eliminationvalue)
                        selection = new Selection(variable.Code);
                        foreach (ValueType value in variable.Values)
                        {
                            if (!value.Equals(variable.EliminationValue))
                            {
                                selection.ValueCodes.Add(value.Code);
                            }
                        }
                        selectionList.Add(selection);
                    }
                }
            }

            // Delete the values
            if (selectionList.Count > 0)
            {
                var delval = new DeleteValue();
                newModel = delval.Execute(newModel, selectionList.ToArray());
            }

            // Remove all variables with elimination value
            for (int i = 0, loopTo = eliminations.Length - 1; i <= loopTo; i++)
            {
                if (eliminations[i].EliminationByValue)
                {
                    var v = newModel.Meta.Variables.GetByCode(eliminations[i].VariableCode);
                    // If variable is a content variable it is already deleted in delval.Execute because contentvariables
                    // with only one value always is removed.
                    if (v is not null)
                    {
                        newMeta.RemoveVariable(v);
                    }

                }
            }

            // Remove all variables with no elimination value
            Sum func;
            SumDescription sumDesc;
            for (int i = 0, loopTo1 = eliminations.Length - 1; i <= loopTo1; i++)
            {
                if (!eliminations[i].EliminationByValue)
                {
                    var v = newModel.Meta.Variables.GetByCode(eliminations[i].VariableCode);
                    sumDesc = CreateSumDescription(v);
                    func = new Sum();
                    newModel = func.Execute(newModel, sumDesc);
                }
            }


            foreach (EliminationDescription ei in eliminations)
            {
                Variable v;
                v = newModel.Meta.Variables.GetByCode(ei.VariableCode);
                // Removes the variable from the collections if not already removed
                if (v is not null)
                {
                    newModel.Meta.RemoveVariable(v);
                }
            }

            // Call Prune to validate CellNotes/DataNoteCells ...
            newModel.Meta.Prune();

            newModel.Meta.CreateTitle();

            return newModel;
        }



        private static SumDescription CreateSumDescription(Variable variable)
        {
            var sd = new SumDescription();
            sd.VariableCode = variable.Code;
            sd.NewValueCode = "?";
            sd.NewValueName = "?";
            sd.KeepValues = false;
            sd.Operation = SumOperationType.Addition;

            for (int i = 0, loopTo = variable.Values.Count - 1; i <= loopTo; i++)
                sd.ValueCodes.Add(variable.Values[i].Code);

            return sd;
        }
    }

}