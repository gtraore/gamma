using Newtonsoft.Json;

namespace Gamma.Business.Models
{
    public class OrangePaymentNotification
    {
        public string Status { get; set; }
        [JsonProperty("txnid")]
        public string TransactionId { get; set; }
        [JsonProperty("notif_token")]
        public string NotificationToken { get; set; }
    }
}
