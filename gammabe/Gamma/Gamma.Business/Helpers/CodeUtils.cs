using System;
using System.Linq;

namespace Gamma.Business.Helpers
{
    public class CodeUtils
    {
        private static readonly Random random = new Random();
        private static readonly string numerical = "0123456789";
        private static readonly string alphaNumerical = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string GenerateSampleCode()
        {
            var result = new string(
                  Enumerable.Repeat(alphaNumerical, 6)
                  .Select(s => s[random.Next(s.Length)])
                  .ToArray());
            return $"{result}";
        }

        public static string GenerateConfirmationCode()
        {
            var result = new string(
                  Enumerable.Repeat(numerical, 9)
                  .Select(s => s[random.Next(s.Length)])
                  .ToArray());
            return $"{result}";
        }
    }
}
