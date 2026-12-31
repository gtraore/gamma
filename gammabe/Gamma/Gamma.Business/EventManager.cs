using log4net;
using Gamma.Business.Models.DTO;
using Gamma.Business.Extensions;
using Gamma.Business.Helpers;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Contracts;
using Gamma.Data.Contracts;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class EventManager : IEventManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(EventManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="EventManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public EventManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<EventDetail> CreateAsync(EventDetail entity)
        {
            var evnt = entity.ToNewEntity<EventDetail, Event>();
            evnt = await _uow.EventStore.CreateAsync(evnt);
            var eventDetail = evnt.ToDetail<Event, EventDetail>();
			
            return eventDetail;
        }

        /// <inheritdoc/>
        public async Task<EventDetail> UpdateAsync(EventDetail entity)
        {
            var evnt = await _uow.EventStore.FindAsync(x => x.Id == entity.Id);

            evnt.Name = entity.Name;
            evnt.StartTime = entity.StartTime;
            evnt.EndTime = entity.EndTime;
            evnt.Description = entity.Description;
            evnt.Status = entity.Status;

            await _uow.EventStore.UpdateAsync(evnt);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Event> DeleteAsync(Guid id)
        {
            var evnt = await _uow.EventStore.FindAsync(x => x.Id == id);
            evnt.Status = EventStatus.Deleted;
            evnt = await _uow.EventStore.UpdateAsync(evnt);
            return evnt;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Event, bool>> whereExpression)
        {
            return await _uow.EventStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<EventDetail> FindAsync(Guid id)
        {
            var evnt = await _uow.EventStore.FindAsync(id);
            var eventDetail = evnt.ToNewEntity<Event, EventDetail>();
	
	        var participations = await _uow.ParticipationStore.FindAllAsync(x => x.EventId == evnt.Id);

            foreach (Participation p in participations)
            {
                var participationItem = p.ToNewEntity<Participation, ParticipationItem>();
                eventDetail.Participations.Add(participationItem);
            }
	
	        var comments = await _uow.EventCommentStore.FindAllAsync(x => x.EventId == evnt.Id);

            foreach (EventComment c in comments)
            {
                var commentItem = c.ToNewEntity<EventComment, CommentItem>();
                eventDetail.Comments.Add(commentItem);
            }
	
	        var reactions = await _uow.EventReactionStore.FindAllAsync(x => x.EventId == evnt.Id);

            foreach (EventReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<EventReaction, ReactionItem>();
                eventDetail.Reactions.Add(reactionItem);
            }
	
	        var shares = await _uow.EventShareStore.FindAllAsync(x => x.EventId == evnt.Id);

            foreach (EventShare s in shares)
            {
                var shareItem = s.ToNewEntity<EventShare, ShareItem>();
                eventDetail.Shares.Add(shareItem);
            }

            return eventDetail;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<EventItem> GetEventListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredEventQuery(filters);
            var filteredEvents = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<EventItem>();
            foreach (Event evnt in filteredEvents)
            {
                rows.Add(new EventItem
                {
                    Id = evnt.Id,
                    Name = evnt.Name,
                    StartTime = evnt.StartTime,
                    EndTime = evnt.EndTime,
                    Description = evnt.Description,
                    UserName = AccountUtils.GetUserFullName(evnt.User),
                    StatusName = EnumUtils.GetNameOfEventStatus(evnt.Status)
                });
            }

            return new DefaultSearchResults<EventItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Event> GetFilteredEventQuery(Dictionary<string, string> filters)
        {
            IQueryable<Event> eventQuery = _uow.EventStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "userId":
                        eventQuery = _uow.EventStore.FilterQuery(eventQuery, x => x.UserId == new Guid(filters[key]));
                        break;

                    case "personId":
                        eventQuery = _uow.EventStore.FilterQuery(eventQuery, x => x.PersonId == new Guid(filters[key]));
                        break;

                    case "citizenId":
                        eventQuery = _uow.EventStore.FilterQuery(eventQuery, x => x.CitizenId == new Guid(filters[key]));
                        break;

                    case "name":
                        eventQuery = _uow.EventStore.FilterQuery(eventQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "startTime":
                        eventQuery = _uow.EventStore.FilterQuery(eventQuery, x => x.StartTime == DateTime.Parse(filters[key]));
                        break;

                    case "endTime":
                        eventQuery = _uow.EventStore.FilterQuery(eventQuery, x => x.EndTime == DateTime.Parse(filters[key]));
                        break;

                    case "status":
                        eventQuery = _uow.EventStore.FilterQuery(eventQuery, x => x.Status == (EventStatus)int.Parse(filters[key]));
                        break;
                }
            }
            return eventQuery;

        }
    }
}
