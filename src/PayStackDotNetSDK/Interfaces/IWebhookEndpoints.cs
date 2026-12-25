using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Webhooks;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IWebhookEndpoints
    {
        Task<PaystackResponse<Dictionary<string, List<WebhookEventType>>>> ListAvailableEvents();

        Task<PaystackResponse<List<WebhookEndpoint>>> ListEndpoints(WebhookEndpointListRequest request = null);

        Task<PaystackResponse<WebhookEndpoint>> FetchEndpoint(string code);

        Task<PaystackResponse<WebhookEndpoint>> CreateEndpoint(WebhookEndpointRequest request);

        Task<PaystackResponse<WebhookEndpoint>> UpdateEndpoint(string code, WebhookEndpointRequest request);

        Task<PaystackResponse<WebhookEndpoint>> DeleteEndpoint(string code);

        Task<PaystackResponse<WebhookPing>> PingEndpoint(string code);
    }
}
