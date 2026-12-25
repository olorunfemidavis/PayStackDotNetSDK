using System;
using System.Collections.Generic;

namespace PayStackDotNetSDK.Models.Splits
{
    /// <summary>
    /// A transaction split. Create one with PaystackSplit, or pass one in TransactionRequestModel.split for a single payment.
    /// </summary>
    public class SplitRequest
    {
        public string name { get; set; }
        /// <summary>percentage or flat</summary>
        public string type { get; set; }
        public string currency { get; set; }
        public List<SplitShare> subaccounts { get; set; }
        /// <summary>Who pays the Paystack fee: subaccount, account, all-proportional or all</summary>
        public string bearer_type { get; set; }
        /// <summary>Needed only when bearer_type is subaccount</summary>
        public string bearer_subaccount { get; set; }
    }

    public class SplitShare
    {
        /// <summary>Subaccount code, such as ACCT_xxx</summary>
        public string subaccount { get; set; }
        /// <summary>A percentage, or an amount in kobo, depending on the split type</summary>
        public decimal share { get; set; }
    }

    public class SplitUpdateRequest
    {
        public string name { get; set; }
        public bool? active { get; set; }
        public string bearer_type { get; set; }
        public string bearer_subaccount { get; set; }
    }

    public class SplitListRequest
    {
        public string name { get; set; }
        public bool? active { get; set; }
        public string sort_by { get; set; }
        public int perPage { get; set; }
        public int page { get; set; }
        public DateTime from { get; set; }
        public DateTime to { get; set; }
    }

    public class Split
    {
        public long id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string currency { get; set; }
        public long integration { get; set; }
        public string domain { get; set; }
        public string split_code { get; set; }
        public bool active { get; set; }
        public string bearer_type { get; set; }
        public string bearer_subaccount { get; set; }
        public bool is_dynamic { get; set; }
        public List<SplitMember> subaccounts { get; set; }
        public int total_subaccounts { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }

    public class SplitMember
    {
        public SplitSubaccount subaccount { get; set; }
        public decimal share { get; set; }
    }

    public class SplitSubaccount
    {
        public long id { get; set; }
        public string subaccount_code { get; set; }
        public string business_name { get; set; }
        public string description { get; set; }
        public string primary_contact_name { get; set; }
        public string primary_contact_email { get; set; }
        public string primary_contact_phone { get; set; }
        public Metadata metadata { get; set; }
        public string settlement_bank { get; set; }
        public string currency { get; set; }
        public string account_number { get; set; }
    }
}
