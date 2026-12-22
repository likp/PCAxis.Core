
namespace PCAxis.Paxiom
{

    /// <summary>
    /// Class for handling variables that do not belong to a PXMeta object (special case!!!)
    /// </summary>
    /// <remarks></remarks>
    public class VariableHelper
    {

        /// <summary>
        /// Delete alla languages from variable except the language with the given language index
        /// </summary>
        /// <param name="var">Variable object</param>
        /// <param name="langIndex">Index of language to keep</param>
        /// <remarks></remarks>
        public static void DeleteAllLanguagesExceptOne(Variable @var, int langIndex)
        {
            if (langIndex > @var.m_name.Length - 1)
            {
                // Index out of range - exit sub
                return;
            }

            @var.mLanguageIndex = langIndex;
            @var.SetCurrentLanguageDefault();
            @var.SetLanguage(0);
            @var.ResizeLanguageVariables(1);
        }

    }

}