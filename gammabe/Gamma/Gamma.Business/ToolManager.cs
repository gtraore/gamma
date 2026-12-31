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
using Gamma.Business.Models.DTO;
using System.Linq;
using Gamma.Business.Extensions;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class ToolManager : IToolManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ToolManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ToolManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ToolManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ToolDetail> CreateAsync(ToolDetail entity)
        {
            var tool = entity.ToNewEntity<ToolDetail, Tool>();
            tool = await _uow.ToolStore.CreateAsync(tool);
            var toolDetail = tool.ToDetail<Tool, ToolDetail>();

            return toolDetail;
        }

        /// <inheritdoc/>
        public async Task<ToolDetail> UpdateAsync(ToolDetail entity)
        {
            var tool = await _uow.ToolStore.FindAsync(x => x.Id == entity.Id);

            tool.ToolCategoryId = entity.ToolCategoryId;
            tool.Name = entity.Name;
            tool.Description = entity.Description;
            tool.PhotoPath = entity.PhotoPath;
            tool.Weight = entity.Weight;
            tool.Dimension = entity.Dimension;
            tool.Price = entity.Price;
            tool.Currency = entity.Currency;
            tool.ProcessOption = entity.ProcessOption;
            tool.MeasureUnit = entity.MeasureUnit;
            tool.MeasureValue = entity.MeasureValue;
            tool.Status = entity.Status;

            await _uow.ToolStore.UpdateAsync(tool);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<ToolDetail> UpdatePhotoAsync(Guid id, string fileLink)
        {
            var tool = await _uow.ToolStore.FindAsync(id);

            tool.PhotoPath = fileLink;
            await _uow.ToolStore.UpdateAsync(tool);

            return await FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<Tool> DeleteAsync(Guid id)
        {
            var tool = await _uow.ToolStore.FindAsync(x => x.Id == id);
            tool.Status = ToolStatus.Deleted;
            tool = await _uow.ToolStore.UpdateAsync(tool);
            return tool;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Tool, bool>> whereExpression)
        {
            return await _uow.ToolStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<ToolDetail> FindAsync(Guid id)
        {
            var tool = await _uow.ToolStore.FindAsync(id);
            var toolDetail = tool.ToNewEntity<Tool, ToolDetail>();

            var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == tool.Id && x.ReferenceType == PhotoReferenceType.Tool);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                toolDetail.Photos.Add(photoItem);
            }

            var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == tool.Id && x.ReferenceType == VideoReferenceType.Tool);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                toolDetail.Videos.Add(videoItem);
            }

            var promotions = await _uow.PromotionStore.FindAllAsync(x => x.ToolId == tool.Id);

            foreach (Promotion p in promotions)
            {
                var promotionItem = p.ToNewEntity<Promotion, PromotionItem>();
                toolDetail.Promotions.Add(promotionItem);
            }

            var comments = await _uow.ToolCommentStore.FindAllAsync(x => x.ToolId == tool.Id);

            foreach (ToolComment c in comments)
            {
                var commentItem = c.ToNewEntity<ToolComment, CommentItem>();
                toolDetail.Comments.Add(commentItem);
            }

            var reactions = await _uow.ToolReactionStore.FindAllAsync(x => x.ToolId == tool.Id);

            foreach (ToolReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<ToolReaction, ReactionItem>();
                toolDetail.Reactions.Add(reactionItem);
            }

            var shares = await _uow.ToolShareStore.FindAllAsync(x => x.ToolId == tool.Id);

            foreach (ToolShare s in shares)
            {
                var shareItem = s.ToNewEntity<ToolShare, ShareItem>();
                toolDetail.Shares.Add(shareItem);
            }

            return toolDetail;
        }

        /// <inheritdoc/>
        public async Task<ToolDetail> FindAsync(Expression<Func<Tool, bool>> whereExpression)
        {
            var tool = await _uow.ToolStore.FindAsync(whereExpression);

            if (tool != null)
            {
                return await FindAsync(tool.Id);
            }

            return null;
        }
		
        /// <inheritdoc/>
        public DefaultSearchResults<ToolItem> GetToolListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredToolQuery(filters);
            var filteredTools = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();
           
            var rows = new List<ToolItem>();
            foreach (Tool tool in filteredTools)
            {
                rows.Add(new ToolItem
                {
                    Id = tool.Id,
                    Name = tool.Name,
                    Description = tool.Description,
                    PhotoPath = tool.PhotoPath,
                    Weight = tool.Weight,
                    Dimension = tool.Dimension,
                    Price = tool.Price,
                    Currency = tool.Currency,
                    MeasureValue = tool.MeasureValue,
                    PositiveCount = tool.PositiveCount,
                    NegativeCount = tool.NegativeCount,
                    ToolCategoryName = tool.ToolCategory.Name,
                    ProviderName = tool.Provider.Name,
                    ProcessOptionName = EnumUtils.GetNameOfProcessOption(tool.ProcessOption),
                    MeasureUnitName = EnumUtils.GetNameOfMeasureUnit(tool.MeasureUnit),
                    StatusName = EnumUtils.GetNameOfToolStatus(tool.Status)
                });
            }

            return new DefaultSearchResults<ToolItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Tool> GetFilteredToolQuery(Dictionary<string, string> filters)
        {
            IQueryable<Tool> toolQuery = _uow.ToolStore.GetQuery("ToolCategory,Provider");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "providerId":
                        toolQuery = _uow.ToolStore.FilterQuery(toolQuery, x => x.ProviderId == new Guid(filters[key]));
                        break;

                    case "toolCategoryId":
                        toolQuery = _uow.ToolStore.FilterQuery(toolQuery, x => x.ToolCategoryId == new Guid(filters[key]));
                        break;

                    case "name":
                        toolQuery = _uow.ToolStore.FilterQuery(toolQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        toolQuery = _uow.ToolStore.FilterQuery(toolQuery, x => x.Status == (ToolStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return toolQuery;
        }
    }
}
