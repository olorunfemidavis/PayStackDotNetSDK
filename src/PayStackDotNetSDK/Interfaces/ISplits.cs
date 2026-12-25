using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Splits;

namespace PayStackDotNetSDK.Interfaces
{
    public interface ISplits
    {
        Task<PaystackResponse<Split>> CreateSplit(SplitRequest request);

        Task<PaystackResponse<List<Split>>> ListSplits(SplitListRequest request = null);

        Task<PaystackResponse<Split>> FetchSplit(long id);

        Task<PaystackResponse<Split>> UpdateSplit(long id, SplitUpdateRequest request);

        Task<PaystackResponse<Split>> AddSubaccount(long id, string subaccount, decimal share);

        Task<PaystackResponse<object>> RemoveSubaccount(long id, string subaccount);
    }
}
