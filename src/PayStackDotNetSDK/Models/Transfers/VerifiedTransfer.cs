using System;

namespace PayStackDotNetSDK.Models.Transfers
{
    public class VerifiedTransfer
    {
        public long id { get; set; }
        public long integration { get; set; }
        public string domain { get; set; }
        public string transfer_code { get; set; }
        public string reference { get; set; }
        public string status { get; set; }
        public long amount { get; set; }
        public string currency { get; set; }
        public string source { get; set; }
        public string reason { get; set; }
        public string gateway_response { get; set; }
        public object failures { get; set; }
        public TransferRecipients.Recipient recipient { get; set; }
        public DateTime? transferred_at { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
}
