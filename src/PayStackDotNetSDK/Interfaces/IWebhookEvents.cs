using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Webhooks;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IWebhookEvents
    {
        Task<PaystackResponse<List<WebhookEvent>>> ListEvents(WebhookEventListRequest request = null);

        Task<PaystackResponse<WebhookEvent>> LookUpEvent(string id);

        Task<PaystackResponse<WebhookEvent>> FetchEvent(string id);

        Task<PaystackResponse<WebhookResend>> ResendEvents(IEnumerable<string> ids);

        Task<PaystackResponse<WebhookResend>> CountMatchingEvents(WebhookEventFilter filters);

        Task<PaystackResponse<WebhookResend>> ResendMatchingEvents(WebhookEventFilter filters);
    }
}
