using Newtonsoft.Json;
using PayStackDotNetSDK.Helpers;
using System.Collections.Generic;

namespace PayStackDotNetSDK.Models
{
    [JsonConverter(typeof(MetadataConverter))]
    public class Metadata
    {
        /// <summary>
        /// Any other metadata, sent to and read from Paystack as top level keys.
        /// </summary>
        [JsonExtensionData]
        public Dictionary<string, object> extra { get; set; }

        public List<CustomField> custom_fields { get; set; } = null;

    }
    public class CustomField
    {
        public string display_name { get; set; } = null;
        public string variable_name { get; set; } = null;
        public string value { get; set; } = null;
    }
}
