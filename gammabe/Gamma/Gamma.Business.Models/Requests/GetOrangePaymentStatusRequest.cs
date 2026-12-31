namespace Gamma.Business.Models.Requests
{
    public class GetOrangePaymentStatusRequest
    {
        public string OrderId { get; set; }
        public string PaymentToken { get; set; }
        public decimal Amount { get; set; }
    }
}
