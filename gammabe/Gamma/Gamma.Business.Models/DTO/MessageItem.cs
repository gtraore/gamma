using System;

namespace Gamma.Business.Models.DTO
{
    public class MessageItem
    {
        public Guid Id { get; set; }
        public Guid SenderUserId { get; set; }
        public Guid? GroupConversationId { get; set; }
        public Guid? PersonConversationId { get; set; }
        public Guid? CommunityConversationId { get; set; }
        public string Content { get; set; }
        public string SenderUserName { get; set; }
        public string StatusName { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
