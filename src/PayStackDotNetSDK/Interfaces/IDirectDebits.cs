using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.DirectDebits;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IDirectDebits
    {
        Task<PaystackResponse<AuthorizationLink>> InitializeAuthorization(AuthorizationRequest request);

        Task<PaystackResponse<DebitAuthorization>> VerifyAuthorization(string reference);

        Task<PaystackResponse<AuthorizationLink>> LinkAccount(long customer_id, DebitAccount account, DebitAddress address);

        Task<PaystackResponse<object>> RetryActivationCharge(long customer_id, long authorization_id);

        Task<PaystackResponse<object>> RetryActivationCharge(IEnumerable<long> customer_ids);

        Task<PaystackResponse<List<Mandate>>> ListMandates(MandateListRequest request = null);

        Task<PaystackResponse<List<Mandate>>> ListCustomerMandates(long customer_id);
    }
}
