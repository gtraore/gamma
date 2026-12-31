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
    public class ContractLevelManager : IContractLevelManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ContractLevelManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ContractLevelManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ContractLevelManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ContractLevelDetail> CreateAsync(ContractLevelDetail entity)
        {
            var contractLevel = entity.ToNewEntity<ContractLevelDetail, ContractLevel>();
            contractLevel = await _uow.ContractLevelStore.CreateAsync(contractLevel);
            var contractLevelDetail = contractLevel.ToDetail<ContractLevel, ContractLevelDetail>();
			
            return contractLevelDetail;
        }

        /// <inheritdoc/>
        public async Task<ContractLevelDetail> UpdateAsync(ContractLevelDetail entity)
        {
            var contractLevel = await _uow.ContractLevelStore.FindAsync(x => x.Id == entity.Id);

            contractLevel.Name = entity.Name;
            contractLevel.Position = entity.Position;
            contractLevel.Status = entity.Status;

            await _uow.ContractLevelStore.UpdateAsync(contractLevel);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<ContractLevel> DeleteAsync(Guid id)
        {
            var contractLevel = await _uow.ContractLevelStore.FindAsync(x => x.Id == id);
            contractLevel.Status = ContractLevelStatus.Deleted;
            contractLevel = await _uow.ContractLevelStore.UpdateAsync(contractLevel);
            return contractLevel;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<ContractLevel, bool>> whereExpression)
        {
            return await _uow.ContractLevelStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<ContractLevelDetail> FindAsync(Guid id)
        {
            var contractLevel = await _uow.ContractLevelStore.FindAsync(id);
            var contractLevelDetail = contractLevel.ToNewEntity<ContractLevel, ContractLevelDetail>();
            return contractLevelDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ContractLevelItem> GetContractLevelListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredContractLevelQuery(filters);
            var filteredContractLevels = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<ContractLevelItem>();
            foreach (ContractLevel contractLevel in filteredContractLevels)
            {
                rows.Add(new ContractLevelItem
                {
                    Id = contractLevel.Id,
                    Name = contractLevel.Name,
                    Position = contractLevel.Position,
                    StatusName = EnumUtils.GetNameOfContractLevelStatus(contractLevel.Status)
                });
            }

            return new DefaultSearchResults<ContractLevelItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<ContractLevel> GetFilteredContractLevelQuery(Dictionary<string, string> filters)
        {
            IQueryable<ContractLevel> contractLevelQuery = _uow.ContractLevelStore.GetQuery();

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "name":
                        contractLevelQuery = _uow.ContractLevelStore.FilterQuery(contractLevelQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "position":
                        contractLevelQuery = _uow.ContractLevelStore.FilterQuery(contractLevelQuery, x => x.Position == int.Parse(filters[key]));
                        break;
						
                    case "status":
                        contractLevelQuery = _uow.ContractLevelStore.FilterQuery(contractLevelQuery, x => x.Status == (ContractLevelStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return contractLevelQuery;

        }
    }
}
