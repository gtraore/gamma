using Gamma.Data.Entities;
using Gamma.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.Requests;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IDelivrerManager.
    /// </summary>
    public interface IDelivrerManager
    {
        /// <summary>
        /// Crée un livreur.
        /// </summary>
        /// <param name="delivrer">Le livreur.</param>
        /// <param name="password">Le mot de passe.</param>
        /// <returns>Le livreur créé.</returns>
        Task<DelivrerDetail> CreateAsync(DelivrerDetail delivrer, string password);

        /// <summary>
        /// Modifie un livreur.
        /// </summary>
        /// <param name="delivrer">Le livreur.</param>
        /// <returns>Le livreur modifié.</returns>
        Task<DelivrerDetail> UpdateAsync(DelivrerDetail delivrer);

        /// <summary>
        /// Supprime un livreur.
        /// </summary>
        /// <param name="delivrerId">L'Id du livreur.</param>
        /// <returns>Le livreur supprimé.</returns>
        Task<Delivrer> DeleteAsync(Guid delivrerId);

        /// <summary>
        /// Vérifie l'existance d'un livreur.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La liste des caractéristiques possibles.</returns>
        Task<bool> ExistsAsync(Expression<Func<Delivrer, bool>> whereExpression);

        /// <summary>
        /// Obtient un livreur.
        /// </summary>
        /// <param name="id">L'Id du livreur.</param>
        /// <returns>Le livreur voulu.</returns>
        Task<DelivrerDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient un livreur.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le livreur voulu.</returns>
        Task<DelivrerDetail> FindAsync(Expression<Func<Delivrer, bool>> whereExpression);

        /// <summary>
        /// Obtient la liste des livreurs.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des livreurs.</returns>
        DefaultSearchResults<DelivrerItem> GetDelivrerListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Enregistre un livreur.
        /// </summary>
        /// <param name="registerDelivrerInfo">Les informations d'enregistrement.</param>
        /// <returns>Le livreur enregistré.</returns>
        Task<DelivrerDetail> RegisterAsync(RegisterDelivrerRequest registerDelivrerInfo);
    }
}
