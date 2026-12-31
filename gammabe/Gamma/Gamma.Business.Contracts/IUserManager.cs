using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IUserManager.
    /// </summary>
    public interface IUserManager
    {
        /// <summary>
        /// Crée un utilisateur.
        /// </summary>
        /// <param name="user">L'utilisateur.</param>
        /// <param name="password">Le mot de passe.</param>
        /// <returns>L'utilisateur créé.</returns>
        Task<User> CreateAsync(User user, string password);

        /// Changer un mot de passe d'utilisateur.
        /// </summary>
        /// <param name="user">L'utilisateur.</param>
        /// <param name="password">Le nouveau mot de passe.</param>
        /// <returns>L'utilisateur mis à jour</returns>
        Task<User> UpdatePassword(User user, string newPassword);

        /// <summary>
        /// Modifie un utilisateur.
        /// </summary>
        /// <param name="user">L'utilisateur.</param>
        /// <returns>L'utilisateur modifié.</returns>
        Task<User> UpdateAsync(User user);

        /// <summary>
        /// Supprime un utilisateur.
        /// </summary>
        /// <param name="userId">L'Id de l'utilisateur.</param>
        /// <returns>L'utilisateur supprimé.</returns>
        Task<User> DeleteAsync(Guid userId);

        /// <summary>
        /// Vérifie l'existance d'un utilisateur.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance de l'utilisateur.</returns>
        Task<bool> ExistsAsync(Expression<Func<User, bool>> whereExpression);

        /// <summary>
        /// Obtient un utilisateur.
        /// </summary>
        /// <param name="id">L'Id de l'utilisateur.</param>
        /// <returns>L'utilisateur voulu.</returns>
        Task<User> FindAsync(Guid id);

        /// <summary>
        /// Obtient un utilisateur.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'utilisateur voulu.</returns>
        Task<User> FindAsync(Expression<Func<User, bool>> whereExpression);
    }
}
