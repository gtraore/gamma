using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.Requests
{
    public class SendManyCommunicationsRequest
    {
        public List<Guid> UserIds { get; set; }
        public SendCommunicationMode Mode { get; set; }
        public Template NewEmailTemplate { get; set; }
        public Template NewSMSTemplate { get; set; }
        public bool SaveTemplate { get; set; }
    }
}

