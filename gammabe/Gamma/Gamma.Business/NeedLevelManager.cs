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
    public class NeedLevelManager : INeedLevelManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(NeedLevelManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="NeedLevelManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public NeedLevelManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<NeedLevelDetail> CreateAsync(NeedLevelDetail entity)
        {
            var needLevel = entity.ToNewEntity<NeedLevelDetail, NeedLevel>();
            needLevel = await _uow.NeedLevelStore.CreateAsync(needLevel);
            var needLevelDetail = needLevel.ToDetail<NeedLevel, NeedLevelDetail>();
			
            return needLevelDetail;
        }

        /// <inheritdoc/>
        public async Task<NeedLevelDetail> UpdateAsync(NeedLevelDetail entity)
        {
            var needLevel = await _uow.NeedLevelStore.FindAsync(x => x.Id == entity.Id);

            needLevel.Name = entity.Name;
            needLevel.Position = entity.Position;
            needLevel.Status = entity.Status;

            await _uow.NeedLevelStore.UpdateAsync(needLevel);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<NeedLevel> DeleteAsync(Guid id)
        {
            var needLevel = await _uow.NeedLevelStore.FindAsync(x => x.Id == id);
            needLevel.Status = NeedLevelStatus.Deleted;
            needLevel = await _uow.NeedLevelStore.UpdateAsync(needLevel);
            return needLevel;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<NeedLevel, bool>> whereExpression)
        {
            return await _uow.NeedLevelStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<NeedLevelDetail> FindAsync(Guid id)
        {
            var needLevel = await _uow.NeedLevelStore.FindAsync(id);
            var needLevelDetail = needLevel.ToNewEntity<NeedLevel, NeedLevelDetail>();

	        var needProcesses = await _uow.NeedProcessStore.FindAllAsync(x => x.NeedLevelId == needLevel.Id);

            foreach (NeedProcess p in needProcesses)
            {
                var needProcessItem = p.ToNewEntity<NeedProcess, NeedProcessItem>();
                needLevelDetail.NeedProcesses.Add(needProcessItem);
            }

            return needLevelDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<NeedLevelItem> GetNeedLevelListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredNeedLevelQuery(filters);
            var filteredNeedLevels = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<NeedLevelItem>();
            foreach (NeedLevel needLevel in filteredNeedLevels)
            {
                rows.Add(new NeedLevelItem
                {
                    Id = needLevel.Id,
                    Name = needLevel.Name,
                    Position = needLevel.Position,
                    StatusName = EnumUtils.GetNameOfNeedLevelStatus(needLevel.Status)
                });
            }

            return new DefaultSearchResults<NeedLevelItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<NeedLevel> GetFilteredNeedLevelQuery(Dictionary<string, string> filters)
        {
            IQueryable<NeedLevel> needLevelQuery = _uow.NeedLevelStore.GetQuery();

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "name":
                        needLevelQuery = _uow.NeedLevelStore.FilterQuery(needLevelQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "position":
                        needLevelQuery = _uow.NeedLevelStore.FilterQuery(needLevelQuery, x => x.Position == int.Parse(filters[key]));
                        break;

                    case "status":
                        needLevelQuery = _uow.NeedLevelStore.FilterQuery(needLevelQuery, x => x.Status == (NeedLevelStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return needLevelQuery;

        }
    }
}
