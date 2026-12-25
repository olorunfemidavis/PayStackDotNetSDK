using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.ApplePay;

namespace PayStackDotNetSDK.Methods.ApplePay
{
    /// <summary>
    /// The web domains where you show Apple Pay.
    /// </summary>
    public class PaystackApplePay : PaystackApi, IApplePay
    {
        public PaystackApplePay(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<object>> RegisterDomain(string domainName) => Post<object>("apple-pay/domain", new { domainName });

        public Task<PaystackResponse<ApplePayDomains>> ListDomains() => Get<ApplePayDomains>("apple-pay/domain");

        public Task<PaystackResponse<object>> UnregisterDomain(string domainName) => Delete<object>("apple-pay/domain", new { domainName });
    }
}
