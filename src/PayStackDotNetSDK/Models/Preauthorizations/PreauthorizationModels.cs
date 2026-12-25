using System;
using PayStackDotNetSDK.Models.Splits;

namespace PayStackDotNetSDK.Models.Preauthorizations
{
    public class PreauthorizationRequest
    {
        public string email { get; set; }
        /// <summary>In cents</summary>
        public long amount { get; set; }
        /// <summary>Paystack only supports ZAR for now.</summary>
        public string currency { get; set; } = "ZAR";
        public string reference { get; set; }
        public string callback_url { get; set; }
        public Metadata metadata { get; set; }
        public string split_code { get; set; }
        public SplitRequest split { get; set; }
        public long? transaction_charge { get; set; }
        public string bearer { get; set; }
        /// <summary>What happens on the expiry date: capture or release. Paystack uses release if you leave it out.</summary>
        public string expire_action { get; set; }
        /// <summary>Paystack uses 5 days if you leave it out.</summary>
        public int? expire_after_days { get; set; }
    }

    public class ReserveRequest
    {
        public string email { get; set; }
        /// <summary>In cents</summary>
        public long amount { get; set; }
        public string authorization_code { get; set; }
        /// <summary>Paystack only supports ZAR for now.</summary>
        public string currency { get; set; } = "ZAR";
        public string reference { get; set; }
    }

    public class PreauthorizationListRequest
    {
        public int perPage { get; set; }
        public int page { get; set; }
        /// <summary>Customer id</summary>
        public long? customer { get; set; }
        /// <summary>authorized, captured, released, ongoing, failed or abandoned</summary>
        public string status { get; set; }
        public DateTime from { get; set; }
        public DateTime to { get; set; }
        public long? amount { get; set; }
    }

    public class Preauthorization
    {
        public long id { get; set; }
        public long? transaction_id { get; set; }
        public string domain { get; set; }
        public string status { get; set; }
        public string reference { get; set; }
        public long amount { get; set; }
        public string currency { get; set; }
        public long? fees { get; set; }
        /// <summary>Text or an object, depending on the call</summary>
        public object gateway_response { get; set; }
        public string channel { get; set; }
        public Metadata metadata { get; set; }
        public PaystackAuthorization authorization { get; set; }
        public PaystackCustomerInfo customer { get; set; }
        public long? merchant_id { get; set; }
        public string merchant_name { get; set; }
        public string expire_action { get; set; }
        public string split_code { get; set; }
        public DateTime? transaction_date { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? captured_at { get; set; }
        public DateTime? released_at { get; set; }
        public DateTime? expiry_date { get; set; }
    }
}
