using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PayStackDotNetSDK.Helpers;

namespace PayStackDotNetSDK.Models.DedicatedAccounts
{
    public class DedicatedAccountRequest
    {
        /// <summary>Customer id or code</summary>
        public string customer { get; set; }
        /// <summary>Bank slug, such as wema-bank or titan-paystack. Use test-bank with a test key.</summary>
        public string preferred_bank { get; set; }
        public string subaccount { get; set; }
        public string split_code { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string phone { get; set; }
    }

    public class DedicatedAccountAssignRequest
    {
        public string email { get; set; }
        public string first_name { get; set; }
        public string middle_name { get; set; }
        public string last_name { get; set; }
        public string phone { get; set; }
        /// <summary>Bank slug, such as wema-bank or titan-paystack. Use test-bank with a test key.</summary>
        public string preferred_bank { get; set; }
        /// <summary>NG or GH</summary>
        public string country { get; set; }
        public string account_number { get; set; }
        public string bvn { get; set; }
        public string bank_code { get; set; }
        public string subaccount { get; set; }
        public string split_code { get; set; }
    }

    public class DedicatedAccountListRequest
    {
        public bool? active { get; set; }
        public string currency { get; set; }
        public string provider_slug { get; set; }
        public string bank_id { get; set; }
        public string customer { get; set; }
        public int perPage { get; set; }
        public int page { get; set; }
    }

    public class DedicatedAccountSplitRequest
    {
        /// <summary>Customer id or code</summary>
        public string customer { get; set; }
        public string preferred_bank { get; set; }
        public string subaccount { get; set; }
        public string split_code { get; set; }
    }

    public class DedicatedAccount
    {
        public long id { get; set; }
        public string account_name { get; set; }
        public string account_number { get; set; }
        public bool assigned { get; set; }
        public bool active { get; set; }
        public string currency { get; set; }
        public DedicatedAccountBank bank { get; set; }
        [JsonConverter(typeof(IdOrObjectConverter))]
        public PaystackCustomerInfo customer { get; set; }
        public DedicatedAccountAssignment assignment { get; set; }
        /// <summary>The split or subaccount set on this account. Paystack sends an object or a JSON string.</summary>
        public object split_config { get; set; }
        public Metadata metadata { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
    }

    public class DedicatedAccountBank
    {
        public long id { get; set; }
        public string name { get; set; }
        public string slug { get; set; }
    }

    public class DedicatedAccountAssignment
    {
        public long? integration { get; set; }
        public long? assignee_id { get; set; }
        public string assignee_type { get; set; }
        public bool? expired { get; set; }
        public string account_type { get; set; }
        public DateTime? assigned_at { get; set; }
        public DateTime? expired_at { get; set; }
    }

    public class DedicatedAccountProvider
    {
        public long id { get; set; }
        public long bank_id { get; set; }
        public string bank_name { get; set; }
        public string provider_slug { get; set; }
    }
}
