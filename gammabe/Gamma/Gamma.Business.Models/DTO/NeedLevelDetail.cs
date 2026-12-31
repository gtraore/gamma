using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class NeedLevelDetail
    {
        public NeedLevelDetail()
        {
            NeedProcesses = new List<NeedProcessItem>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Position { get; set; }
        public NeedLevelStatus Status { get; set; }
        public List<NeedProcessItem> NeedProcesses { get; }
    }
}
