using System;

namespace FAMS.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try { var addr = new System.Net.Mail.MailAddress(email); return addr.Address == email; }
            catch { return false; }
        }

        public static bool TryParsePositiveDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, out value) && value > 0;
        }
    }
}
