using System;
using System.Collections.Generic;

namespace PayStackDotNetSDK.Models.Refunds
{
    public class ListRefundResponseModel
    {
        public bool status { get; set; }
        public string message { get; set; }
        public List<RefundListData> data { get; set; }
        public RefundListMeta meta { get; set; }
    }

    public class RefundListData
    {
        public long integration { get; set; }
        public long transaction { get; set; }
        public object dispute { get; set; }
        public object settlement { get; set; }
        public long id { get; set; }
        public string domain { get; set; }
        public string currency { get; set; }
        public long amount { get; set; }
        public string status { get; set; }
        public object refunded_at { get; set; }
        public string refunded_by { get; set; }
        public string customer_note { get; set; }
        public string merchant_note { get; set; }
        public int deducted_amount { get; set; }
        public bool fully_deducted { get; set; }
        public DateTime createdAt { get; set; }
    }

    public class RefundListMeta
    {
        public int total { get; set; }
        public int skipped { get; set; }
        public int perPage { get; set; }
        public int page { get; set; }
        public int pageCount { get; set; }
    }
}
