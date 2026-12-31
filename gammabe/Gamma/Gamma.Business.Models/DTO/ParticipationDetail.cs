using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class ParticipationDetail
    {
        public Guid Id { get; set; }
        public Guid EventId { get; set; }
        public Guid UserId { get; set; }
        public Guid PersonId { get; set; }
        public Guid CitizenId { get; set; }
        public ParticipationStatus Status { get; set; }
    }
}
