using System;

namespace Gamma.Business.Models.DTO
{
    public class ContractLevelItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Position { get; set; }
        public string StatusName { get; set; }
    }
}
