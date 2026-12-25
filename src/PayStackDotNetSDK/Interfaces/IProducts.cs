using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Products;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IProducts
    {
        Task<PaystackResponse<Product>> CreateProduct(ProductRequest request);

        Task<PaystackResponse<List<Product>>> ListProducts(ProductListRequest request = null);

        Task<PaystackResponse<Product>> FetchProduct(long id);

        Task<PaystackResponse<Product>> UpdateProduct(long id, ProductUpdateRequest request);

        Task<PaystackResponse<object>> DeleteProduct(long id);
    }
}
