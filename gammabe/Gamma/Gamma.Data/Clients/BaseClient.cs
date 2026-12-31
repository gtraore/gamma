using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Gamma.Data.Clients
{
    public static class BaseClient
    {
        private static readonly CultureInfo _cultureFrCa = new CultureInfo("fr-CA");
        private static HttpClient _httpClient;
        private static AuthenticationHeaderValue _authenticationHeader;
        private static Entities.Orange.AuthResult _orangeAuthResult;
        private static string _authUri;
        private static string _authToken;
        private static string _serviceUri;

        public static HttpClient GetOrangeClient(string authUri, string authToken, string serviceUri)
        {
            if (_httpClient == null)
            {
                _authUri = authUri;
                _authToken = authToken;
                _serviceUri = serviceUri;
                _httpClient = new HttpClient()
                {
                    BaseAddress = new Uri(_serviceUri),
                    Timeout = new TimeSpan(0, 2, 0),  //2 minutes
                };
            }

            _httpClient.DefaultRequestHeaders.Authorization = GetOrangeAccessToken();

            return _httpClient;
        }

        private static AuthenticationHeaderValue GetOrangeAccessToken()
        {
            if (_authenticationHeader == null)
            {
                var authClient = new HttpClient()
                {
                    BaseAddress = new Uri(_authUri),
                    Timeout = new TimeSpan(0, 2, 0),  //2 minutes
                };

                authClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", _authToken);

                var postData = new Dictionary<string, string>();
                postData.Add("grant_type", "client_credentials");

                var authResponse = authClient.PostAsync("token", new FormUrlEncodedContent(postData)).Result;
                var authResponseContent = authResponse.Content.ReadAsStringAsync().Result;
                _orangeAuthResult = JsonConvert.DeserializeObject<Entities.Orange.AuthResult>(authResponseContent);

                _authenticationHeader = new AuthenticationHeaderValue("Bearer", _orangeAuthResult.access_token);
            }

            return _authenticationHeader;
        }

        public static void RefreshOrangeToken()
        {
            try
            {
                var authClient = new HttpClient()
                {
                    BaseAddress = new Uri(_authUri),
                    Timeout = new TimeSpan(0, 2, 0),  //2 minutes
                };

                authClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", _authToken);

                var postData = new Dictionary<string, string>();
                postData.Add("grant_type", "client_credentials");

                var authResponse = authClient.PostAsync("token", new FormUrlEncodedContent(postData)).Result;
                var authResponseContent = authResponse.Content.ReadAsStringAsync().Result;

                _orangeAuthResult = JsonConvert.DeserializeObject<Entities.Orange.AuthResult>(authResponseContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            if (_orangeAuthResult != null)
            {
                _authenticationHeader = new AuthenticationHeaderValue("Bearer", _orangeAuthResult.access_token);
            }
            else
            {
                throw new Exception("Une erreur est survenue lors de l'obtention de L'authorisation de connexion");
            }
        }

        public static HttpRequestMessage Clone(this HttpRequestMessage req)
        {
            HttpRequestMessage clone = new HttpRequestMessage(req.Method, req.RequestUri);

            clone.Content = req.Content;
            clone.Version = req.Version;

            foreach (KeyValuePair<string, object> prop in req.Properties)
            {
                clone.Properties.Add(prop);
            }

            foreach (KeyValuePair<string, IEnumerable<string>> header in req.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return clone;
        }
    }
}
