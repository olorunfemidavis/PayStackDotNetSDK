using System.Collections.Generic;

namespace PayStackDotNetSDK.Models
{
    /// <summary>
    /// What Paystack returns for every call: whether it worked, a message, and the data.
    /// </summary>
    public class PaystackResponse<T>
    {
        public bool status { get; set; }
        public string message { get; set; }
        public T data { get; set; }
        /// <summary>Paging details, on list calls.</summary>
        public PaystackMeta meta { get; set; }
        /// <summary>Set by Paystack on some errors.</summary>
        public string code { get; set; }
        /// <summary>Set by Paystack on some errors.</summary>
        public string type { get; set; }
    }

    /// <summary>
    /// Paging details. Paystack fills either the page numbers or the next and previous cursors.
    /// </summary>
    public class PaystackMeta
    {
        public long? total { get; set; }
        public long? skipped { get; set; }
        public int? perPage { get; set; }
        public int? page { get; set; }
        public int? pageCount { get; set; }
        public string next { get; set; }
        public string previous { get; set; }
    }

    public class PaystackCustomerInfo
    {
        public long id { get; set; }
        public string customer_code { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string international_format_phone { get; set; }
        public string risk_action { get; set; }
        public Metadata metadata { get; set; }
    }

    public class PaystackAuthorization
    {
        public string authorization_code { get; set; }
        public string bin { get; set; }
        public string last4 { get; set; }
        public string exp_month { get; set; }
        public string exp_year { get; set; }
        public string channel { get; set; }
        public string card_type { get; set; }
        public string bank { get; set; }
        public string country_code { get; set; }
        public string brand { get; set; }
        public bool? reusable { get; set; }
        public string signature { get; set; }
        public string account_name { get; set; }
    }

    /// <summary>
    /// A link to a file that Paystack prepared, such as an export.
    /// </summary>
    public class PaystackExport
    {
        public string path { get; set; }
        public System.DateTime? expiresAt { get; set; }
    }
}
