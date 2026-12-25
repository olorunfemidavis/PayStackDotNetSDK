using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.DirectDebits;

namespace PayStackDotNetSDK.Methods.DirectDebits
{
    /// <summary>
    /// Direct debit: get a customer's permission to charge their bank account. Charge it later with PaystackTransaction.ChargeAuthorization.
    /// </summary>
    public class PaystackDirectDebit : PaystackApi, IDirectDebits
    {
        public PaystackDirectDebit(string secretKey) : base(secretKey) { }

        /// <summary>
        /// Start a request for permission. Send the customer to data.redirect_url.
        /// </summary>
        public Task<PaystackResponse<AuthorizationLink>> InitializeAuthorization(AuthorizationRequest request) => Post<AuthorizationLink>("customer/authorization/initialize", request);

        public Task<PaystackResponse<DebitAuthorization>> VerifyAuthorization(string reference) => Get<DebitAuthorization>($"customer/authorization/verify/{Path(reference)}");

        /// <summary>
        /// Link a bank account to a customer that already exists. Send the customer to data.redirect_url.
        /// </summary>
        public Task<PaystackResponse<AuthorizationLink>> LinkAccount(long customer_id, DebitAccount account, DebitAddress address) =>
            Post<AuthorizationLink>($"customer/{customer_id}/initialize-direct-debit", new { account, address });

        /// <summary>
        /// Try the activation charge again for one customer's mandate.
        /// </summary>
        public Task<PaystackResponse<object>> RetryActivationCharge(long customer_id, long authorization_id) => Put<object>($"customer/{customer_id}/directdebit-activation-charge", new { authorization_id });

        /// <summary>
        /// Try the activation charge again for the pending mandates of several customers.
        /// </summary>
        public Task<PaystackResponse<object>> RetryActivationCharge(IEnumerable<long> customer_ids) => Put<object>("directdebit/activation-charge", new { customer_ids });

        public Task<PaystackResponse<List<Mandate>>> ListMandates(MandateListRequest request = null) => Get<List<Mandate>>("directdebit/mandate-authorizations", request);

        public Task<PaystackResponse<List<Mandate>>> ListCustomerMandates(long customer_id) => Get<List<Mandate>>($"customer/{customer_id}/directdebit-mandate-authorizations");
    }
}
