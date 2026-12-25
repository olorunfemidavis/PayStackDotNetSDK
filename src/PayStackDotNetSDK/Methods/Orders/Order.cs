using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Orders;

namespace PayStackDotNetSDK.Methods.Orders
{
    /// <summary>
    /// Orders for the products you sell with Paystack.
    /// </summary>
    public class PaystackOrder : PaystackApi, IOrders
    {
        public PaystackOrder(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<Order>> CreateOrder(OrderRequest request) => Post<Order>("order", request);

        public Task<PaystackResponse<List<Order>>> ListOrders(OrderListRequest request = null) => Get<List<Order>>("order", request);

        public Task<PaystackResponse<Order>> FetchOrder(long id) => Get<Order>($"order/{id}");

        public Task<PaystackResponse<List<ProductOrder>>> ListProductOrders(long product_id) => Get<List<ProductOrder>>($"order/product/{product_id}");

        /// <summary>
        /// Check an order that someone else will pay for, using data.pay_for_me_code from CreateOrder.
        /// </summary>
        public Task<PaystackResponse<Order>> ValidateOrder(string pay_for_me_code) => Get<Order>($"order/{Path(pay_for_me_code)}/validate");
    }
}
