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
    public class ParticipationManager : IParticipationManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ParticipationManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ParticipationManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ParticipationManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ParticipationDetail> CreateAsync(ParticipationDetail entity)
        {
            var participation = entity.ToNewEntity<ParticipationDetail, Participation>();
            participation = await _uow.ParticipationStore.CreateAsync(participation);
            var participationDetail = participation.ToDetail<Participation, ParticipationDetail>();
			
            return participationDetail;
        }

        /// <inheritdoc/>
        public async Task<ParticipationDetail> UpdateAsync(ParticipationDetail entity)
        {
            var participation = await _uow.ParticipationStore.FindAsync(x => x.Id == entity.Id);

            participation.Status = entity.Status;

            await _uow.ParticipationStore.UpdateAsync(participation);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Participation> DeleteAsync(Guid id)
        {
            var participation = await _uow.ParticipationStore.FindAsync(x => x.Id == id);
            participation.Status = ParticipationStatus.Deleted;
            participation = await _uow.ParticipationStore.UpdateAsync(participation);
            return participation;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Participation, bool>> whereExpression)
        {
            return await _uow.ParticipationStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<ParticipationDetail> FindAsync(Guid id)
        {
            var participation = await _uow.ParticipationStore.FindAsync(id);
            var participationDetail = participation.ToNewEntity<Participation, ParticipationDetail>();
            return participationDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ParticipationItem> GetParticipationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredParticipationQuery(filters);
            var filteredParticipations = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<ParticipationItem>();
            foreach (Participation participation in filteredParticipations)
            {
                rows.Add(new ParticipationItem
                {
                    Id = participation.Id,
                    EventName = participation.Event.Name,
                    UserName = AccountUtils.GetUserFullName(participation.User),
                    StatusName = EnumUtils.GetNameOfParticipationStatus(participation.Status)
                });
            }

            return new DefaultSearchResults<ParticipationItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Participation> GetFilteredParticipationQuery(Dictionary<string, string> filters)
        {
            IQueryable<Participation> participationQuery = _uow.ParticipationStore.GetQuery("Event,User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "eventId":
                        participationQuery = _uow.ParticipationStore.FilterQuery(participationQuery, x => x.EventId == new Guid(filters[key]));
                        break;

                    case "userId":
                        participationQuery = _uow.ParticipationStore.FilterQuery(participationQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "personId":
                        participationQuery = _uow.ParticipationStore.FilterQuery(participationQuery, x => x.PersonId == new Guid(filters[key]));
                        break;

                    case "citizenId":
                        participationQuery = _uow.ParticipationStore.FilterQuery(participationQuery, x => x.CitizenId == new Guid(filters[key]));
                        break;

                    case "status":
                        participationQuery = _uow.ParticipationStore.FilterQuery(participationQuery, x => x.Status == (ParticipationStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return participationQuery;

        }
    }
}
