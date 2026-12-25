using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PayStackDotNetSDK.Helpers;

namespace PayStackDotNetSDK.Models.Webhooks
{
    public class WebhookEndpointRequest
    {
        public string name { get; set; }
        /// <summary>A public https URL</summary>
        public string url { get; set; }
        /// <summary>Event names, or only "*" for all of them. On an update this replaces the current list.</summary>
        public List<string> events { get; set; }
        /// <summary>Only used on an update</summary>
        public bool? enabled { get; set; }
    }

    /// <summary>
    /// Pages by cursor: pass meta.next or meta.previous from the last response, not both.
    /// </summary>
    public class WebhookEndpointListRequest
    {
        public int limit { get; set; }
        public string next { get; set; }
        public string previous { get; set; }
    }

    public class WebhookEndpoint
    {
        public string webhook_url_code { get; set; }
        public string name { get; set; }
        public string webhook_url { get; set; }
        public bool enabled { get; set; }
        /// <summary>Not set when listing endpoints</summary>
        [JsonConverter(typeof(EventNamesConverter))]
        public List<string> events { get; set; }
        public int event_count { get; set; }
    }

    public class WebhookEventType
    {
        public string event_name { get; set; }
        public string description { get; set; }
    }

    public class WebhookPing
    {
        /// <summary>True when your URL answered with a 2xx status</summary>
        public bool ok { get; set; }
        public int? http_status { get; set; }
        public int? latency_ms { get; set; }
    }

    public class WebhookEventFilter
    {
        public string category { get; set; }
        public string event_type { get; set; }
        /// <summary>Delivered, Pending or Failed</summary>
        public string status { get; set; }
        /// <summary>The id of the transaction or other record the event is about</summary>
        public string category_row_id { get; set; }
        public DateTime? from { get; set; }
        public DateTime? to { get; set; }
    }

    public class WebhookEventListRequest : WebhookEventFilter
    {
        public string webhook_url_code { get; set; }
        public int limit { get; set; }
        public string next { get; set; }
        public string previous { get; set; }
    }

    public class WebhookEvent
    {
        [JsonProperty("_id")]
        public string id { get; set; }
        public string domain { get; set; }
        public string category { get; set; }
        public string category_row_id { get; set; }
        public string event_name { get; set; }
        public string status { get; set; }
        public string status_detail { get; set; }
        public int? response_code { get; set; }
        public int? trial_count { get; set; }
        public string webhook_url { get; set; }
        public string webhook_url_code { get; set; }
        /// <summary>What Paystack sent. Not set when listing events.</summary>
        public object event_payload { get; set; }
        /// <summary>What your server answered. Not set when listing events.</summary>
        public object merchant_response_body { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }

    public class WebhookResend
    {
        public int count { get; set; }
        public int failed { get; set; }
        public List<string> failed_ids { get; set; }
    }
}
