using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class ResponseDetail
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
		
        public Guid? PersonId { get; set; }
        public Guid? CitizenId { get; set; }
		
        public Guid? ContractCommentId { get; set; }
        public Guid? RevisionCommentId { get; set; }
        public Guid? EventCommentId { get; set; }
        public Guid? MenuCommentId { get; set; }
        public Guid? DishCommentId { get; set; }
        public Guid? ProductCommentId { get; set; }
        public Guid? ToolCommentId { get; set; }
        public Guid? PromotionCommentId { get; set; }
        public Guid? UserPublicationCommentId { get; set; }
        public Guid? CommunityPublicationCommentId { get; set; }
        public Guid? PhotoCommentId { get; set; }
        public Guid? VideoCommentId { get; set; }

		public InteractionReferenceType Type { get; set; }
        public string Content { get; set; }
        public ResponseStatus Status { get; set; }
    }
}
