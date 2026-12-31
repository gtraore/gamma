using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IProductCategoryManager.
    /// </summary>
    public interface IProductCategoryManager
    {
        /// <summary>
        /// Crée une catégorie de produit.
        /// </summary>
        /// <param name="productCategory">La catégorie de produit.</param>
        /// <returns>La catégorie de produit créé.</returns>
        Task<ProductCategory> CreateAsync(ProductCategory productCategory);
		
        /// <summary>
        /// Modifie une catégorie de produit.
        /// </summary>
        /// <param name="productCategory">La catégorie de produit.</param>
        /// <returns>La catégorie de produit modifié.</returns>
        Task<ProductCategory> UpdateAsync(ProductCategory productCategory);

        /// <summary>
        /// Supprime une catégorie de produit.
        /// </summary>
        /// <param name="productCategoryId">L'Id de la catégorie de produit.</param>
        /// <returns>La catégorie de produit supprimé.</returns>
        Task<ProductCategory> DeleteAsync(Guid productCategoryId);

        /// <summary>
        /// Obtient la liste des catégories de produit.
        /// </summary>
        /// <returns>La liste des catégories de produit.</returns>
        Task<IEnumerable<ProductCategory>> AllAsync();

        /// <summary>
        /// Vérifie l'existance d'une catégorie de produit.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance de la catégorie de produit.</returns>
        Task<bool> ExistsAsync(Expression<Func<ProductCategory, bool>> whereExpression);

        /// <summary>
        /// Obtient une catégorie de produit.
        /// </summary>
        /// <param name="id">L'Id de la catégorie de produit.</param>
        /// <returns>La catégorie de produit voulu.</returns>
        Task<ProductCategory> FindAsync(Guid id);

        /// <summary>
        /// Obtient une catégorie de produit.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La catégorie de produit voulu.</returns>
        Task<ProductCategory> FindAsync(Expression<Func<ProductCategory, bool>> whereExpression);
    }
}
