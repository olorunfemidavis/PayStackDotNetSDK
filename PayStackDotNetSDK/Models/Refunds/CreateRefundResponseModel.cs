using System;

namespace PayStackDotNetSDK.Models.Refunds
{
    public class CreateRefundResponseModel
    {
        public bool status { get; set; }
        public string message { get; set; }
        public RefundData data { get; set; }
    }
    
}
