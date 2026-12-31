using System;

namespace Gamma.Business.Models.DTO
{
    public class PaymentResponse
    {
        public string ClientSecret { get; set; }
        public string PaymentCode { get; set; }
    }
}
