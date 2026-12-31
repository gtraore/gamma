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
    public class NeedProcessManager : INeedProcessManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(NeedProcessManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="NeedProcessManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public NeedProcessManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<NeedProcessDetail> CreateAsync(NeedProcessDetail entity)
        {
            var needProcess = entity.ToNewEntity<NeedProcessDetail, NeedProcess>();
            needProcess = await _uow.NeedProcessStore.CreateAsync(needProcess);
            var needProcessDetail = needProcess.ToDetail<NeedProcess, NeedProcessDetail>();
			
            return needProcessDetail;
        }

        /// <inheritdoc/>
        public async Task<NeedProcessDetail> UpdateAsync(NeedProcessDetail entity)
        {
            var needProcess = await _uow.NeedProcessStore.FindAsync(x => x.Id == entity.Id);

            needProcess.NeedLevelId = entity.NeedLevelId;
            needProcess.Name = entity.Name;
            needProcess.Status = entity.Status;

            await _uow.NeedProcessStore.UpdateAsync(needProcess);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<NeedProcess> DeleteAsync(Guid id)
        {
            var needProcess = await _uow.NeedProcessStore.FindAsync(x => x.Id == id);
            needProcess.Status = NeedProcessStatus.Deleted;
            needProcess = await _uow.NeedProcessStore.UpdateAsync(needProcess);
            return needProcess;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<NeedProcess, bool>> whereExpression)
        {
            return await _uow.NeedProcessStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<NeedProcessDetail> FindAsync(Guid id)
        {
            var needProcess = await _uow.NeedProcessStore.FindAsync(id);
            var needProcessDetail = needProcess.ToNewEntity<NeedProcess, NeedProcessDetail>();
            return needProcessDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<NeedProcessItem> GetNeedProcessListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredNeedProcessQuery(filters);
            var filteredNeedProcesss = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<NeedProcessItem>();
            foreach (NeedProcess needProcess in filteredNeedProcesss)
            {
                rows.Add(new NeedProcessItem
                {
                    Id = needProcess.Id,
                    Name = needProcess.Name,
                    NeedLevelName = needProcess.NeedLevel.Name,
                    StatusName = EnumUtils.GetNameOfNeedProcessStatus(needProcess.Status)
                });
            }

            return new DefaultSearchResults<NeedProcessItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<NeedProcess> GetFilteredNeedProcessQuery(Dictionary<string, string> filters)
        {
            IQueryable<NeedProcess> needProcessQuery = _uow.NeedProcessStore.GetQuery("NeedLevel");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "name":
                        needProcessQuery = _uow.NeedProcessStore.FilterQuery(needProcessQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "needLevelId":
                        needProcessQuery = _uow.NeedProcessStore.FilterQuery(needProcessQuery, x => x.NeedLevelId == new Guid(filters[key]));
                        break;

                    case "status":
                        needProcessQuery = _uow.NeedProcessStore.FilterQuery(needProcessQuery, x => x.Status == (NeedProcessStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return needProcessQuery;

        }
    }
}
