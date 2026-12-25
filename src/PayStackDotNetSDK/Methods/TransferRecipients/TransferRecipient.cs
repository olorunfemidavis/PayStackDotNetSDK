using System.Net.Http;
using PayStackDotNetSDK.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PayStackDotNetSDK.Interfaces;
using Newtonsoft.Json;
using PayStackDotNetSDK.Models.TransferRecipients;
using PayStackDotNetSDK.Helpers;
using System.Web;

namespace PayStackDotNetSDK.Methods.TransferRecipients
{
    public class PaystackTransferRecipient : ITransferRecipients
    {
        string _secretKey;
        public PaystackTransferRecipient(string secretKey)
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
                return "transferrecipient";
            return $"transferrecipient/{url}";
        }
        static string GetUrl()
        {
            return "transferrecipient";
        }
        /// <summary>
        /// POST Create Transfer Recipient with default values
        /// </summary>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="account_number"></param>
        /// <param name="bank_code"></param>
        /// <returns></returns>
        public async Task<TransferRecipientModel> CreateTransferRecipient(string type, string name, string account_number,
           string bank_code)
        {
            string url = GetUrl();
            var values = new Dictionary<string, string>
        {
           { "type", type },
           { "name", $"{name}" },
           { "bank_code", $"{bank_code}" },
           { "account_number", $"{account_number}" }
        };
            var content = await BaseClient.PostEntities(url, GetContent(values), this._secretKey);
            return PaystackJson.Deserialize<TransferRecipientModel>(content);
        }
        /// <summary>
        /// POST Create Transfer Recipient with more details
        /// </summary>
        /// <param name="recipientRequestModel"></param>
        /// <returns></returns>
        public async Task<TransferRecipientModel> CreateTransferRecipient(TransferRecipientRequestModel recipientRequestModel)
        {
            string url = GetUrl();
            var content = await BaseClient.PostEntities(url, PaystackJson.Serialize(recipientRequestModel), this._secretKey);
            return PaystackJson.Deserialize<TransferRecipientModel>(content);
        }
        /// <summary>
        /// GET List Transfer Recipients
        /// </summary>
        /// <returns></returns>
        public async Task<TransferRecipientListModel> ListTransferRecipients()
        {
            var url = GetUrl();
            var getResult = await BaseClient.GetEntities(url, this._secretKey);
            return PaystackJson.Deserialize<TransferRecipientListModel>(getResult);
        }
        /// <summary>
        /// GET List Transfer Recipients with filters
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public async Task<TransferRecipientListModel> ListTransferRecipients(TransferRecipientListRequestModel requestModel)
        {
            var url = GetUrl("?");
            string queryString = url + PaystackJson.Query(requestModel);
            var getResult = await BaseClient.GetEntities(queryString, this._secretKey);
            return PaystackJson.Deserialize<TransferRecipientListModel>(getResult);
        }

        /// <summary>
        /// Create several recipients at once. Look in data.errors for the ones that failed.
        /// </summary>
        public Task<PaystackResponse<BulkRecipientResult>> CreateBulkTransferRecipients(IEnumerable<TransferRecipientRequestModel> batch) => PaystackApi.Send<BulkRecipientResult>(_secretKey, HttpMethod.Post, "transferrecipient/bulk", new { batch });

        public Task<PaystackResponse<Recipient>> FetchTransferRecipient(string id_or_code) => PaystackApi.Send<Recipient>(_secretKey, HttpMethod.Get, GetUrl(PaystackApi.Path(id_or_code)));

        public Task<PaystackResponse<object>> UpdateTransferRecipient(string id_or_code, string name, string email = null) => PaystackApi.Send<object>(_secretKey, HttpMethod.Put, GetUrl(PaystackApi.Path(id_or_code)), new { name, email });

        public Task<PaystackResponse<object>> DeleteTransferRecipient(string id_or_code) => PaystackApi.Send<object>(_secretKey, HttpMethod.Delete, GetUrl(PaystackApi.Path(id_or_code)));
    }
}
