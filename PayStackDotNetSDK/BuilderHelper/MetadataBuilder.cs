using System.Collections.Generic;
using PayStackDotNetSDK.Models;

namespace PayStackDotNetSDK.Builders
{
    public class MetadataBuilder
    {
        private readonly Metadata _metadata = new Metadata();

        public MetadataBuilder AddField(string key, object value)
        {
            _metadata.AdditionalData[key] = Newtonsoft.Json.Linq.JToken.FromObject(value);
            return this;
        }

        public MetadataBuilder AddCustomField(string displayName, string variableName, string value)
        {
            _metadata.CustomFields.Add(new CustomField
            {
                DisplayName = displayName,
                VariableName = variableName,
                Value = value
            });
            return this;
        }

        public Metadata Build() => _metadata;
    }
}
