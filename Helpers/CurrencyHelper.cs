using System;

namespace FAMS.Helpers
{
    public static class CurrencyHelper
    {
        public static string Format(decimal amount) => string.Format("Rs. {0:N2}", amount);
        public static string FormatShort(decimal amount) => string.Format("Rs. {0:N0}", amount);
    }
}
