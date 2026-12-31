using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.DTO
{
    public class CommunityItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string VisibilityName { get; set; }
        public string StatusName { get; set; }
        public bool IsCommunityAdministrator { get; set; }
}
}
