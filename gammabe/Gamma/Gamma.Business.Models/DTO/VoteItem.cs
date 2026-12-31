using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.DTO
{
    public class VoteItem
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public VoteExpression Expression { get; set; }
        public DateTime LastUpdate { get; set; }
        public string UserName { get; set; }
        public string StatusName { get; set; }
    }
}
