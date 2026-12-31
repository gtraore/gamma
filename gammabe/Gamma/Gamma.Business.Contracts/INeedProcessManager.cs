using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de INeedProcessManager.
    /// </summary>
    public interface INeedProcessManager
    {
        /// <summary>
        /// Crée un groupe de processus.
        /// </summary>
        /// <param name="entity">Le groupe de processus.</param>
        /// <returns>Le groupe de processus créé.</returns>
        Task<NeedProcessDetail> CreateAsync(NeedProcessDetail entity);

        /// <summary>
        /// Modifie un groupe de processus.
        /// </summary>
        /// <param name="entity">Le groupe de processus.</param>
        /// <returns>Le groupe de processus modifié.</returns>
        Task<NeedProcessDetail> UpdateAsync(NeedProcessDetail entity);

        /// <summary>
        /// Supprime un groupe de processus.
        /// </summary>
        /// <param name="id">L'Id du groupe de processus.</param>
        /// <returns>Le groupe de processus supprimé.</returns>
        Task<NeedProcess> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'un groupe de processus.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<NeedProcess, bool>> whereExpression);

        /// <summary>
        /// Obtient un groupe de processus.
        /// </summary>
        /// <param name="id">L'Id du groupe de processus.</param>
        /// <returns>Le groupe de processus voulu.</returns>
        Task<NeedProcessDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des groupes de processus.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des groupes de processus.</returns>
        DefaultSearchResults<NeedProcessItem> GetNeedProcessListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
