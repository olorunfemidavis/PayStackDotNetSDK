using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Disputes;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IDisputes
    {
        Task<PaystackResponse<List<Dispute>>> ListDisputes(DisputeListRequest request = null);

        Task<PaystackResponse<Dispute>> FetchDispute(long id);

        Task<PaystackResponse<Dispute>> FetchTransactionDispute(long transaction_id);

        Task<PaystackResponse<object>> UpdateDispute(long id, long refund_amount, string uploaded_filename = null);

        Task<PaystackResponse<DisputeEvidence>> AddEvidence(long id, DisputeEvidenceRequest request);

        Task<PaystackResponse<DisputeUploadUrl>> GetUploadUrl(long id, string upload_filename);

        Task<PaystackResponse<Dispute>> ResolveDispute(long id, DisputeResolveRequest request);

        Task<PaystackResponse<PaystackExport>> ExportDisputes(DisputeListRequest request = null);
    }
}
