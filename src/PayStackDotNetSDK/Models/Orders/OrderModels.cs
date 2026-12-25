using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PayStackDotNetSDK.Helpers;

namespace PayStackDotNetSDK.Models.Orders
{
    public class OrderRequest
    {
        public string email { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string phone { get; set; }
        public string currency { get; set; }
        public List<OrderItemRequest> items { get; set; }
        public OrderShippingRequest shipping { get; set; }
        public bool? is_gift { get; set; }
        /// <summary>True when someone else will pay for the order</summary>
        public bool? pay_for_me { get; set; }
    }

    public class OrderItemRequest
    {
        /// <summary>Product id</summary>
        public long item { get; set; }
        /// <summary>product</summary>
        public string type { get; set; } = "product";
        public int quantity { get; set; }
        /// <summary>In kobo</summary>
        public long amount { get; set; }
    }

    public class OrderShippingRequest
    {
        public string street_line { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        /// <summary>In kobo</summary>
        public long? shipping_fee { get; set; }
        public string delivery_note { get; set; }
    }

    public class OrderListRequest
    {
        public int perPage { get; set; }
        public int page { get; set; }
        public DateTime from { get; set; }
        public DateTime to { get; set; }
    }

    public class Order
    {
        public long id { get; set; }
        public string order_code { get; set; }
        public string domain { get; set; }
        public string currency { get; set; }
        public long amount { get; set; }
        public string email { get; set; }
        public string status { get; set; }
        /// <summary>Only the id is set when Paystack sends just that.</summary>
        [JsonConverter(typeof(IdOrObjectConverter))]
        public PaystackCustomerInfo customer { get; set; }
        public string customer_name { get; set; }
        [JsonConverter(typeof(IdOrObjectConverter))]
        public OrderTransaction transaction { get; set; }
        [JsonConverter(typeof(IdOrObjectConverter))]
        public OrderPage page { get; set; }
        public OrderShipping shipping { get; set; }
        /// <summary>Text or an object, depending on the call</summary>
        public object shipping_method { get; set; }
        public object shipping_address { get; set; }
        public long? shipping_fees { get; set; }
        public List<OrderItem> items { get; set; }
        public List<object> discounts { get; set; }
        public long? discount_amount { get; set; }
        public bool? refunded { get; set; }
        public bool? fully_refunded { get; set; }
        public long? refunded_amount { get; set; }
        public bool? is_viewed { get; set; }
        public bool? is_gift { get; set; }
        public bool? pay_for_me { get; set; }
        public string pay_for_me_code { get; set; }
        public PaystackCustomerInfo payer { get; set; }
        public Metadata metadata { get; set; }
        public DateTime? paid_at { get; set; }
        public DateTime? expiration_date { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
        // Paystack names these differently when listing orders.
        [JsonProperty("created_at")]
        private DateTime? createdAlias { set { createdAt = value; } }
        [JsonProperty("updated_at")]
        private DateTime? updatedAlias { set { updatedAt = value; } }
    }

    public class OrderTransaction
    {
        public long id { get; set; }
        public string reference { get; set; }
        public string status { get; set; }
    }

    public class OrderPage
    {
        public long id { get; set; }
    }

    public class OrderShipping
    {
        public long id { get; set; }
        public string street_line { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public long? fees { get; set; }
        public string delivery_note { get; set; }
        public bool? is_shipped { get; set; }
        public string delivery_tracking_link { get; set; }
    }

    public class OrderItem
    {
        public long? order_item_id { get; set; }
        public long? item { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public long? product_id { get; set; }
        public long? quantity { get; set; }
        public long? amount { get; set; }
        public long? current_total_items_price { get; set; }
    }

    public class ProductOrder
    {
        public long order_id { get; set; }
        public string order_code { get; set; }
        public long? transaction { get; set; }
        public long? customer { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string customer_name { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string product_code { get; set; }
        public long? product_id { get; set; }
        public string product_name { get; set; }
        public long? price { get; set; }
        public string currency { get; set; }
        public long? quantity { get; set; }
        public long? amount { get; set; }
        public long? amount_paid { get; set; }
        public string status { get; set; }
        public bool? refunded { get; set; }
        public bool? is_shipped { get; set; }
        public string storefront_slug { get; set; }
        public DateTime? paid_at { get; set; }
        public DateTime? created_at { get; set; }
    }
}
