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

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class DishManager : IDishManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(DishManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="DishManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public DishManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<DishDetail> CreateAsync(DishDetail entity)
        {
            var dish = entity.ToNewEntity<DishDetail, Dish>();
            dish = await _uow.DishStore.CreateAsync(dish);
            var dishDetail = dish.ToDetail<Dish, DishDetail>();

            return dishDetail;
        }

        /// <inheritdoc/>
        public async Task<DishDetail> UpdateAsync(DishDetail entity)
        {
            var dish = await _uow.DishStore.FindAsync(x => x.Id == entity.Id);

            dish.MenuId = entity.MenuId;
            dish.DishCategoryId = entity.DishCategoryId;
            dish.Name = entity.Name;
            dish.Description = entity.Description;
            dish.PhotoPath = entity.PhotoPath;
            dish.Price = entity.Price;
            dish.Currency = entity.Currency;
            dish.ProcessOption = entity.ProcessOption;
            dish.Customizable = entity.Customizable;
            dish.Status = entity.Status;

            await _uow.DishStore.UpdateAsync(dish);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<DishDetail> UpdatePhotoAsync(Guid id, string fileLink)
        {
            var dish = await _uow.DishStore.FindAsync(id);

            dish.PhotoPath = fileLink;
            await _uow.DishStore.UpdateAsync(dish);

            return await FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<Dish> DeleteAsync(Guid id)
        {
            var dish = await _uow.DishStore.FindAsync(x => x.Id == id);
            dish.Status = DishStatus.Deleted;
            dish = await _uow.DishStore.UpdateAsync(dish);
            return dish;
        }

        /// <inheritdoc/>
        public async Task<DishDetail> UpdateDishIngredientsAsync(Guid id, List<DishIngredient> ingredients)
        {
            var dish = await _uow.DishStore.FindAsync(id);

            await _uow.DishIngredientStore.DeleteAsync(x => x.DishId == id);

            foreach (var ingredient in ingredients)
            {
                ingredient.CreationTime = DateTime.UtcNow;
                await _uow.DishIngredientStore.CreateAsync(ingredient);
            }

            return await FindAsync(dish.Id);
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Dish, bool>> whereExpression)
        {
            return await _uow.DishStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<DishDetail> FindAsync(Guid id)
        {
            var dish = await _uow.DishStore.FindAsync(id);
            var dishDetail = dish.ToNewEntity<Dish, DishDetail>();

            var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == dish.Id && x.ReferenceType == PhotoReferenceType.Dish);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                dishDetail.Photos.Add(photoItem);
            }

            var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == dish.Id && x.ReferenceType == VideoReferenceType.Dish);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                dishDetail.Videos.Add(videoItem);
            }

            var dishIngredients = _uow.DishIngredientStore.FindAllAsync(x => x.DishId == dishDetail.Id).Result;

            foreach (var ingredient in dishIngredients)
            {
                ingredient.Ingredient = _uow.IngredientStore.FindAsync(ingredient.IngredientId).Result;
                dishDetail.PossibleIngredients.Add(ingredient);
            }

            var promotions = await _uow.PromotionStore.FindAllAsync(x => x.DishId == dish.Id);

            foreach (Promotion p in promotions)
            {
                var promotionItem = p.ToNewEntity<Promotion, PromotionItem>();
                dishDetail.Promotions.Add(promotionItem);
            }

            var comments = await _uow.DishCommentStore.FindAllAsync(x => x.DishId == dish.Id);

            foreach (DishComment c in comments)
            {
                var commentItem = c.ToNewEntity<DishComment, CommentItem>();
                dishDetail.Comments.Add(commentItem);
            }

            var reactions = await _uow.DishReactionStore.FindAllAsync(x => x.DishId == dish.Id);

            foreach (DishReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<DishReaction, ReactionItem>();
                dishDetail.Reactions.Add(reactionItem);
            }

            var shares = await _uow.DishShareStore.FindAllAsync(x => x.DishId == dish.Id);

            foreach (DishShare s in shares)
            {
                var shareItem = s.ToNewEntity<DishShare, ShareItem>();
                dishDetail.Shares.Add(shareItem);
            }

            return dishDetail;
        }

        /// <inheritdoc/>
        public async Task<DishDetail> FindAsync(Expression<Func<Dish, bool>> whereExpression)
        {
            var dish = await _uow.DishStore.FindAsync(whereExpression);

            if (dish != null)
            {
                return await FindAsync(dish.Id);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<DishItem> GetDishListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredDishQuery(filters);
            var filteredDishs = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<DishItem>();
            foreach (Dish dish in filteredDishs)
            {
                rows.Add(new DishItem
                {
                    Id = dish.Id,
                    Name = dish.Name,
                    Description = dish.Description,
                    PhotoPath = dish.PhotoPath,
                    Price = dish.Price,
                    Currency = dish.Currency,
                    PositiveCount = dish.PositiveCount,
                    NegativeCount = dish.NegativeCount,
                    Customizable = dish.Customizable,
                    MenuName = dish.Menu.Name,
                    DishCategoryName = dish.DishCategory.Name,
                    ProviderName = dish.Provider.Name,
                    ProcessOptionName = EnumUtils.GetNameOfProcessOption(dish.ProcessOption),
                    StatusName = EnumUtils.GetNameOfDishStatus(dish.Status)
                });
            }

            return new DefaultSearchResults<DishItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Dish> GetFilteredDishQuery(Dictionary<string, string> filters)
        {
            IQueryable<Dish> dishQuery = _uow.DishStore.GetQuery("DishCategory,Provider,Menu");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "providerId":
                        dishQuery = _uow.DishStore.FilterQuery(dishQuery, x => x.ProviderId == new Guid(filters[key]));
                        break;

                    case "dishCategoryId":
                        dishQuery = _uow.DishStore.FilterQuery(dishQuery, x => x.DishCategoryId == new Guid(filters[key]));
                        break;

                    case "name":
                        dishQuery = _uow.DishStore.FilterQuery(dishQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        dishQuery = _uow.DishStore.FilterQuery(dishQuery, x => x.Status == (DishStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return dishQuery;
        }
    }
}
