using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.DTO
{
    public class VoteDetail
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public Guid UserId { get; set; }
        public Guid PersonId { get; set; }
        public Guid CitizenId { get; set; }
        public VoteExpression Expression { get; set; }
        public DateTime LastUpdate { get; set; }
        public VoteStatus Status { get; set; }
    }
}
