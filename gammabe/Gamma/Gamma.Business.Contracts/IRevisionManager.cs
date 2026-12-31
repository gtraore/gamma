using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IRevisionManager.
    /// </summary>
    public interface IRevisionManager
    {
        /// <summary>
        /// Crée une révision.
        /// </summary>
        /// <param name="entity">La révision.</param>
        /// <returns>La révision créée.</returns>
        Task<RevisionDetail> CreateAsync(RevisionDetail entity);

        /// <summary>
        /// Modifie une révision.
        /// </summary>
        /// <param name="entity">La révision.</param>
        /// <returns>La révision modifiée.</returns>
        Task<RevisionDetail> UpdateAsync(RevisionDetail entity);

        /// <summary>
        /// Supprime une révision.
        /// </summary>
        /// <param name="id">L'Id de la révision.</param>
        /// <returns>La révision supprimée.</returns>
        Task<Revision> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'une révision.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Revision, bool>> whereExpression);

        /// <summary>
        /// Obtient une révision.
        /// </summary>
        /// <param name="id">L'Id de la révision.</param>
        /// <returns>La révision voulue.</returns>
        Task<RevisionDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des révisions.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des révisions.</returns>
        DefaultSearchResults<RevisionItem> GetRevisionListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
