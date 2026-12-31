using Gamma.Business.Models;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;

namespace Gamma.Business.Helpers
{
    /// <summary>
    /// Représente les fonctions utiles pour les opérations sur les comptes.
    /// </summary>
    public class AccountUtils
    {
        public static string GetUserFullName(User user)
        {
            return user.FirstName + " " + user.Name;
        }

        /// <summary>
        /// Détermine si un compte existe déjà avec les infos de connexion.
        /// </summary>
        /// <param name="email">L'adresse Email</param>
        /// <param name="phone">Le numéro de téléphone.</param>
        /// <param name="uow">L'unité de travail.</param>
        /// <returns>L'existance.</returns>
        public static async Task<bool> AccountExists(string email, string phone, IApplicationUnitOfWork uow)
        {
            return await uow.UserStore.ExistsAsync(x => (email != null && email != "" && x.Email == email) || (phone != null && phone != "" && x.Phone == phone));
        }
    }
}

