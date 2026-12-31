using System;

namespace Gamma.Business.Models.DTO
{
    public class NeedProcessItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string NeedLevelName { get; set; }
        public string StatusName { get; set; }
    }
}
