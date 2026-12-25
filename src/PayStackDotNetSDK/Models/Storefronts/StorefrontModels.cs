using System;
using System.Collections.Generic;

namespace PayStackDotNetSDK.Models.Storefronts
{
    public class StorefrontRequest
    {
        public string name { get; set; }
        /// <summary>The name of the storefront in its link</summary>
        public string slug { get; set; }
        public string currency { get; set; }
        public string description { get; set; }
    }

    public class StorefrontListRequest
    {
        /// <summary>active or inactive</summary>
        public string status { get; set; }
        public int perPage { get; set; }
        public int page { get; set; }
    }

    public class Storefront
    {
        public long id { get; set; }
        public string name { get; set; }
        public string slug { get; set; }
        public string currency { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public string welcome_message { get; set; }
        public string success_message { get; set; }
        public string redirect_url { get; set; }
        public string delivery_note { get; set; }
        public string background_color { get; set; }
        public bool? shippable { get; set; }
        public long? orders_count { get; set; }
        public object revenue { get; set; }
        public List<StorefrontContact> contacts { get; set; }
        public List<object> social_media { get; set; }
        public List<object> products { get; set; }
        public List<object> shipping_fees { get; set; }
        public object digital_product_expiry { get; set; }
        public Metadata metadata { get; set; }
        /// <summary>An id, or an object when you look up a slug</summary>
        public object integration { get; set; }
        public string domain { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }

    public class StorefrontContact
    {
        public long? id { get; set; }
        public string value { get; set; }
        public string type { get; set; }
        public string type_name { get; set; }
    }
}
