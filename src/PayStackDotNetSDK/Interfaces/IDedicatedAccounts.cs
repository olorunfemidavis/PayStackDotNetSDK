using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.DedicatedAccounts;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IDedicatedAccounts
    {
        Task<PaystackResponse<DedicatedAccount>> CreateDedicatedAccount(DedicatedAccountRequest request);

        Task<PaystackResponse<object>> AssignDedicatedAccount(DedicatedAccountAssignRequest request);

        Task<PaystackResponse<List<DedicatedAccount>>> ListDedicatedAccounts(DedicatedAccountListRequest request = null);

        Task<PaystackResponse<DedicatedAccount>> FetchDedicatedAccount(long id);

        Task<PaystackResponse<object>> RequeryDedicatedAccount(string account_number, string provider_slug, DateTime? date = null);

        Task<PaystackResponse<DedicatedAccount>> DeactivateDedicatedAccount(long id);

        Task<PaystackResponse<DedicatedAccount>> SplitDedicatedAccount(DedicatedAccountSplitRequest request);

        Task<PaystackResponse<DedicatedAccount>> RemoveSplit(string account_number);

        Task<PaystackResponse<List<DedicatedAccountProvider>>> ListProviders();
    }
}
