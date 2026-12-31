using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models
{
    public class Payment
    {
        public Guid Id { get; set; }
        public string ProfilCode { get; set; }
        public string ServiceName { get; set; }
        public TransactionMode Mode { get; set; }
        public TransactionStatus Status { get; set; }
        public decimal Amount { get; set; }
        public string TransactionId { get; set; }
        public DateTime? TransactionTime { get; set; }

    }
}
