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
    public class ReactionManager : IReactionManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ReactionManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ReactionManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ReactionManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ReactionDetail> CreateAsync(ReactionDetail entity)
        {
			ReactionDetail reactionDetail = null;

			if(entity.ReferenceType == InteractionReferenceType.Contract && entity.ContractId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, ContractReaction>();
				reaction = await _uow.ContractReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<ContractReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Revision && entity.RevisionId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, RevisionReaction>();
				reaction = await _uow.RevisionReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<RevisionReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Event && entity.EventId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, EventReaction>();
				reaction = await _uow.EventReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<EventReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Menu && entity.MenuId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, MenuReaction>();
				reaction = await _uow.MenuReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<MenuReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Dish && entity.DishId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, DishReaction>();
				reaction = await _uow.DishReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<DishReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Product && entity.ProductId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, ProductReaction>();
				reaction = await _uow.ProductReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<ProductReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Tool && entity.ToolId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, ToolReaction>();
				reaction = await _uow.ToolReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<ToolReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Promotion && entity.PromotionId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, PromotionReaction>();
				reaction = await _uow.PromotionReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<PromotionReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.UserPublication && entity.UserPublicationId.HasValue)
			{
				var existingReaction = await _uow.UserPublicationReactionStore.FindAsync(x => x.UserId == entity.UserId && x.UserPublicationId == entity.UserPublicationId.Value);

				if (existingReaction == null)
				{
					var reaction = entity.ToNewEntity<ReactionDetail, UserPublicationReaction>();
					reaction = await _uow.UserPublicationReactionStore.CreateAsync(reaction);
					reactionDetail = reaction.ToDetail<UserPublicationReaction, ReactionDetail>();
                    reactionDetail.ReferenceType = InteractionReferenceType.UserPublication;
				}
				else
				{
					if (existingReaction.Type != entity.Type)
					{
						var reaction = entity.ToNewEntity<ReactionDetail, UserPublicationReaction>();
						reaction = await _uow.UserPublicationReactionStore.CreateAsync(reaction);
						reactionDetail = reaction.ToDetail<UserPublicationReaction, ReactionDetail>();
					}
					else 
					{
						reactionDetail = existingReaction.ToDetail<UserPublicationReaction, ReactionDetail>();
					}
					reactionDetail.ReferenceType = InteractionReferenceType.UserPublication;

					await _uow.UserPublicationReactionStore.DeleteAsync(existingReaction.Id);
				}
			}
			else if(entity.ReferenceType == InteractionReferenceType.CommunityPublication && entity.CommunityPublicationId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, CommunityPublicationReaction>();
				reaction = await _uow.CommunityPublicationReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<CommunityPublicationReaction, ReactionDetail>();
			}
			else if(entity.ReferenceType == InteractionReferenceType.Photo && entity.PhotoId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, PhotoReaction>();
				reaction = await _uow.PhotoReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<PhotoReaction, ReactionDetail>();
			}
			else if (entity.ReferenceType == InteractionReferenceType.Video && entity.VideoId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, VideoReaction>();
				reaction = await _uow.VideoReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<VideoReaction, ReactionDetail>();
			}
			else if (entity.ReferenceType == InteractionReferenceType.Message && entity.ReferenceId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, MessageReaction>();
				reaction = await _uow.MessageReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<MessageReaction, ReactionDetail>();
			}
			else if (entity.ReferenceType == InteractionReferenceType.Comment && entity.ReferenceId.HasValue)
			{
				var existingReaction = await _uow.CommentReactionStore.FindAsync(x => x.UserId == entity.UserId && x.ReferenceId == entity.ReferenceId.Value);

				if (existingReaction == null)
				{
					var reaction = entity.ToNewEntity<ReactionDetail, CommentReaction>();
					reaction = await _uow.CommentReactionStore.CreateAsync(reaction);
					reactionDetail = reaction.ToDetail<CommentReaction, ReactionDetail>();
					reactionDetail.ReferenceType = InteractionReferenceType.Comment;
				}
				else
				{
					if (existingReaction.Type != entity.Type)
					{
						var reaction = entity.ToNewEntity<ReactionDetail, CommentReaction>();
						reaction = await _uow.CommentReactionStore.CreateAsync(reaction);
						reactionDetail = reaction.ToDetail<CommentReaction, ReactionDetail>();
					}
					else
					{
						reactionDetail = existingReaction.ToDetail<CommentReaction, ReactionDetail>();
					}
					reactionDetail.ReferenceType = InteractionReferenceType.Comment;

					await _uow.CommentReactionStore.DeleteAsync(existingReaction.Id);
				}
			}
			else if (entity.ReferenceType == InteractionReferenceType.Response && entity.ReferenceId.HasValue)
			{
				var reaction = entity.ToNewEntity<ReactionDetail, ResponseReaction>();
				reaction = await _uow.ResponseReactionStore.CreateAsync(reaction);
				reactionDetail = reaction.ToDetail<ResponseReaction, ReactionDetail>();
			}

			return reactionDetail;
        }

		/// <inheritdoc/>
		public async Task<ReactionDetail> UpdateAsync(ReactionDetail entity)
        {
			if(entity.ReferenceType == InteractionReferenceType.Contract && entity.ContractId.HasValue)
			{
				var reaction = await _uow.ContractReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.ContractReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Revision && entity.RevisionId.HasValue)
			{
				var reaction = await _uow.RevisionReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.RevisionReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Event && entity.EventId.HasValue)
			{
				var reaction = await _uow.EventReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.EventReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Menu && entity.MenuId.HasValue)
			{
				var reaction = await _uow.MenuReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.MenuReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Dish && entity.DishId.HasValue)
			{
				var reaction = await _uow.DishReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.DishReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Product && entity.ProductId.HasValue)
			{
				var reaction = await _uow.ProductReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.ProductReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Tool && entity.ToolId.HasValue)
			{
				var reaction = await _uow.ToolReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.ToolReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Promotion && entity.PromotionId.HasValue)
			{
				var reaction = await _uow.PromotionReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.PromotionReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.UserPublication && entity.UserPublicationId.HasValue)
			{
				var reaction = await _uow.UserPublicationReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.UserPublicationReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.CommunityPublication && entity.CommunityPublicationId.HasValue)
			{
				var reaction = await _uow.CommunityPublicationReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.CommunityPublicationReactionStore.UpdateAsync(reaction);
			}
			else if(entity.ReferenceType == InteractionReferenceType.Photo && entity.PhotoId.HasValue)
			{
				var reaction = await _uow.PhotoReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.PhotoReactionStore.UpdateAsync(reaction);
			}
			else if (entity.ReferenceType == InteractionReferenceType.Video && entity.VideoId.HasValue)
			{
				var reaction = await _uow.VideoReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.VideoReactionStore.UpdateAsync(reaction);
			}
			else if (entity.ReferenceType == InteractionReferenceType.Message && entity.ReferenceId.HasValue)
			{
				var reaction = await _uow.MessageReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.MessageReactionStore.UpdateAsync(reaction);
			}
			else if (entity.ReferenceType == InteractionReferenceType.Comment && entity.ReferenceId.HasValue)
			{
				var reaction = await _uow.CommentReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.CommentReactionStore.UpdateAsync(reaction);
			}
			else if (entity.ReferenceType == InteractionReferenceType.Response && entity.ReferenceId.HasValue)
			{
				var reaction = await _uow.ResponseReactionStore.FindAsync(x => x.Id == entity.Id);
				reaction.Type = entity.Type;
				await _uow.ResponseReactionStore.UpdateAsync(reaction);
			}

			return entity;
        }

        /// <inheritdoc/>
        public async Task<Guid> DeleteAsync(Guid id, InteractionReferenceType type)
        {
			if(type == InteractionReferenceType.Contract)
			{
				await _uow.ContractReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Revision)
			{
				await _uow.RevisionReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Event)
			{
				await _uow.EventReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Menu)
			{
				await _uow.MenuReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Dish)
			{
				await _uow.DishReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Product)
			{
				await _uow.ProductReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Tool)
			{
				await _uow.ToolReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				await _uow.PromotionReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				await _uow.UserPublicationReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				await _uow.CommunityPublicationReactionStore.DeleteAsync(id);
			}
			else if(type == InteractionReferenceType.Photo)
			{
				await _uow.PhotoReactionStore.DeleteAsync(id);
			}
			else if (type == InteractionReferenceType.Video)
			{
				await _uow.VideoReactionStore.DeleteAsync(id);
			}
			else if (type == InteractionReferenceType.Message)
			{
				await _uow.MessageReactionStore.DeleteAsync(id);
			}
			else if (type == InteractionReferenceType.Comment)
			{
				await _uow.CommentReactionStore.DeleteAsync(id);
			}
			else if (type == InteractionReferenceType.Response)
			{
				await _uow.ResponseReactionStore.DeleteAsync(id);
			}

			return id;
        }

        /// <inheritdoc/>
        public async Task<ReactionDetail> FindAsync(Guid id, InteractionReferenceType type)
        {
			ReactionDetail reactionDetail = null;
			
			if(type == InteractionReferenceType.Contract)
			{
				var reaction = await _uow.ContractReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<ContractReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var reaction = await _uow.RevisionReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<RevisionReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.Event)
			{
				var reaction = await _uow.EventReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<EventReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var reaction = await _uow.MenuReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<MenuReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var reaction = await _uow.DishReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<DishReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.Product)
			{
				var reaction = await _uow.ProductReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<ProductReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var reaction = await _uow.ToolReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<ToolReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var reaction = await _uow.PromotionReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<PromotionReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var reaction = await _uow.UserPublicationReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<UserPublicationReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var reaction = await _uow.CommunityPublicationReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<CommunityPublicationReaction, ReactionDetail>();
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var reaction = await _uow.PhotoReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<PhotoReaction, ReactionDetail>();
			}
			else if (type == InteractionReferenceType.Video)
			{
				var reaction = await _uow.VideoReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<VideoReaction, ReactionDetail>();
			}
			else if (type == InteractionReferenceType.Message)
			{
				var reaction = await _uow.MessageReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<MessageReaction, ReactionDetail>();
			}
			else if (type == InteractionReferenceType.Comment)
			{
				var reaction = await _uow.CommentReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<CommentReaction, ReactionDetail>();
			}
			else if (type == InteractionReferenceType.Response)
			{
				var reaction = await _uow.ResponseReactionStore.FindAsync(id);
				reactionDetail = reaction.ToNewEntity<ResponseReaction, ReactionDetail>();
			}

			return reactionDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ReactionItem> GetReactionListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, InteractionReferenceType type)
        {
            var rows = new List<ReactionItem>();
			int count = 0;
			
			if(type == InteractionReferenceType.Contract)
			{
				var request = _uow.ContractReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Revision)
			{
				var request = _uow.RevisionReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Event)
			{
				var request = _uow.EventReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Menu)
			{
				var request = _uow.MenuReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Dish)
			{
				var request = _uow.DishReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Product)
			{
				var request = _uow.ProductReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Tool)
			{
				var request = _uow.ToolReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Promotion)
			{
				var request = _uow.PromotionReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.UserPublication)
			{
				var request = _uow.UserPublicationReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.CommunityPublication)
			{
				var request = _uow.CommunityPublicationReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if(type == InteractionReferenceType.Photo)
			{
				var request = _uow.PhotoReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if (type == InteractionReferenceType.Video)
			{
				var request = _uow.VideoReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if (type == InteractionReferenceType.Message)
			{
				var request = _uow.MessageReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if (type == InteractionReferenceType.Comment)
			{
				var request = _uow.CommentReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}
			else if (type == InteractionReferenceType.Response)
			{
				var request = _uow.ResponseReactionStore.GetQuery("User");
				var reactions = (pageIndex == -1) ? request.ToList() : request.Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (var reaction in reactions)
				{
					rows.Add(new ReactionItem
					{
						Id = reaction.Id,
						UserName = AccountUtils.GetUserFullName(reaction.User),
						TypeName = EnumUtils.GetNameOfReactionType(reaction.Type)
					});
				}
				count = request.Count();
			}

			return new DefaultSearchResults<ReactionItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = count,
                Results = rows
            };
        }
    }
}
