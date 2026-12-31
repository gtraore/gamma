using System;

namespace Gamma.Business.Models.DTO
{
    public class ConversationItem
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? GroupId { get; set; }
        public Guid? PersonUserId { get; set; }
        public Guid? PersonId { get; set; }
        public Guid? CommunityId { get; set; }
        public string LastSenderUserName { get; set; }
        public string LastContent { get; set; }
        public string ConversationTitle { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
