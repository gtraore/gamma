using System.Text.RegularExpressions;

namespace Gamma.Data.Helpers
{
    public static class Utils
    {
        private static readonly string countryCodeExp = @"^(\+[0-9]+) (.*)";
        private static readonly string onlyNumbersExp = @"\D+";

        public static string SanitizePhone(string phone)
        {
            var match = Regex.Match(phone, countryCodeExp);
            if (match.Groups.Count != 3) { return phone; }

            var numbersOnly = Regex.Replace(match.Groups[2].Value, onlyNumbersExp, "");
            var countryCode = match.Groups[1];
            string sanitizedPhone = $"{countryCode} {numbersOnly}";
            return sanitizedPhone;
        }
    }
}
