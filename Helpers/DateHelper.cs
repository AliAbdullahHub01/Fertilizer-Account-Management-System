using System;

namespace FAMS.Helpers
{
    public static class DateHelper
    {
        public static DateTime StartOfMonth(int year, int month) => new DateTime(year, month, 1);
        public static DateTime EndOfMonth(int year, int month) => StartOfMonth(year, month).AddMonths(1).AddSeconds(-1);
        public static string FormatDate(DateTime dt) => dt.ToString("dd-MMM-yyyy");
        public static string FormatDateTime(DateTime dt) => dt.ToString("dd-MMM-yyyy HH:mm");
    }
}
