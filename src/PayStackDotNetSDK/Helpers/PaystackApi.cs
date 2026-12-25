using System;
using System.Net.Http;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;

namespace PayStackDotNetSDK.Helpers
{
    /// <summary>
    /// Shared request code for the API classes.
    /// </summary>
    public abstract class PaystackApi
    {
        private readonly string _secretKey;

        private protected PaystackApi(string secretKey)
        {
            _secretKey = secretKey;
        }

        private protected Task<PaystackResponse<T>> Get<T>(string url, object query = null) => Send<T>(_secretKey, HttpMethod.Get, url, null, query);

        private protected Task<PaystackResponse<T>> Post<T>(string url, object body = null) => Send<T>(_secretKey, HttpMethod.Post, url, body);

        private protected Task<PaystackResponse<T>> Put<T>(string url, object body = null) => Send<T>(_secretKey, HttpMethod.Put, url, body);

        private protected Task<PaystackResponse<T>> Patch<T>(string url, object body) => Send<T>(_secretKey, new HttpMethod("PATCH"), url, body);

        private protected Task<PaystackResponse<T>> Delete<T>(string url, object body = null) => Send<T>(_secretKey, HttpMethod.Delete, url, body);

        internal static async Task<PaystackResponse<T>> Send<T>(string secretKey, HttpMethod method, string url, object body = null, object query = null)
        {
            var queryString = query == null ? "" : PaystackJson.Query(query);
            if (queryString != "") url += "?" + queryString;
            var content = await BaseClient.Send(method, url, body == null ? null : PaystackJson.Serialize(body), secretKey);
            return PaystackJson.Deserialize<PaystackResponse<T>>(content);
        }

        /// <summary>Makes a code or reference safe to put in a URL path.</summary>
        internal static string Path(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("A code, id or reference is required.");
            return Uri.EscapeDataString(value);
        }
    }
}
