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
    public class ContractManager : IContractManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ContractManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ContractManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ContractManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ContractDetail> CreateAsync(ContractDetail entity)
        {
            var contract = entity.ToNewEntity<ContractDetail, Contract>();
            contract = await _uow.ContractStore.CreateAsync(contract);
            var contractDetail = contract.ToDetail<Contract, ContractDetail>();
			
            return contractDetail;
        }

        /// <inheritdoc/>
        public async Task<ContractDetail> UpdateAsync(ContractDetail entity)
        {
            var contract = await _uow.ContractStore.FindAsync(x => x.Id == entity.Id);

            contract.ContractLevelId = entity.ContractLevelId;
            contract.NeedLevelId = entity.NeedLevelId;
            contract.NeedProcessId = entity.NeedProcessId;
            contract.Content = entity.Content;
            contract.LastUpdate = entity.LastUpdate;
            contract.Status = entity.Status;

            await _uow.ContractStore.UpdateAsync(contract);
			
            return entity;
        }

        /// <inheritdoc/>
        public async Task<Contract> DeleteAsync(Guid id)
        {
            var contract = await _uow.ContractStore.FindAsync(x => x.Id == id);
            contract.Status = ContractStatus.Deleted;
            contract = await _uow.ContractStore.UpdateAsync(contract);
            return contract;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Contract, bool>> whereExpression)
        {
            return await _uow.ContractStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<ContractDetail> FindAsync(Guid id)
        {
            var contract = await _uow.ContractStore.FindAsync(id);
            var contractDetail = contract.ToNewEntity<Contract, ContractDetail>();

            var revisions = await _uow.RevisionStore.FindAllAsync(x => x.ContractId == contract.Id);

            foreach (Revision r in revisions)
            {
                var revisionItem = r.ToNewEntity<Revision, RevisionItem>();
                contractDetail.Revisions.Add(revisionItem);
            }
	
	        var votes = await _uow.VoteStore.FindAllAsync(x => x.ContractId == contract.Id);

            foreach (Vote v in votes)
            {
                var voteItem = v.ToNewEntity<Vote, VoteItem>();
                contractDetail.Votes.Add(voteItem);
            }
	
	        var comments = await _uow.ContractCommentStore.FindAllAsync(x => x.ContractId == contract.Id);

            foreach (ContractComment c in comments)
            {
                var commentItem = c.ToNewEntity<ContractComment, CommentItem>();
                contractDetail.Comments.Add(commentItem);
            }
	
	        var reactions = await _uow.ContractReactionStore.FindAllAsync(x => x.ContractId == contract.Id);

            foreach (ContractReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<ContractReaction, ReactionItem>();
                contractDetail.Reactions.Add(reactionItem);
            }
	
	        var shares = await _uow.ContractShareStore.FindAllAsync(x => x.ContractId == contract.Id);

            foreach (ContractShare s in shares)
            {
                var shareItem = s.ToNewEntity<ContractShare, ShareItem>();
                contractDetail.Shares.Add(shareItem);
            }

            return contractDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ContractItem> GetContractListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredContractQuery(filters);
            var filteredContracts = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<ContractItem>();
            foreach (Contract contract in filteredContracts)
            {
                rows.Add(new ContractItem
                {
                    Id = contract.Id,
                    Content = contract.Content,
                    LastUpdate = contract.LastUpdate,
                    UserName = AccountUtils.GetUserFullName(contract.User),
                    ContractLevelName = contract.ContractLevel.Name,
                    NeedLevelName = contract.NeedLevel.Name,
                    NeedProcessName = contract.NeedProcess.Name,
                    StatusName = EnumUtils.GetNameOfContractStatus(contract.Status)
                });
            }

            return new DefaultSearchResults<ContractItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Contract> GetFilteredContractQuery(Dictionary<string, string> filters)
        {
            IQueryable<Contract> contractQuery = _uow.ContractStore.GetQuery("User,ContractLevel,NeedLevel,NeedProcess");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "userId":
                        contractQuery = _uow.ContractStore.FilterQuery(contractQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "personId":
                        contractQuery = _uow.ContractStore.FilterQuery(contractQuery, x => x.PersonId == new Guid(filters[key]));
                        break;

                    case "citizenId":
                        contractQuery = _uow.ContractStore.FilterQuery(contractQuery, x => x.CitizenId == new Guid(filters[key]));
                        break;

                    case "contractLevelId":
                        contractQuery = _uow.ContractStore.FilterQuery(contractQuery, x => x.ContractLevelId == new Guid(filters[key]));
                        break;

                    case "needLevelId":
                        contractQuery = _uow.ContractStore.FilterQuery(contractQuery, x => x.NeedLevelId == new Guid(filters[key]));
                        break;

                    case "needProcessId":
                        contractQuery = _uow.ContractStore.FilterQuery(contractQuery, x => x.NeedProcessId == new Guid(filters[key]));
                        break;

                    case "status":
                        contractQuery = _uow.ContractStore.FilterQuery(contractQuery, x => x.Status == (ContractStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return contractQuery;

        }
    }
}
