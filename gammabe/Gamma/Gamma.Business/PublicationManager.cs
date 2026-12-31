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
    public class PublicationManager : IPublicationManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(PublicationManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="PublicationManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public PublicationManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<PublicationDetail> CreateAsync(PublicationDetail entity)
        {
			PublicationDetail publicationDetail = null;
				
            if(entity.Type == PublicationType.Community && entity.CommunityId.HasValue)
            {
				var publication = entity.ToNewEntity<PublicationDetail, CommunityPublication>();
				publication = await _uow.CommunityPublicationStore.CreateAsync(publication);
				publicationDetail = publication.ToDetail<CommunityPublication, PublicationDetail>();
            }
            else if(entity.Type == PublicationType.Person && entity.PersonId.HasValue)
            {
				var publication = entity.ToNewEntity<PublicationDetail, UserPublication>();
				publication = await _uow.UserPublicationStore.CreateAsync(publication);
				publicationDetail = publication.ToDetail<UserPublication, PublicationDetail>();
            }
				
            return publicationDetail;
        }

        /// <inheritdoc/>
        public async Task<PublicationDetail> UpdateAsync(PublicationDetail entity)
        {
            if(entity.Type == PublicationType.Community && entity.CommunityId.HasValue)
            {
				var publication = await _uow.CommunityPublicationStore.FindAsync(x => x.Id == entity.Id);

				publication.Content = entity.Content;
				publication.Visibility = entity.Visibility;
				publication.Status = entity.Status;

				await _uow.CommunityPublicationStore.UpdateAsync(publication);
            }
            else if(entity.Type == PublicationType.Person && entity.PersonId.HasValue)
            {
				var publication = await _uow.UserPublicationStore.FindAsync(x => x.Id == entity.Id);

				publication.Content = entity.Content;
				publication.Status = entity.Status;

				await _uow.UserPublicationStore.UpdateAsync(publication);
            }

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Guid> DeleteAsync(Guid id, PublicationType type)
        {
            if(type == PublicationType.Community)
            {
				var publication = await _uow.CommunityPublicationStore.FindAsync(x => x.Id == id);
				publication.Status = PublicationStatus.Deleted;
				await _uow.CommunityPublicationStore.UpdateAsync(publication);
            }
            else if(type == PublicationType.Person)
            {
				var publication = await _uow.UserPublicationStore.FindAsync(x => x.Id == id);
				publication.Status = PublicationStatus.Deleted;
				await _uow.UserPublicationStore.UpdateAsync(publication);
            }
				
			return id;
        }

        /// <inheritdoc/>
        public async Task<PublicationDetail> FindAsync(Guid id, PublicationType type, Guid requestingUserId)
        {
			PublicationDetail publicationDetail = null;
			
            if(type == PublicationType.Community)
            {
				var publication = await _uow.CommunityPublicationStore.FindIncludeAsync<CommunityPublication>("User", x => x.Id == id, x => x);
				publicationDetail = publication.ToNewEntity<CommunityPublication, PublicationDetail>();
				publicationDetail.UserName = AccountUtils.GetUserFullName(publication.User);

				var comments = await _uow.CommunityPublicationCommentStore.FindAllIncludeAsync<CommunityPublicationComment>("User", x => x.CommunityPublicationId == publication.Id);
				IEnumerable<Guid> commentsUserIds = comments.Select(x => x.UserId);

				foreach (CommunityPublicationComment c in comments)
				{
					publicationDetail.Comments.Add(await GetCommentItem(c.Id, InteractionReferenceType.CommunityPublication, requestingUserId));
				}
		
				var reactions = await _uow.CommunityPublicationReactionStore.FindAllIncludeAsync<CommunityPublicationReaction>("User", x => x.CommunityPublicationId == publication.Id);
				IEnumerable<Guid> reactionsUserIds = reactions.Select(x => x.UserId);

				foreach (CommunityPublicationReaction r in reactions)
				{
					var reactionItem = r.ToNewEntity<CommunityPublicationReaction, ReactionItem>();
					reactionItem.UserName = AccountUtils.GetUserFullName(r.User);
					publicationDetail.Reactions.Add(reactionItem);
				}
		
				var shares = await _uow.CommunityPublicationShareStore.FindAllIncludeAsync<CommunityPublicationShare>("User", x => x.CommunityPublicationId == publication.Id);
				IEnumerable<Guid> sharesUserIds = shares.Select(x => x.UserId);

				foreach (CommunityPublicationShare s in shares)
				{
					var shareItem = s.ToNewEntity<CommunityPublicationShare, ShareItem>();
					shareItem.UserName = AccountUtils.GetUserFullName(s.User);
					publicationDetail.Shares.Add(shareItem);
				}

				publicationDetail.UserCommented = commentsUserIds.Contains(requestingUserId);
				publicationDetail.UserReacted = reactionsUserIds.Contains(requestingUserId);
				publicationDetail.UserShared = sharesUserIds.Contains(requestingUserId);

				if (publicationDetail.UserReacted)
				{
					var reaction = reactions.Where(x => x.UserId == requestingUserId).FirstOrDefault();
					if (reaction != default(CommunityPublicationReaction))
					{
						publicationDetail.UserReactionType = reaction.Type;
					}
				}

				if (publication.SharedPublicationId.HasValue)
				{
					var sharedPublication = await _uow.CommunityPublicationStore.FindIncludeAsync<CommunityPublication>("User", x => x.Id == publication.SharedPublicationId.Value, x => x);
					publicationDetail.IsSharedPublication = true;
					publicationDetail.SharedUserId = sharedPublication.UserId;
					publicationDetail.SharedUserName = AccountUtils.GetUserFullName(sharedPublication.User);
					publicationDetail.SharedContent = sharedPublication.Content;
					publicationDetail.SharedCreationTime = sharedPublication.CreationTime;
				}
			}
            else if(type == PublicationType.Person)
            {
				var publication = await _uow.UserPublicationStore.FindIncludeAsync<UserPublication>("User", x => x.Id == id, x => x);
				publicationDetail = publication.ToNewEntity<UserPublication, PublicationDetail>();
				publicationDetail.UserName = AccountUtils.GetUserFullName(publication.User);

				var comments = await _uow.UserPublicationCommentStore.FindAllIncludeAsync<UserPublicationComment>("User", x => x.UserPublicationId == publication.Id);
				IEnumerable<Guid> commentsUserIds = comments.Select(x => x.UserId);

				foreach (UserPublicationComment c in comments)
				{
					publicationDetail.Comments.Add(await GetCommentItem(c.Id, InteractionReferenceType.UserPublication, requestingUserId));
				}
		
				var reactions = await _uow.UserPublicationReactionStore.FindAllIncludeAsync<UserPublicationReaction>("User", x => x.UserPublicationId == publication.Id);
				IEnumerable<Guid> reactionsUserIds = reactions.Select(x => x.UserId);

				foreach (UserPublicationReaction r in reactions)
				{
					var reactionItem = r.ToNewEntity<UserPublicationReaction, ReactionItem>();
					reactionItem.UserName = AccountUtils.GetUserFullName(r.User);
					publicationDetail.Reactions.Add(reactionItem);
				}
		
				var shares = await _uow.UserPublicationShareStore.FindAllIncludeAsync<UserPublicationShare>("User", x => x.UserPublicationId == publication.Id);
				IEnumerable<Guid> sharesUserIds = shares.Select(x => x.UserId);

				foreach (UserPublicationShare s in shares)
				{
					var shareItem = s.ToNewEntity<UserPublicationShare, ShareItem>();
					shareItem.UserName = AccountUtils.GetUserFullName(s.User);
					publicationDetail.Shares.Add(shareItem);
				}

				publicationDetail.UserCommented = commentsUserIds.Contains(requestingUserId);
				publicationDetail.UserReacted = reactionsUserIds.Contains(requestingUserId);
				publicationDetail.UserShared = sharesUserIds.Contains(requestingUserId);

				if (publicationDetail.UserReacted) 
				{
					var reaction = reactions.Where(x => x.UserId == requestingUserId).FirstOrDefault();
					if (reaction != default(UserPublicationReaction))
					{
						publicationDetail.UserReactionType = reaction.Type;
					}
				}

				if (publication.SharedPublicationId.HasValue)
				{
					var sharedPublication = await _uow.UserPublicationStore.FindIncludeAsync<UserPublication>("User", x => x.Id == publication.SharedPublicationId.Value, x => x);
					publicationDetail.IsSharedPublication = true;
					publicationDetail.SharedUserId = sharedPublication.UserId;
					publicationDetail.SharedPersonId = sharedPublication.PersonId;
					publicationDetail.SharedUserName = AccountUtils.GetUserFullName(sharedPublication.User);
					publicationDetail.SharedContent = sharedPublication.Content;
					publicationDetail.SharedCreationTime = sharedPublication.CreationTime;
				}
			}

			if (publicationDetail != null)
			{
				publicationDetail.TotalReactions = publicationDetail.Reactions.Count();
				publicationDetail.TotalComments = publicationDetail.Comments.Count();
				publicationDetail.TotalShares = publicationDetail.Shares.Count();
			}

			return publicationDetail;
		}

		/// <inheritdoc/>
		public async Task<PublicationItem> GetPublicationItem(Guid id, PublicationType type, Guid requestingUserId)
		{
			PublicationItem publicationItem = null;

			if (type == PublicationType.Community)
			{
				var publication = await _uow.CommunityPublicationStore.FindIncludeAsync<CommunityPublication>("User", x => x.Id == id, x => x);

				publicationItem = new PublicationItem
				{
					Id = publication.Id,
					UserId = publication.UserId,
					CommunityId = publication.CommunityId,
					Content = publication.Content,
					UserName = AccountUtils.GetUserFullName(publication.User),
					VisibilityName = EnumUtils.GetNameOfPublicationVisibility(publication.Visibility),
					StatusName = EnumUtils.GetNameOfPublicationStatus(publication.Status),
					CreationTime = publication.CreationTime
				};

				var topComments = await _uow.CommunityPublicationCommentStore.FindAllIncludeAsync<CommunityPublicationComment>("User", x => x.CommunityPublicationId == publication.Id);
				var reactions = await _uow.CommunityPublicationReactionStore.FindAllAsync(x => x.CommunityPublicationId == publication.Id && x.UserId == requestingUserId);
				publicationItem.UserCommented = (await _uow.CommunityPublicationCommentStore.FindAllAsync(x => x.CommunityPublicationId == publication.Id && x.UserId == requestingUserId)).Count() > 0;
				publicationItem.UserReacted = reactions.Count() > 0;
				publicationItem.UserShared = (await _uow.CommunityPublicationShareStore.FindAllAsync(x => x.CommunityPublicationId == publication.Id && x.UserId == requestingUserId)).Count() > 0;

				foreach (CommunityPublicationComment c in topComments)
				{
					var commentItem = c.ToNewEntity<CommunityPublicationComment, CommentItem>();
					commentItem.UserId = c.UserId;
					commentItem.UserName = AccountUtils.GetUserFullName(c.User);
					publicationItem.TopComments.Add(commentItem);
				}

				if (publicationItem.UserReacted)
				{
					var reaction = reactions.Where(x => x.UserId == requestingUserId).FirstOrDefault();
					if (reaction != default(CommunityPublicationReaction))
					{
						publicationItem.UserReactionType = reaction.Type;
					}
				}

				publicationItem.TotalComments = _uow.CommunityPublicationCommentStore.FilterQuery(_uow.CommunityPublicationCommentStore.GetQuery(), x => x.CommunityPublicationId == publication.Id).Count();
				publicationItem.TotalReactions = _uow.CommunityPublicationReactionStore.FilterQuery(_uow.CommunityPublicationReactionStore.GetQuery(), x => x.CommunityPublicationId == publication.Id).Count();
				publicationItem.TotalShares = _uow.CommunityPublicationShareStore.FilterQuery(_uow.CommunityPublicationShareStore.GetQuery(), x => x.CommunityPublicationId == publication.Id).Count();

				if (publication.SharedPublicationId.HasValue)
				{
					var sharedPublication = await _uow.CommunityPublicationStore.FindIncludeAsync<CommunityPublication>("User", x => x.Id == publication.SharedPublicationId.Value, x => x);
					publicationItem.IsSharedPublication = true;
					publicationItem.SharedUserId = sharedPublication.UserId;
					publicationItem.SharedUserName = AccountUtils.GetUserFullName(sharedPublication.User);
					publicationItem.SharedContent = sharedPublication.Content;
					publicationItem.SharedCreationTime = sharedPublication.CreationTime;
				}
			}
			else if (type == PublicationType.Person)
			{
				var publication = await _uow.UserPublicationStore.FindIncludeAsync<UserPublication>("User", x => x.Id == id, x => x);

				publicationItem = new PublicationItem
				{
					Id = publication.Id,
					UserId = publication.UserId,
					PersonId = publication.PersonId,
					Content = publication.Content,
					UserName = AccountUtils.GetUserFullName(publication.User),
					VisibilityName = EnumUtils.GetNameOfPublicationVisibility(publication.Visibility),
					StatusName = EnumUtils.GetNameOfPublicationStatus(publication.Status),
					CreationTime = publication.CreationTime
				};

				var topComments = await _uow.UserPublicationCommentStore.FindAllIncludeAsync<UserPublicationComment>("User", x => x.UserPublicationId == publication.Id);
				var reactions = await _uow.UserPublicationReactionStore.FindAllAsync(x => x.UserPublicationId == publication.Id && x.UserId == requestingUserId);
				publicationItem.UserCommented = (await _uow.UserPublicationCommentStore.FindAllAsync(x => x.UserPublicationId == publication.Id && x.UserId == requestingUserId)).Count() > 0;
				publicationItem.UserReacted = reactions.Count() > 0;
				publicationItem.UserShared = (await _uow.UserPublicationShareStore.FindAllAsync(x => x.UserPublicationId == publication.Id && x.UserId == requestingUserId)).Count() > 0;

				foreach (UserPublicationComment c in topComments)
				{
					var commentItem = c.ToNewEntity<UserPublicationComment, CommentItem>();
					commentItem.UserId = c.UserId;
					commentItem.UserName = AccountUtils.GetUserFullName(c.User);
					publicationItem.TopComments.Add(commentItem);
				}

				if (publicationItem.UserReacted)
				{
					var reaction = reactions.Where(x => x.UserId == requestingUserId).FirstOrDefault();
					if (reaction != default(UserPublicationReaction))
					{
						publicationItem.UserReactionType = reaction.Type;
					}
				}

				publicationItem.TotalComments = _uow.UserPublicationCommentStore.FilterQuery(_uow.UserPublicationCommentStore.GetQuery(), x => x.UserPublicationId == publication.Id).Count();
				publicationItem.TotalReactions = _uow.UserPublicationReactionStore.FilterQuery(_uow.UserPublicationReactionStore.GetQuery(), x => x.UserPublicationId == publication.Id).Count();
				publicationItem.TotalShares = _uow.UserPublicationShareStore.FilterQuery(_uow.UserPublicationShareStore.GetQuery(), x => x.UserPublicationId == publication.Id).Count();

				if (publication.SharedPublicationId.HasValue)
				{
					var sharedPublication = await _uow.UserPublicationStore.FindIncludeAsync<UserPublication>("User", x => x.Id == publication.SharedPublicationId.Value, x => x);
					publicationItem.IsSharedPublication = true;
					publicationItem.SharedUserId = sharedPublication.UserId;
					publicationItem.SharedPersonId = sharedPublication.PersonId;
					publicationItem.SharedUserName = AccountUtils.GetUserFullName(sharedPublication.User);
					publicationItem.SharedContent = sharedPublication.Content;
					publicationItem.SharedCreationTime = sharedPublication.CreationTime;
				}
			}

			return publicationItem;
		}

		/// <inheritdoc/>
		public DefaultSearchResults<PublicationItem> GetPublicationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, PublicationType type, Guid requestingUserId)
        {
            var rows = new List<PublicationItem>();
			int count = 0;
			
            if(type == PublicationType.Community)
            {
				var request = _uow.CommunityPublicationStore.GetQuery();

				if (filters.ContainsKey("communityId"))
				{
					var communityIdGuid = new Guid(filters["communityId"]);
					request = _uow.CommunityPublicationStore.FilterQuery(request, x => x.CommunityId == communityIdGuid);
				}
				
				var publications = (pageIndex == -1) ? request.OrderByDescending(x => x.CreationTime).ToList() : request.OrderByDescending(x => x.CreationTime).Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (CommunityPublication publication in publications)
				{
					rows.Add(GetPublicationItem(publication.Id, PublicationType.Community, requestingUserId).Result);
				}
				count = request.Count();
            }
            else if(type == PublicationType.Person)
            {
				var request = _uow.UserPublicationStore.GetQuery();

				if (filters.ContainsKey("personId"))
				{
					var personIdGuid = new Guid(filters["personId"]);
					request = _uow.UserPublicationStore.FilterQuery(request, x => x.PersonId == personIdGuid);
				}

				var publications = (pageIndex == -1) ? request.OrderByDescending(x => x.CreationTime).ToList() : request.OrderByDescending(x => x.CreationTime).Skip(pageIndex * pageSize).Take(pageSize).ToList();

				foreach (UserPublication publication in publications)
				{
					rows.Add(GetPublicationItem(publication.Id, PublicationType.Person, requestingUserId).Result);
				}
				count = request.Count();
			}

			return new DefaultSearchResults<PublicationItem>
			{
				Page = pageIndex,
				CountPerPage = pageSize,
				TotalCount = count,
				Results = rows
			};
		}

		private async Task<CommentItem> GetCommentItem(Guid id, InteractionReferenceType type, Guid requestingUserId)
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
	}
}
