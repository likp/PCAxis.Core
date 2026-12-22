using System;

namespace PCAxis.Paxiom.ClassAttributes
{

    /// <summary>
    /// Tells that the field is language dependent. In other words it is an array where
    /// each index represents a language. Applies only to fields.
    /// </summary>
    /// <remarks></remarks>
    [AttributeUsage(AttributeTargets.Field)]
    public class LanguageDependentAttribute : Attribute
    {
    }

}