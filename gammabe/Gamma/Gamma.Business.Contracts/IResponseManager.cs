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
    /// Interface de IResponseManager.
    /// </summary>
    public interface IResponseManager
    {
        /// <summary>
        /// Crée une réponse.
        /// </summary>
        /// <param name="entity">La réponse.</param>
        /// <returns>La réponse créée.</returns>
        Task<ResponseDetail> CreateAsync(ResponseDetail entity);

        /// <summary>
        /// Modifie une réponse.
        /// </summary>
        /// <param name="entity">La réponse.</param>
        /// <returns>La réponse modifiée.</returns>
        Task<ResponseDetail> UpdateAsync(ResponseDetail entity);

        /// <summary>
        /// Supprime une réponse.
        /// </summary>
        /// <param name="id">L'Id de la réponse.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>L'id de la réponse supprimée.</returns>
        Task<Guid> DeleteAsync(Guid id, InteractionReferenceType type);

        /// <summary>
        /// Obtient une réponse.
        /// </summary>
        /// <param name="id">L'Id de la réponse.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>La réponse voulue.</returns>
        Task<ResponseDetail> FindAsync(Guid id, InteractionReferenceType type);

        /// <summary>
        /// Obtient la liste des réponses.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>La liste des réponses.</returns>
        DefaultSearchResults<ResponseItem> GetResponseListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, InteractionReferenceType type);
    }
}
