using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace PCAxis.Paxiom.Extensions
{

    /// <summary>
    /// Class representing a PX date
    /// </summary>
    /// <remarks>
    /// Dates in PC-Axis shall have the following format:
    /// yyyyMMdd HH:mm
    /// Year (4 characters), month (2), day (2), hour (2), colon (:), minute (2)
    /// </remarks>
    public static class PxDate
    {
        // Private ReadOnly _regex As Regex = New Regex("^\d{8} \d{2}:\d{2}$", RegexOptions.Compiled)
        // Shall have format yyyyMMdd hh:mm
        private readonly static Regex _regex = new Regex(@"^(19|20)\d\d(0[1-9]|1[012])(0[1-9]|[12][0-9]|3[01]) (([0-1]?[0-9])|([2][0-3])):([0-5]?[0-9])$", RegexOptions.Compiled);

        /// <summary>
        /// Checks if a string follows the pattern of a PX date
        /// </summary>
        /// <param name="dateString">Date string to check</param>
        /// <returns>True if it is a legal PX date, else false</returns>
        /// <remarks></remarks>
        public static bool IsPxDate(this string dateString)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return false;
            }

            return _regex.IsMatch(dateString);
        }

        public static DateTime PxDateStringToDateTime(this string value)
        {
            if (!value.IsPxDate())
            {
                return DateTime.MaxValue;
            }

            DateTime dt;

            if (!DateTime.TryParseExact(value, PXConstant.PXDATEFORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                return DateTime.MaxValue;
            }

            return dt;

        }

        public static string DateTimeToPxDateString(this DateTime value)
        {
            if (value == DateTime.MinValue)
                return "";

            return value.ToString("yyyyMMdd HH:mm", CultureInfo.InvariantCulture);
        }
    }
}