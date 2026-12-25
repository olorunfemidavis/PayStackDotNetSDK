using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PayStackDotNetSDK.Helpers;

namespace PayStackDotNetSDK.Models.Disputes
{
    public class DisputeListRequest
    {
        public DateTime from { get; set; }
        public DateTime to { get; set; }
        public int perPage { get; set; }
        public int page { get; set; }
        /// <summary>Transaction id</summary>
        public string transaction { get; set; }
        /// <summary>awaiting-merchant-feedback, awaiting-bank-feedback, pending or resolved</summary>
        public string status { get; set; }
    }

    public class DisputeEvidenceRequest
    {
        public string customer_email { get; set; }
        public string customer_name { get; set; }
        public string customer_phone { get; set; }
        /// <summary>What the customer paid for</summary>
        public string service_details { get; set; }
        public string delivery_address { get; set; }
        /// <summary>yyyy-MM-dd</summary>
        public string delivery_date { get; set; }
    }

    public class DisputeResolveRequest
    {
        /// <summary>merchant-accepted or declined</summary>
        public string resolution { get; set; }
        public string message { get; set; }
        /// <summary>In kobo</summary>
        public long refund_amount { get; set; }
        /// <summary>The fileName from GetUploadUrl, after you upload the file</summary>
        public string uploaded_filename { get; set; }
        /// <summary>Evidence id, for fraud claims</summary>
        public long? evidence { get; set; }
    }

    public class Dispute
    {
        public long id { get; set; }
        public long? integration { get; set; }
        public long? refund_amount { get; set; }
        public string currency { get; set; }
        public string status { get; set; }
        public string resolution { get; set; }
        public string domain { get; set; }
        /// <summary>Only the id is set when Paystack sends just that.</summary>
        [JsonConverter(typeof(IdOrObjectConverter))]
        public DisputeTransaction transaction { get; set; }
        public string transaction_reference { get; set; }
        public string merchant_transaction_reference { get; set; }
        public string category { get; set; }
        [JsonConverter(typeof(IdOrObjectConverter))]
        public PaystackCustomerInfo customer { get; set; }
        public string bin { get; set; }
        public string last4 { get; set; }
        /// <summary>An evidence id, an object or null</summary>
        public object evidence { get; set; }
        public object attachments { get; set; }
        public string note { get; set; }
        public List<DisputeHistory> history { get; set; }
        public List<DisputeMessage> messages { get; set; }
        public DateTime? dueAt { get; set; }
        public DateTime? resolvedAt { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }

    public class DisputeTransaction
    {
        public long id { get; set; }
        public string domain { get; set; }
        public string status { get; set; }
        public string reference { get; set; }
        public long? amount { get; set; }
        public string gateway_response { get; set; }
        public string channel { get; set; }
        public string currency { get; set; }
        public string ip_address { get; set; }
        public long? fees { get; set; }
        public Metadata metadata { get; set; }
        public DateTime? paid_at { get; set; }
        public DateTime? created_at { get; set; }
    }

    public class DisputeHistory
    {
        public string status { get; set; }
        public string by { get; set; }
        public DateTime? createdAt { get; set; }
    }

    public class DisputeMessage
    {
        public string sender { get; set; }
        public string body { get; set; }
        public DateTime? createdAt { get; set; }
    }

    public class DisputeEvidence : DisputeEvidenceRequest
    {
        public long id { get; set; }
        public long dispute { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }

    public class DisputeUploadUrl
    {
        /// <summary>PUT the file here</summary>
        public string signedUrl { get; set; }
        /// <summary>Use this as uploaded_filename afterwards</summary>
        public string fileName { get; set; }
    }
}
