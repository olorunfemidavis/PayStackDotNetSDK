using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Methods.BulkCharges;
using PayStackDotNetSDK.Methods.Customers;
using PayStackDotNetSDK.Methods.Pages;
using PayStackDotNetSDK.Methods.Plans;
using PayStackDotNetSDK.Methods.Refunds;
using PayStackDotNetSDK.Methods.Subaccounts;
using PayStackDotNetSDK.Methods.Transactions;
using PayStackDotNetSDK.Methods.Transfers;
using PayStackDotNetSDK.Methods.TransfersControls;
using PayStackDotNetSDK.Methods.Verifications;
using PayStackDotNetSDK.Models.Charges;
using PayStackDotNetSDK.Models.Customers;
using PayStackDotNetSDK.Models.Transactions;
using PayStackDotNetSDK.Models.Transfers;
using Xunit;

[assembly: AssemblyFixture(typeof(PayStackDotNetSDK.Tests.FakeNetwork))]

namespace PayStackDotNetSDK.Tests
{
    /// <summary>Answers requests made with a fake key. Live tests, which use a real test key, still reach Paystack.</summary>
    public class FakeNetwork
    {
        public FakeNetwork()
        {
            BaseClient.CreateClient = key => Handler.Active.TryGetValue(key, out var h)
                ? new HttpClient(h, false) { BaseAddress = new Uri(Constants.PaystackBaseURL) }
                : Paced(key);
        }

        private static HttpClient Paced(string key)
        {
            var real = HttpConnection.CreateClient(key);
            var client = new HttpClient(new PacedHandler()) { BaseAddress = real.BaseAddress };
            foreach (var header in real.DefaultRequestHeaders) client.DefaultRequestHeaders.Add(header.Key, header.Value);
            return client;
        }
    }

    /// <summary>Paystack limits test mode calls, so live tests go slowly and try again when told to slow down.</summary>
    public class PacedHandler : DelegatingHandler
    {
        public PacedHandler() : base(new HttpClientHandler()) { }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            if (request.Content != null) await request.Content.LoadIntoBufferAsync(token);
            for (var attempt = 1; ; attempt++)
            {
                await Task.Delay(300, token);
                var response = await base.SendAsync(request, token);
                var limited = (await response.Content.ReadAsStringAsync(token)).Contains("Rate limit exceeded");
                if (!limited || attempt == 6) return response;
                await Task.Delay(TimeSpan.FromSeconds(5), token);
            }
        }
    }

    public class Handler : HttpMessageHandler
    {
        public static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Handler> Active = new();
        public string Key { get; } = "fake-" + Guid.NewGuid();
        public string Reply = "{\"status\":true,\"message\":\"ok\"}";
        public string Request;
        public JToken Body;

        public Handler() => Active[Key] = this;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Request = request.Method + " " + request.RequestUri.PathAndQuery;
            if (request.Content != null) Body = JToken.Parse(await request.Content.ReadAsStringAsync(token));
            return new HttpResponseMessage { Content = new StringContent(Reply) };
        }
    }

    public class RequestTests
    {
        private readonly Handler net = new();

        [Fact]
        public async Task Verbs_and_paths()
        {
            async Task Check(string expected, Func<Task> call) { await call(); Assert.Equal(expected, net.Request); }
            var sub = new PaystackSubAccount(net.Key);
            var control = new PaystackTransfersControl(net.Key);
            var verify = new PaystackVerification(net.Key);
            var bulk = new PaystackBulkCharge(net.Key);

            await Check("PUT /plan/PLN_1", () => new PaystackPlan(net.Key).UpdatePlan("PLN_1", "n", 1, "monthly"));
            await Check("PUT /page/p", () => new PaystackPage(net.Key).UpdatePage("p", "n", "d", 1, true));
            await Check("GET /page/check_slug_availability/s", () => new PaystackPage(net.Key).CheckSlug("s"));
            await Check("PUT /subaccount/A", () => sub.UpdateSubAccount("A", "b", "057", "1", 1));
            await Check("PUT /subaccount/A", () => sub.CreateSubAccount("A", new Models.SubAccounts.SubAccountModel()));
            await Check("GET /transaction/6000000000", () => new PaystackTransaction(net.Key).FetchTransaction(6000000000));
            await Check("PUT /customer/CUS_1", () => new PaystackCustomer(net.Key).UpdateCustomer("CUS_1", new CustomersModel()));
            await Check("GET /bulkcharge/pause/B", () => bulk.PauseBulkCharge("B"));
            await Check("GET /bulkcharge/resume/B", () => bulk.ResumeBulkCharge("B"));
            // These change account security settings or cost money, so they are only checked here and never live.
            await Check("POST /transfer/resend_otp", () => control.ResendOTPforTransfer("T", "transfer"));
            await Check("POST /transfer/disable_otp", () => control.DisableOTP());
            await Check("POST /transfer/disable_otp_finalize", () => control.DisableOtpFinalize("1"));
            await Check("POST /transfer/enable_otp", () => control.EnableOTP());
            await Check("POST /transfer/finalize_transfer", () => new PaystackTransfer(net.Key).FinalizeTransfer("T", "1"));
            await Check("GET /bank/resolve_bvn/1", () => verify.ResolveBVN("1"));
        }

        [Fact]
        public async Task Bulk_transfer_sends_a_real_list()
        {
            await new PaystackTransfer(net.Key).InitiateBulkTransfer(new List<TransferInitiationRequestModel> { new() { amount = 5, recipient = "R" } });
            Assert.Equal("POST /transfer/bulk", net.Request);
            Assert.Equal("R", (string)net.Body["transfers"][0]["recipient"]);
        }

        [Fact]
        public async Task Bulk_charge_sends_authorization()
        {
            await new PaystackBulkCharge(net.Key).InitiateBulkCharge(new List<ChargePaymentRequestModel> { new() { authorization_code = "AUTH_1", amount = "5" } });
            Assert.Equal("AUTH_1", (string)net.Body[0]["authorization"]);
        }

        [Theory]
        [InlineData("en-US")]
        [InlineData("en-GB")]
        [InlineData("ar-SA")]
        public async Task Dates_do_not_depend_on_the_machine(string culture)
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);
            await new PaystackTransaction(net.Key).ListTransactions(new TransactionListRequestModel { perPage = 2, from = new DateTime(2026, 3, 4, 5, 6, 7, DateTimeKind.Utc) });
            Assert.Equal("GET /transaction/?perPage=2&from=2026-03-04T05%3a06%3a07.000Z", net.Request);
        }

        [Fact]
        public async Task Unset_values_are_not_sent()
        {
            await new PaystackCustomer(net.Key).CreateCustomer(new CustomersModel { email = "a@example.com" });
            Assert.Equal("{\"email\":\"a@example.com\"}", net.Body.ToString(Newtonsoft.Json.Formatting.None));
        }

        [Fact]
        public async Task Custom_metadata_is_sent_as_top_level_keys()
        {
            await new PaystackTransaction(net.Key).InitializeTransaction(new TransactionRequestModel { email = "a@example.com", amount = 1, metadata = new Models.Transactions.Metadata { extra = new() { ["cart_id"] = 398 } } });
            Assert.Equal("{\"cart_id\":398}", net.Body["metadata"].ToString(Newtonsoft.Json.Formatting.None));
        }

        [Theory]
        [InlineData("\"\"", null)]
        [InlineData("0", null)]
        [InlineData("[]", null)]
        [InlineData("\"plain text\"", null)]
        [InlineData("{\"cart_id\":398,\"custom_fields\":\"odd\"}", "398")]
        [InlineData("\"{\\\"cart_id\\\":398}\"", "398")]
        public async Task Any_metadata_can_be_read(string metadata, string cart)
        {
            net.Reply = "{\"status\":true,\"data\":{\"id\":6000000000,\"reference\":\"r\",\"metadata\":" + metadata + "}}";
            var r = await new PaystackTransaction(net.Key).VerifyTransaction("r");
            Assert.Equal("r", r.data.reference);
            Assert.Equal(cart, r.data.metadata?.extra?["cart_id"].ToString());
        }

        [Fact]
        public async Task Refund_transaction_object_can_be_read()
        {
            net.Reply = "{\"status\":true,\"data\":{\"id\":1,\"dispute\":null,\"transaction\":{\"id\":6000000000,\"reference\":\"r\"}}}";
            var r = await new PaystackRefund(net.Key).CreateRefund("r");
            Assert.Equal(6000000000, r.data.transaction.id);
        }
    }
}
