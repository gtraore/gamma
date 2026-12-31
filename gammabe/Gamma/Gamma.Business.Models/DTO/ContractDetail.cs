using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class ContractDetail
    {
        public ContractDetail()
        {
            Revisions = new List<RevisionItem>();
            Votes = new List<VoteItem>();
            Comments = new List<CommentItem>();
            Reactions = new List<ReactionItem>();
            Shares = new List<ShareItem>();
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid PersonId { get; set; }
        public Guid CitizenId { get; set; }
        public Guid ContractLevelId { get; set; }
        public Guid NeedLevelId { get; set; }
        public Guid NeedProcessId { get; set; }
        public string Content { get; set; }
        public DateTime LastUpdate { get; set; }
        public ContractStatus Status { get; set; }
        public List<RevisionItem> Revisions { get; }
        public List<VoteItem> Votes { get; }
        public List<CommentItem> Comments { get; }
        public List<ReactionItem> Reactions { get; }
        public List<ShareItem> Shares { get; }
    }
}
