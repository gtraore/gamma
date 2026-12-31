using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Gamma.Data.Contracts;
using Gamma.Data.Entities.Config;
using Gamma.Data.Entities.Orange;
using Gamma.Data.Helpers;

namespace Gamma.Data.Clients
{
    /// <inheritdoc/>
    public class OrangeSMSClient : IOrangeSMSClient
    {
        private string _authUri;
        private string _authToken;
        private string _serviceUri;
        private string _sender;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="OrangeSMSClient"/>.
        /// </summary>
        public OrangeSMSClient(SMSConfig config)
        {
            _authUri = config.AuthUrl;
            _authToken = config.AccessToken;
            _serviceUri = config.APIUrl;
            _sender = config.Sender.ToString();
        }

        /// <inheritdoc/>
        public async Task<SMSResult> SendSMS(string receiver, string message)
        {
            if (string.IsNullOrEmpty(receiver))
            {
                throw new Exception("L'identifiant de la demande doit être connu");
            }

            if (string.IsNullOrEmpty(message))
            {
                throw new Exception("L'identifiant de la demande doit être connu");
            }

            HttpResponseMessage response = null;

            var outboundSMSTextMessage = new JObject();
            outboundSMSTextMessage.Add("message", message);

            var outboundSMSMessageRequest = new JObject();
            outboundSMSMessageRequest.Add("address", "tel:" + receiver.Replace(" ", ""));
            outboundSMSMessageRequest.Add("senderAddress", "tel:+224" + _sender);
            outboundSMSMessageRequest.Add("outboundSMSTextMessage", outboundSMSTextMessage);

            var properties = new JObject();
            properties.Add("outboundSMSMessageRequest", outboundSMSMessageRequest);

            var content = new StringContent(properties.ToString(), Encoding.UTF8, "application/json");

            RetryHelper.RetryOnException(3, 500, () =>
            {
                response = BaseClient.GetOrangeClient(_authUri, _authToken, _serviceUri).PostAsync("outbound/tel%3A%2B224" + _sender + "/requests", content).Result;

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    BaseClient.RefreshOrangeToken();
                    throw new Exception("Une erreur d'authorisation est survenue");
                }
                else if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Une erreur de connexion est survenue");
                }
            });

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                var smsResult = JsonConvert.DeserializeObject<SMSResult>(responseContent);

                return smsResult;
            }
            else
            {
                throw new Exception("Une erreur de communication avec Orange est survenue lors de l'envoi de SMS (" + (response != null ? response.StatusCode.ToString() : "null") + ")");
            }
        }
    }
}

