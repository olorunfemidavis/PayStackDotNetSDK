namespace PayStackDotNetSDK.Models.Terminals
{
    public class TerminalListRequest
    {
        public int perPage { get; set; }
        /// <summary>meta.next from the last response</summary>
        public string next { get; set; }
        /// <summary>meta.previous from the last response</summary>
        public string previous { get; set; }
    }

    public class Terminal
    {
        public long id { get; set; }
        public string serial_number { get; set; }
        public string device_make { get; set; }
        public string terminal_id { get; set; }
        public long integration { get; set; }
        public string domain { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string status { get; set; }
        public string split_code { get; set; }
    }

    public class TerminalEventRequest
    {
        /// <summary>invoice or transaction</summary>
        public string type { get; set; }
        /// <summary>process, view or print. transaction supports only print.</summary>
        public string action { get; set; }
        public TerminalEventData data { get; set; }
    }

    public class TerminalEventData
    {
        /// <summary>The invoice or transaction id</summary>
        public long id { get; set; }
        /// <summary>The invoice offline reference. Leave out for a transaction.</summary>
        public string reference { get; set; }
    }

    public class TerminalEvent
    {
        public string id { get; set; }
    }

    public class TerminalEventStatus
    {
        public bool delivered { get; set; }
    }

    public class TerminalPresence
    {
        public bool online { get; set; }
        public bool available { get; set; }
    }
}
