using Newtonsoft.Json;

namespace Gamma.Business.Models.DTO
{
    public class OrangePaymentResponse
    {
        [JsonProperty("pay_token")]
        public string PaymentToken { get; set; }
        [JsonProperty("payment_url")]
        public string PaymentUrl { get; set; }
        [JsonProperty("notif_token")]
        public string NotificationToken { get; set; }
        [JsonProperty("order_id")]
        public string OrderId { get; set; }
        [JsonProperty("amount")]
        public decimal Amount { get; set; }
        public int Status { get; set; }
        public string Message { get; set; }
    }
}
