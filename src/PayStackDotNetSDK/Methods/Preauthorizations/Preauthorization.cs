using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Preauthorizations;

namespace PayStackDotNetSDK.Methods.Preauthorizations
{
    /// <summary>
    /// Hold an amount on a customer's card now and take it later. South Africa only.
    /// </summary>
    public class PaystackPreauthorization : PaystackApi, IPreauthorizations
    {
        public PaystackPreauthorization(string secretKey) : base(secretKey) { }

        /// <summary>
        /// Start a hold for a new customer. Send them to data.authorization_url.
        /// </summary>
        public Task<PaystackResponse<SubData>> InitializePreauthorization(PreauthorizationRequest request) => Post<SubData>("preauthorization/initialize", request);

        /// <summary>
        /// Hold an amount on a card the customer used before.
        /// </summary>
        public Task<PaystackResponse<Preauthorization>> ReserveAuthorization(ReserveRequest request) => Post<Preauthorization>("preauthorization/reserve_authorization", request);

        /// <summary>
        /// Take the held money.
        /// </summary>
        public Task<PaystackResponse<Preauthorization>> CapturePreauthorization(string reference, long amount, string currency = "ZAR") =>
            Post<Preauthorization>("preauthorization/capture", new { reference, amount, currency });

        public Task<PaystackResponse<Preauthorization>> VerifyPreauthorization(string reference) => Get<Preauthorization>($"preauthorization/verify/{Path(reference)}");

        /// <summary>
        /// Give the held money back to the customer.
        /// </summary>
        public Task<PaystackResponse<Preauthorization>> ReleasePreauthorization(string reference) => Post<Preauthorization>("preauthorization/release", new { reference });

        public Task<PaystackResponse<List<Preauthorization>>> ListPreauthorizations(PreauthorizationListRequest request = null) => Get<List<Preauthorization>>("preauthorization", request);
    }
}
