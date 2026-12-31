using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class EventDetail
    {
        public EventDetail()
        {
            Participations = new List<ParticipationItem>();
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid PersonId { get; set; }
        public Guid CitizenId { get; set; }
        public string Name { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Description { get; set; }
        public EventStatus Status { get; set; }
        public List<ParticipationItem> Participations { get; }
        public List<CommentItem> Comments { get; }
        public List<ReactionItem> Reactions { get; }
        public List<ShareItem> Shares { get; }
    }
}
