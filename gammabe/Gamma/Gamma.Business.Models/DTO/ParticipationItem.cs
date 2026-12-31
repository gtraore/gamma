using System;

namespace Gamma.Business.Models.DTO
{
    public class ParticipationItem
    {
        public Guid Id { get; set; }
        public string EventName { get; set; }
        public string UserName { get; set; }
        public string StatusName { get; set; }
    }
}
