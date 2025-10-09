using System;

namespace PayStackDotNetSDK.Models.Refunds
{
    public class RefundData
    {
        public RefundTransaction transaction { get; set; }
        public long integration { get; set; }
        public int deducted_amount { get; set; }
        public string channel { get; set; }
        public string merchant_note { get; set; }
        public string customer_note { get; set; }
        public string status { get; set; }
        public string refunded_by { get; set; }
        public DateTime expected_at { get; set; }
        public string currency { get; set; }
        public string domain { get; set; }
        public long amount { get; set; }
        public bool fully_deducted { get; set; }
        public long id { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }

    public class RefundTransaction
    {
        public long id { get; set; }
        public string domain { get; set; }
        public string reference { get; set; }
        public long amount { get; set; }
        public DateTime paid_at { get; set; }
        public string channel { get; set; }
        public string currency { get; set; }
        public RefundAuthorization authorization { get; set; }
        public RefundCustomer customer { get; set; }
        public RefundPlan plan { get; set; }
        public RefundSubaccount subaccount { get; set; }
        public RefundSplit split { get; set; }
        public string order_id { get; set; }
        public DateTime paidAt { get; set; }
        public object pos_transaction_data { get; set; }
        public object source { get; set; }
        public object fees_breakdown { get; set; }
    }

    public class RefundAuthorization
    {
        public string exp_month { get; set; }
        public string exp_year { get; set; }
        public string account_name { get; set; }
    }

    public class RefundCustomer
    {
        public string international_format_phone { get; set; }
    }

    public class RefundPlan { }

    public class RefundSplit { }

    public class RefundSubaccount
    {
        public string currency { get; set; }
    }
}
