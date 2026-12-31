using log4net;
using Gamma.Business.Contracts;
using Gamma.Business.Models.DTO;
using Gamma.Business.Extensions;
using Gamma.Business.Helpers;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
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
    public class CommentManager : ICommentManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(CommentManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CommentManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public CommentManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<CommentDetail> CreateAsync(CommentDetail entity)
        {
			CommentDetail commentDetail = null;

			if(entity.Type == InteractionReferenceType.Contract && entity.ContractId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, ContractComment>();
				comment = await _uow.ContractCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<ContractComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Revision && entity.RevisionId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, RevisionComment>();
				comment = await _uow.RevisionCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<RevisionComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Event && entity.EventId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, EventComment>();
				comment = await _uow.EventCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<EventComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Menu && entity.MenuId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, MenuComment>();
				comment = await _uow.MenuCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<MenuComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Dish && entity.DishId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, DishComment>();
				comment = await _uow.DishCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<DishComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Product && entity.ProductId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, ProductComment>();
				comment = await _uow.ProductCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<ProductComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Tool && entity.ToolId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, ToolComment>();
				comment = await _uow.ToolCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<ToolComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Promotion && entity.PromotionId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, PromotionComment>();
				comment = await _uow.PromotionCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<PromotionComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.UserPublication && entity.UserPublicationId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, UserPublicationComment>();
				comment = await _uow.UserPublicationCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<UserPublicationComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.CommunityPublication && entity.CommunityPublicationId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, CommunityPublicationComment>();
				comment = await _uow.CommunityPublicationCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<CommunityPublicationComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Photo && entity.PhotoId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, PhotoComment>();
				comment = await _uow.PhotoCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<PhotoComment, CommentDetail>();
			}
			else if(entity.Type == InteractionReferenceType.Video && entity.VideoId.HasValue)
			{
				var comment = entity.ToNewEntity<CommentDetail, VideoComment>();
				comment = await _uow.VideoCommentStore.CreateAsync(comment);
				commentDetail = comment.ToDetail<VideoComment, CommentDetail>();
			}

			return commentDetail;
        }

        /// <inheritdoc/>
        public async Task<CommentDetail> UpdateAsync(CommentDetail entity)
        {
			if(entity.Type == InteractionReferenceType.Contract && entity.ContractId.HasValue)
			{
				var comment = await _uow.ContractCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.ContractCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Revision && entity.RevisionId.HasValue)
			{
				var comment = await _uow.RevisionCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.RevisionCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Event && entity.EventId.HasValue)
			{
				var comment = await _uow.EventCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.EventCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Menu && entity.MenuId.HasValue)
			{
				var comment = await _uow.MenuCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.MenuCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Dish && entity.DishId.HasValue)
			{
				var comment = await _uow.DishCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.DishCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Product && entity.ProductId.HasValue)
			{
				var comment = await _uow.ProductCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.ProductCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Tool && entity.ToolId.HasValue)
			{
				var comment = await _uow.ToolCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.ToolCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Promotion && entity.PromotionId.HasValue)
			{
				var comment = await _uow.PromotionCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.PromotionCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.UserPublication && entity.UserPublicationId.HasValue)
			{
				var comment = await _uow.UserPublicationCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.UserPublicationCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.CommunityPublication && entity.CommunityPublicationId.HasValue)
			{
				var comment = await _uow.CommunityPublicationCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.CommunityPublicationCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Photo && entity.PhotoId.HasValue)
			{
				var comment = await _uow.PhotoCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.PhotoCommentStore.UpdateAsync(comment);
			}
			else if(entity.Type == InteractionReferenceType.Video && entity.VideoId.HasValue)
			{
				var comment = await _uow.VideoCommentStore.FindAsync(x => x.Id == entity.Id);
				comment.Content = entity.Content;
				comment.Status = entity.Status;
				await _uow.VideoCommentStore.UpdateAsync(comment);
			}

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Guid> DeleteAsync(Guid id, InteractionReferenceType type)
        {
			if(type == InteractionReferenceType.Contract)
			{
				var comment = await _uow.ContractCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.ContractCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var comment = await _uow.RevisionCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.RevisionCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Event)
			{
				var comment = await _uow.EventCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.EventCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var comment = await _uow.MenuCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.MenuCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var comment = await _uow.DishCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.DishCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Product)
			{
				var comment = await _uow.ProductCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.ProductCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var comment = await _uow.ToolCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.ToolCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var comment = await _uow.PromotionCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.PromotionCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var comment = await _uow.UserPublicationCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.UserPublicationCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var comment = await _uow.CommunityPublicationCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.CommunityPublicationCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var comment = await _uow.PhotoCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.PhotoCommentStore.UpdateAsync(comment);
			}
			else if(type == InteractionReferenceType.Video)
			{
				var comment = await _uow.VideoCommentStore.FindAsync(x => x.Id == id);
				comment.Status = CommentStatus.Deleted;
				comment = await _uow.VideoCommentStore.UpdateAsync(comment);
			}

            return id;
        }

        /// <inheritdoc/>
        public async Task<CommentDetail> FindAsync(Guid id, InteractionReferenceType type, Guid requestingUserId)
        {
			CommentDetail commentDetail = null;
			
			if(type == InteractionReferenceType.Contract)
			{
				var comment = await _uow.ContractCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<ContractComment, CommentDetail>();

				var responses = await _uow.ContractResponseStore.FindAllAsync(x => x.ContractCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<ContractResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var comment = await _uow.RevisionCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<RevisionComment, CommentDetail>();

				var responses = await _uow.RevisionResponseStore.FindAllAsync(x => x.RevisionCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<RevisionResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.Event)
			{
				var comment = await _uow.EventCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<EventComment, CommentDetail>();

				var responses = await _uow.EventResponseStore.FindAllAsync(x => x.EventCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<EventResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var comment = await _uow.MenuCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<MenuComment, CommentDetail>();

				var responses = await _uow.MenuResponseStore.FindAllAsync(x => x.MenuCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<MenuResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var comment = await _uow.DishCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<DishComment, CommentDetail>();

				var responses = await _uow.DishResponseStore.FindAllAsync(x => x.DishCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<DishResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.Product)
			{
				var comment = await _uow.ProductCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<ProductComment, CommentDetail>();

				var responses = await _uow.ProductResponseStore.FindAllAsync(x => x.ProductCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<ProductResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var comment = await _uow.ToolCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<ToolComment, CommentDetail>();

				var responses = await _uow.ToolResponseStore.FindAllAsync(x => x.ToolCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<ToolResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var comment = await _uow.PromotionCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<PromotionComment, CommentDetail>();

				var responses = await _uow.PromotionResponseStore.FindAllAsync(x => x.PromotionCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<PromotionResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var comment = await _uow.UserPublicationCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<UserPublicationComment, CommentDetail>();

				var responses = await _uow.UserPublicationResponseStore.FindAllAsync(x => x.UserPublicationCommentId == comment.Id);
				IEnumerable<Guid> responsesUserIds = responses.Select(x => x.UserId);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<UserPublicationResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}

				var reactions = await _uow.CommentReactionStore.FindAllIncludeAsync<CommentReaction>("User", x => x.ReferenceId == comment.Id && x.ReactionReferenceType == ReactionReferenceType.UserPublicationComment);
				IEnumerable<Guid> reactionsUserIds = reactions.Select(x => x.UserId);

				foreach (CommentReaction r in reactions)
				{
					var reactionItem = r.ToNewEntity<CommentReaction, ReactionItem>();
					reactionItem.UserName = AccountUtils.GetUserFullName(r.User);
					commentDetail.Reactions.Add(reactionItem);
				}

				commentDetail.UserReacted = reactionsUserIds.Contains(requestingUserId);
				commentDetail.UserResponded = responsesUserIds.Contains(requestingUserId);

				if (commentDetail.UserReacted)
				{
					var reaction = reactions.Where(x => x.UserId == requestingUserId).FirstOrDefault();
					if (reaction != default(CommentReaction))
					{
						commentDetail.UserReactionType = reaction.Type;
					}
				}

				commentDetail.TotalReactions = _uow.CommentReactionStore.FilterQuery(_uow.CommentReactionStore.GetQuery(), x => x.ReferenceId == comment.Id && x.ReactionReferenceType == ReactionReferenceType.UserPublicationComment).Count();
				commentDetail.TotalResponses = _uow.UserPublicationResponseStore.FilterQuery(_uow.UserPublicationResponseStore.GetQuery(), x => x.UserPublicationCommentId == comment.Id).Count();
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var comment = await _uow.CommunityPublicationCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<CommunityPublicationComment, CommentDetail>();

				var responses = await _uow.CommunityPublicationResponseStore.FindAllAsync(x => x.CommunityPublicationCommentId == comment.Id);
				IEnumerable<Guid> responsesUserIds = responses.Select(x => x.UserId);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<CommunityPublicationResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}

				var reactions = await _uow.CommentReactionStore.FindAllIncludeAsync<CommentReaction>("User", x => x.ReferenceId == comment.Id && x.ReactionReferenceType == ReactionReferenceType.CommunityPublicationComment);
				IEnumerable<Guid> reactionsUserIds = reactions.Select(x => x.UserId);

				foreach (CommentReaction r in reactions)
				{
					var reactionItem = r.ToNewEntity<CommentReaction, ReactionItem>();
					reactionItem.UserName = AccountUtils.GetUserFullName(r.User);
					commentDetail.Reactions.Add(reactionItem);
				}

				commentDetail.UserReacted = reactionsUserIds.Contains(requestingUserId);
				commentDetail.UserResponded = responsesUserIds.Contains(requestingUserId);

				if (commentDetail.UserReacted)
				{
					var reaction = reactions.Where(x => x.UserId == requestingUserId).FirstOrDefault();
					if (reaction != default(CommentReaction))
					{
						commentDetail.UserReactionType = reaction.Type;
					}
				}

				commentDetail.TotalReactions = _uow.CommentReactionStore.FilterQuery(_uow.CommentReactionStore.GetQuery(), x => x.ReferenceId == comment.Id && x.ReactionReferenceType == ReactionReferenceType.CommunityPublicationComment).Count();
				commentDetail.TotalResponses = _uow.CommunityPublicationResponseStore.FilterQuery(_uow.CommunityPublicationResponseStore.GetQuery(), x => x.CommunityPublicationCommentId == comment.Id).Count();
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var comment = await _uow.PhotoCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<PhotoComment, CommentDetail>();

				var responses = await _uow.PhotoResponseStore.FindAllAsync(x => x.PhotoCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<PhotoResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}
			else if(type == InteractionReferenceType.Video)
			{
				var comment = await _uow.VideoCommentStore.FindAsync(id);
				commentDetail = comment.ToNewEntity<VideoComment, CommentDetail>();

				var responses = await _uow.VideoResponseStore.FindAllAsync(x => x.VideoCommentId == comment.Id);

				foreach (var r in responses)
				{
					var responseItem = r.ToNewEntity<VideoResponse, ResponseItem>();
					commentDetail.Responses.Add(responseItem);
				}
			}

            return commentDetail;
        }

		public async Task<CommentItem> GetCommentItem(Guid id, InteractionReferenceType type, Guid requestingUserId)
		{
			CommentItem commentItem = null;

			if (type == InteractionReferenceType.UserPublication)
			{
				var comment = await _uow.UserPublicationCommentStore.FindIncludeAsync<UserPublicationComment>("User", x => x.Id == id, x => x);

				commentItem = new CommentItem
				{
					Id = comment.Id,
					Content = comment.Content,
					UserId = comment.UserId,
					UserName = AccountUtils.GetUserFullName(comment.User),
					StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
					CreationTime = comment.CreationTime
				};

				var reactions = await _uow.CommentReactionStore.FindAllAsync(x => x.ReferenceId == comment.Id && x.ReactionReferenceType == ReactionReferenceType.UserPublicationComment && x.UserId == requestingUserId);
				commentItem.UserReacted = reactions.Count() > 0;
				commentItem.UserResponded = (await _uow.UserPublicationResponseStore.FindAllAsync(x => x.UserPublicationCommentId == comment.Id && x.UserId == requestingUserId)).Count() > 0;

				if (commentItem.UserReacted)
				{
					var reaction = reactions.Where(x => x.UserId == requestingUserId).FirstOrDefault();
					if (reaction != default(CommentReaction))
					{
						commentItem.UserReactionType = reaction.Type;
					}
				}

				commentItem.TotalReactions = _uow.CommentReactionStore.FilterQuery(_uow.CommentReactionStore.GetQuery(), x => x.ReferenceId == comment.Id && x.ReactionReferenceType == ReactionReferenceType.UserPublicationComment).Count();
				commentItem.TotalResponses = _uow.UserPublicationResponseStore.FilterQuery(_uow.UserPublicationResponseStore.GetQuery(), x => x.UserPublicationCommentId == comment.Id).Count();
			}

			return commentItem;
		}

		/// <inheritdoc/>
		public DefaultSearchResults<CommentItem> GetCommentListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, InteractionReferenceType type, Guid requestingUserId)
        {
            var rows = new List<CommentItem>();
			int count = 0;
			
			if(type == InteractionReferenceType.Contract)
			{
				var request = _uow.ContractCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var request = _uow.RevisionCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Event)
			{
				var request = _uow.EventCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var request = _uow.MenuCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var request = _uow.DishCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Product)
			{
				var request = _uow.ProductCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var request = _uow.ToolCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var request = _uow.PromotionCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var request = _uow.UserPublicationCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var request = _uow.CommunityPublicationCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var request = _uow.PhotoCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Video)
			{
				var request = _uow.VideoCommentStore.GetQuery("User");
				var comments = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var comment in comments)
				{
					rows.Add(new CommentItem
					{
						Id = comment.Id,
						Content = comment.Content,
						UserId = comment.UserId,
						UserName = AccountUtils.GetUserFullName(comment.User),
						StatusName = EnumUtils.GetNameOfCommentStatus(comment.Status),
						CreationTime = comment.CreationTime
					});
				}
				count = request.Count();
			}

            return new DefaultSearchResults<CommentItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = count,
                Results = rows
            };
        }
    }
}
