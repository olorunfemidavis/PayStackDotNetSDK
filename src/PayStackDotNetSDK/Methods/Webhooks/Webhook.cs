using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Webhooks;

namespace PayStackDotNetSDK.Methods.Webhooks
{
    /// <summary>
    /// Manage where Paystack sends webhooks. To check a webhook you received, use PaystackWebhook in PayStackDotNetSDK.Helpers.
    /// </summary>
    public class PaystackWebhookEndpoint : PaystackApi, IWebhookEndpoints
    {
        private const string Url = "integration/webhooks/endpoints";

        public PaystackWebhookEndpoint(string secretKey) : base(secretKey) { }

        /// <summary>
        /// The events you can subscribe to, by category.
        /// </summary>
        public Task<PaystackResponse<Dictionary<string, List<WebhookEventType>>>> ListAvailableEvents() => Get<Dictionary<string, List<WebhookEventType>>>("integration/webhooks/events-catalog");

        public Task<PaystackResponse<List<WebhookEndpoint>>> ListEndpoints(WebhookEndpointListRequest request = null) => Get<List<WebhookEndpoint>>(Url, request);

        public Task<PaystackResponse<WebhookEndpoint>> FetchEndpoint(string code) => Get<WebhookEndpoint>($"{Url}/{Path(code)}");

        public Task<PaystackResponse<WebhookEndpoint>> CreateEndpoint(WebhookEndpointRequest request) => Post<WebhookEndpoint>(Url, request);

        public Task<PaystackResponse<WebhookEndpoint>> UpdateEndpoint(string code, WebhookEndpointRequest request) => Patch<WebhookEndpoint>($"{Url}/{Path(code)}", request);

        public Task<PaystackResponse<WebhookEndpoint>> DeleteEndpoint(string code) => Delete<WebhookEndpoint>($"{Url}/{Path(code)}");

        /// <summary>
        /// Send a signed test event to the endpoint.
        /// </summary>
        public Task<PaystackResponse<WebhookPing>> PingEndpoint(string code) => Post<WebhookPing>($"{Url}/{Path(code)}/ping");
    }

    /// <summary>
    /// Look at the webhooks Paystack sent you, and send them again.
    /// </summary>
    public class PaystackWebhookEvent : PaystackApi, IWebhookEvents
    {
        private const string Url = "integration/webhooks/events";

        public PaystackWebhookEvent(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<List<WebhookEvent>>> ListEvents(WebhookEventListRequest request = null) => Get<List<WebhookEvent>>(Url, request);

        /// <summary>
        /// Find an event by its id or by the transaction id. The transaction reference does not work here.
        /// </summary>
        public Task<PaystackResponse<WebhookEvent>> LookUpEvent(string id) => Get<WebhookEvent>($"{Url}/lookup", new { reference = id });

        public Task<PaystackResponse<WebhookEvent>> FetchEvent(string id) => Get<WebhookEvent>($"{Url}/{Path(id)}");

        /// <summary>
        /// Send up to 100 events again. Your server gets each one once for every time its id is sent.
        /// </summary>
        public Task<PaystackResponse<WebhookResend>> ResendEvents(IEnumerable<string> ids) => Post<WebhookResend>($"{Url}/resend", new { ids });

        /// <summary>
        /// Count the events that ResendMatchingEvents would send again.
        /// </summary>
        public Task<PaystackResponse<WebhookResend>> CountMatchingEvents(WebhookEventFilter filters) => Post<WebhookResend>($"{Url}/resend-matching?preview=true", new { filters });

        public Task<PaystackResponse<WebhookResend>> ResendMatchingEvents(WebhookEventFilter filters) => Post<WebhookResend>($"{Url}/resend-matching", new { filters });
    }
}
