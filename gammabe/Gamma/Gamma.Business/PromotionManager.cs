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
    public class PromotionManager : IPromotionManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(PromotionManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="PromotionManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public PromotionManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<PromotionDetail> CreateAsync(PromotionDetail entity)
        {
            var promotion = entity.ToNewEntity<PromotionDetail, Promotion>();
            promotion = await _uow.PromotionStore.CreateAsync(promotion);
            var promotionDetail = promotion.ToDetail<Promotion, PromotionDetail>();

            return promotionDetail;
        }

        /// <inheritdoc/>
        public async Task<PromotionDetail> UpdateAsync(PromotionDetail entity)
        {
            var promotion = await _uow.PromotionStore.FindAsync(x => x.Id == entity.Id);

            promotion.Type = entity.Type;
            promotion.Description = entity.Description;
            promotion.PhotoPath = entity.PhotoPath;
            promotion.StartTime = entity.StartTime;
            promotion.EndTime = entity.EndTime;
            promotion.DishId = entity.DishId;
            promotion.ProductId = entity.ProductId;
            promotion.ToolId = entity.ToolId;
            promotion.DiscoutAmount = entity.DiscoutAmount;
            promotion.DiscoutRate = entity.DiscoutRate;
            promotion.OrderQuantity = entity.OrderQuantity;
            promotion.OfferQuantity = entity.OfferQuantity;
            promotion.Status = entity.Status;

            await _uow.PromotionStore.UpdateAsync(promotion);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<PromotionDetail> UpdatePhotoAsync(Guid id, string fileLink)
        {
            var promotion = await _uow.PromotionStore.FindAsync(id);

            promotion.PhotoPath = fileLink;
            await _uow.PromotionStore.UpdateAsync(promotion);

            return await FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<Promotion> DeleteAsync(Guid id)
        {
            var promotion = await _uow.PromotionStore.FindAsync(x => x.Id == id);
            promotion.Status = PromotionStatus.Deleted;
            promotion = await _uow.PromotionStore.UpdateAsync(promotion);
            return promotion;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Promotion, bool>> whereExpression)
        {
            return await _uow.PromotionStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<PromotionDetail> FindAsync(Guid id)
        {
            var promotion = await _uow.PromotionStore.FindAsync(id);
            var promotionDetail = promotion.ToNewEntity<Promotion, PromotionDetail>();

            var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == promotion.Id && x.ReferenceType == PhotoReferenceType.Promotion);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                promotionDetail.Photos.Add(photoItem);
            }

            var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == promotion.Id && x.ReferenceType == VideoReferenceType.Promotion);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                promotionDetail.Videos.Add(videoItem);
            }

            var comments = await _uow.PromotionCommentStore.FindAllAsync(x => x.PromotionId == promotion.Id);

            foreach (PromotionComment c in comments)
            {
                var commentItem = c.ToNewEntity<PromotionComment, CommentItem>();
                promotionDetail.Comments.Add(commentItem);
            }

            var reactions = await _uow.PromotionReactionStore.FindAllAsync(x => x.PromotionId == promotion.Id);

            foreach (PromotionReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<PromotionReaction, ReactionItem>();
                promotionDetail.Reactions.Add(reactionItem);
            }

            var shares = await _uow.PromotionShareStore.FindAllAsync(x => x.PromotionId == promotion.Id);

            foreach (PromotionShare s in shares)
            {
                var shareItem = s.ToNewEntity<PromotionShare, ShareItem>();
                promotionDetail.Shares.Add(shareItem);
            }

            return promotionDetail;
        }

        /// <inheritdoc/>
        public async Task<PromotionDetail> FindAsync(Expression<Func<Promotion, bool>> whereExpression)
        {
            var promotion = await _uow.PromotionStore.FindAsync(whereExpression);

            if (promotion != null)
            {
                return await FindAsync(promotion.Id);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<PromotionItem> GetPromotionListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredPromotionQuery(filters);
            var filteredPromotions = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<PromotionItem>();
            foreach (Promotion promotion in filteredPromotions)
            {
                rows.Add(new PromotionItem
                {
                    Id = promotion.Id,
                    Description = promotion.Description,
                    PhotoPath = promotion.PhotoPath,
                    StartTime = promotion.StartTime,
                    EndTime = promotion.EndTime,
                    DishId = promotion.DishId,
                    ProductId = promotion.ProductId,
                    ToolId = promotion.ToolId,
                    DiscoutAmount = promotion.DiscoutAmount,
                    DiscoutRate = promotion.DiscoutRate,
                    OrderQuantity = promotion.OrderQuantity,
                    OfferQuantity = promotion.OfferQuantity,
                    ProviderName = promotion.Provider.Name,
                    TypeName = EnumUtils.GetNameOfPromotionType(promotion.Type),
                    StatusName = EnumUtils.GetNameOfPromotionStatus(promotion.Status)
                });
            }

            return new DefaultSearchResults<PromotionItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Promotion> GetFilteredPromotionQuery(Dictionary<string, string> filters)
        {
            IQueryable<Promotion> promotionQuery = _uow.PromotionStore.GetQuery("Provider");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "providerId":
                        promotionQuery = _uow.PromotionStore.FilterQuery(promotionQuery, x => x.ProviderId == new Guid(filters[key]));
                        break;

                    case "type":
                        promotionQuery = _uow.PromotionStore.FilterQuery(promotionQuery, x => x.Type == (PromotionType)int.Parse(filters[key]));
                        break;

                    case "dishId":
                        promotionQuery = _uow.PromotionStore.FilterQuery(promotionQuery, x => x.DishId == new Guid(filters[key]));
                        break;

                    case "productId":
                        promotionQuery = _uow.PromotionStore.FilterQuery(promotionQuery, x => x.ProductId == new Guid(filters[key]));
                        break;

                    case "toolId":
                        promotionQuery = _uow.PromotionStore.FilterQuery(promotionQuery, x => x.ToolId == new Guid(filters[key]));
                        break;

                    case "status":
                        promotionQuery = _uow.PromotionStore.FilterQuery(promotionQuery, x => x.Status == (PromotionStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return promotionQuery;
        }
    }
}
