using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class PublicationDetail
    {
        public PublicationDetail()
        {
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? PersonId { get; set; }
        public Guid? CommunityId { get; set; }
        public string Content { get; set; }
        public PublicationType Type { get; set; }
        public PublicationVisibility Visibility { get; set; }
        public PublicationStatus Status { get; set; }
        public DateTime CreationTime { get; set; }
        public string UserName { get; set; }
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
        public List<CommentItem> Comments { get; }
        public List<ReactionItem> Reactions { get; }
        public List<ShareItem> Shares { get; }
    }
}
