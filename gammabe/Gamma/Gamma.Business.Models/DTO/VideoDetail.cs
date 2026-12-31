using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class VideoDetail
    {
        public VideoDetail()
        {
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ReferenceId { get; set; }
        public VideoReferenceType ReferenceType { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public VideoStatus Status { get; set; }
        public List<CommentItem> Comments { get; }
        public List<ReactionItem> Reactions { get; }
        public List<ShareItem> Shares { get; }
    }
}
