using System;

namespace PayStackDotNetSDK.Models.Refunds
{
    public class RefundAccountDetails
    {
        public string currency { get; set; }
        public string account_number { get; set; }
        /// <summary>The id from ListBanks</summary>
        public string bank_id { get; set; }
    }

    public class RetriedRefund
    {
        public long id { get; set; }
        public long integration { get; set; }
        public long transaction { get; set; }
        public string domain { get; set; }
        public string status { get; set; }
        public long amount { get; set; }
        public string currency { get; set; }
        public string channel { get; set; }
        public string refunded_by { get; set; }
        public string customer_note { get; set; }
        public string merchant_note { get; set; }
        public string reason { get; set; }
        public string bank_reference { get; set; }
        public DateTime? refunded_at { get; set; }
        public DateTime? expected_at { get; set; }
    }
}
