using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class RevisionDetail
    {
        public RevisionDetail()
        {
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public Guid UserId { get; set; }
        public Guid PersonId { get; set; }
        public Guid CitizenId { get; set; }
        public Guid ContractLevelId { get; set; }
        public Guid NeedLevelId { get; set; }
        public Guid NeedProcessId { get; set; }
        public string Content { get; set; }
        public DateTime LastUpdate { get; set; }
        public RevisionStatus Status { get; set; }
        public List<CommentItem> Comments { get; }
        public List<ReactionItem> Reactions { get; }
        public List<ShareItem> Shares { get; }
    }
}
