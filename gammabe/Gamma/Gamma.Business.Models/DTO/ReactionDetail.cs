using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class ReactionDetail
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public InteractionReferenceType ReferenceType { get; set; }
        public ReactionType Type { get; set; }

        public Guid? PersonId { get; set; }
        public Guid? CitizenId { get; set; }
		
        public Guid? ContractId { get; set; }
        public Guid? RevisionId { get; set; }
        public Guid? EventId { get; set; }
        public Guid? MenuId { get; set; }
        public Guid? DishId { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? ToolId { get; set; }
        public Guid? PromotionId { get; set; }
        public Guid? UserPublicationId { get; set; }
        public Guid? CommunityPublicationId { get; set; }
        public Guid? PhotoId { get; set; }
        public Guid? VideoId { get; set; }
        public Guid? ReferenceId { get; set; }
        public ReactionReferenceType? ReactionReferenceType { get; set; }
    }
}
