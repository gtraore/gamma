using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IDishManager.
    /// </summary>
    public interface IDishManager
    {
        /// <summary>
        /// Crée un plat.
        /// </summary>
        /// <param name="dish">Le plat.</param>
        /// <returns>Le plat créé.</returns>
        Task<DishDetail> CreateAsync(DishDetail dish);

        /// <summary>
        /// Modifie un plat.
        /// </summary>
        /// <param name="dish">Le plat.</param>
        /// <returns>Le plat modifié.</returns>
        Task<DishDetail> UpdateAsync(DishDetail dish);

        /// <summary>
        /// Modifie la photo d'un plat.
        /// </summary>
        /// <param name="id">L'Id du plat.</param>
        /// <param name="fileLink">Le lien de la photo.</param>
        /// <returns>Le plat modifié.</returns>
        Task<DishDetail> UpdatePhotoAsync(Guid id, string fileLink);

        /// <summary>
        /// Modifie les ingredients d'un plat.
        /// </summary>
        /// <param name="id">L'Id du plat.</param>
        /// <param name="ingredients">Les ingrédients.</param>
        /// <returns>Le plat modifié.</returns>
        Task<DishDetail> UpdateDishIngredientsAsync(Guid id, List<DishIngredient> ingredients);

        /// <summary>
        /// Supprime un plat.
        /// </summary>
        /// <param name="dishId">L'Id du plat.</param>
        /// <returns>Le plat supprimé.</returns>
        Task<Dish> DeleteAsync(Guid dishId);

        /// <summary>
        /// Vérifie l'existance d'un plat.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance du plat.</returns>
        Task<bool> ExistsAsync(Expression<Func<Dish, bool>> whereExpression);

        /// <summary>
        /// Obtient un plat.
        /// </summary>
        /// <param name="id">L'Id du plat.</param>
        /// <returns>Le plat voulu.</returns>
        Task<DishDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient un plat.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le plat voulu.</returns>
        Task<DishDetail> FindAsync(Expression<Func<Dish, bool>> whereExpression);
		
        /// <summary>
        /// Obtient la liste des plats.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des plats.</returns>
        DefaultSearchResults<DishItem> GetDishListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
