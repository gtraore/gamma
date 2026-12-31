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
    public class VoteManager : IVoteManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(VoteManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="VoteManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public VoteManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<VoteDetail> CreateAsync(VoteDetail entity)
        {
            var vote = entity.ToNewEntity<VoteDetail, Vote>();
            vote = await _uow.VoteStore.CreateAsync(vote);
            var voteDetail = vote.ToDetail<Vote, VoteDetail>();
			
            return voteDetail;
        }

        /// <inheritdoc/>
        public async Task<VoteDetail> UpdateAsync(VoteDetail entity)
        {
            var vote = await _uow.VoteStore.FindAsync(x => x.Id == entity.Id);

            vote.Expression = entity.Expression;
            vote.LastUpdate = entity.LastUpdate;
            vote.Status = entity.Status;

            await _uow.VoteStore.UpdateAsync(vote);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Vote> DeleteAsync(Guid id)
        {
            var vote = await _uow.VoteStore.FindAsync(x => x.Id == id);
            vote.Status = VoteStatus.Deleted;
            vote = await _uow.VoteStore.UpdateAsync(vote);
            return vote;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Vote, bool>> whereExpression)
        {
            return await _uow.VoteStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<VoteDetail> FindAsync(Guid id)
        {
            var vote = await _uow.VoteStore.FindAsync(id);
            var voteDetail = vote.ToNewEntity<Vote, VoteDetail>();

            return voteDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<VoteItem> GetVoteListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredVoteQuery(filters);
            var filteredVotes = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<VoteItem>();
            foreach (Vote vote in filteredVotes)
            {
                rows.Add(new VoteItem
                {
                    Id = vote.Id,
                    ContractId = vote.ContractId,
                    Expression = vote.Expression,
                    LastUpdate = vote.LastUpdate,
                    UserName = AccountUtils.GetUserFullName(vote.User),
                    StatusName = EnumUtils.GetNameOfVoteStatus(vote.Status)
                });
            }

            return new DefaultSearchResults<VoteItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Vote> GetFilteredVoteQuery(Dictionary<string, string> filters)
        {
            IQueryable<Vote> voteQuery = _uow.VoteStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "contractId":
                        voteQuery = _uow.VoteStore.FilterQuery(voteQuery, x => x.ContractId == new Guid(filters[key]));
                        break;

                    case "userId":
                        voteQuery = _uow.VoteStore.FilterQuery(voteQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "personId":
                        voteQuery = _uow.VoteStore.FilterQuery(voteQuery, x => x.PersonId == new Guid(filters[key]));
                        break;

                    case "citizenId":
                        voteQuery = _uow.VoteStore.FilterQuery(voteQuery, x => x.CitizenId == new Guid(filters[key]));
                        break;

                    case "expression":
                        voteQuery = _uow.VoteStore.FilterQuery(voteQuery, x => x.Expression == (VoteExpression)int.Parse(filters[key]));
                        break;

                    case "status":
                        voteQuery = _uow.VoteStore.FilterQuery(voteQuery, x => x.Status == (VoteStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return voteQuery;

        }
    }
}
