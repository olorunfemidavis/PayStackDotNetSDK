using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.ApplePay;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IApplePay
    {
        Task<PaystackResponse<object>> RegisterDomain(string domainName);

        Task<PaystackResponse<ApplePayDomains>> ListDomains();

        Task<PaystackResponse<object>> UnregisterDomain(string domainName);
    }
}
