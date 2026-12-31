using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;
using Gamma.Business.Models.Requests;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IBasketManager.
    /// </summary>
    public interface IBasketManager
    {
        /// <summary>
        /// Crée un panier.
        /// </summary>
        /// <param name="basket">Le panier.</param>
        /// <returns>Le panier créé.</returns>
        Task<BasketDetail> CreateAsync(BasketDetail basket);
		
        /// <summary>
        /// Modifie un panier.
        /// </summary>
        /// <param name="basket">Le panier.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> UpdateAsync(BasketDetail basket);

        /// <summary>
        /// Supprime un panier.
        /// </summary>
        /// <param name="basketId">L'Id du panier.</param>
        /// <returns>Le panier supprimé.</returns>
        Task<Basket> DeleteAsync(Guid basketId);

        /// <summary>
        /// Vérifie l'existance d'un panier.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance du panier.</returns>
        Task<bool> ExistsAsync(Expression<Func<Basket, bool>> whereExpression);

        /// <summary>
        /// Obtient un panier.
        /// </summary>
        /// <param name="id">L'Id du panier.</param>
        /// <returns>Le panier voulu.</returns>
        Task<BasketDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient un panier.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le panier voulu.</returns>
        Task<BasketDetail> FindAsync(Expression<Func<Basket, bool>> whereExpression);
		
        /// <summary>
        /// Obtient la liste des paniers.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des paniers.</returns>
        DefaultSearchResults<BasketItem> GetBasketListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Ajoute un plat au panier.
        /// </summary>
        /// <param name="request">La requête d'ajout.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> AddDishSelectionAsync(AddSelectionRequest request);

        /// <summary>
        /// Modifie un plat dans le panier.
        /// </summary>
        /// <param name="request">La requête de modification.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> UpdateDishSelectionAsync(UpdateSelectionRequest request);

        /// <summary>
        /// Supprime un plat du panier.
        /// </summary>
        /// <param name="request">La requête de suppresion.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> RemoveDishSelectionAsync(RemoveSelectionRequest request);

        /// <summary>
        /// Ajoute un produit au panier.
        /// </summary>
        /// <param name="request">La requête d'ajout.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> AddProductSelectionAsync(AddSelectionRequest request);

        /// <summary>
        /// Modifie un produit dans le panier.
        /// </summary>
        /// <param name="request">La requête de modification.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> UpdateProductSelectionAsync(UpdateSelectionRequest request);

        /// <summary>
        /// Supprime un produit du panier.
        /// </summary>
        /// <param name="request">La requête de suppresion.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> RemoveProductSelectionAsync(RemoveSelectionRequest request);

        /// <summary>
        /// Ajoute un outil au panier.
        /// </summary>
        /// <param name="request">La requête d'ajout.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> AddToolSelectionAsync(AddSelectionRequest request);

        /// <summary>
        /// Modifie un outil dans le panier.
        /// </summary>
        /// <param name="request">La requête de modification.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> UpdateToolSelectionAsync(UpdateSelectionRequest request);

        /// <summary>
        /// Supprime un outil du panier.
        /// </summary>
        /// <param name="request">La requête de suppresion.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> RemoveToolSelectionAsync(RemoveSelectionRequest request);

        /// <summary>
        /// Ajoute un ingrédient à un plat du panier.
        /// </summary>
        /// <param name="request">La requête de d'ajout.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> AddDishIngredientSelectionAsync(AddIngredientSelectionRequest request);

        /// <summary>
        /// Supprime un ingrédient d'un plat du panier.
        /// </summary>
        /// <param name="request">La requête de suppresion.</param>
        /// <returns>Le panier modifié.</returns>
        Task<BasketDetail> RemoveDishIngredientSelectionAsync(RemoveIngredientSelectionRequest request);
    }
}
