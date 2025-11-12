using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


namespace WorkerServiceAWS
{
    public class AmazonSPAPIAuthHelper
    {
        private static readonly HttpClient httpClient = new HttpClient();

        //Get Token keys from SP_API Config and create Refresh Token
        public static async Task<string> GetAccessTokenAsync()
        {
            var requestData = new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", AmazonSPAPIConfig.RefreshToken },
                { "client_id", AmazonSPAPIConfig.LWAClientId },
                { "client_secret", AmazonSPAPIConfig.LWAClientSecret }
            };

            var formContent = new FormUrlEncodedContent(requestData);

            var response = await httpClient.PostAsync("https://api.amazon.com/auth/o2/token", formContent);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to get access token: {responseContent}");
            }

            var tokenResponse = JsonConvert.DeserializeObject<JObject>(responseContent);
            return tokenResponse["access_token"]?.ToString();
        }

        //Get Token keys from database and create Refresh Token
        public static async Task<string> GetAccessTokenAsync(string clientId, string clientSecret, string refreshToken)
        {
            using var client = new HttpClient();

            var form = new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", refreshToken },
                { "client_id", clientId },
                { "client_secret", clientSecret }
            };

            var response = await client.PostAsync("https://api.amazon.com/auth/o2/token", new FormUrlEncodedContent(form));
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return null;

            var tokenObj = JsonConvert.DeserializeObject<JObject>(content);
            return tokenObj["access_token"]?.ToString();
        }
    }

}
