using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IMenuManager.
    /// </summary>
    public interface IMenuManager
    {
        /// <summary>
        /// Crée un menu.
        /// </summary>
        /// <param name="menu">Le menu.</param>
        /// <returns>Le menu créé.</returns>
        Task<MenuDetail> CreateAsync(MenuDetail menu);
		
        /// <summary>
        /// Modifie un menu.
        /// </summary>
        /// <param name="menu">Le menu.</param>
        /// <returns>Le menu modifié.</returns>
        Task<MenuDetail> UpdateAsync(MenuDetail menu);

        /// <summary>
        /// Supprime un menu.
        /// </summary>
        /// <param name="menuId">L'Id du menu.</param>
        /// <returns>Le menu supprimé.</returns>
        Task<Menu> DeleteAsync(Guid menuId);

        /// <summary>
        /// Vérifie l'existance d'un menu.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance du menu.</returns>
        Task<bool> ExistsAsync(Expression<Func<Menu, bool>> whereExpression);

        /// <summary>
        /// Obtient un menu.
        /// </summary>
        /// <param name="id">L'Id du menu.</param>
        /// <returns>Le menu voulu.</returns>
        Task<MenuDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient un menu.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le menu voulu.</returns>
        Task<MenuDetail> FindAsync(Expression<Func<Menu, bool>> whereExpression);
		
        /// <summary>
        /// Obtient la liste des menus.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des menus.</returns>
        DefaultSearchResults<MenuItem> GetMenuListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
