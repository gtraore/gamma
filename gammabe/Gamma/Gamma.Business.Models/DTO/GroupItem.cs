using System;

namespace Gamma.Business.Models.DTO
{
    public class GroupItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string StatusName { get; set; }
    }
}
