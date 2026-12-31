using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class PublicationItem
    {
        public PublicationItem()
        {
            TopComments = new List<CommentItem>();
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? PersonId { get; set; }
        public Guid? CommunityId { get; set; }
        public string Content { get; set; }
        public string UserName { get; set; }
        public string VisibilityName { get; set; }
        public string StatusName { get; set; }
        public DateTime CreationTime { get; set; }
        public int TotalComments { get; set; }
        public int TotalReactions { get; set; }
        public int TotalShares { get; set; }
        public bool UserCommented { get; set; }
        public bool UserReacted { get; set; }
        public bool UserShared { get; set; }
        public ReactionType UserReactionType { get; set; }
        public bool IsSharedPublication { get; set; }
        public Guid? SharedUserId { get; set; }
        public Guid? SharedPersonId { get; set; }
        public string SharedUserName { get; set; }
        public string SharedContent { get; set; }
        public DateTime? SharedCreationTime { get; set; }
        public List<CommentItem> TopComments { get; }
    }
}
