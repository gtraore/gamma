using Gamma.Business.Models;
using System;
using System.Security.Cryptography;
using System.Linq;

namespace Gamma.Business.Helpers
{
    /// <summary>
    /// Représente les fonctions utiles pour les opérations sur les mots de passe.
    /// </summary>
    public class PasswordUtils
    {
        private static readonly Random random = new Random();
        private static readonly string alphaNumerical = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        /// <summary>
        /// Encrypt un mot de passe en vue de le persister.
        /// </summary>
        /// <param name="password">Le mot de passe.</param>
        /// <returns>Le mot de passe encrypté.</returns>
        public static PasswordHashSalt EncryptPassword(string password)
        {
            var saltBytes = new byte[60];
            var provider = new RNGCryptoServiceProvider();
            provider.GetNonZeroBytes(saltBytes);
            var salt = Convert.ToBase64String(saltBytes);

            var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, saltBytes, 10000);
            var hashPassword = Convert.ToBase64String(rfc2898DeriveBytes.GetBytes(256));

            PasswordHashSalt hashSalt = new PasswordHashSalt { Hash = hashPassword, Salt = salt };
            return hashSalt;
        }

        /// <summary>
        /// Vérifie un mot de passe.
        /// </summary>
        /// <param name="password">Le mot de passe.</param>
        /// <param name="hashSalt">La structure du mot de passe enregistrée.</param>
        /// <returns>Le résultat de la validation.</returns>
        public static bool ValidatePassword(string password, PasswordHashSalt hashSalt)
        {
            var saltBytes = Convert.FromBase64String(hashSalt.Salt);
            var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, saltBytes, 10000);
            return Convert.ToBase64String(rfc2898DeriveBytes.GetBytes(256)) == hashSalt.Hash;
        }

        public static string GenerateTemporaryPassword()
        {
            var result = new string(
                  Enumerable.Repeat(alphaNumerical, 6)
                  .Select(s => s[random.Next(s.Length)])
                  .ToArray());
            return $"{result}";
        }
    }
}
