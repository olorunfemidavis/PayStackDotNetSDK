using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Orders;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IOrders
    {
        Task<PaystackResponse<Order>> CreateOrder(OrderRequest request);

        Task<PaystackResponse<List<Order>>> ListOrders(OrderListRequest request = null);

        Task<PaystackResponse<Order>> FetchOrder(long id);

        Task<PaystackResponse<List<ProductOrder>>> ListProductOrders(long product_id);

        Task<PaystackResponse<Order>> ValidateOrder(string pay_for_me_code);
    }
}
