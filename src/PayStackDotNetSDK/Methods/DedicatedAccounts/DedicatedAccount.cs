using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.DedicatedAccounts;

namespace PayStackDotNetSDK.Methods.DedicatedAccounts
{
    /// <summary>
    /// Dedicated virtual accounts: give a customer a bank account number to pay into.
    /// </summary>
    public class PaystackDedicatedAccount : PaystackApi, IDedicatedAccounts
    {
        public PaystackDedicatedAccount(string secretKey) : base(secretKey) { }

        /// <summary>
        /// Create an account for a customer that already exists.
        /// </summary>
        public Task<PaystackResponse<DedicatedAccount>> CreateDedicatedAccount(DedicatedAccountRequest request) => Post<DedicatedAccount>("dedicated_account", request);

        /// <summary>
        /// Create the customer, check their identity and assign an account in one call. The result arrives later as a webhook.
        /// </summary>
        public Task<PaystackResponse<object>> AssignDedicatedAccount(DedicatedAccountAssignRequest request) => Post<object>("dedicated_account/assign", request);

        public Task<PaystackResponse<List<DedicatedAccount>>> ListDedicatedAccounts(DedicatedAccountListRequest request = null) => Get<List<DedicatedAccount>>("dedicated_account", request);

        public Task<PaystackResponse<DedicatedAccount>> FetchDedicatedAccount(long id) => Get<DedicatedAccount>($"dedicated_account/{id}");

        /// <summary>
        /// Ask Paystack to look for new transfers into an account.
        /// </summary>
        public Task<PaystackResponse<object>> RequeryDedicatedAccount(string account_number, string provider_slug, DateTime? date = null) =>
            Get<object>("dedicated_account/requery", new { account_number, provider_slug, date = date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

        public Task<PaystackResponse<DedicatedAccount>> DeactivateDedicatedAccount(long id) => Delete<DedicatedAccount>($"dedicated_account/{id}");

        /// <summary>
        /// Share every payment into this customer's account with a subaccount or split.
        /// </summary>
        public Task<PaystackResponse<DedicatedAccount>> SplitDedicatedAccount(DedicatedAccountSplitRequest request) => Post<DedicatedAccount>("dedicated_account/split", request);

        public Task<PaystackResponse<DedicatedAccount>> RemoveSplit(string account_number) => Delete<DedicatedAccount>("dedicated_account/split", new { account_number });

        public Task<PaystackResponse<List<DedicatedAccountProvider>>> ListProviders() => Get<List<DedicatedAccountProvider>>("dedicated_account/available_providers");
    }
}
