using System.Net.Http;
using PayStackDotNetSDK.Models;
using Newtonsoft.Json;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace PayStackDotNetSDK.Methods.Subscription
{
    public class PaystackSubscription : ISubscriptions
    {
      
        string _secretKey;
        public PaystackSubscription(string secretKey)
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
                return "subscription";
            return $"subscription/{url}";
        }
        static string GetUrl()
        {
            return "subscription";
        }
        /// <summary>
        /// (required) - Customer's email address or customer code
        /// (required) - Plan code
        /// </summary>
        /// <param name="customerEmail"></param>
        /// <param name="planCode"></param>
        /// <param name="authorization"></param>
        /// <param name="start_date"></param>
        /// <returns></returns>
        public async Task<SubscriptionModel> CreateSubscription(string customer_Email_or_Code, string planCode)
        {
            string url = GetUrl();
            var values = new Dictionary<string, string>
        {
           { "customer", customer_Email_or_Code },
           { "plan", planCode },
        };
            var content = await BaseClient.PostEntities(url, GetContent(values), this._secretKey);
            return PaystackJson.Deserialize<SubscriptionModel>(content);
        }
        /// <summary>
        /// If customer has multiple authorizations, you can set the desired authorization you wish to use for this subscription here. If this is not supplied, the customer's most recent authorization would be used
        /// Set the date for the first debit. (ISO 8601 format)
        /// </summary>
        /// <param name="customer_Email_or_Code"></param>
        /// <param name="planCode"></param>
        /// <param name="authorization"></param>
        /// <param name="start_date"></param>
        /// <returns></returns>
        public async Task<SubscriptionModel> CreateSubscription(string customer_Email_or_Code, string planCode, string authorization,
           string start_date)
        {
            string url = GetUrl();
            var values = new Dictionary<string, string>
        {
           { "customer", customer_Email_or_Code },
           { "plan", planCode },
            { "authorization", authorization },
           { "start_date", start_date },
        };
            var content = await BaseClient.PostEntities(url, GetContent(values), this._secretKey);
            return PaystackJson.Deserialize<SubscriptionModel>(content);

        }
        public async Task<SubscriptionListModel> ListSubscription()
        {
            var url = GetUrl();
            var getResult = await BaseClient.GetEntities(url, this._secretKey);
            return PaystackJson.Deserialize<SubscriptionListModel>(getResult);
        }
        public async Task<SubscriptionListModel> ListSubscription(SubscriptionListRequestModel requestModel)
        {
            var url = GetUrl("?");
            string queryString = url + PaystackJson.Query(requestModel);
            var getResult = await BaseClient.GetEntities(queryString, this._secretKey);
            return PaystackJson.Deserialize<SubscriptionListModel>(getResult);
        }
        /// <summary>
        /// code (required) - Subscription code
        /// token(required) - Email token
        /// </summary>
        /// <param name="code"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<SubscriptionModel> DisableSubscription(string code, string token)
        {
            string url = GetUrl("disable");
            var values = new Dictionary<string, string>
        {
           { "code", code },
           { "token", token }
        };
            var content = await BaseClient.PostEntities(url, GetContent(values), this._secretKey);
            return PaystackJson.Deserialize<SubscriptionModel>(content);
        }
        public async Task<SubscriptionModel> EnableSubscription(string code, string token)
        {
            string url = GetUrl("enable");
            var values = new Dictionary<string, string>
        {
           { "code", code },
           { "token", token }
        };
            var content = await BaseClient.PostEntities(url, GetContent(values), this._secretKey);
            return PaystackJson.Deserialize<SubscriptionModel>(content);
        }
        /// <summary>
        /// Fetch Subscription
        /// </summary>
        /// <param name="id_or_subscription_code"></param>
        /// <returns></returns>
        public async Task<SubscriptionFetchModel> FetchSubscription(string id_or_subscription_code)
        {
            var url = GetUrl(id_or_subscription_code);
            var getResult = await BaseClient.GetEntities(url, this._secretKey);
            return PaystackJson.Deserialize<SubscriptionFetchModel>(getResult);
        }

        /// <summary>
        /// Get a link where the customer can change the card on their subscription.
        /// </summary>
        public Task<PaystackResponse<SubscriptionLink>> GenerateUpdateLink(string subscription_code) => PaystackApi.Send<SubscriptionLink>(_secretKey, HttpMethod.Get, $"subscription/{PaystackApi.Path(subscription_code)}/manage/link");

        /// <summary>
        /// Email the customer a link where they can change the card on their subscription.
        /// </summary>
        public Task<PaystackResponse<object>> SendUpdateLink(string subscription_code) => PaystackApi.Send<object>(_secretKey, HttpMethod.Post, $"subscription/{PaystackApi.Path(subscription_code)}/manage/email");
    }
}
