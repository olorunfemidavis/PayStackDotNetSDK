using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PayStackDotNetSDK.Helpers
{
    /// <summary>
    /// Checks that a webhook event really came from Paystack, and reads it.
    /// Always pass the raw request body, exactly as received. Parsing it first changes it and the check fails.
    /// </summary>
    public static class PaystackWebhook
    {
        /// <summary>Header signed with the webhook signing secret (whsec_).</summary>
        public const string SignatureHeader = "Paystack-Signature";

        /// <summary>Older header, signed with the API secret key (sk_).</summary>
        public const string LegacySignatureHeader = "x-paystack-signature";

        /// <summary>How far the signing time may be from now, in seconds.</summary>
        public const int ToleranceSeconds = 300;

        /// <summary>
        /// Checks the Paystack-Signature header. Rejects events signed more than five minutes ago.
        /// </summary>
        /// <param name="rawBody">The raw request body.</param>
        /// <param name="signatureHeader">The value of the Paystack-Signature header.</param>
        /// <param name="signingSecret">The webhook signing secret, including whsec_.</param>
        public static bool Verify(byte[] rawBody, string signatureHeader, string signingSecret)
            => Verify(rawBody, signatureHeader, signingSecret, DateTimeOffset.UtcNow);

        internal static bool Verify(byte[] rawBody, string signatureHeader, string signingSecret, DateTimeOffset now)
        {
            RequireSecret(signingSecret, nameof(signingSecret));
            if (rawBody == null || string.IsNullOrEmpty(signatureHeader)) return false;

            string time = null;
            var signatures = new List<string>();
            foreach (var part in signatureHeader.Split(','))
            {
                var equals = part.IndexOf('=');
                if (equals < 0) continue;
                var name = part.Substring(0, equals).Trim();
                var value = part.Substring(equals + 1).Trim();
                if (name == "t")
                {
                    if (time != null) return false;
                    time = value;
                }
                else if (name == "v1")
                {
                    var colon = value.IndexOf(':');
                    if (colon >= 0) signatures.Add(value.Substring(colon + 1));
                }
            }

            if (!long.TryParse(time, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)) return false;
            var current = now.ToUnixTimeSeconds();
            if (seconds < current - ToleranceSeconds || seconds > current + ToleranceSeconds) return false;

            var prefix = Encoding.UTF8.GetBytes(time + ".");
            var signed = new byte[prefix.Length + rawBody.Length];
            Buffer.BlockCopy(prefix, 0, signed, 0, prefix.Length);
            Buffer.BlockCopy(rawBody, 0, signed, prefix.Length, rawBody.Length);
            var expected = Hash(signed, signingSecret);

            var matched = false;
            foreach (var signature in signatures)
                matched |= SameText(expected, signature);
            return matched;
        }

        /// <summary>
        /// Checks the older x-paystack-signature header. It has no time, so an old event can be sent again. Prefer
        /// <see cref="Verify(byte[], string, string)"/> once your events carry the Paystack-Signature header.
        /// </summary>
        /// <param name="rawBody">The raw request body.</param>
        /// <param name="signatureHeader">The value of the x-paystack-signature header.</param>
        /// <param name="secretKey">Your API secret key.</param>
        public static bool VerifyLegacy(byte[] rawBody, string signatureHeader, string secretKey)
        {
            RequireSecret(secretKey, nameof(secretKey));
            if (rawBody == null || string.IsNullOrEmpty(signatureHeader)) return false;
            return SameText(Hash(rawBody, secretKey), signatureHeader);
        }

        /// <summary>
        /// Reads an event. Call this only after the signature check passes.
        /// </summary>
        public static PaystackWebhookEvent Parse(byte[] rawBody)
            => PaystackJson.Deserialize<PaystackWebhookEvent>(Encoding.UTF8.GetString(rawBody));

        private static void RequireSecret(string secret, string name)
        {
            // An empty secret would let anyone sign events.
            if (string.IsNullOrWhiteSpace(secret)) throw new ArgumentException("A secret is required.", name);
        }

        private static string Hash(byte[] content, string secret)
        {
            using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(secret)))
                return BitConverter.ToString(hmac.ComputeHash(content)).Replace("-", "").ToLowerInvariant();
        }

        /// <summary>Compares without stopping at the first difference, so timing gives nothing away.</summary>
        private static bool SameText(string expected, string actual)
        {
            if (expected.Length != actual.Length) return false;
            var difference = 0;
            for (var i = 0; i < expected.Length; i++) difference |= expected[i] ^ actual[i];
            return difference == 0;
        }
    }

    /// <summary>
    /// A webhook event, such as charge.success.
    /// </summary>
    public class PaystackWebhookEvent
    {
        /// <summary>The event name, such as charge.success or refund.processed.</summary>
        [JsonProperty("event")]
        public string Event { get; set; }

        /// <summary>The event details. The fields depend on the event.</summary>
        [JsonProperty("data")]
        public JToken Data { get; set; }

        /// <summary>
        /// Reads the details into a model, for example Models.Transactions.Data for charge.success.
        /// </summary>
        public T ReadData<T>() where T : class => Data == null ? null : PaystackJson.Deserialize<T>(Data.ToString());
    }
}
