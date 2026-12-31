using System;

namespace Gamma.Business.Models.Requests
{
    public class AddSelectionRequest
    {
        public Guid UserId { get; set; }
        public Guid ElementId { get; set; }
        public string Instruction { get; set; }
    }
}
