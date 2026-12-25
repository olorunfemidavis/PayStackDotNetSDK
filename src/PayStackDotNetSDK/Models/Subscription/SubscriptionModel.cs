using System;
using System.Collections.Generic;

namespace PayStackDotNetSDK.Models.Subscription
{
    public class SubscriptionModel
    {
        public bool status { get; set; }
        public string message { get; set; }
        public Data data { get; set; }
    }

    public class Data
    {
        public int customer { get; set; }
        public int plan { get; set; }
        public int integration { get; set; }
        public string domain { get; set; }
        public int start { get; set; }
        public string status { get; set; }
        public int quantity { get; set; }
        public int amount { get; set; }
        public int authorization { get; set; }
        public string subscription_code { get; set; }
        public string email_token { get; set; }
        public int id { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }

    public class SubscriptionListModel
    {
        public bool status { get; set; }
        public string message { get; set; }
        public List<SubscriptionDetails> data { get; set; }
        public SubscriptionListMeta meta { get; set; }
    }

    public class SubscriptionFetchModel
    {
        public bool status { get; set; }
        public string message { get; set; }
        public SubscriptionDetails data { get; set; }
    }

    /// <summary>
    /// A subscription with its customer, plan and card, as Paystack returns it from list and fetch.
    /// </summary>
    public class SubscriptionDetails
    {
        public long id { get; set; }
        public int integration { get; set; }
        public string domain { get; set; }
        public string status { get; set; }
        public long start { get; set; }
        public int quantity { get; set; }
        public long amount { get; set; }
        public string subscription_code { get; set; }
        public string email_token { get; set; }
        public string cron_expression { get; set; }
        public DateTime? next_payment_date { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? cancelledAt { get; set; }
        public Customers.Data customer { get; set; }
        public Plans.PlanResponseData plan { get; set; }
        public Transactions.Authorization authorization { get; set; }
    }

    public class SubscriptionListMeta
    {
        public int total { get; set; }
        public int skipped { get; set; }
        public int perPage { get; set; }
        public int page { get; set; }
        public int pageCount { get; set; }
    }
}
