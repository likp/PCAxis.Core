
namespace PCAxis.Paxiom
{

    public class PaxiomUtil
    {
        public static void SetCode(ValueType value, string code)
        {
            value.SetCode(code);
        }

        public static void SetData(PXModel model, PXData data)
        {
            model.SetData(data);
        }

        public static void SetLanguage(Variable variable, int languageIndex)
        {
            variable.SetLanguage(languageIndex);
        }

        public static void ResizeLanguageVariables(Variable variable, int size)
        {
            variable.ResizeLanguageVariables(size);
        }


    }

}