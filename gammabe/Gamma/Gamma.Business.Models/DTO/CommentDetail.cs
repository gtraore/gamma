using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class CommentDetail
    {
        public CommentDetail()
        {
            Reactions = new List<ReactionItem>();
            Responses = new List<ResponseItem>();
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
		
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
        public DateTime CreationTime { get; set; }

        public InteractionReferenceType Type { get; set; }
        public string Content { get; set; }
        public CommentStatus Status { get; set; }
        public int TotalReactions { get; set; }
        public int TotalResponses { get; set; }
        public bool UserReacted { get; set; }
        public bool UserResponded { get; set; }
        public ReactionType UserReactionType { get; set; }
        public List<ReactionItem> Reactions { get; }
        public List<ResponseItem> Responses { get; }
    }
}
