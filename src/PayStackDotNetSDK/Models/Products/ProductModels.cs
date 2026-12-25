using System;
using System.Collections.Generic;

namespace PayStackDotNetSDK.Models.Products
{
    public class ProductRequest
    {
        public string name { get; set; }
        public string description { get; set; }
        /// <summary>In kobo</summary>
        public long price { get; set; }
        public string currency { get; set; }
        /// <summary>True when stock never runs out</summary>
        public bool? unlimited { get; set; }
        /// <summary>Needed when unlimited is not true</summary>
        public long? quantity { get; set; }
        public string split_code { get; set; }
        public Metadata metadata { get; set; }
    }

    public class ProductUpdateRequest
    {
        public string name { get; set; }
        public string description { get; set; }
        /// <summary>In kobo</summary>
        public long? price { get; set; }
        public string currency { get; set; }
        public bool? unlimited { get; set; }
        public long? quantity { get; set; }
        public string split_code { get; set; }
        public Metadata metadata { get; set; }
    }

    public class ProductListRequest
    {
        public bool? active { get; set; }
        public int perPage { get; set; }
        public int page { get; set; }
        public DateTime from { get; set; }
        public DateTime to { get; set; }
    }

    public class Product
    {
        public long id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string product_code { get; set; }
        public string slug { get; set; }
        public string currency { get; set; }
        public long price { get; set; }
        public long? quantity { get; set; }
        public long? quantity_sold { get; set; }
        public string type { get; set; }
        public bool? active { get; set; }
        public bool? in_stock { get; set; }
        public bool? unlimited { get; set; }
        public bool? is_shippable { get; set; }
        public ProductShipping shipping_fields { get; set; }
        public List<object> files { get; set; }
        public List<object> digital_assets { get; set; }
        public List<object> variants { get; set; }
        public List<object> variants_options { get; set; }
        public long? minimum_orderable { get; set; }
        public long? maximum_orderable { get; set; }
        public bool? low_stock_alert { get; set; }
        public string success_message { get; set; }
        public string redirect_url { get; set; }
        public string split_code { get; set; }
        public object notification_emails { get; set; }
        public Metadata metadata { get; set; }
        public long integration { get; set; }
        public string domain { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }

    public class ProductShipping
    {
        public string delivery_note { get; set; }
        public string shipping_address { get; set; }
        public List<object> shipping_fees { get; set; }
    }
}
