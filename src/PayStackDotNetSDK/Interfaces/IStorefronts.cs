using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Storefronts;
using PayStackDotNetSDK.Models.Orders;
using PayStackDotNetSDK.Models.Products;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IStorefronts
    {
        Task<PaystackResponse<Storefront>> CreateStorefront(StorefrontRequest request);

        Task<PaystackResponse<List<Storefront>>> ListStorefronts(StorefrontListRequest request = null);

        Task<PaystackResponse<Storefront>> FetchStorefront(long id);

        Task<PaystackResponse<Storefront>> UpdateStorefront(long id, StorefrontRequest request);

        Task<PaystackResponse<object>> DeleteStorefront(long id);

        Task<PaystackResponse<Storefront>> VerifySlug(string slug);

        Task<PaystackResponse<List<Order>>> ListOrders(long id);

        Task<PaystackResponse<object>> AddProducts(long id, IEnumerable<long> products);

        Task<PaystackResponse<List<Product>>> ListProducts(long id);

        Task<PaystackResponse<Storefront>> PublishStorefront(long id);

        Task<PaystackResponse<Storefront>> DuplicateStorefront(long id);
    }
}
