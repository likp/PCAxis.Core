using System;
using System.Reflection;
using PCAxis.Paxiom.ClassAttributes;

namespace PCAxis
{
    public class Util
    {

        /// <summary>
        /// Depending on settings in the model, title should be read from different properties.
        /// </summary>
        /// <param name="model">The model to get the title from</param>
        /// <returns>The title of the model</returns>
        /// <remarks></remarks>
        public static string GetModelTitle(Paxiom.PXModel model)
        {
            if (model is null)
            {
                return "";
            }

            // If model.Meta.DescriptionDefault And Not String.IsNullOrEmpty(model.Meta.Description) Then
            if (!string.IsNullOrEmpty(model.Meta.Description))
            {
                return model.Meta.Description;
            }
            else
            {
                return model.Meta.Title;
            }
        }

        /// <summary>
        /// Resizes all the language dependent field of the given object to the given size
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="size"></param>
        /// <remarks></remarks>
        public static void ResizeLanguageDependentFields(object obj, int size)
        {
            // Check all the (private) fields of the object
            foreach (FieldInfo fi in obj.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
            {
                LanguageDependentAttribute[] attr = (LanguageDependentAttribute[])fi.GetCustomAttributes(typeof(LanguageDependentAttribute), true);

                // Is the field language dependent?
                if (attr.GetLength(0) > 0)
                {
                    // Redim the array
                    RedimArrayField(obj, fi, size);
                }
            }
        }

        /// <summary>
        /// Used to redim the given 1-dimensional array-field of the given object
        /// </summary>
        /// <param name="obj">The object instance that contains the array-field</param>
        /// <param name="arrayField">FieldInfo object for the array-field to redim</param>
        /// <param name="size">The new size of the array</param>
        /// <remarks></remarks>
        private static void RedimArrayField(object obj, FieldInfo arrayField, int size)
        {
            // Create array of length size of the proper element type.  
            var elementType = arrayField.FieldType.GetElementType();
            var newArray = Array.CreateInstance(elementType, size);
            object[] arr;

            arr = (object[])arrayField.GetValue(obj);

            if (arr is not null)
            {
                if (size <= arr.Length)
                {
                    Array.Copy(arr, newArray, size);
                }
                else
                {
                    arr.CopyTo(newArray, 0);
                }

                // Set the object instance's field to the array.  
                // Behind the scenes, there really is no such thing as a "redim".  
                // The old array (if present) is replaced with the new, resized array.  
                arrayField.SetValue(obj, newArray);
            }
        }

        /// <summary>
        /// Switches places for the languages with the given indexes on the given object
        /// </summary>
        /// <param name="obj">The object</param>
        /// <param name="index1">Index of language 1. Will have the index of language 2 when the method is completed</param>
        /// <param name="index2">Index of language 2. Will have the index of language 1 when the method is completed</param>
        /// <remarks></remarks>
        public static void SwitchLanguages(object obj, int index1, int index2)
        {
            // Check all the (private) fields of the object
            foreach (FieldInfo fi in obj.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
            {
                LanguageDependentAttribute[] attr = (LanguageDependentAttribute[])fi.GetCustomAttributes(typeof(LanguageDependentAttribute), true);

                // Is the field language dependent?
                if (attr.GetLength(0) > 0)
                {
                    object[] arr;
                    object t;

                    arr = (object[])fi.GetValue(obj);

                    if (arr is not null)
                    {
                        t = arr[index1];
                        arr[index1] = arr[index2];
                        arr[index2] = t;
                    }
                }
            }
        }

        /// <summary>
        /// Handles language bug for chinese in .NET 3.5 
        /// </summary>
        /// <param name="lang">Language string</param>
        /// <returns></returns>
        /// <remarks>TODO: Remove this method when .Net is upgraded to later version</remarks>
        public static string GetLanguageForNet3_5(string lang)
        {
            if (string.IsNullOrEmpty(lang))
            {
                return "";
            }

            // fix for Chinese / Taiwanese bug in net 3.5
            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If v3_5 Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                        If String.Compare(lang, "zh", True) = 0 Then
                            lang = "zh-TW"
                        End If
            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
            return lang;
        }


    }
}