using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Splits;

namespace PayStackDotNetSDK.Methods.Splits
{
    /// <summary>
    /// Share one payment between your account and one or more subaccounts.
    /// </summary>
    public class PaystackSplit : PaystackApi, ISplits
    {
        public PaystackSplit(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<Split>> CreateSplit(SplitRequest request) => Post<Split>("split", request);

        public Task<PaystackResponse<List<Split>>> ListSplits(SplitListRequest request = null) => Get<List<Split>>("split", request);

        public Task<PaystackResponse<Split>> FetchSplit(long id) => Get<Split>($"split/{id}");

        public Task<PaystackResponse<Split>> UpdateSplit(long id, SplitUpdateRequest request) => Put<Split>($"split/{id}", request);

        /// <summary>
        /// Add a subaccount to a split, or change its share if it is already there.
        /// </summary>
        public Task<PaystackResponse<Split>> AddSubaccount(long id, string subaccount, decimal share) => Post<Split>($"split/{id}/subaccount/add", new { subaccount, share });

        public Task<PaystackResponse<object>> RemoveSubaccount(long id, string subaccount) => Post<object>($"split/{id}/subaccount/remove", new { subaccount });
    }
}
