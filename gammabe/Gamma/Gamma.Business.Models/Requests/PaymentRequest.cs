using System;
using System.ComponentModel.DataAnnotations;

namespace Gamma.Business.Models.Requests
{
    public class PaymentRequest
    {
        public Guid UserId { get; set; }
        public Guid ItemId { get; set; }
        public int NumberItems { get; set; } = 1;
        [Required]
        public decimal Amount { get; set; }
    }
}
