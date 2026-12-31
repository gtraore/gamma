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
    /// Interface de IReactionManager.
    /// </summary>
    public interface IReactionManager
    {
        /// <summary>
        /// Crée une réaction.
        /// </summary>
        /// <param name="entity">La réaction.</param>
        /// <returns>La réaction créée.</returns>
        Task<ReactionDetail> CreateAsync(ReactionDetail entity);

        /// <summary>
        /// Modifie une réaction.
        /// </summary>
        /// <param name="entity">La réaction.</param>
        /// <returns>La réaction modifiée.</returns>
        Task<ReactionDetail> UpdateAsync(ReactionDetail entity);

        /// <summary>
        /// Supprime une réaction.
        /// </summary>
        /// <param name="id">L'Id de la réaction.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>L'id de la réaction supprimée.</returns>
        Task<Guid> DeleteAsync(Guid id, InteractionReferenceType type);

        /// <summary>
        /// Obtient une réaction.
        /// </summary>
        /// <param name="id">L'Id de la réaction.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>La réaction voulue.</returns>
        Task<ReactionDetail> FindAsync(Guid id, InteractionReferenceType type);

        /// <summary>
        /// Obtient la liste des réactions.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <param name="type">Le type d'objet référencé.</param>
        /// <returns>La liste des réactions.</returns>
        DefaultSearchResults<ReactionItem> GetReactionListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, InteractionReferenceType type);
    }
}
