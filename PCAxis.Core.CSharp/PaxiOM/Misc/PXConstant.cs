
namespace PCAxis.Paxiom
{

    /// <summary>
    /// Paxiom constants
    /// </summary>
    /// <remarks></remarks>
    public class PXConstant
    {
        /// <summary>
        /// Value representation for datasymbol 1
        /// </summary>
        /// <remarks></remarks>
        public const double DATASYMBOL_1 = -1.0E+19d;

        /// <summary>
        /// Value representation for datasymbol 2
        /// </summary>
        /// <remarks></remarks>
        public const double DATASYMBOL_2 = -1.0E+20d;

        /// <summary>
        /// Value representation for datasymbol 3
        /// </summary>
        /// <remarks></remarks>
        public const double DATASYMBOL_3 = -1.0E+21d;

        /// <summary>
        /// Value representation for datasymbol 4
        /// </summary>
        /// <remarks></remarks>
        public const double DATASYMBOL_4 = -1.0E+22d;

        /// <summary>
        /// Value representation for datasymbol 5
        /// </summary>
        /// <remarks></remarks>
        public const double DATASYMBOL_5 = -9.9999999991E+22d;

        /// <summary>
        /// Value representation for datasymbol 6
        /// </summary>
        /// <remarks></remarks>
        public const double DATASYMBOL_6 = -1.0E+24d;

        /// <summary>
        /// Value representation for datasymbol NIL
        /// </summary>
        /// <remarks></remarks>
        public const double DATASYMBOL_NIL = -1.0E+25d;

        // TODO S�tt till riktigt v�rde
        /// <summary>
        /// Value representation for datasymbol 7
        /// </summary>
        /// <remarks></remarks>
        public const double DATASYMBOL_7 = -9999999999999.9d;

        /// <summary>
        /// Default string representation for datasymbol 1
        /// </summary>
        /// <remarks></remarks>
        public const string DATASYMBOL_1_STRING = ".";

        /// <summary>
        /// Default string representation for datasymbol 2
        /// </summary>
        /// <remarks></remarks>
        public const string DATASYMBOL_2_STRING = "..";

        /// <summary>
        /// Default string representation for datasymbol 3
        /// </summary>
        /// <remarks></remarks>
        public const string DATASYMBOL_3_STRING = "...";

        /// <summary>
        /// Default string representation for datasymbol 4
        /// </summary>
        /// <remarks></remarks>
        public const string DATASYMBOL_4_STRING = "....";

        /// <summary>
        /// Default string representation for datasymbol 5
        /// </summary>
        /// <remarks></remarks>
        public const string DATASYMBOL_5_STRING = ".....";

        /// <summary>
        /// Default string representation for datasymbol 6
        /// </summary>
        /// <remarks></remarks>
        public const string DATASYMBOL_6_STRING = "......";

        /// <summary>
        /// Default string representation for datasymbol 7
        /// </summary>
        /// <remarks></remarks>
        public const string DATASYMBOL_7_STRING = ".......";

        /// <summary>
        /// Default string representation for datasymbol NIL
        /// </summary>
        /// <remarks></remarks>
        public const string DATASYMBOL_NIL_STRING = "-";

        /// <summary>
        /// String representation for YES
        /// </summary>
        /// <remarks></remarks>
        public const string YES = "YES";

        /// <summary>
        /// String representation for datasymbol NO
        /// </summary>
        /// <remarks></remarks>
        public const string NO = "NO";

        /// <summary>
        /// String representation CURRENT for current or fixed prices
        /// </summary>
        /// <remarks></remarks>
        public const string CFPRICES_CURRENT = "C";

        /// <summary>
        /// String representation FIXED for current or fixed prices
        /// </summary>
        /// <remarks></remarks>
        public const string CFPRICES_FIXED = "F";

        /// <summary>
        /// String representation STOCK for stock or flow or avergae
        /// </summary>
        /// <remarks></remarks>
        public const string STOCKFA_STOCK = "S";

        /// <summary>
        /// String representation FLOW for stock or flow or average
        /// </summary>
        /// <remarks></remarks>
        public const string STOCKFA_FLOW = "F";

        /// <summary>
        /// String representation AVERAGE for stock or flow or average
        /// </summary>
        /// <remarks></remarks>
        public const string STOCKFA_AVERAGE = "A";

        /// <summary>
        /// String representation OTHER for stock or flow or average
        /// </summary>
        /// <remarks></remarks>
        public const string STOCKFA_OTHER = "X";


        /// <summary>
        /// String representation of There are no text, please use codes 
        /// </summary>
        /// <remarks></remarks>
        public const string VALUETEXTOPTION_NOTEXT = "S";

        /// <summary>
        /// String representation of The texts are very long, please display codes 
        /// </summary>
        /// <remarks></remarks>
        public const string VALUETEXTOPTION_TOOLONG = "X";

        /// <summary>
        /// String representation of The texts are suitable for display. 
        /// </summary>
        /// <remarks></remarks>
        public const string VALUETEXTOPTION_NORMAL = "N";





        /// <summary>
        /// The default representation of a sort variable and also the code for the 
        /// sort variable
        /// </summary>
        /// <remarks></remarks>
        public const string SORTVARIABLE = "$$SORT";

        /// <summary>
        /// The Datetime format used in PC-Axis files
        /// </summary>
        /// <remarks>Year (4 characters), month (2), day (2), hour (2), colon (:), minute (2)</remarks>
        public const string PXDATEFORMAT = "yyyyMMdd HH:mm";

        /// <summary>
        /// Array of all datasymbol values
        /// </summary>
        /// <remarks></remarks>
        public static double[] ProtectedValues = new double[] { DATASYMBOL_NIL, DATASYMBOL_1, DATASYMBOL_2, DATASYMBOL_3, DATASYMBOL_4, DATASYMBOL_5, DATASYMBOL_6, DATASYMBOL_7 };

        /// <summary>
        /// Array of all protected datasymbol NIL
        /// </summary>
        /// <remarks></remarks>
        public static double[] ProtectedNullValues = new double[] { DATASYMBOL_NIL };

    }

}