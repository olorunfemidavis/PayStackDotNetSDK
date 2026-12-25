using System;
using System.Globalization;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace PayStackDotNetSDK.Helpers
{
    /// <summary>
    /// The one place that turns models into requests and responses into models.
    /// </summary>
    internal static class PaystackJson
    {
        // Paystack rejects some explicit nulls (metadata), and returns null for numbers such as a page amount.
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };

        internal static string Serialize(object value) => JsonConvert.SerializeObject(value, Settings);

        internal static T Deserialize<T>(string json) => JsonConvert.DeserializeObject<T>(json, Settings);

        /// <summary>
        /// Builds a query string from the properties that were set. Unset dates and zero numbers are left out.
        /// </summary>
        internal static string Query(object model)
        {
            var parts = from p in model.GetType().GetProperties()
                        let text = Format(p.GetValue(model, null))
                        where text != null
                        select p.Name + "=" + HttpUtility.UrlEncode(text);
            return string.Join("&", parts);
        }

        private static string Format(object value)
        {
            switch (value)
            {
                case null:
                case int i when i == 0:
                case DateTime unset when unset == default(DateTime):
                    return null;
                case DateTime date:
                    if (date.Kind == DateTimeKind.Local) date = date.ToUniversalTime();
                    return date.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
                default:
                    return Convert.ToString(value, CultureInfo.InvariantCulture);
            }
        }
    }

    /// <summary>
    /// Reads metadata, which merchants control and Paystack can return as an object, a JSON string, a number or an empty string.
    /// Anything that does not fit a known property goes to the extra dictionary, so it never breaks the whole response.
    /// </summary>
    internal class MetadataConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => true;

        public override bool CanWrite => false;

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => throw new NotSupportedException();

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var token = JToken.Load(reader);
            if (token.Type == JTokenType.String)
            {
                try { token = JToken.Parse((string)token); }
                catch (JsonException) { return null; }
            }
            if (!(token is JObject source)) return null;

            var contract = (JsonObjectContract)serializer.ContractResolver.ResolveContract(objectType);
            var result = contract.DefaultCreator();
            foreach (var item in source.Properties())
            {
                var known = contract.Properties.GetClosestMatchProperty(item.Name);
                if (known != null)
                {
                    try
                    {
                        known.ValueProvider.SetValue(result, item.Value.ToObject(known.PropertyType, serializer));
                        continue;
                    }
                    catch (JsonException) { }
                }
                contract.ExtensionDataSetter(result, item.Name, item.Value is JValue simple ? simple.Value : item.Value);
            }
            return result;
        }
    }
}
