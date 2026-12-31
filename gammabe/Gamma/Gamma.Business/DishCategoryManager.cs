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
    public class DishCategoryManager : IDishCategoryManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(DishCategoryManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="DishCategoryManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public DishCategoryManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<DishCategory> CreateAsync(DishCategory entity)
        {
            entity.Status = DishCategoryStatus.Active;
            entity.CreationTime = DateTime.UtcNow;
            return await _uow.DishCategoryStore.CreateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<DishCategory> UpdateAsync(DishCategory entity)
        {
            return await _uow.DishCategoryStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<DishCategory> DeleteAsync(Guid id)
        {
            return await _uow.DishCategoryStore.DeleteAsync(id);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DishCategory>> AllAsync()
        {
            IQueryable<DishCategory> query = _uow.DishCategoryStore.GetQueryWithCommand();
            query = _uow.DishCategoryStore.OrderQuery(query, x => x.Name, true);
            return query.ToList();
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<DishCategory, bool>> whereExpression)
        {
            return await _uow.DishCategoryStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<DishCategory> FindAsync(Guid id)
        {
            return await _uow.DishCategoryStore.FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<DishCategory> FindAsync(Expression<Func<DishCategory, bool>> whereExpression)
        {
            return await _uow.DishCategoryStore.FindAsync(whereExpression);
        }
    }
}
