using Newtonsoft.Json;

namespace Gamma.Business.Models.DTO
{
    public class GetOrangePaymentStatusResponse
    {
        public string Status { get; set; }
        [JsonProperty("order_id")]
        public string OrderId { get; set; }
        [JsonProperty("txnid")]
        public string TransactionId { get; set; }
    }
}
