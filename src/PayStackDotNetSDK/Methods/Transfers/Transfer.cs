using System.Net.Http;
using Newtonsoft.Json;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Transfers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace PayStackDotNetSDK.Methods.Transfers
{
    public class PaystackTransfer : ITransfers
    {
        string _secretKey;
        public PaystackTransfer(string secretKey)
        {
            this._secretKey = secretKey;
        }
        static String GetContent(Dictionary<string, string> values)
        {
            return PaystackJson.Serialize(values);
        }
        static string GetUrl(String url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return "transfer";
            return $"transfer/{url}";
        }
        static string GetUrl()
        {
            return "transfer";
        }
        /// <summary>
        /// POST Initiate Transfer
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="recipient_code"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public async Task<TransferInitiationResponseModel> InitiateTransfer(int amount, string recipient_code, string source = "balance")
        {
            string url = GetUrl();
            var values = new Dictionary<string, string>
        {
           { "recipient", recipient_code },
           { "amount", $"{amount}" },
            { "source", source }
        };
            var content = await BaseClient.PostEntities(url, GetContent(values), this._secretKey);
            return PaystackJson.Deserialize<TransferInitiationResponseModel>(content);
        }
        /// <summary>
        /// POST Initiate Transfer
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public async Task<TransferInitiationResponseModel> InitiateTransfer(TransferInitiationRequestModel requestModel)
        {
            string url = GetUrl();
            var content = await BaseClient.PostEntities(url, PaystackJson.Serialize(requestModel), this._secretKey);
            return PaystackJson.Deserialize<TransferInitiationResponseModel>(content);
        }
        /// <summary>
        /// GET List Transfers
        /// </summary>
        /// <returns></returns>
        public async Task<TransferListResponseModel> ListTransfers()
        {
            var url = GetUrl();
            var getResult = await BaseClient.GetEntities(url, this._secretKey);
            return PaystackJson.Deserialize<TransferListResponseModel>(getResult);
        }
        /// <summary>
        /// GET List Transfers with params
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public async Task<TransferListResponseModel> ListTransfers(GeneralListRequestModel requestModel)
        {
            var url = GetUrl("?");
            string queryString = url + PaystackJson.Query(requestModel);
            var getResult = await BaseClient.GetEntities(queryString, this._secretKey);
            return PaystackJson.Deserialize<TransferListResponseModel>(getResult);

        }

        public async Task<TransferModel> FetchTransfer(string transfer_code)
        {
            var client = HttpConnection.CreateClient(this._secretKey);
            var response = await client.GetAsync($"transfer/{transfer_code}");

            var json = await response.Content.ReadAsStringAsync();

            return PaystackJson.Deserialize<TransferModel>(json);
        }

        public async Task<FinalizeTransferResponseModel> FinalizeTransfer(string transfer_code, string otp)
        {
            string url = GetUrl("finalize_transfer");
            var values = new Dictionary<string, string>
        {
           { "transfer_code", transfer_code },
           { "otp", $"{otp}" }
        };
            var content = await BaseClient.PostEntities(url, GetContent(values), this._secretKey);
            return PaystackJson.Deserialize<FinalizeTransferResponseModel>(content);
        }
        public async Task<GeneralResponseModel> InitiateBulkTransfer(List<TransferInitiationRequestModel> transfers, string currency = Constants.Currency.Naira, string source = Constants.Transfer.Source.Balance)
        {
            string url = GetUrl("bulk");
            var values = new Dictionary<string, object>
        {
           { "currency", currency },
           { "transfers", transfers },
            { "source", source },
        };
            var content = await BaseClient.PostEntities(url, PaystackJson.Serialize(values), this._secretKey);
            return PaystackJson.Deserialize<GeneralResponseModel>(content);
        }

        /// <summary>
        /// Check a transfer by the reference you sent with it.
        /// </summary>
        public Task<PaystackResponse<VerifiedTransfer>> VerifyTransfer(string reference) => PaystackApi.Send<VerifiedTransfer>(_secretKey, HttpMethod.Get, $"transfer/verify/{PaystackApi.Path(reference)}");
    }
}
