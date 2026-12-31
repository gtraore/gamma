using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IIngredientManager.
    /// </summary>
    public interface IIngredientManager
    {
        /// <summary>
        /// Crée un ingredient.
        /// </summary>
        /// <param name="ingredient">Le ingredient.</param>
        /// <returns>Le ingredient créé.</returns>
        Task<Ingredient> CreateAsync(Ingredient ingredient);

        /// <summary>
        /// Modifie un ingredient.
        /// </summary>
        /// <param name="ingredient">Le ingredient.</param>
        /// <returns>Le ingredient modifié.</returns>
        Task<Ingredient> UpdateAsync(Ingredient ingredient);

        /// <summary>
        /// Modifie la photo d'un ingredient.
        /// </summary>
        /// <param name="id">L'Id de l'ingredient.</param>
        /// <param name="fileLink">Le lien de la photo.</param>
        /// <returns>Le ingredient modifié.</returns>
        Task<Ingredient> UpdatePhotoAsync(Guid id, string fileLink);

        /// <summary>
        /// Supprime un ingredient.
        /// </summary>
        /// <param name="ingredientId">L'Id du ingredient.</param>
        /// <returns>Le ingredient supprimé.</returns>
        Task<Ingredient> DeleteAsync(Guid ingredientId);

        /// <summary>
        /// Vérifie l'existance d'un ingredient.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance du ingredient.</returns>
        Task<bool> ExistsAsync(Expression<Func<Ingredient, bool>> whereExpression);

        /// <summary>
        /// Obtient un ingredient.
        /// </summary>
        /// <param name="id">L'Id du ingredient.</param>
        /// <returns>Le ingredient voulu.</returns>
        Task<Ingredient> FindAsync(Guid id);

        /// <summary>
        /// Obtient un ingredient.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le ingredient voulu.</returns>
        Task<Ingredient> FindAsync(Expression<Func<Ingredient, bool>> whereExpression);
		
        /// <summary>
        /// Obtient la liste des ingredients.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des ingredients.</returns>
        DefaultSearchResults<Ingredient> GetIngredientListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
