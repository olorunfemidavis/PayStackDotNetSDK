using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace PayStackDotNetSDK.Helpers
{
    internal class BaseClient
    {
        /// <summary>Lets the offline tests replace the network.</summary>
        internal static Func<string, HttpClient> CreateClient = HttpConnection.CreateClient;

        internal static async Task<string> PostEntities(string urlLink, string content, string secretKey)
        {
            var httpClient = CreateClient(secretKey);
            HttpResponseMessage httpResponse = await httpClient.PostAsync(urlLink, new StringContent(content, Encoding.UTF8, Constants.ContentTypeHeaderJson));
            return await httpResponse.Content.ReadAsStringAsync();
        }
        internal static async Task<string> GetEntities(string urlLink, string secretKey)
        {
            var client = CreateClient(secretKey);
            var response = await client.GetAsync(urlLink);
            return await response.Content.ReadAsStringAsync();
        }
        internal static async Task<string> PutEntities(string urlLink, string content, string secretKey)
        {
            var client = CreateClient(secretKey);
            var response = await client.PutAsync(urlLink, new StringContent(content, Encoding.UTF8, Constants.ContentTypeHeaderJson));
            return await response.Content.ReadAsStringAsync();
        }
        internal static async Task<string> Send(HttpMethod method, string urlLink, string content, string secretKey)
        {
            var request = new HttpRequestMessage(method, urlLink);
            if (content != null) request.Content = new StringContent(content, Encoding.UTF8, Constants.ContentTypeHeaderJson);
            var response = await CreateClient(secretKey).SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
