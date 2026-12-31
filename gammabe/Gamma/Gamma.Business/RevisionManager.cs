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
    public class RevisionManager : IRevisionManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(RevisionManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="RevisionManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public RevisionManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<RevisionDetail> CreateAsync(RevisionDetail entity)
        {
            var revision = entity.ToNewEntity<RevisionDetail, Revision>();
            revision = await _uow.RevisionStore.CreateAsync(revision);
            var revisionDetail = revision.ToDetail<Revision, RevisionDetail>();
			
            return revisionDetail;
        }

        /// <inheritdoc/>
        public async Task<RevisionDetail> UpdateAsync(RevisionDetail entity)
        {
            var revision = await _uow.RevisionStore.FindAsync(x => x.Id == entity.Id);

            revision.Content = entity.Content;
            revision.LastUpdate = entity.LastUpdate;
            revision.Status = entity.Status;

            await _uow.RevisionStore.UpdateAsync(revision);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Revision> DeleteAsync(Guid id)
        {
            var revision = await _uow.RevisionStore.FindAsync(x => x.Id == id);
            revision.Status = RevisionStatus.Deleted;
            revision = await _uow.RevisionStore.UpdateAsync(revision);
            return revision;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Revision, bool>> whereExpression)
        {
            return await _uow.RevisionStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<RevisionDetail> FindAsync(Guid id)
        {
            var revision = await _uow.RevisionStore.FindAsync(id);
            var revisionDetail = revision.ToNewEntity<Revision, RevisionDetail>();
	
	        var comments = await _uow.RevisionCommentStore.FindAllAsync(x => x.RevisionId == revision.Id);

            foreach (RevisionComment c in comments)
            {
                var commentItem = c.ToNewEntity<RevisionComment, CommentItem>();
                revisionDetail.Comments.Add(commentItem);
            }
	
	        var reactions = await _uow.RevisionReactionStore.FindAllAsync(x => x.RevisionId == revision.Id);

            foreach (RevisionReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<RevisionReaction, ReactionItem>();
                revisionDetail.Reactions.Add(reactionItem);
            }
	
	        var shares = await _uow.RevisionShareStore.FindAllAsync(x => x.RevisionId == revision.Id);

            foreach (RevisionShare s in shares)
            {
                var shareItem = s.ToNewEntity<RevisionShare, ShareItem>();
                revisionDetail.Shares.Add(shareItem);
            }

            return revisionDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<RevisionItem> GetRevisionListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredRevisionQuery(filters);
            var filteredRevisions = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<RevisionItem>();
            foreach (Revision revision in filteredRevisions)
            {
                rows.Add(new RevisionItem
                {
                    Id = revision.Id,
                    ContractId = revision.ContractId,
                    Content = revision.Content,
                    LastUpdate = revision.LastUpdate,
                    UserName = AccountUtils.GetUserFullName(revision.User),
                    ContractLevelName = revision.ContractLevel.Name,
                    NeedLevelName = revision.NeedLevel.Name,
                    NeedProcessName = revision.NeedProcess.Name,
                    StatusName = EnumUtils.GetNameOfRevisionStatus(revision.Status)
                });
            }

            return new DefaultSearchResults<RevisionItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Revision> GetFilteredRevisionQuery(Dictionary<string, string> filters)
        {
            IQueryable<Revision> revisionQuery = _uow.RevisionStore.GetQuery("User,ContractLevel,NeedLevel,NeedProcess");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "contractId":
                        revisionQuery = _uow.RevisionStore.FilterQuery(revisionQuery, x => x.ContractId == new Guid(filters[key]));
                        break;

                    case "userId":
                        revisionQuery = _uow.RevisionStore.FilterQuery(revisionQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "personId":
                        revisionQuery = _uow.RevisionStore.FilterQuery(revisionQuery, x => x.PersonId == new Guid(filters[key]));
                        break;

                    case "citizenId":
                        revisionQuery = _uow.RevisionStore.FilterQuery(revisionQuery, x => x.CitizenId == new Guid(filters[key]));
                        break;

                    case "contractLevelId":
                        revisionQuery = _uow.RevisionStore.FilterQuery(revisionQuery, x => x.ContractLevelId == new Guid(filters[key]));
                        break;

                    case "needLevelId":
                        revisionQuery = _uow.RevisionStore.FilterQuery(revisionQuery, x => x.NeedLevelId == new Guid(filters[key]));
                        break;

                    case "needProcessId":
                        revisionQuery = _uow.RevisionStore.FilterQuery(revisionQuery, x => x.NeedProcessId == new Guid(filters[key]));
                        break;

                    case "status":
                        revisionQuery = _uow.RevisionStore.FilterQuery(revisionQuery, x => x.Status == (RevisionStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return revisionQuery;

        }
    }
}
