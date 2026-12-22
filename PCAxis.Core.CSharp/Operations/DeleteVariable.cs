using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Operation that deletes a variable from a PXModel.
    /// </summary>
    /// <remarks></remarks>
    public class DeleteVariable : IPXOperation
    {

        /// <summary>
        /// Implementation of the IPXOperation Execute function
        /// </summary>
        /// <param name="lhs">The input model</param>
        /// <param name="rhs">Description about the operation</param>
        /// <returns>A new PXModel where the variable has been deleted</returns>
        /// <remarks>Throws an exception if the description parameter rhs is not of the type DeleteVariableDescription</remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is DeleteVariableDescription))
            {
                throw new PXOperationException("DeleteVariableDescription required");
            }

            return Execute(lhs, (DeleteVariableDescription)rhs);
        }

        /// <summary>
        /// Executes the variable delete operation
        /// </summary>
        /// <param name="oldModel">The input model</param>
        /// <param name="rhs">Description of which variable to delete</param>
        /// <returns>A new PXModel where the variable has been deleted</returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, DeleteVariableDescription rhs)
        {
            PXModel newModel;
            PXMeta newMeta;
            PXData newData;
            Variable variable;
            ValueType value;
            var elims = new List<EliminationDescription>();
            EliminationDescription elimDesc;
            Elimination elim;

            newMeta = oldModel.Meta.CreateCopy();
            newData = oldModel.Data.CreateCopy();

            // Create new model to return
            newModel = new PXModel(newMeta, newData);

            variable = newModel.Meta.Variables.GetByCode(rhs.variableCode);

            if (variable is null)
            {
                throw new PXOperationException("Cannot find variable");
            }

            value = variable.Values.GetByCode(rhs.valueCode);

            if (value is null)
            {
                throw new PXOperationException("Cannot find value");
            }

            if (rhs.addToContents)
            {
                int selectedLanguageIndex;
                string[] langs = newModel.Meta.GetAllLanguages();

                if (langs is null)
                {
                    if (langs is null)
                    {
                        // Only default language exists - Add it to langs
                        langs = new string[1];
                        langs[0] = newModel.Meta.Language;
                    }
                }

                // Get selected language index so we can restore it 
                selectedLanguageIndex = newModel.Meta.CurrentLanguageIndex;

                // Change contents for all languages
                for (int i = 0, loopTo = langs.Length - 1; i <= loopTo; i++)
                {
                    newModel.Meta.SetLanguage(i);
                    newModel.Meta.Contents = newModel.Meta.Contents + ", " + value.ValueString;
                }

                // Restore selected language
                newModel.Meta.SetLanguage(selectedLanguageIndex);
            }

            variable.EliminationValue = value;
            variable.Elimination = true;

            elimDesc = new EliminationDescription(variable.Code, true);
            elims.Add(elimDesc);
            elim = new Elimination();

            newModel = elim.Execute(newModel, elims.ToArray());

            newModel.Meta.CreateTitle();
            newModel.Meta.Prune();
            newModel.IsComplete = true;
            return newModel;
        }

    }

}