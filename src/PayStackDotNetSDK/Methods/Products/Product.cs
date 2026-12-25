using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Products;

namespace PayStackDotNetSDK.Methods.Products
{
    /// <summary>
    /// The products you sell with Paystack.
    /// </summary>
    public class PaystackProduct : PaystackApi, IProducts
    {
        public PaystackProduct(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<Product>> CreateProduct(ProductRequest request) => Post<Product>("product", request);

        public Task<PaystackResponse<List<Product>>> ListProducts(ProductListRequest request = null) => Get<List<Product>>("product", request);

        public Task<PaystackResponse<Product>> FetchProduct(long id) => Get<Product>($"product/{id}");

        public Task<PaystackResponse<Product>> UpdateProduct(long id, ProductUpdateRequest request) => Put<Product>($"product/{id}", request);

        public Task<PaystackResponse<object>> DeleteProduct(long id) => Delete<object>($"product/{id}");
    }
}
