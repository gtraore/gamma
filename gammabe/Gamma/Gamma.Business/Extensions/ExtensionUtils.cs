using System;
using System.Globalization;
using System.Text;

namespace Gamma.Business.Extensions
{
    public static class ExtensionUtils
    {

        public static string ToNumberString(this int number, int length)
        {
            var str = number.ToString();
            return str.Length >= length ? str : $"{new string('0', length - str.Length)}{str}";
        }

        public static int ToAge(this DateTime birthDate)
        {
            var dateTimeNow = DateTime.UtcNow;
            return dateTimeNow.Year - birthDate.Year - (dateTimeNow.DayOfYear < birthDate.DayOfYear ? 1 : 0);
        }

        public static string RemoveDiacritics(this string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
