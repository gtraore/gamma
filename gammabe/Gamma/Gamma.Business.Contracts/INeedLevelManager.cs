using Gamma.Data.Entities;
using Gamma.Business.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de INeedLevelManager.
    /// </summary>
    public interface INeedLevelManager
    {
        /// <summary>
        /// Crée un niveau de besoin.
        /// </summary>
        /// <param name="entity">Le niveau de besoin.</param>
        /// <returns>Le niveau de besoin créé.</returns>
        Task<NeedLevelDetail> CreateAsync(NeedLevelDetail entity);

        /// <summary>
        /// Modifie un niveau de besoin.
        /// </summary>
        /// <param name="entity">Le niveau de besoin.</param>
        /// <returns>Le niveau de besoin modifié.</returns>
        Task<NeedLevelDetail> UpdateAsync(NeedLevelDetail entity);

        /// <summary>
        /// Supprime un niveau de besoin.
        /// </summary>
        /// <param name="id">L'Id du niveau de besoin.</param>
        /// <returns>Le niveau de besoin supprimé.</returns>
        Task<NeedLevel> DeleteAsync(Guid id);

        /// <summary>
        /// Vérifie l'existance d'un niveau de besoin.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'indicateur d'existance.</returns>
        Task<bool> ExistsAsync(Expression<Func<NeedLevel, bool>> whereExpression);

        /// <summary>
        /// Obtient un niveau de besoin.
        /// </summary>
        /// <param name="id">L'Id du niveau de besoin.</param>
        /// <returns>Le niveau de besoin voulu.</returns>
        Task<NeedLevelDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient la liste des niveaux de besoin.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des niveaux de besoin.</returns>
        DefaultSearchResults<NeedLevelItem> GetNeedLevelListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
