using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IShareManager.
    /// </summary>
    public interface IShareManager
    {
        /// <summary>
        /// Crée un partage.
        /// </summary>
        /// <param name="entity">Le partage.</param>
        /// <returns>Le partage créé.</returns>
        Task<ShareDetail> CreateAsync(ShareDetail entity);

        /// <summary>
        /// Modifie un partage.
        /// </summary>
        /// <param name="entity">Le partage.</param>
        /// <returns>Le partage modifié.</returns>
        Task<ShareDetail> UpdateAsync(ShareDetail entity);

        /// <summary>
        /// Supprime un partage.
        /// </summary>
        /// <param name="id">L'Id du partage.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>L'id du partage supprimé.</returns>
        Task<Guid> DeleteAsync(Guid id, InteractionReferenceType type);

        /// <summary>
        /// Obtient un partage.
        /// </summary>
        /// <param name="id">L'Id du partage.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>Le partage voulu.</returns>
        Task<ShareDetail> FindAsync(Guid id, InteractionReferenceType type);

        /// <summary>
        /// Obtient la liste des partages.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>La liste des partages.</returns>
        DefaultSearchResults<ShareItem> GetShareListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, InteractionReferenceType type);
    }
}
