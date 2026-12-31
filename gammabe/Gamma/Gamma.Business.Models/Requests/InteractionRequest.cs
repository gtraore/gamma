using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.Requests
{
    public class InteractionRequest
    {
        public Guid Id { get; set; }
        public InteractionReferenceType Type { get; set; }
    }
}
