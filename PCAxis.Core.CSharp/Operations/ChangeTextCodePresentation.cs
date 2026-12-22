using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{

    /// <summary>
    /// Class for handling Change text/code presentation Operation
    /// </summary>
    /// <remarks></remarks>
    public class ChangeTextCodePresentation : IPXOperation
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
            if (!(rhs is ChangeTextCodePresentationDescription))
            {
                throw new PXOperationException("Parameter is not supported");
            }

            return Execute(lhs, (ChangeTextCodePresentationDescription)rhs);
        }

        /// <summary>
        /// Local Execute function handling the typeCasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, ChangeTextCodePresentationDescription rhs)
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
            foreach (KeyValuePair<string, HeaderPresentationType> itm in rhs.PresentationDictionary)
            {
                v = newModel.Meta.Variables.GetByCode(itm.Key);
                v.PresentationText = (int)itm.Value;
            }

            // 'Contents and Units
            // Dim selectedLanguageIndex As Integer
            // Dim langs() As String = newModel.Meta.GetAllLanguages()

            // If langs Is Nothing Then
            // If langs Is Nothing Then
            // 'Only default language exists - Add it to langs
            // ReDim langs(0)
            // langs(0) = newModel.Meta.Language
            // End If
            // End If

            // 'Get selected language index so we can restore it 
            // selectedLanguageIndex = newModel.Meta.CurrentLanguageIndex

            // 'Change contents for all languages
            // For i As Integer = 0 To langs.Length - 1
            // newModel.Meta.SetLanguage(i)
            // newModel.Meta.Contents = rhs.Content
            // newModel.Meta.ContentInfo.Units = rhs.Units
            // Next

            // 'Restore selected language
            // newModel.Meta.SetLanguage(selectedLanguageIndex)

            // newModel.Meta.DeleteAllLanguagesExceptCurrent()

            // Save
            // newModel.Meta.CreateTitle()
            // newModel.Meta.Prune()
            newModel.IsComplete = true;

            return newModel;
        }
    }

}