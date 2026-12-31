using log4net;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;
using Gamma.Business.Contracts;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Clients
{
    public class OrangeAuthResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
    }

    public class OrangeAccessToken
    {
        public string Value { get; set; }
    }

    public class OrangeMoneyClient : IOrangeMoneyClient
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(OrangeMoneyClient));
        public string AuthUri { get; private set; }
        public string AuthToken { get; private set; }
        public OrangeAccessToken AccessToken { get; private set; }
        public string Currency { get; private set; }
        public string MerchantKey { get; private set; }
        public string WebPayUri { get; private set; }
        public string CancelUrl { get; private set; }
        public string NotifUrl { get; private set; }
        public string ReturnUrl { get; private set; }

        public OrangeMoneyClient(IConfigurationRoot configuration, OrangeAccessToken token)
        {
            AuthUri = configuration["Orange:AuthUri"];
            AuthToken = configuration["Orange:AuthToken"];
            AccessToken = token;
            Currency = configuration["Orange:Currency"];
            MerchantKey = configuration["Orange:MerchantKey"];
            WebPayUri = configuration["Orange:WebPayUri"];
            CancelUrl = configuration["Orange:CancelUrl"];
            NotifUrl = configuration["Orange:NotifUrl"];
            ReturnUrl = configuration["Orange:ReturnUrl"];
        }

        public void RefressAccessToken()
        {
            using var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(AuthUri);
            httpClient.Timeout = new TimeSpan(0, 2, 0);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", AuthToken);
            var postData = new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" }
            };

            var authResponse = httpClient.PostAsync("token", new FormUrlEncodedContent(postData)).Result;
            var authResponseContent = authResponse.Content.ReadAsStringAsync().Result;
            AccessToken.Value = JsonConvert.DeserializeObject<OrangeAuthResponse>(authResponseContent).AccessToken;
        }

        public async Task<OrangePaymentResponse> RequestPayment(decimal amount)
        {
            string orderId = "po_" + DateTime.UtcNow.ToString("yyyy-MM-dd-HH-mm-ss-fff", CultureInfo.InvariantCulture);
            using var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(WebPayUri);
            httpClient.Timeout = new TimeSpan(0, 2, 0);
            var properties = new JObject
            {
                { "merchant_key", MerchantKey },
                { "currency", Currency },
                { "order_id", orderId },
                { "amount", amount },
                { "notif_url", NotifUrl },
                { "cancel_url", CancelUrl },
                { "return_url", ReturnUrl },
                { "lang", "fr" },
                { "reference", "INSP" }
            };
            var stringContent = new StringContent(properties.ToString(), Encoding.UTF8, "application/json");

            RetryPolicy<HttpResponseMessage> httpRetryWithReauthorizationPolicy =
                Policy.HandleResult<HttpResponseMessage>(response => !response.IsSuccessStatusCode)
                    .Retry(1, onRetry: (response, retryCount) =>
                    {

                        if (response.Result.StatusCode != HttpStatusCode.OK)
                        {
                            RefressAccessToken();
                        }
                    });

            var response = httpRetryWithReauthorizationPolicy.Execute(() =>
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken.Value);
                return httpClient.PostAsync("webpayment", stringContent).Result;
            });

            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var dto = JsonConvert.DeserializeObject<OrangePaymentResponse>(responseContent);
            dto.OrderId = orderId;
            dto.Amount = amount;
            return dto;
        }

        public async Task<GetOrangePaymentStatusResponse> GetTransactionStatus(string orderId, string paymentToken, decimal amount)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                throw new ArgumentNullException("Order Id cannot be EMPTY");
            }

            using var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(WebPayUri);
            httpClient.Timeout = new TimeSpan(0, 2, 0);
            var properties = new JObject
            {
                { "order_id", orderId },
                { "amount", amount },
                { "pay_token", paymentToken }
            };
            var stringContent = new StringContent(properties.ToString(), Encoding.UTF8, "application/json");

            RetryPolicy<HttpResponseMessage> httpRetryWithReauthorizationPolicy =
                Policy.HandleResult<HttpResponseMessage>(response => !response.IsSuccessStatusCode)
                    .Retry(1, onRetry: (response, retryCount) =>
                    {
                        if (response.Result.StatusCode == HttpStatusCode.Unauthorized)
                        {
                            RefressAccessToken();
                        }
                    });

            var response = httpRetryWithReauthorizationPolicy.Execute(() =>
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken.Value);
                return httpClient.PostAsync("transactionstatus", stringContent).Result;
            });

            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return JsonConvert.DeserializeObject<GetOrangePaymentStatusResponse>(responseContent);
        }
    }
}
