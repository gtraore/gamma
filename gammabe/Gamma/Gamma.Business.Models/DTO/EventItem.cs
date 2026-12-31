using System;

namespace Gamma.Business.Models.DTO
{
    public class EventItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Description { get; set; }
        public string UserName { get; set; }
        public string StatusName { get; set; }
    }
}
