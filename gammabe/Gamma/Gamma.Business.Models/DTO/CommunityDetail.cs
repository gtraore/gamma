using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class CommunityDetail
    {
        public CommunityDetail()
        {
            Administrators = new List<UserItem>();
            Users = new List<UserItem>();
            Publications = new List<PublicationItem>();
            Photos = new List<PhotoItem>();
            Videos = new List<VideoItem>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public CommunityVisibility Visibility { get; set; }
        public CommunityStatus Status { get; set; }
        public bool IsCommunityAdministrator { get; set; }
        public bool IsCommunityUser { get; set; }
        public bool IsInvitedUser { get; set; }
        public List<UserItem> Administrators { get; }
        public List<UserItem> Users { get; }
        public List<PublicationItem> Publications { get; }
        public List<PhotoItem> Photos { get; }
        public List<VideoItem> Videos { get; }
    }
}
