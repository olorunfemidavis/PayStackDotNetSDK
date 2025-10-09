using System;

namespace PayStackDotNetSDK.Models.Refunds
{
    public class FetchRefundResponseModel
    {
        public bool status { get; set; }
        public string message { get; set; }
        public RefundData data { get; set; }
    }
   
}
