using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class NeedProcessDetail
    {
        public Guid Id { get; set; }
        public Guid NeedLevelId { get; set; }
        public string Name { get; set; }
        public NeedProcessStatus Status { get; set; }
    }
}
