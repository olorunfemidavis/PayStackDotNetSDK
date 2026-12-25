using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Miscellaneous;

namespace PayStackDotNetSDK.Methods.Miscellaneous
{
    /// <summary>
    /// Countries Paystack supports, and states for address checks.
    /// </summary>
    public class PaystackMiscellaneous : PaystackApi, IMiscellaneous
    {
        public PaystackMiscellaneous(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<List<Country>>> ListCountries() => Get<List<Country>>("country");

        /// <param name="country">Two letter code, such as US or CA</param>
        public Task<PaystackResponse<List<State>>> ListStates(string country) => Get<List<State>>("address_verification/states", new { country });
    }
}
