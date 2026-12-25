using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace PayStackDotNetSDK.Models.VirtualTerminals
{
    public class VirtualTerminalRequest
    {
        public string name { get; set; }
        /// <summary>Who gets a WhatsApp message for each payment</summary>
        public List<VirtualTerminalDestination> destinations { get; set; }
        public string split_code { get; set; }
        public string currency { get; set; }
        public Metadata metadata { get; set; }
    }

    public class VirtualTerminalListRequest
    {
        /// <summary>active or inactive</summary>
        public string status { get; set; }
        public string search { get; set; }
        public int perPage { get; set; }
        public string next { get; set; }
        public string previous { get; set; }
    }

    public class VirtualTerminalDestination
    {
        /// <summary>A WhatsApp phone number, with the country code</summary>
        public string target { get; set; }
        public string name { get; set; }
    }

    public class VirtualTerminalContact : VirtualTerminalDestination
    {
        public long? id { get; set; }
        public long? integration { get; set; }
        public string type { get; set; }
        public DateTime? created_at { get; set; }
        [JsonProperty("createdAt")]
        private DateTime? createdAlias { set { created_at = value; } }
    }

    public class VirtualTerminal
    {
        public long id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public long integration { get; set; }
        public string domain { get; set; }
        public bool active { get; set; }
        public string currency { get; set; }
        public List<VirtualTerminalContact> destinations { get; set; }
        public List<object> paymentMethods { get; set; }
        public Metadata metadata { get; set; }
        public DateTime? created_at { get; set; }
    }
}
