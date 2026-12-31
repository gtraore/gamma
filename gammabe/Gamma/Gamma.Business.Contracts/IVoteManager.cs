using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IVoteManager.
    /// </summary>
    public interface IVoteManager
    {
        /// <summary>
        /// Crée un vote.
        /// </summary>
        /// <param name="entity">Le vote.</param>
        /// <returns>Le vote créé.</returns>
        Task<VoteDetail> CreateAsync(VoteDetail entity);

        /// <summary>
        /// Modifie un vote.
        /// </summary>
        /// <param name="entity">Le vote.</param>
        /// <returns>Le vote modifié.</returns>
        Task<VoteDetail> UpdateAsync(VoteDetail entity);

        /// <summary>
        /// Supprime un vote.
        /// </summary>
        /// <param name="id">L'Id du vote.</param>
        /// <returns>Le vote supprimé.</returns>
        Task<Vote> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'un vote.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Vote, bool>> whereExpression);

        /// <summary>
        /// Obtient un vote.
        /// </summary>
        /// <param name="id">L'Id du vote.</param>
        /// <returns>Le vote voulu.</returns>
        Task<VoteDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des votes.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des votes.</returns>
        DefaultSearchResults<VoteItem> GetVoteListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
