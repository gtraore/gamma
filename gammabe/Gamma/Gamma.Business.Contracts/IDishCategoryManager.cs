using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IDishCategoryManager.
    /// </summary>
    public interface IDishCategoryManager
    {
        /// <summary>
        /// Crée une catégorie de plat.
        /// </summary>
        /// <param name="dishCategory">La catégorie de plat.</param>
        /// <returns>La catégorie de plat créé.</returns>
        Task<DishCategory> CreateAsync(DishCategory dishCategory);
		
        /// <summary>
        /// Modifie une catégorie de plat.
        /// </summary>
        /// <param name="dishCategory">La catégorie de plat.</param>
        /// <returns>La catégorie de plat modifié.</returns>
        Task<DishCategory> UpdateAsync(DishCategory dishCategory);

        /// <summary>
        /// Supprime une catégorie de plat.
        /// </summary>
        /// <param name="dishCategoryId">L'Id de la catégorie de plat.</param>
        /// <returns>La catégorie de plat supprimé.</returns>
        Task<DishCategory> DeleteAsync(Guid dishCategoryId);

        /// <summary>
        /// Obtient la liste des catégories de plat.
        /// </summary>
        /// <returns>La liste des catégories de plat.</returns>
        Task<IEnumerable<DishCategory>> AllAsync();

        /// <summary>
        /// Vérifie l'existance d'une catégorie de plat.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance de la catégorie de plat.</returns>
        Task<bool> ExistsAsync(Expression<Func<DishCategory, bool>> whereExpression);

        /// <summary>
        /// Obtient une catégorie de plat.
        /// </summary>
        /// <param name="id">L'Id de la catégorie de plat.</param>
        /// <returns>La catégorie de plat voulu.</returns>
        Task<DishCategory> FindAsync(Guid id);

        /// <summary>
        /// Obtient une catégorie de plat.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La catégorie de plat voulu.</returns>
        Task<DishCategory> FindAsync(Expression<Func<DishCategory, bool>> whereExpression);
    }
}
