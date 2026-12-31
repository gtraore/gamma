using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.Requests
{
    public class PublicationRequest
    {
        public Guid Id { get; set; }
        public PublicationType Type { get; set; }
    }
}
