using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.DTO
{
    public class CommentItem
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; }
        public int TotalReactions { get; set; }
        public int TotalResponses { get; set; }
        public bool UserReacted { get; set; }
        public bool UserResponded { get; set; }
        public ReactionType UserReactionType { get; set; }
        public string UserName { get; set; }
        public string StatusName { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
