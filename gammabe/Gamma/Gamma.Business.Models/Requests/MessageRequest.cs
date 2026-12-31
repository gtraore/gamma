using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.Requests
{
    public class MessageRequest
    {
        public Guid Id { get; set; }
        public MessageType Type { get; set; }
    }
}
