using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class GroupDetail
    {
        public GroupDetail()
        {
            UserIds = new List<Guid>();
            Users = new List<UserItem>();
            Photos = new List<PhotoItem>();
            Videos = new List<VideoItem>();
        }

        public Guid Id { get; set; }
        public Guid ConversationId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public GroupStatus Status { get; set; }
        public List<Guid> UserIds { get; }
        public List<UserItem> Users { get; }
        public List<PhotoItem> Photos { get; }
        public List<VideoItem> Videos { get; }
    }
}
