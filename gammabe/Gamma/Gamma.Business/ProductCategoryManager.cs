using Gamma.Business.Contracts;
using Gamma.Business.Helpers;
using Gamma.Business.Models;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class ProductCategoryManager : IProductCategoryManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ProductCategoryManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ProductCategoryManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ProductCategoryManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ProductCategory> CreateAsync(ProductCategory entity)
        {
            entity.Status = ProductCategoryStatus.Active;
            entity.CreationTime = DateTime.UtcNow;
            return await _uow.ProductCategoryStore.CreateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<ProductCategory> UpdateAsync(ProductCategory entity)
        {
            return await _uow.ProductCategoryStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<ProductCategory> DeleteAsync(Guid id)
        {
            return await _uow.ProductCategoryStore.DeleteAsync(id);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<ProductCategory>> AllAsync()
        {
            IQueryable<ProductCategory> query = _uow.ProductCategoryStore.GetQueryWithCommand();
            query = _uow.ProductCategoryStore.OrderQuery(query, x => x.Name, true);
            return query.ToList();
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<ProductCategory, bool>> whereExpression)
        {
            return await _uow.ProductCategoryStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<ProductCategory> FindAsync(Guid id)
        {
            return await _uow.ProductCategoryStore.FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<ProductCategory> FindAsync(Expression<Func<ProductCategory, bool>> whereExpression)
        {
            return await _uow.ProductCategoryStore.FindAsync(whereExpression);
        }
    }
}
