using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IProductManager.
    /// </summary>
    public interface IProductManager
    {
        /// <summary>
        /// Crée un produit.
        /// </summary>
        /// <param name="product">Le produit.</param>
        /// <returns>Le produit créé.</returns>
        Task<ProductDetail> CreateAsync(ProductDetail product);

        /// <summary>
        /// Modifie un produit.
        /// </summary>
        /// <param name="product">Le produit.</param>
        /// <returns>Le produit modifié.</returns>
        Task<ProductDetail> UpdateAsync(ProductDetail product);

        /// <summary>
        /// Modifie la photo d'un produit.
        /// </summary>
        /// <param name="id">L'Id du produit.</param>
        /// <param name="fileLink">Le lien de la photo.</param>
        /// <returns>Le produit modifié.</returns>
        Task<ProductDetail> UpdatePhotoAsync(Guid id, string fileLink);

        /// <summary>
        /// Supprime un produit.
        /// </summary>
        /// <param name="productId">L'Id du produit.</param>
        /// <returns>Le produit supprimé.</returns>
        Task<Product> DeleteAsync(Guid productId);

        /// <summary>
        /// Vérifie l'existance d'un produit.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance du produit.</returns>
        Task<bool> ExistsAsync(Expression<Func<Product, bool>> whereExpression);

        /// <summary>
        /// Obtient un produit.
        /// </summary>
        /// <param name="id">L'Id du produit.</param>
        /// <returns>Le produit voulu.</returns>
        Task<ProductDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient un produit.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le produit voulu.</returns>
        Task<ProductDetail> FindAsync(Expression<Func<Product, bool>> whereExpression);
		
        /// <summary>
        /// Obtient la liste des produits.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des produits.</returns>
        DefaultSearchResults<ProductItem> GetProductListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
