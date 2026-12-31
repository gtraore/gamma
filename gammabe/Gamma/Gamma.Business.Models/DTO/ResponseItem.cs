using System;

namespace Gamma.Business.Models.DTO
{
    public class ResponseItem
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
        public string UserName { get; set; }
        public string StatusName { get; set; }
    }
}
