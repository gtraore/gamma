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
    /// Interface de IProviderManager.
    /// </summary>
    public interface IProviderManager
    {
        /// <summary>
        /// Crée un fournisseur.
        /// </summary>
        /// <param name="provider">Le fournisseur.</param>
        /// <param name="password">Le mot de passe.</param>
        /// <returns>Le fournisseur créé.</returns>
        Task<ProviderDetail> CreateAsync(ProviderDetail provider, string password);

        /// <summary>
        /// Modifie un fournisseur.
        /// </summary>
        /// <param name="provider">Le fournisseur.</param>
        /// <returns>Le fournisseur modifié.</returns>
        Task<ProviderDetail> UpdateAsync(ProviderDetail provider);

        /// <summary>
        /// Modifie la photo d'un fournisseur.
        /// </summary>
        /// <param name="id">L'Id du fournisseur.</param>
        /// <param name="fileLink">Le lien de la photo.</param>
        /// <returns>Le fournisseur modifié.</returns>
        Task<ProviderDetail> UpdatePhotoAsync(Guid id, string fileLink);

        /// <summary>
        /// Supprime un fournisseur.
        /// </summary>
        /// <param name="providerId">L'Id du fournisseur.</param>
        /// <returns>Le fournisseur supprimé.</returns>
        Task<Provider> DeleteAsync(Guid providerId);

        /// <summary>
        /// Vérifie l'existance d'un fournisseur.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La liste des caractéristiques possibles.</returns>
        Task<bool> ExistsAsync(Expression<Func<Provider, bool>> whereExpression);

        /// <summary>
        /// Obtient un fournisseur.
        /// </summary>
        /// <param name="id">L'Id du fournisseur.</param>
        /// <returns>Le fournisseur voulu.</returns>
        Task<ProviderDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient un fournisseur.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le fournisseur voulu.</returns>
        Task<ProviderDetail> FindAsync(Expression<Func<Provider, bool>> whereExpression);

        /// <summary>
        /// Obtient la liste des fournisseurs.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des fournisseurs.</returns>
        DefaultSearchResults<ProviderItem> GetProviderListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Enregistre un fournisseur.
        /// </summary>
        /// <param name="registerProviderInfo">Les informations d'enregistrement.</param>
        /// <returns>Le fournisseur enregistré.</returns>
        Task<ProviderDetail> RegisterAsync(RegisterProviderRequest registerProviderInfo);
    }
}
