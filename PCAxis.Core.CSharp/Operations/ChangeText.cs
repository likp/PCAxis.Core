using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Class for handling ChangeText Operation
    /// </summary>
    /// <remarks></remarks>
    public class ChangeText : IPXOperation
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
            if (!(rhs is ChangeTextDescription))
            {
                throw new PXOperationException("Parameter is not supported");
            }

            return Execute(lhs, (ChangeTextDescription)rhs);

        }

        /// <summary>
        /// Local Execute function handling the typeCasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, ChangeTextDescription rhs)
        {
            PXModel newModel;
            PXMeta newMeta;
            PXData newData;
            Variable v;

            newMeta = oldModel.Meta.CreateCopy();
            newData = oldModel.Data.CreateCopy();

            // Create new model to return
            newModel = new PXModel(newMeta, newData);

            // Variables
            foreach (KeyValuePair<string, string> itm in rhs.Variables)
            {
                v = newModel.Meta.Variables.GetByCode(itm.Key);
                v.Name = itm.Value;
            }

            // Contents and Units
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
                newModel.Meta.Contents = rhs.Content;
                newModel.Meta.ContentInfo.Units = rhs.Units;
            }

            // Restore selected language
            newModel.Meta.SetLanguage(selectedLanguageIndex);

            newModel.Meta.DeleteAllLanguagesExceptCurrent();

            // Save
            newModel.Meta.CreateTitle();
            newModel.Meta.Prune();
            newModel.IsComplete = true;

            return newModel;
        }
    }

}