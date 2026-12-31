using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class MessageDetail
    {
        public Guid Id { get; set; }
        public Guid SenderUserId { get; set; }
        public Guid? GroupConversationId { get; set; }
        public Guid? PersonConversationId { get; set; }
        public Guid? CommunityConversationId { get; set; }
        public string Content { get; set; }
        public MessageType Type { get; set; }
        public MessageStatus Status { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
