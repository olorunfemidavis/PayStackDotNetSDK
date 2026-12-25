using System;

namespace PayStackDotNetSDK.Models.Transactions
{
    public class PartialDebitRequest
    {
        public string email { get; set; }
        /// <summary>The most to charge, in kobo</summary>
        public long amount { get; set; }
        public string authorization_code { get; set; }
        /// <summary>NGN or GHS</summary>
        public string currency { get; set; }
        /// <summary>The least to charge, in kobo</summary>
        public long? at_least { get; set; }
        public string reference { get; set; }
    }

    public class PartialDebit
    {
        public long id { get; set; }
        public string status { get; set; }
        public string reference { get; set; }
        public string domain { get; set; }
        /// <summary>What was charged</summary>
        public long amount { get; set; }
        public long? requested_amount { get; set; }
        public string currency { get; set; }
        public DateTime? transaction_date { get; set; }
        public string gateway_response { get; set; }
        public string channel { get; set; }
        public long? fees { get; set; }
        public PaystackAuthorization authorization { get; set; }
        public PaystackCustomerInfo customer { get; set; }
    }
}
