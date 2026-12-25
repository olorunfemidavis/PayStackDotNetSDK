using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Preauthorizations;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IPreauthorizations
    {
        Task<PaystackResponse<SubData>> InitializePreauthorization(PreauthorizationRequest request);

        Task<PaystackResponse<Preauthorization>> ReserveAuthorization(ReserveRequest request);

        Task<PaystackResponse<Preauthorization>> CapturePreauthorization(string reference, long amount, string currency = "ZAR");

        Task<PaystackResponse<Preauthorization>> VerifyPreauthorization(string reference);

        Task<PaystackResponse<Preauthorization>> ReleasePreauthorization(string reference);

        Task<PaystackResponse<List<Preauthorization>>> ListPreauthorizations(PreauthorizationListRequest request = null);
    }
}
