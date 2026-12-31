using System;

namespace Gamma.Business.Models.DTO
{
    public class RevisionItem
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public string Content { get; set; }
        public DateTime LastUpdate { get; set; }
        public string UserName { get; set; }
        public string ContractLevelName { get; set; }
        public string NeedLevelName { get; set; }
        public string NeedProcessName { get; set; }
        public string StatusName { get; set; }
    }
}
