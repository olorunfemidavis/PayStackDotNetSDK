using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Storefronts;
using PayStackDotNetSDK.Models.Orders;
using PayStackDotNetSDK.Models.Products;

namespace PayStackDotNetSDK.Methods.Storefronts
{
    /// <summary>
    /// Online shop pages hosted by Paystack.
    /// </summary>
    public class PaystackStorefront : PaystackApi, IStorefronts
    {
        public PaystackStorefront(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<Storefront>> CreateStorefront(StorefrontRequest request) => Post<Storefront>("storefront", request);

        public Task<PaystackResponse<List<Storefront>>> ListStorefronts(StorefrontListRequest request = null) => Get<List<Storefront>>("storefront", request);

        public Task<PaystackResponse<Storefront>> FetchStorefront(long id) => Get<Storefront>($"storefront/{id}");

        public Task<PaystackResponse<Storefront>> UpdateStorefront(long id, StorefrontRequest request) => Put<Storefront>($"storefront/{id}", request);

        public Task<PaystackResponse<object>> DeleteStorefront(long id) => Delete<object>($"storefront/{id}");

        /// <summary>
        /// Find a storefront by its slug. When the slug is free, status is false and message is "Storefront not found".
        /// </summary>
        public Task<PaystackResponse<Storefront>> VerifySlug(string slug) => Get<Storefront>($"storefront/verify/{Path(slug)}");

        public Task<PaystackResponse<List<Order>>> ListOrders(long id) => Get<List<Order>>($"storefront/{id}/order");

        public Task<PaystackResponse<object>> AddProducts(long id, IEnumerable<long> products) => Post<object>($"storefront/{id}/product", new { products });

        public Task<PaystackResponse<List<Product>>> ListProducts(long id) => Get<List<Product>>($"storefront/{id}/product");

        /// <summary>
        /// Copy a storefront to live mode and make it public. This changes your live account even when you use a test key.
        /// </summary>
        public Task<PaystackResponse<Storefront>> PublishStorefront(long id) => Post<Storefront>($"storefront/{id}/publish");

        public Task<PaystackResponse<Storefront>> DuplicateStorefront(long id) => Post<Storefront>($"storefront/{id}/duplicate");
    }
}
