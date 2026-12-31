using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IGroupManager.
    /// </summary>
    public interface IGroupManager
    {
        /// <summary>
        /// Crée un groupe.
        /// </summary>
        /// <param name="entity">Le groupe.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la création.</param>
        /// <returns>Le groupe créé.</returns>
        Task<GroupDetail> CreateAsync(GroupDetail entity, Guid requestingUserId);

        /// <summary>
        /// Modifie un groupe.
        /// </summary>
        /// <param name="entity">Le groupe.</param>
        /// <returns>Le groupe modifié.</returns>
        Task<GroupDetail> UpdateAsync(GroupDetail entity);

        /// <summary>
        /// Supprime un groupe.
        /// </summary>
        /// <param name="id">L'Id du groupe.</param>
        /// <returns>Le groupe supprimé.</returns>
        Task<Group> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'un groupe.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<Group, bool>> whereExpression);

        /// <summary>
        /// Obtient un groupe.
        /// </summary>
        /// <param name="id">L'Id du groupe.</param>
        /// <returns>Le groupe voulu.</returns>
        Task<GroupDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des groupes.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des groupes.</returns>
        DefaultSearchResults<GroupItem> GetGroupListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
