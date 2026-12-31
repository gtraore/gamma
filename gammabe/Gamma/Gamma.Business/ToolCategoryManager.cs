using Gamma.Business.Contracts;
using Gamma.Business.Helpers;
using Gamma.Business.Models;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Linq;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class ToolCategoryManager : IToolCategoryManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ToolCategoryManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ToolCategoryManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ToolCategoryManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ToolCategory> CreateAsync(ToolCategory entity)
        {
            entity.Status = ToolCategoryStatus.Active;
            entity.CreationTime = DateTime.UtcNow;
            return await _uow.ToolCategoryStore.CreateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<ToolCategory> UpdateAsync(ToolCategory entity)
        {
            return await _uow.ToolCategoryStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<ToolCategory> DeleteAsync(Guid id)
        {
            return await _uow.ToolCategoryStore.DeleteAsync(id);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<ToolCategory>> AllAsync()
        {
            IQueryable<ToolCategory> query = _uow.ToolCategoryStore.GetQueryWithCommand();
            query = _uow.ToolCategoryStore.OrderQuery(query, x => x.Name, true);
            return query.ToList();
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<ToolCategory, bool>> whereExpression)
        {
            return await _uow.ToolCategoryStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<ToolCategory> FindAsync(Guid id)
        {
            return await _uow.ToolCategoryStore.FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<ToolCategory> FindAsync(Expression<Func<ToolCategory, bool>> whereExpression)
        {
            return await _uow.ToolCategoryStore.FindAsync(whereExpression);
        }
    }
}
