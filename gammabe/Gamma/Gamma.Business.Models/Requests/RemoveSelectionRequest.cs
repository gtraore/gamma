using System;

namespace Gamma.Business.Models.Requests
{
    public class RemoveSelectionRequest
    {
        public Guid UserId { get; set; }
        public Guid ElementId { get; set; }
    }
}
