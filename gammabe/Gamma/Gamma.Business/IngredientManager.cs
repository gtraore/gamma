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
    public class IngredientManager : IIngredientManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(IngredientManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="IngredientManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public IngredientManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<Ingredient> CreateAsync(Ingredient entity)
        {
            entity.Status = IngredientStatus.Active;
            entity.CreationTime = DateTime.UtcNow;
            return await _uow.IngredientStore.CreateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<Ingredient> UpdateAsync(Ingredient entity)
        {
            return await _uow.IngredientStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<Ingredient> UpdatePhotoAsync(Guid id, string fileLink)
        {
            var ingredient = await _uow.IngredientStore.FindAsync(id);

            if (ingredient != null)
            {
                ingredient.PhotoPath = fileLink;
                ingredient = await _uow.IngredientStore.UpdateAsync(ingredient);
            }

            return ingredient;
        }

        /// <inheritdoc/>
        public async Task<Ingredient> DeleteAsync(Guid id)
        {
            var ingredient = await _uow.IngredientStore.FindAsync(x => x.Id == id);
            ingredient.Status = IngredientStatus.Deleted;
            ingredient = await _uow.IngredientStore.UpdateAsync(ingredient);
            return ingredient;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Ingredient, bool>> whereExpression)
        {
            return await _uow.IngredientStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<Ingredient> FindAsync(Guid id)
        {
            return await _uow.IngredientStore.FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<Ingredient> FindAsync(Expression<Func<Ingredient, bool>> whereExpression)
        {
            return await _uow.IngredientStore.FindAsync(whereExpression);
        }
		
        /// <inheritdoc/>
        public DefaultSearchResults<Ingredient> GetIngredientListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredIngredientQuery(filters);
            List<Ingredient> filteredIngredients = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            return new DefaultSearchResults<Ingredient>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = filteredIngredients
            };
        }

        private IQueryable<Ingredient> GetFilteredIngredientQuery(Dictionary<string, string> filters)
        {
            IQueryable<Ingredient> ingredientQuery = _uow.IngredientStore.GetQuery();

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "type":
                        ingredientQuery = _uow.IngredientStore.FilterQuery(ingredientQuery, x => x.Type == (IngredientType)Enum.Parse(typeof(IngredientType), filters[key]));
                        break;

                    case "name":
                        ingredientQuery = _uow.IngredientStore.FilterQuery(ingredientQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        ingredientQuery = _uow.IngredientStore.FilterQuery(ingredientQuery, x => x.Status == (IngredientStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return ingredientQuery;
        }
    }
}
