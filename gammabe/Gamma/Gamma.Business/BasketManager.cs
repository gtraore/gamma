using Gamma.Business.Contracts;
using Gamma.Business.Helpers;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;
using System.Linq;
using Gamma.Business.Extensions;
using Gamma.Business.Models.Requests;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class BasketManager : IBasketManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(BasketManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="BasketManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public BasketManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> CreateAsync(BasketDetail entity)
        {
            var basket = entity.ToNewEntity<BasketDetail, Basket>();
            basket = await _uow.BasketStore.CreateAsync(basket);
            var basketDetail = basket.ToDetail<Basket, BasketDetail>();

            return basketDetail;
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> UpdateAsync(BasketDetail entity)
        {
            var basket = await _uow.BasketStore.FindAsync(x => x.Id == entity.Id);

            basket.Status = entity.Status;

            await _uow.BasketStore.UpdateAsync(basket);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Basket> DeleteAsync(Guid id)
        {
            var basket = await _uow.BasketStore.FindAsync(x => x.Id == id);
            basket.Status = BasketStatus.Deleted;
            basket = await _uow.BasketStore.UpdateAsync(basket);
            return basket;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Basket, bool>> whereExpression)
        {
            return await _uow.BasketStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> FindAsync(Guid id)
        {
            var basket = await _uow.BasketStore.FindAsync(id);
            var basketDetail = basket.ToNewEntity<Basket, BasketDetail>();

            var dishSelection = _uow.DishSelectionStore.FindAllAsync(x => x.BasketId == basketDetail.Id).Result;

            foreach (var selection in dishSelection)
            {
                var dish = _uow.DishStore.FindAsync(x => x.Id == selection.DishId).Result;
                var dishItem = dish.ToNewEntity<Dish, DishItem>();
                dishItem.Quantity = selection.Quantity;

                var ingredientSelection = _uow.DishIngredientSelectionStore.FindAllAsync(x => x.Id == selection.DishId).Result;

                var dishIngredientSelection = new Models.DTO.DishIngredientSelection();
                dishIngredientSelection.Dish = dishItem;

                foreach (var ingredient in ingredientSelection)
                {
                    dishIngredientSelection.SelectedIngredients.Add(new IngredientSelection
                    {
                        IngredientId = ingredient.IngredientId,
                        Ingredient = ingredient.Ingredient,
                        IncludeOption = ingredient.IncludeOption,
                        IncludePricing = ingredient.IncludePricing,
                        Quantity = ingredient.Quantity
                    });
                }

                if (basketDetail.SelectedDishes.Exists(x => x.Category.Id == dish.DishCategoryId))
                {

                    basketDetail.SelectedDishes.Find(x => x.Category.Id == dish.DishCategoryId).SelectedDishes.Add(dishIngredientSelection);
                }
                else
                {
                    var newSelection = new Models.DTO.DishSelection();
                    newSelection.Category = _uow.DishCategoryStore.FindAsync(x => x.Id == dish.DishCategoryId).Result;
                    newSelection.SelectedDishes.Add(dishIngredientSelection);
                    basketDetail.SelectedDishes.Add(newSelection);
                }
            }

            var productSelection = _uow.ProductSelectionStore.FindAllAsync(x => x.BasketId == basketDetail.Id).Result;

            foreach (var selection in productSelection)
            {
                var product = _uow.ProductStore.FindAsync(x => x.Id == selection.ProductId).Result;
                var productItem = product.ToNewEntity<Product, ProductItem>();
                productItem.Quantity = selection.Quantity;

                if (basketDetail.SelectedProducts.Exists(x => x.Category.Id == product.ProductCategoryId))
                {
                    basketDetail.SelectedProducts.Find(x => x.Category.Id == product.ProductCategoryId).SelectedProducts.Add(productItem);
                }
                else
                {
                    var newSelection = new Models.DTO.ProductSelection();
                    newSelection.Category = _uow.ProductCategoryStore.FindAsync(x => x.Id == product.ProductCategoryId).Result;
                    newSelection.SelectedProducts.Add(productItem);
                    basketDetail.SelectedProducts.Add(newSelection);
                }
            }

            var toolSelection = _uow.ToolSelectionStore.FindAllAsync(x => x.BasketId == basketDetail.Id).Result;

            foreach (var selection in toolSelection)
            {
                var tool = _uow.ToolStore.FindAsync(x => x.Id == selection.ToolId).Result;
                var toolItem = tool.ToNewEntity<Tool, ToolItem>();
                toolItem.Quantity = selection.Quantity;

                if (basketDetail.SelectedTools.Exists(x => x.Category.Id == tool.ToolCategoryId))
                {
                    basketDetail.SelectedTools.Find(x => x.Category.Id == tool.ToolCategoryId).SelectedTools.Add(toolItem);
                }
                else
                {
                    var newSelection = new Models.DTO.ToolSelection();
                    newSelection.Category = _uow.ToolCategoryStore.FindAsync(x => x.Id == tool.ToolCategoryId).Result;
                    newSelection.SelectedTools.Add(toolItem);
                    basketDetail.SelectedTools.Add(newSelection);
                }
            }

            return basketDetail;
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> FindAsync(Expression<Func<Basket, bool>> whereExpression)
        {
            var basket = await _uow.BasketStore.FindAsync(whereExpression);

            if (basket != null)
            {
                return await FindAsync(basket.Id);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<BasketItem> GetBasketListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredBasketQuery(filters);
            var filteredBaskets = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<BasketItem>();
            foreach (Basket basket in filteredBaskets)
            {
                rows.Add(new BasketItem
                {
                    Id = basket.Id,
                    UserId = basket.UserId,
                    Status = basket.Status
                });
            }

            return new DefaultSearchResults<BasketItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> AddDishSelectionAsync(AddSelectionRequest request)
        {
            var dish = await _uow.DishStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (dish != null && basket != null)
            {
                var existingSelection = await _uow.DishSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.DishId == dish.Id);

                if (existingSelection == null)
                {
                    var selection = new Data.Entities.DishSelection();
                    selection.BasketId = basket.Id;
                    selection.DishId = dish.Id;
                    selection.Instruction = request.Instruction;
                    selection.Quantity = 1;
                    selection.CreationTime = DateTime.UtcNow;
                    existingSelection = await _uow.DishSelectionStore.CreateAsync(selection);
                }
                else
                {
                    existingSelection.Quantity += 1;
                    existingSelection = await _uow.DishSelectionStore.UpdateAsync(existingSelection);
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> UpdateDishSelectionAsync(UpdateSelectionRequest request)
        {
            var dish = await _uow.DishStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (dish != null && basket != null)
            {
                var existingSelection = await _uow.DishSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.DishId == dish.Id);

                if (existingSelection != null)
                {
                    existingSelection.Instruction += request.Instruction;
                    existingSelection = await _uow.DishSelectionStore.UpdateAsync(existingSelection);
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> RemoveDishSelectionAsync(RemoveSelectionRequest request)
        {
            var dish = await _uow.DishStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (dish != null && basket != null)
            {
                var existingSelection = await _uow.DishSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.DishId == dish.Id);

                if (existingSelection != null)
                {
                    existingSelection.Quantity -= 1;

                    if (existingSelection.Quantity > 0)
                    {
                        existingSelection = await _uow.DishSelectionStore.UpdateAsync(existingSelection);
                    }
                    else
                    {
                        existingSelection = await _uow.DishSelectionStore.DeleteAsync(existingSelection.Id);
                    }
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> AddProductSelectionAsync(AddSelectionRequest request)
        {
            var product = await _uow.ProductStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (product != null && basket != null)
            {
                var existingSelection = await _uow.ProductSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.ProductId == product.Id);

                if (existingSelection == null)
                {
                    var selection = new Data.Entities.ProductSelection();
                    selection.BasketId = basket.Id;
                    selection.ProductId = product.Id;
                    selection.Instruction = request.Instruction;
                    selection.Quantity = 1;
                    selection.CreationTime = DateTime.UtcNow;
                    existingSelection = await _uow.ProductSelectionStore.CreateAsync(selection);
                }
                else
                {
                    existingSelection.Quantity += 1;
                    existingSelection = await _uow.ProductSelectionStore.UpdateAsync(existingSelection);
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> UpdateProductSelectionAsync(UpdateSelectionRequest request)
        {
            var product = await _uow.ProductStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (product != null && basket != null)
            {
                var existingSelection = await _uow.ProductSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.ProductId == product.Id);

                if (existingSelection != null)
                {
                    existingSelection.Instruction += request.Instruction;
                    existingSelection = await _uow.ProductSelectionStore.UpdateAsync(existingSelection);
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> RemoveProductSelectionAsync(RemoveSelectionRequest request)
        {
            var product = await _uow.ProductStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (product != null && basket != null)
            {
                var existingSelection = await _uow.ProductSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.ProductId == product.Id);

                if (existingSelection != null)
                {
                    existingSelection.Quantity -= 1;

                    if (existingSelection.Quantity > 0)
                    {
                        existingSelection = await _uow.ProductSelectionStore.UpdateAsync(existingSelection);
                    }
                    else
                    {
                        existingSelection = await _uow.ProductSelectionStore.DeleteAsync(existingSelection.Id);
                    }
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> AddToolSelectionAsync(AddSelectionRequest request)
        {
            var tool = await _uow.ToolStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (tool != null && basket != null)
            {
                var existingSelection = await _uow.ToolSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.ToolId == tool.Id);

                if (existingSelection == null)
                {
                    var selection = new Data.Entities.ToolSelection();
                    selection.BasketId = basket.Id;
                    selection.ToolId = tool.Id;
                    selection.Instruction = request.Instruction;
                    selection.Quantity = 1;
                    selection.CreationTime = DateTime.UtcNow;
                    existingSelection = await _uow.ToolSelectionStore.CreateAsync(selection);
                }
                else
                {
                    existingSelection.Quantity += 1;
                    existingSelection = await _uow.ToolSelectionStore.UpdateAsync(existingSelection);
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> UpdateToolSelectionAsync(UpdateSelectionRequest request)
        {
            var tool = await _uow.ToolStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (tool != null && basket != null)
            {
                var existingSelection = await _uow.ToolSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.ToolId == tool.Id);

                if (existingSelection != null)
                {
                    existingSelection.Instruction += request.Instruction;
                    existingSelection = await _uow.ToolSelectionStore.UpdateAsync(existingSelection);
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> RemoveToolSelectionAsync(RemoveSelectionRequest request)
        {
            var tool = await _uow.ToolStore.FindAsync(request.ElementId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);

            if (tool != null && basket != null)
            {
                var existingSelection = await _uow.ToolSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.ToolId == tool.Id);

                if (existingSelection != null)
                {
                    existingSelection.Quantity -= 1;

                    if (existingSelection.Quantity > 0)
                    {
                        existingSelection = await _uow.ToolSelectionStore.UpdateAsync(existingSelection);
                    }
                    else
                    {
                        existingSelection = await _uow.ToolSelectionStore.DeleteAsync(existingSelection.Id);
                    }
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> AddDishIngredientSelectionAsync(AddIngredientSelectionRequest request)
        {
            var dish = await _uow.DishStore.FindAsync(request.DishId);
            var ingredient = await _uow.IngredientStore.FindAsync(request.IngredientId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);
            var dishIngredient = await _uow.DishIngredientStore.FindAsync(x => x.DishId == request.DishId && x.IngredientId == request.IngredientId);

            if (dish != null && ingredient != null && basket != null && dishIngredient != null)
            {
                var dishSelection = await _uow.DishSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.DishId == dish.Id);

                if (dishSelection != null)
                {
                    var existingSelection = await _uow.DishIngredientSelectionStore.FindAsync(x => x.DishSelectionId == dishSelection.Id && x.IngredientId == ingredient.Id);

                    if (existingSelection == null)
                    {
                        var selection = new Data.Entities.DishIngredientSelection();
                        selection.DishSelectionId = dishSelection.Id;
                        selection.IngredientId = ingredient.Id;
                        selection.IncludeOption = dishIngredient.IncludeOption;
                        selection.IncludePricing = dishIngredient.IncludePricing;
                        selection.Quantity = 1;
                        selection.CreationTime = DateTime.UtcNow;
                        existingSelection = await _uow.DishIngredientSelectionStore.CreateAsync(selection);
                    }
                    else
                    {
                        existingSelection.Quantity += 1;
                        existingSelection = await _uow.DishIngredientSelectionStore.UpdateAsync(existingSelection);
                    }
                }
            }

            return await FindAsync(basket.Id);
        }

        /// <inheritdoc/>
        public async Task<BasketDetail> RemoveDishIngredientSelectionAsync(RemoveIngredientSelectionRequest request)
        {
            var dish = await _uow.DishStore.FindAsync(request.DishId);
            var ingredient = await _uow.IngredientStore.FindAsync(request.IngredientId);
            var basket = await _uow.BasketStore.FindAsync(x => x.UserId == request.UserId);
            var dishIngredient = await _uow.DishIngredientStore.FindAsync(x => x.DishId == request.DishId && x.IngredientId == request.IngredientId);

            if (dish != null && ingredient != null && basket != null && dishIngredient != null)
            {
                var dishSelection = await _uow.DishSelectionStore.FindAsync(x => x.BasketId == basket.Id && x.DishId == dish.Id);

                if (dishSelection != null)
                {
                    var existingSelection = await _uow.DishIngredientSelectionStore.FindAsync(x => x.DishSelectionId == dishSelection.Id && x.IngredientId == ingredient.Id);

                    if (existingSelection != null)
                    {
                        existingSelection.Quantity -= 1;

                        if (existingSelection.Quantity > 0)
                        {
                            existingSelection = await _uow.DishIngredientSelectionStore.UpdateAsync(existingSelection);
                        }
                        else
                        {
                            existingSelection = await _uow.DishIngredientSelectionStore.DeleteAsync(existingSelection.Id);
                        }
                    }
                }
            }

            return await FindAsync(basket.Id);
        }

        private IQueryable<Basket> GetFilteredBasketQuery(Dictionary<string, string> filters)
        {
            IQueryable<Basket> basketQuery = _uow.BasketStore.GetQuery("BasketCategory,Provider");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "userId":
                        basketQuery = _uow.BasketStore.FilterQuery(basketQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "status":
                        basketQuery = _uow.BasketStore.FilterQuery(basketQuery, x => x.Status == (BasketStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return basketQuery;
        }
    }
}
