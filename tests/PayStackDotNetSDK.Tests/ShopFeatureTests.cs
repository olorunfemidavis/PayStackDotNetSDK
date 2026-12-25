using System;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PayStackDotNetSDK.Methods.ApplePay;
using PayStackDotNetSDK.Methods.Orders;
using PayStackDotNetSDK.Methods.Products;
using PayStackDotNetSDK.Methods.Storefronts;
using PayStackDotNetSDK.Methods.Terminals;
using PayStackDotNetSDK.Methods.VirtualTerminals;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Orders;
using PayStackDotNetSDK.Models.Products;
using PayStackDotNetSDK.Models.Storefronts;
using PayStackDotNetSDK.Models.Terminals;
using PayStackDotNetSDK.Models.VirtualTerminals;
using Xunit;

namespace PayStackDotNetSDK.Tests
{
    public class ShopFeatureRequestTests
    {
        private readonly Handler net = new();

        private async Task Check(string expected, Func<Task> call, string body = null)
        {
            net.Body = null;
            await call();
            Assert.Equal(expected, net.Request);
            Assert.Equal(body, net.Body?.ToString(Formatting.None));
        }

        [Fact]
        public async Task Terminals()
        {
            var api = new PaystackTerminal(net.Key);
            await Check("POST /terminal/T1/event", () => api.SendEvent("T1", new TerminalEventRequest { type = "transaction", action = "print", data = new TerminalEventData { id = 6000000000 } }), "{\"type\":\"transaction\",\"action\":\"print\",\"data\":{\"id\":6000000000}}");
            await Check("GET /terminal/T1/event/E1", () => api.FetchEventStatus("T1", "E1"));
            await Check("GET /terminal/T1/presence", () => api.FetchTerminalStatus("T1"));
            await Check("GET /terminal?perPage=2", () => api.ListTerminals(new TerminalListRequest { perPage = 2 }));
            await Check("GET /terminal/T1", () => api.FetchTerminal("T1"));
            await Check("PUT /terminal/T1", () => api.UpdateTerminal("T1", "n", "a"), "{\"name\":\"n\",\"address\":\"a\"}");
            await Check("POST /terminal/commission_device", () => api.CommissionTerminal("S1"), "{\"serial_number\":\"S1\"}");
            await Check("POST /terminal/decommission_device", () => api.DecommissionTerminal("S1"), "{\"serial_number\":\"S1\"}");
        }

        [Fact]
        public async Task Virtual_terminals()
        {
            var api = new PaystackVirtualTerminal(net.Key);
            await Check("POST /virtual_terminal", () => api.CreateVirtualTerminal(new VirtualTerminalRequest { name = "n", destinations = new() { new() { target = "+234", name = "a" } } }), "{\"name\":\"n\",\"destinations\":[{\"target\":\"+234\",\"name\":\"a\"}]}");
            await Check("GET /virtual_terminal?status=active", () => api.ListVirtualTerminals(new VirtualTerminalListRequest { status = "active" }));
            await Check("GET /virtual_terminal/VT", () => api.FetchVirtualTerminal("VT"));
            await Check("PUT /virtual_terminal/VT", () => api.UpdateVirtualTerminal("VT", "n"), "{\"name\":\"n\"}");
            await Check("PUT /virtual_terminal/VT/deactivate", () => api.DeactivateVirtualTerminal("VT"));
            await Check("POST /virtual_terminal/VT/destination/assign", () => api.AssignDestinations("VT", new[] { new VirtualTerminalDestination { target = "+234" } }), "{\"destinations\":[{\"target\":\"+234\"}]}");
            await Check("POST /virtual_terminal/VT/destination/unassign", () => api.UnassignDestinations("VT", new[] { "+234" }), "{\"targets\":[\"+234\"]}");
            await Check("PUT /virtual_terminal/VT/split_code", () => api.AddSplitCode("VT", "SPL_1"), "{\"split_code\":\"SPL_1\"}");
            await Check("DELETE /virtual_terminal/VT/split_code", () => api.RemoveSplitCode("VT", "SPL_1"), "{\"split_code\":\"SPL_1\"}");
        }

        [Fact]
        public async Task Products_storefronts_and_orders()
        {
            var products = new PaystackProduct(net.Key);
            await Check("POST /product", () => products.CreateProduct(new ProductRequest { name = "n", price = 5, currency = "NGN", unlimited = true }), "{\"name\":\"n\",\"price\":5,\"currency\":\"NGN\",\"unlimited\":true}");
            await Check("GET /product?active=true", () => products.ListProducts(new ProductListRequest { active = true }));
            await Check("GET /product/1", () => products.FetchProduct(1));
            await Check("PUT /product/1", () => products.UpdateProduct(1, new ProductUpdateRequest { name = "n" }), "{\"name\":\"n\"}");
            await Check("DELETE /product/1", () => products.DeleteProduct(1));

            var shops = new PaystackStorefront(net.Key);
            await Check("POST /storefront", () => shops.CreateStorefront(new StorefrontRequest { name = "n" }), "{\"name\":\"n\"}");
            await Check("GET /storefront?status=active", () => shops.ListStorefronts(new StorefrontListRequest { status = "active" }));
            await Check("GET /storefront/1", () => shops.FetchStorefront(1));
            await Check("PUT /storefront/1", () => shops.UpdateStorefront(1, new StorefrontRequest { name = "n" }), "{\"name\":\"n\"}");
            await Check("DELETE /storefront/1", () => shops.DeleteStorefront(1));
            await Check("GET /storefront/verify/s", () => shops.VerifySlug("s"));
            await Check("GET /storefront/1/order", () => shops.ListOrders(1));
            await Check("POST /storefront/1/product", () => shops.AddProducts(1, new long[] { 2 }), "{\"products\":[2]}");
            await Check("GET /storefront/1/product", () => shops.ListProducts(1));
            await Check("POST /storefront/1/publish", () => shops.PublishStorefront(1));
            await Check("POST /storefront/1/duplicate", () => shops.DuplicateStorefront(1));

            var orders = new PaystackOrder(net.Key);
            await Check("POST /order", () => orders.CreateOrder(new OrderRequest { email = "a@example.com", items = new() { new() { item = 1, quantity = 2, amount = 5 } } }), "{\"email\":\"a@example.com\",\"items\":[{\"item\":1,\"type\":\"product\",\"quantity\":2,\"amount\":5}]}");
            await Check("GET /order?perPage=2", () => orders.ListOrders(new OrderListRequest { perPage = 2 }));
            await Check("GET /order/1", () => orders.FetchOrder(1));
            await Check("GET /order/product/1", () => orders.ListProductOrders(1));
            await Check("GET /order/ORD_1/validate", () => orders.ValidateOrder("ORD_1"));
        }

        [Theory]
        [InlineData("createdAt")]
        [InlineData("created_at")]
        public async Task Order_dates_are_read_under_both_names(string name)
        {
            net.Reply = "{\"status\":true,\"data\":{\"id\":1,\"customer\":5,\"" + name + "\":\"2026-01-02T03:04:05.000Z\"}}";
            var order = (await new PaystackOrder(net.Key).FetchOrder(1)).data;
            Assert.Equal(2026, order.createdAt?.Year);
            Assert.Equal(5, order.customer.id);
        }

        [Fact]
        public async Task Apple_pay()
        {
            var api = new PaystackApplePay(net.Key);
            await Check("POST /apple-pay/domain", () => api.RegisterDomain("example.com"), "{\"domainName\":\"example.com\"}");
            await Check("GET /apple-pay/domain", () => api.ListDomains());
            await Check("DELETE /apple-pay/domain", () => api.UnregisterDomain("example.com"), "{\"domainName\":\"example.com\"}");
        }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveShopFeatures
    {
        private static void Ok<T>(PaystackResponse<T> r) => Live.OkOrNotAllowed(r.status, r.message);

        [Fact]
        public async Task Product_storefront_and_order()
        {
            var products = new PaystackProduct(Live.Key);
            var shops = new PaystackStorefront(Live.Key);
            var orders = new PaystackOrder(Live.Key);
            var product = await products.CreateProduct(new ProductRequest { name = Live.Unique("product"), description = "Made by the SDK tests", price = 50000, currency = "NGN", unlimited = false, quantity = 10 });
            Ok(product);
            var id = product.data.id;
            Ok(await products.UpdateProduct(id, new ProductUpdateRequest { name = "Renamed", description = "Made by the SDK tests", price = 60000, currency = "NGN", unlimited = false, quantity = 5 }));
            Assert.Equal(60000, (await products.FetchProduct(id)).data.price);
            var listed = await products.ListProducts(new ProductListRequest { perPage = 2 });
            Ok(listed);
            Assert.NotEmpty(listed.data);

            var slug = Live.Unique("sdk");
            Assert.Equal("Storefront not found", (await shops.VerifySlug(slug)).message);
            var shop = await shops.CreateStorefront(new StorefrontRequest { name = slug, slug = slug, currency = "NGN", description = "Made by the SDK tests" });
            Ok(shop);
            try
            {
                Assert.Equal(shop.data.id, (await shops.VerifySlug(slug)).data.id);
                // Never call PublishStorefront here: it copies the storefront to the live account, even with a test key.
                Ok(await shops.AddProducts(shop.data.id, new[] { id }));
                var inShop = await shops.ListProducts(shop.data.id);
                Ok(inShop);
                Assert.Single(inShop.data);
                Ok(await shops.FetchStorefront(shop.data.id));
                Ok(await shops.UpdateStorefront(shop.data.id, new StorefrontRequest { name = slug + "2" }));
                Ok(await shops.ListStorefronts(new StorefrontListRequest { perPage = 5 }));
                Ok(await shops.ListOrders(shop.data.id));
            }
            finally { Ok(await shops.DeleteStorefront(shop.data.id)); }

            var order = await orders.CreateOrder(new OrderRequest
            {
                email = Live.Email(), first_name = "Sdk", last_name = "Test", phone = "+2348100000000", currency = "NGN",
                items = new() { new() { item = id, quantity = 1, amount = 60000 } },
                shipping = new OrderShippingRequest { street_line = "1 Test Street", city = "Ikeja", state = "Lagos", country = "NG", shipping_fee = 1000 }
            });
            Ok(order);
            Assert.StartsWith("ORD_", order.data.order_code);
            // Paystack answers "An error occurred" when you fetch an order that is not paid yet, so FetchOrder is only checked offline.
            Ok(await orders.ListProductOrders(id));
            Ok(await products.DeleteProduct(id));
        }

        [Fact] public async Task Order_list() => Ok(await new PaystackOrder(Live.Key).ListOrders(new OrderListRequest { perPage = 5 }));

        [Fact]
        public async Task Virtual_terminal_life()
        {
            var api = new PaystackVirtualTerminal(Live.Key);
            var made = await api.CreateVirtualTerminal(new VirtualTerminalRequest { name = "sdk test", currency = "NGN", destinations = new() { new() { target = "+2348100000000", name = "Sdk Test" } } });
            Ok(made);
            var code = made.data.code;
            Ok(await api.UpdateVirtualTerminal(code, "sdk test 2"));
            var got = await api.FetchVirtualTerminal(code);
            Ok(got);
            Assert.Equal("sdk test 2", got.data.name);
            Ok(await api.AssignDestinations(code, new[] { new VirtualTerminalDestination { target = "+2348100000001", name = "Second" } }));
            Ok(await api.UnassignDestinations(code, new[] { "+2348100000001" }));
            Ok(await api.ListVirtualTerminals(new VirtualTerminalListRequest { perPage = 5 }));
            Ok(await api.DeactivateVirtualTerminal(code));
        }

        [Fact] public async Task Terminal_list() => Ok(await new PaystackTerminal(Live.Key).ListTerminals());

        [Fact] public async Task Apple_pay_domains() => Ok(await new PaystackApplePay(Live.Key).ListDomains());
    }
}
