using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.Requests
{
    public class CommunityInvitationRequest
    {
        public Guid CommunityId { get; set; }
        public List<Guid> UserIds { get; set; }
    }
}
