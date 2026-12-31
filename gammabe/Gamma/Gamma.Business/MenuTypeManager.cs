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
    public class MenuTypeManager : IMenuTypeManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(MenuTypeManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="MenuTypeManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public MenuTypeManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<MenuType> CreateAsync(MenuType entity)
        {
            entity.Status = MenuTypeStatus.Active;
            entity.CreationTime = DateTime.UtcNow;
            return await _uow.MenuTypeStore.CreateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<MenuType> UpdateAsync(MenuType entity)
        {
            return await _uow.MenuTypeStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<MenuType> DeleteAsync(Guid id)
        {
            return await _uow.MenuTypeStore.DeleteAsync(id);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<MenuType>> AllAsync()
        {
            IQueryable<MenuType> query = _uow.MenuTypeStore.GetQueryWithCommand();
            query = _uow.MenuTypeStore.OrderQuery(query, x => x.Name, true);
            return query.ToList();
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<MenuType, bool>> whereExpression)
        {
            return await _uow.MenuTypeStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<MenuType> FindAsync(Guid id)
        {
            return await _uow.MenuTypeStore.FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<MenuType> FindAsync(Expression<Func<MenuType, bool>> whereExpression)
        {
            return await _uow.MenuTypeStore.FindAsync(whereExpression);
        }
    }
}
