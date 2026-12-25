using System;
using System.Collections.Generic;

namespace PayStackDotNetSDK.Models.TransferRecipients
{
    public class Recipient
    {
        public long id { get; set; }
        public long integration { get; set; }
        public string domain { get; set; }
        public string type { get; set; }
        public string currency { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string email { get; set; }
        public string recipient_code { get; set; }
        public bool active { get; set; }
        public RecipientDetails details { get; set; }
        public Metadata metadata { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }

    public class RecipientDetails
    {
        public string authorization_code { get; set; }
        public string account_number { get; set; }
        public string account_name { get; set; }
        public string bank_code { get; set; }
        public string bank_name { get; set; }
    }

    public class BulkRecipientResult
    {
        public List<Recipient> success { get; set; }
        public List<BulkRecipientError> errors { get; set; }
    }

    public class BulkRecipientError
    {
        public string message { get; set; }
        /// <summary>The field that was wrong</summary>
        public string field { get; set; }
        /// <summary>The recipients that failed for this reason</summary>
        public object records { get; set; }
    }
}
