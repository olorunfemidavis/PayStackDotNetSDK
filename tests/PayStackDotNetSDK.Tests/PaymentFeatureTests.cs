using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PayStackDotNetSDK.Methods.Banks;
using PayStackDotNetSDK.Methods.Charges;
using PayStackDotNetSDK.Methods.Customers;
using PayStackDotNetSDK.Methods.DedicatedAccounts;
using PayStackDotNetSDK.Methods.DirectDebits;
using PayStackDotNetSDK.Methods.Disputes;
using PayStackDotNetSDK.Methods.Miscellaneous;
using PayStackDotNetSDK.Methods.Preauthorizations;
using PayStackDotNetSDK.Methods.Refunds;
using PayStackDotNetSDK.Methods.Settlements;
using PayStackDotNetSDK.Methods.Splits;
using PayStackDotNetSDK.Methods.Subaccounts;
using PayStackDotNetSDK.Methods.Subscription;
using PayStackDotNetSDK.Methods.Transactions;
using PayStackDotNetSDK.Methods.TransferRecipients;
using PayStackDotNetSDK.Methods.Transfers;
using PayStackDotNetSDK.Methods.Verifications;
using PayStackDotNetSDK.Methods.Webhooks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Charges;
using PayStackDotNetSDK.Models.Customers;
using PayStackDotNetSDK.Models.DedicatedAccounts;
using PayStackDotNetSDK.Models.DirectDebits;
using PayStackDotNetSDK.Models.Disputes;
using PayStackDotNetSDK.Models.Preauthorizations;
using PayStackDotNetSDK.Models.Refunds;
using PayStackDotNetSDK.Models.Splits;
using PayStackDotNetSDK.Models.Transactions;
using PayStackDotNetSDK.Models.TransferRecipients;
using PayStackDotNetSDK.Models.Verifications;
using PayStackDotNetSDK.Models.Webhooks;
using Xunit;

namespace PayStackDotNetSDK.Tests
{
    public class PaymentFeatureRequestTests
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
        public async Task Splits()
        {
            var api = new PaystackSplit(net.Key);
            await Check("POST /split", () => api.CreateSplit(new SplitRequest { name = "n", type = "percentage", currency = "NGN", subaccounts = new() { new() { subaccount = "ACCT_1", share = 20 } } }),
                "{\"name\":\"n\",\"type\":\"percentage\",\"currency\":\"NGN\",\"subaccounts\":[{\"subaccount\":\"ACCT_1\",\"share\":20.0}]}");
            await Check("GET /split", () => api.ListSplits());
            await Check("GET /split?active=true&perPage=5", () => api.ListSplits(new SplitListRequest { active = true, perPage = 5 }));
            await Check("GET /split/1", () => api.FetchSplit(1));
            await Check("PUT /split/1", () => api.UpdateSplit(1, new SplitUpdateRequest { active = false }), "{\"active\":false}");
            await Check("POST /split/1/subaccount/add", () => api.AddSubaccount(1, "ACCT_1", 20), "{\"subaccount\":\"ACCT_1\",\"share\":20.0}");
            await Check("POST /split/1/subaccount/remove", () => api.RemoveSubaccount(1, "ACCT_1"), "{\"subaccount\":\"ACCT_1\"}");
        }

        [Fact]
        public async Task A_payment_can_carry_a_split()
        {
            await new PaystackTransaction(net.Key).InitializeTransaction(new TransactionRequestModel { email = "a@example.com", amount = 1, split_code = "SPL_1" });
            Assert.Equal("SPL_1", (string)net.Body["split_code"]);
        }

        [Fact]
        public async Task Dedicated_accounts()
        {
            var api = new PaystackDedicatedAccount(net.Key);
            await Check("POST /dedicated_account", () => api.CreateDedicatedAccount(new DedicatedAccountRequest { customer = "CUS_1", preferred_bank = "test-bank" }), "{\"customer\":\"CUS_1\",\"preferred_bank\":\"test-bank\"}");
            await Check("POST /dedicated_account/assign", () => api.AssignDedicatedAccount(new DedicatedAccountAssignRequest { email = "a@example.com" }), "{\"email\":\"a@example.com\"}");
            await Check("GET /dedicated_account?active=false", () => api.ListDedicatedAccounts(new DedicatedAccountListRequest { active = false }));
            await Check("GET /dedicated_account/1", () => api.FetchDedicatedAccount(1));
            await Check("GET /dedicated_account/requery?account_number=0123&provider_slug=wema-bank&date=2026-03-04", () => api.RequeryDedicatedAccount("0123", "wema-bank", new DateTime(2026, 3, 4)));
            await Check("DELETE /dedicated_account/1", () => api.DeactivateDedicatedAccount(1));
            await Check("POST /dedicated_account/split", () => api.SplitDedicatedAccount(new DedicatedAccountSplitRequest { customer = "1", split_code = "SPL_1" }), "{\"customer\":\"1\",\"split_code\":\"SPL_1\"}");
            await Check("DELETE /dedicated_account/split", () => api.RemoveSplit("0123"), "{\"account_number\":\"0123\"}");
            await Check("GET /dedicated_account/available_providers", () => api.ListProviders());
        }

        [Fact]
        public async Task Direct_debits()
        {
            var api = new PaystackDirectDebit(net.Key);
            await Check("POST /customer/authorization/initialize", () => api.InitializeAuthorization(new AuthorizationRequest { email = "a@example.com" }), "{\"email\":\"a@example.com\",\"channel\":\"direct_debit\"}");
            await Check("GET /customer/authorization/verify/r", () => api.VerifyAuthorization("r"));
            await Check("POST /customer/1/initialize-direct-debit", () => api.LinkAccount(1, new DebitAccount { number = "0123", bank_code = "058" }, new DebitAddress { city = "Ikeja" }),
                "{\"account\":{\"number\":\"0123\",\"bank_code\":\"058\"},\"address\":{\"city\":\"Ikeja\"}}");
            await Check("PUT /customer/1/directdebit-activation-charge", () => api.RetryActivationCharge(1, 2), "{\"authorization_id\":2}");
            await Check("PUT /directdebit/activation-charge", () => api.RetryActivationCharge(new long[] { 1, 2 }), "{\"customer_ids\":[1,2]}");
            await Check("GET /directdebit/mandate-authorizations?status=active", () => api.ListMandates(new MandateListRequest { status = "active" }));
            await Check("GET /customer/1/directdebit-mandate-authorizations", () => api.ListCustomerMandates(1));
        }

        [Fact]
        public async Task Disputes()
        {
            var api = new PaystackDispute(net.Key);
            await Check("GET /dispute?status=pending", () => api.ListDisputes(new DisputeListRequest { status = "pending" }));
            await Check("GET /dispute/1", () => api.FetchDispute(1));
            await Check("GET /dispute/transaction/6000000000", () => api.FetchTransactionDispute(6000000000));
            await Check("PUT /dispute/1", () => api.UpdateDispute(1, 500), "{\"refund_amount\":500}");
            await Check("POST /dispute/1/evidence", () => api.AddEvidence(1, new DisputeEvidenceRequest { customer_name = "n" }), "{\"customer_name\":\"n\"}");
            await Check("GET /dispute/1/upload_url?upload_filename=receipt.pdf", () => api.GetUploadUrl(1, "receipt.pdf"));
            await Check("PUT /dispute/1/resolve", () => api.ResolveDispute(1, new DisputeResolveRequest { resolution = "declined", refund_amount = 0 }), "{\"resolution\":\"declined\",\"refund_amount\":0}");
            await Check("GET /dispute/export", () => api.ExportDisputes());
        }

        [Theory]
        [InlineData("{\"id\":6000000000,\"reference\":\"r\"}", 6000000000)]
        [InlineData("6000000000", 6000000000)]
        [InlineData("null", null)]
        public async Task A_dispute_transaction_can_be_an_object_or_an_id(string transaction, long? id)
        {
            net.Reply = "{\"status\":true,\"data\":{\"id\":1,\"transaction\":" + transaction + ",\"dueAt\":null}}";
            Assert.Equal(id, (await new PaystackDispute(net.Key).FetchDispute(1)).data.transaction?.id);
        }

        [Fact]
        public async Task Preauthorizations()
        {
            var api = new PaystackPreauthorization(net.Key);
            await Check("POST /preauthorization/initialize", () => api.InitializePreauthorization(new PreauthorizationRequest { email = "a@example.com", amount = 5 }), "{\"email\":\"a@example.com\",\"amount\":5,\"currency\":\"ZAR\"}");
            await Check("POST /preauthorization/reserve_authorization", () => api.ReserveAuthorization(new ReserveRequest { email = "a@example.com", amount = 5, authorization_code = "AUTH_1" }), "{\"email\":\"a@example.com\",\"amount\":5,\"authorization_code\":\"AUTH_1\",\"currency\":\"ZAR\"}");
            await Check("POST /preauthorization/capture", () => api.CapturePreauthorization("r", 5), "{\"reference\":\"r\",\"amount\":5,\"currency\":\"ZAR\"}");
            await Check("GET /preauthorization/verify/r", () => api.VerifyPreauthorization("r"));
            await Check("POST /preauthorization/release", () => api.ReleasePreauthorization("r"), "{\"reference\":\"r\"}");
            await Check("GET /preauthorization?status=captured", () => api.ListPreauthorizations(new PreauthorizationListRequest { status = "captured" }));
        }

        [Fact]
        public async Task Webhook_endpoints_and_events()
        {
            var api = new PaystackWebhookEndpoint(net.Key);
            const string url = "/integration/webhooks/endpoints";
            await Check("GET /integration/webhooks/events-catalog", () => api.ListAvailableEvents());
            await Check($"GET {url}?limit=2", () => api.ListEndpoints(new WebhookEndpointListRequest { limit = 2 }));
            await Check($"GET {url}/WHK_1", () => api.FetchEndpoint("WHK_1"));
            await Check($"POST {url}", () => api.CreateEndpoint(new WebhookEndpointRequest { name = "n", url = "https://example.com", events = new() { "*" } }), "{\"name\":\"n\",\"url\":\"https://example.com\",\"events\":[\"*\"]}");
            await Check($"PATCH {url}/WHK_1", () => api.UpdateEndpoint("WHK_1", new WebhookEndpointRequest { enabled = false }), "{\"enabled\":false}");
            await Check($"DELETE {url}/WHK_1", () => api.DeleteEndpoint("WHK_1"));
            await Check($"POST {url}/WHK_1/ping", () => api.PingEndpoint("WHK_1"));

            var events = new PaystackWebhookEvent(net.Key);
            const string list = "/integration/webhooks/events";
            await Check($"GET {list}?webhook_url_code=WHK_1&limit=2&status=Failed", () => events.ListEvents(new WebhookEventListRequest { status = "Failed", webhook_url_code = "WHK_1", limit = 2 }));
            await Check($"GET {list}/lookup?reference=1", () => events.LookUpEvent("1"));
            await Check($"GET {list}/1", () => events.FetchEvent("1"));
            await Check($"POST {list}/resend", () => events.ResendEvents(new[] { "1" }), "{\"ids\":[\"1\"]}");
            await Check($"POST {list}/resend-matching?preview=true", () => events.CountMatchingEvents(new WebhookEventFilter { status = "Failed" }), "{\"filters\":{\"status\":\"Failed\"}}");
            await Check($"POST {list}/resend-matching", () => events.ResendMatchingEvents(new WebhookEventFilter { status = "Failed" }), "{\"filters\":{\"status\":\"Failed\"}}");
        }

        [Theory]
        [InlineData("[\"charge.failed\",\"charge.success\"]")]
        [InlineData("{\"transactions\":[\"charge.failed\",\"charge.success\"]}")]
        public async Task Endpoint_events_can_be_a_list_or_grouped(string events)
        {
            net.Reply = "{\"status\":true,\"data\":{\"events\":" + events + "}}";
            Assert.Equal(new[] { "charge.failed", "charge.success" }, (await new PaystackWebhookEndpoint(net.Key).FetchEndpoint("WHK_1")).data.events);
        }

        [Fact]
        public async Task Calls_added_to_existing_classes()
        {
            var recipients = new PaystackTransferRecipient(net.Key);
            var subscriptions = new PaystackSubscription(net.Key);
            await Check("POST /transaction/partial_debit", () => new PaystackTransaction(net.Key).PartialDebit(new PartialDebitRequest { amount = 5, at_least = 2 }), "{\"amount\":5,\"at_least\":2}");
            await Check("GET /transfer/verify/a%2Fb", () => new PaystackTransfer(net.Key).VerifyTransfer("a/b"));
            await Check("POST /transferrecipient/bulk", () => recipients.CreateBulkTransferRecipients(new[] { new TransferRecipientRequestModel { name = "n" } }), net.Body?.ToString(Formatting.None) ?? "{\"batch\":[" + JsonConvert.SerializeObject(new TransferRecipientRequestModel { name = "n" }, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }) + "]}");
            await Check("GET /transferrecipient/RCP_1", () => recipients.FetchTransferRecipient("RCP_1"));
            await Check("PUT /transferrecipient/RCP_1", () => recipients.UpdateTransferRecipient("RCP_1", "n"), "{\"name\":\"n\"}");
            await Check("DELETE /transferrecipient/RCP_1", () => recipients.DeleteTransferRecipient("RCP_1"));
            await Check("POST /refund/retry_with_customer_details/1", () => new PaystackRefund(net.Key).RetryRefund("1", new RefundAccountDetails { currency = "NGN", account_number = "0123", bank_id = "9" }),
                "{\"refund_account_details\":{\"currency\":\"NGN\",\"account_number\":\"0123\",\"bank_id\":\"9\"}}");
            await Check("POST /customer/CUS_1/identification", () => new PaystackCustomer(net.Key).ValidateCustomer("CUS_1", new CustomerIdentificationRequest { country = "NG" }), "{\"type\":\"bank_account\",\"country\":\"NG\"}");
            await Check("POST /charge/submit_address", () => new PaystackCharge(net.Key).SubmitAddress(new SubmitAddressRequest { city = "c" }), "{\"city\":\"c\"}");
            await Check("GET /settlement/1/transactions?perPage=2", () => new PaystackSettlement(net.Key).ListSettlementTransactions("1", new GeneralListRequestModel { perPage = 2 }));
            await Check("GET /subscription/SUB_1/manage/link", () => subscriptions.GenerateUpdateLink("SUB_1"));
            await Check("POST /subscription/SUB_1/manage/email", () => subscriptions.SendUpdateLink("SUB_1"));
            await Check("POST /bank/validate", () => new PaystackVerification(net.Key).ValidateAccount(new AccountValidationRequest { bank_code = "1" }), "{\"bank_code\":\"1\"}");
            await Check("GET /country", () => new PaystackMiscellaneous(net.Key).ListCountries());
            await Check("GET /address_verification/states?country=US", () => new PaystackMiscellaneous(net.Key).ListStates("US"));
        }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LivePaymentFeatures
    {
        private static void Ok<T>(PaystackResponse<T> r) => Live.OkOrNotAllowed(r.status, r.message);

        [Fact]
        public async Task Split_can_be_made_changed_and_used()
        {
            var subs = await new PaystackSubAccount(Live.Key).ListSubAccounts();
            Assert.SkipWhen(subs.data == null || subs.data.Count == 0, "This Paystack account has no subaccounts to split with.");
            var code = subs.data[0].subaccount_code;
            var api = new PaystackSplit(Live.Key);
            var made = await api.CreateSplit(new SplitRequest { name = Live.Unique("split"), type = "percentage", currency = "NGN", bearer_type = "account", subaccounts = new() { new() { subaccount = code, share = 20 } } });
            Ok(made);
            Assert.Equal(20, made.data.subaccounts.Single().share);
            Ok(await api.FetchSplit(made.data.id));
            Ok(await api.AddSubaccount(made.data.id, code, 25));
            var pay = await new PaystackTransaction(Live.Key).InitializeTransaction(new TransactionRequestModel { email = Live.Email(), amount = 50000, split_code = made.data.split_code });
            Live.Ok(pay.status, pay.message);
            Ok(await api.UpdateSplit(made.data.id, new SplitUpdateRequest { active = false }));
        }

        [Fact] public async Task Split_list() => Ok(await new PaystackSplit(Live.Key).ListSplits(new SplitListRequest { perPage = 5 }));

        [Fact] public async Task Dedicated_account_providers() => Ok(await new PaystackDedicatedAccount(Live.Key).ListProviders());

        [Fact]
        public async Task Dedicated_account_create_list_fetch_and_deactivate()
        {
            var customer = await new PaystackCustomer(Live.Key).CreateCustomer(new CustomersModel { email = Live.Email(), first_name = "Sdk", last_name = "Test", phone = "+2348100000000" });
            Live.Ok(customer.status, customer.message);
            var api = new PaystackDedicatedAccount(Live.Key);
            Ok(await api.ListDedicatedAccounts());
            var made = await api.CreateDedicatedAccount(new DedicatedAccountRequest { customer = customer.data.customer_code, preferred_bank = "test-bank" });
            Ok(made);
            Assert.NotEmpty(made.data.account_number);
            var got = await api.FetchDedicatedAccount(made.data.id);
            Ok(got);
            Assert.Equal(made.data.account_number, got.data.account_number);
            Ok(await api.DeactivateDedicatedAccount(made.data.id));
        }

        [Fact]
        public async Task Direct_debit_start_and_list()
        {
            var api = new PaystackDirectDebit(Live.Key);
            Ok(await api.ListMandates());
            var r = await api.InitializeAuthorization(new AuthorizationRequest { email = Live.Email(), callback_url = "https://example.com" });
            Ok(r);
            Assert.StartsWith("https://", r.data.redirect_url);
        }

        [Fact]
        public async Task Disputes_list_and_export()
        {
            var api = new PaystackDispute(Live.Key);
            Ok(await api.ListDisputes());
            Ok(await api.ExportDisputes(new DisputeListRequest { from = DateTime.UtcNow.AddDays(-30), to = DateTime.UtcNow }));
        }

        [Fact] public async Task Preauthorization_list() => Ok(await new PaystackPreauthorization(Live.Key).ListPreauthorizations());

        [Fact]
        public async Task Webhook_endpoint_life()
        {
            var api = new PaystackWebhookEndpoint(Live.Key);
            var catalog = await api.ListAvailableEvents();
            Ok(catalog);
            Assert.Contains(catalog.data.Values.SelectMany(x => x), x => x.event_name == "charge.success");
            var made = await api.CreateEndpoint(new WebhookEndpointRequest { name = "sdk test", url = "https://example.com/" + Live.Unique("hook"), events = new() { "charge.success" } });
            Ok(made);
            try
            {
                var code = made.data.webhook_url_code;
                Assert.Equal(new[] { "charge.success" }, (await api.FetchEndpoint(code)).data.events);
                Assert.Contains((await api.ListEndpoints()).data, x => x.webhook_url_code == code);
                Assert.False((await api.UpdateEndpoint(code, new WebhookEndpointRequest { enabled = false })).data.enabled);
            }
            finally { Ok(await api.DeleteEndpoint(made.data.webhook_url_code)); }
        }

        [Fact]
        public async Task Webhook_events_list_and_count()
        {
            var api = new PaystackWebhookEvent(Live.Key);
            var list = await api.ListEvents(new WebhookEventListRequest { limit = 2 });
            Ok(list);
            Ok(await api.CountMatchingEvents(new WebhookEventFilter { status = "Failed", from = DateTime.UtcNow.AddDays(-1), to = DateTime.UtcNow }));
            if (list.data.Count > 0) Assert.Equal(list.data[0].id, (await api.FetchEvent(list.data[0].id)).data.id);
        }

        [Fact]
        public async Task Partial_debit()
        {
            var paid = await Live.Paid.Value;
            Ok(await new PaystackTransaction(Live.Key).PartialDebit(new PartialDebitRequest { email = paid.data.customer.email, amount = 20000, at_least = 10000, currency = "NGN", authorization_code = paid.data.authorization.authorization_code }));
        }

        [Fact]
        public async Task Recipient_life()
        {
            var api = new PaystackTransferRecipient(Live.Key);
            var made = await api.CreateBulkTransferRecipients(new[] { new TransferRecipientRequestModel { type = "nuban", name = "Sdk Test", account_number = "0000000000", bank_code = "057", currency = "NGN" } });
            Ok(made);
            var code = made.data.success.Single().recipient_code;
            Ok(await api.UpdateTransferRecipient(code, "Sdk Test 2"));
            var got = await api.FetchTransferRecipient(code);
            Ok(got);
            Assert.Equal("Sdk Test 2", got.data.name);
            // Test mode always returns the same recipient, and lets it be deleted only once.
            var deleted = await api.DeleteTransferRecipient(code);
            if (deleted.message != "Recipient does not exist") Ok(deleted);
        }

        [Fact]
        public async Task Countries_and_states()
        {
            var api = new PaystackMiscellaneous(Live.Key);
            var countries = await api.ListCountries();
            Ok(countries);
            Assert.Contains(countries.data, x => x.iso_code == "NG");
            var states = await api.ListStates("US");
            Ok(states);
            Assert.Contains(states.data, x => x.abbreviation == "TX");
        }
    }
}
