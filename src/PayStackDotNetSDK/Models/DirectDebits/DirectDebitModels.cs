using System;

namespace PayStackDotNetSDK.Models.DirectDebits
{
    public class AuthorizationRequest
    {
        public string email { get; set; }
        /// <summary>direct_debit is the only channel Paystack supports for now.</summary>
        public string channel { get; set; } = "direct_debit";
        public string callback_url { get; set; }
        public DebitAccount account { get; set; }
        public DebitAddress address { get; set; }
    }

    public class DebitAccount
    {
        public string number { get; set; }
        public string bank_code { get; set; }
    }

    public class DebitAddress
    {
        public string street { get; set; }
        public string city { get; set; }
        public string state { get; set; }
    }

    public class AuthorizationLink
    {
        public string redirect_url { get; set; }
        public string access_code { get; set; }
        public string reference { get; set; }
    }

    public class DebitAuthorization
    {
        public string authorization_code { get; set; }
        public string channel { get; set; }
        public string bank { get; set; }
        public bool active { get; set; }
        public DebitCustomer customer { get; set; }
    }

    public class DebitCustomer
    {
        public string code { get; set; }
        public string email { get; set; }
    }

    public class MandateListRequest
    {
        public string cursor { get; set; }
        /// <summary>pending, active or revoked</summary>
        public string status { get; set; }
        public int per_page { get; set; }
    }

    public class Mandate
    {
        public long id { get; set; }
        public string status { get; set; }
        public long? mandate_id { get; set; }
        public long? authorization_id { get; set; }
        public string authorization_code { get; set; }
        public long? integration_id { get; set; }
        public string account_number { get; set; }
        public string bank_code { get; set; }
        public string bank_name { get; set; }
        public PaystackCustomerInfo customer { get; set; }
        public DateTime? authorized_at { get; set; }
    }
}
