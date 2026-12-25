using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Disputes;

namespace PayStackDotNetSDK.Methods.Disputes
{
    /// <summary>
    /// See and answer chargebacks and other disputes.
    /// </summary>
    public class PaystackDispute : PaystackApi, IDisputes
    {
        public PaystackDispute(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<List<Dispute>>> ListDisputes(DisputeListRequest request = null) => Get<List<Dispute>>("dispute", request);

        public Task<PaystackResponse<Dispute>> FetchDispute(long id) => Get<Dispute>($"dispute/{id}");

        public Task<PaystackResponse<Dispute>> FetchTransactionDispute(long transaction_id) => Get<Dispute>($"dispute/transaction/{transaction_id}");

        public Task<PaystackResponse<object>> UpdateDispute(long id, long refund_amount, string uploaded_filename = null) => Put<object>($"dispute/{id}", new { refund_amount, uploaded_filename });

        public Task<PaystackResponse<DisputeEvidence>> AddEvidence(long id, DisputeEvidenceRequest request) => Post<DisputeEvidence>($"dispute/{id}/evidence", request);

        /// <summary>
        /// Get a link to upload a file as proof. upload_filename needs its extension, such as receipt.pdf.
        /// </summary>
        public Task<PaystackResponse<DisputeUploadUrl>> GetUploadUrl(long id, string upload_filename) => Get<DisputeUploadUrl>($"dispute/{id}/upload_url", new { upload_filename });

        public Task<PaystackResponse<Dispute>> ResolveDispute(long id, DisputeResolveRequest request) => Put<Dispute>($"dispute/{id}/resolve", request);

        public Task<PaystackResponse<PaystackExport>> ExportDisputes(DisputeListRequest request = null) => Get<PaystackExport>("dispute/export", request);
    }
}
