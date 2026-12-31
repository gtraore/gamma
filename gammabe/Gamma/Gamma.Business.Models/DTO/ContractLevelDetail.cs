using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class ContractLevelDetail
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Position { get; set; }
        public ContractLevelStatus Status { get; set; }
    }
}
