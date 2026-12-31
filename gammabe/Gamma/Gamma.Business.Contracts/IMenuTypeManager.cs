using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IMenuTypeManager.
    /// </summary>
    public interface IMenuTypeManager
    {
        /// <summary>
        /// Crée un type de menu.
        /// </summary>
        /// <param name="menuType">Le type de menu.</param>
        /// <returns>Le type de menu créé.</returns>
        Task<MenuType> CreateAsync(MenuType menuType);
		
        /// <summary>
        /// Modifie un type de menu.
        /// </summary>
        /// <param name="menuType">Le type de menu.</param>
        /// <returns>Le type de menu modifié.</returns>
        Task<MenuType> UpdateAsync(MenuType menuType);

        /// <summary>
        /// Supprime un type de menu.
        /// </summary>
        /// <param name="menuTypeId">L'Id du type de menu.</param>
        /// <returns>Le type de menu supprimé.</returns>
        Task<MenuType> DeleteAsync(Guid menuTypeId);

        /// <summary>
        /// Obtient la liste des types de menu.
        /// </summary>
        /// <returns>La liste des types de menu.</returns>
        Task<IEnumerable<MenuType>> AllAsync();

        /// <summary>
        /// Vérifie l'existance d'un type de menu.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance du type de menu.</returns>
        Task<bool> ExistsAsync(Expression<Func<MenuType, bool>> whereExpression);

        /// <summary>
        /// Obtient un type de menu.
        /// </summary>
        /// <param name="id">L'Id du type de menu.</param>
        /// <returns>Le type de menu voulu.</returns>
        Task<MenuType> FindAsync(Guid id);

        /// <summary>
        /// Obtient un type de menu.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le type de menu voulu.</returns>
        Task<MenuType> FindAsync(Expression<Func<MenuType, bool>> whereExpression);
    }
}
