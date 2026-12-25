using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PayStackDotNetSDK.Methods.Banks;
using PayStackDotNetSDK.Methods.BulkCharges;
using PayStackDotNetSDK.Methods.Charges;
using PayStackDotNetSDK.Methods.ControlPanels;
using PayStackDotNetSDK.Methods.Customers;
using PayStackDotNetSDK.Methods.Invoices;
using PayStackDotNetSDK.Methods.Pages;
using PayStackDotNetSDK.Methods.Plans;
using PayStackDotNetSDK.Methods.Refunds;
using PayStackDotNetSDK.Methods.Settlements;
using PayStackDotNetSDK.Methods.Subaccounts;
using PayStackDotNetSDK.Methods.Subscription;
using PayStackDotNetSDK.Methods.Transactions;
using PayStackDotNetSDK.Methods.TransferRecipients;
using PayStackDotNetSDK.Methods.Transfers;
using PayStackDotNetSDK.Methods.TransfersControls;
using PayStackDotNetSDK.Methods.Verifications;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Charges;
using PayStackDotNetSDK.Models.Customers;
using PayStackDotNetSDK.Models.Invoices;
using PayStackDotNetSDK.Models.Pages;
using PayStackDotNetSDK.Models.Plans;
using PayStackDotNetSDK.Models.Refunds;
using PayStackDotNetSDK.Models.Settlements;
using PayStackDotNetSDK.Models.SubAccounts;
using PayStackDotNetSDK.Models.Subscription;
using PayStackDotNetSDK.Models.Transactions;
using PayStackDotNetSDK.Models.TransferRecipients;
using PayStackDotNetSDK.Models.Transfers;
using Xunit;

namespace PayStackDotNetSDK.Tests
{
    /// <summary>
    /// Calls the real Paystack API in test mode. Skipped unless the paystack_test environment variable
    /// holds an sk_test_ key. A live key is always refused.
    /// </summary>
    public static class Live
    {
        private static readonly string _key = Environment.GetEnvironmentVariable("paystack_test")
            ?? (OperatingSystem.IsWindows() ? Environment.GetEnvironmentVariable("paystack_test", EnvironmentVariableTarget.User) : null);

        public static string Key
        {
            get
            {
                if (_key == null || !_key.StartsWith("sk_test_", StringComparison.Ordinal))
                    Assert.Skip("Set paystack_test to an sk_test_ key to run the live tests.");
                return _key;
            }
        }

        public static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}".Substring(0, prefix.Length + 13);
        public static string Email() => Unique("sdk") + "@example.com";

        public static void Ok(bool status, string message) => Assert.True(status, "Paystack said: " + message);

        /// <summary>Skips when the Paystack account itself is not allowed to do this, which says nothing about the SDK.</summary>
        public static void OkOrNotAllowed(bool status, string message)
        {
            if (!status && message != null && (message.Contains("starter business") || message.Contains("cannot add subaccount") || message.Contains("daily limit")
                || message.Contains("not available for your business") || message.Contains("not enabled for") || message.Contains("not yet available in your country") || message.Contains("not eligible for") || message.Contains("No disputes found")))
                Assert.Skip("This Paystack account cannot do this: " + message);
            Ok(status, message);
        }

        /// <summary>One successful charge on Paystack's published test card, shared by the tests that need one.</summary>
        public static readonly Lazy<Task<TransactionResponseModel>> Paid = new(NewCharge);

        public static async Task<TransactionResponseModel> NewCharge()
        {
            var charge = await new PaystackCharge(Key).ChargePayment(new ChargePaymentRequestModel
            {
                email = Email(),
                amount = "50000",
                card = new Card { number = "4084084084084081", cvv = "408", expiry_month = 12, expiry_year = 2030 }
            });
            Ok(charge.status, charge.message);
            var verified = await new PaystackTransaction(Key).VerifyTransaction(charge.data.reference);
            Ok(verified.status, verified.message);
            Assert.Equal("success", verified.data.status);
            return verified;
        }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveTransactions
    {
        private readonly PaystackTransaction api = new(Live.Key);

        [Fact] public async Task Initialize_basic() { var r = await api.InitializeTransaction(Live.Email(), 50000); Live.Ok(r.status, r.message); Assert.StartsWith("https://", r.data.authorization_url); }

        [Fact]
        public async Task Initialize_full_then_verify()
        {
            var reference = Live.Unique("ref");
            var r = await api.InitializeTransaction(new TransactionRequestModel { email = Live.Email(), amount = 50000, reference = reference, metadata = new PayStackDotNetSDK.Models.Transactions.Metadata { referrer = "sdk-tests", extra = new() { ["cart_id"] = 398 } } });
            Live.Ok(r.status, r.message);
            Assert.Equal(reference, r.data.reference);
            var v = await api.VerifyTransaction(reference);
            Live.Ok(v.status, v.message);
            Assert.Equal("sdk-tests", v.data.metadata.referrer);
            Assert.Equal("398", v.data.metadata.extra["cart_id"].ToString());
        }

        [Fact] public async Task List() { var r = await api.ListTransactions(); Live.Ok(r.status, r.message); }

        [Fact]
        public async Task List_filtered()
        {
            await Live.Paid.Value;
            var r = await api.ListTransactions(new TransactionListRequestModel { perPage = 2, page = 1, status = "success", from = DateTime.UtcNow.AddDays(-1), to = DateTime.UtcNow.AddDays(1) });
            Live.Ok(r.status, r.message);
            Assert.NotEmpty(r.data);
            Assert.True(r.data.Count <= 2);
        }

        [Fact]
        public async Task Fetch()
        {
            var paid = await Live.Paid.Value;
            var r = await api.FetchTransaction(paid.data.id);
            Live.Ok(r.status, r.message);
            Assert.Equal(paid.data.reference, r.data.reference);
        }

        [Fact] public async Task Timeline() { var p = await Live.Paid.Value; var r = await api.TransactionTimeline(p.data.reference); Live.Ok(r.status, r.message); }
        [Fact] public async Task Totals() { var r = await api.TransactionTotals(); Live.Ok(r.status, r.message); }
        [Fact] public async Task Totals_filtered() { var r = await api.TransactionTotals(new TransactionTotalsRequestModel { from = DateTime.UtcNow.AddDays(-2), to = DateTime.UtcNow }); Live.Ok(r.status, r.message); }
        [Fact] public async Task Export() { var r = await api.ExportTransactions(); Live.Ok(r.status, r.message); Assert.NotNull(r.data.path); }
        [Fact] public async Task Export_filtered() { var r = await api.ExportTransactions(new ExportRequestModel { from = DateTime.UtcNow.AddDays(-2), to = DateTime.UtcNow }); Live.Ok(r.status, r.message); }

        [Fact]
        public async Task Charge_authorization_basic()
        {
            var p = await Live.Paid.Value;
            var r = await api.ChargeAuthorization(p.data.authorization.authorization_code, p.data.customer.email, 20000);
            Live.Ok(r.status, r.message);
            Assert.Equal("success", r.data.status);
        }
        [Fact] public async Task Request_reauthorization() { var p = await Live.Paid.Value; var r = await api.RequestReAuthorization(p.data.authorization.authorization_code, p.data.customer.email, 20000); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveRefunds
    {
        private readonly PaystackRefund api = new(Live.Key);

        [Fact]
        public async Task Create_fetch_list()
        {
            var paid = await Live.NewCharge();
            var r = await api.CreateRefund(new CreateRefundRequestModel { transaction = paid.data.reference, amount = 10000, merchant_note = "sdk test" });
            Live.Ok(r.status, r.message);
            Assert.Equal(10000, r.data.amount);
            Assert.Equal(paid.data.id, r.data.transaction.id);
            var f = await api.FetchRefund(r.data.id.ToString());
            Live.Ok(f.status, f.message);
            Assert.Equal(paid.data.id, f.data.transaction);
            var l = await api.ListRefund(new ListRefundRequestModel { transaction = paid.data.id.ToString() });
            Live.Ok(l.status, l.message);
            Assert.NotEmpty(l.data);
        }
        [Fact] public async Task Create_basic() { var paid = await Live.NewCharge(); var r = await api.CreateRefund(paid.data.reference); Live.Ok(r.status, r.message); }
        [Fact] public async Task List() { var r = await api.ListRefund(); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveCharges
    {
        private readonly PaystackCharge api = new(Live.Key);

        [Fact] public async Task Card() { var p = await Live.Paid.Value; Assert.True(p.data.authorization.reusable); }

        [Fact]
        public async Task Bank_birthday_otp()
        {
            var r = await api.ChargePayment(new ChargePaymentRequestModel { email = Live.Email(), amount = "20000", bank = new ChargeBank { code = "057", account_number = "0000000000" } });
            Live.Ok(r.status, r.message);
            Assert.Equal("send_birthday", r.data.status);
            var b = await api.SubmitBirthday("1997-12-25", r.data.reference);
            Live.Ok(b.status, b.message);
            var o = await api.SubmitOtp("123456", r.data.reference);
            Live.Ok(o.status, o.message);
        }
        [Fact] public async Task Tokenize() { var r = await api.TokenizePayment(new TokenizePaymentRequestModel { email = Live.Email(), card = new Card { number = "4084084084084081", cvv = "408", expiry_month = 12, expiry_year = 2030 } }); Live.Ok(r.status, r.message); }
        [Fact] public async Task Pending() { var p = await Live.Paid.Value; var r = await api.CheckPendingCharge(p.data.reference); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveCustomers
    {
        private readonly PaystackCustomer api = new(Live.Key);

        [Fact]
        public async Task Lifecycle()
        {
            var c = await api.CreateCustomer(new CustomersModel { email = Live.Email(), first_name = "Sdk", last_name = "Test" });
            Live.Ok(c.status, c.message);
            var f = await api.FetchCustomer(c.data.customer_code);
            Live.Ok(f.status, f.message);
            Assert.Equal(c.data.customer_code, f.data.customer_code);
            var u = await api.UpdateCustomer(c.data.id, new CustomersModel { first_name = "Changed" });
            Live.Ok(u.status, u.message);
            Assert.Equal("Changed", u.data.first_name);
        }

        [Fact]
        public async Task Allow()
        {
            var c = await api.CreateCustomer(Live.Email());
            Live.Ok(c.status, c.message);
            var r = await api.White_BlacklistCustomer(c.data.customer_code, "allow");
            if (r == null) Assert.Skip("This Paystack account gets an empty 403 for set_risk_action.");
            Live.Ok(r.status, r.message);
        }
        [Fact] public async Task Create_basic() { var r = await api.CreateCustomer(Live.Email()); Live.Ok(r.status, r.message); }
        [Fact] public async Task List() { var r = await api.ListCustomers(); Live.Ok(r.status, r.message); }
        [Fact] public async Task List_paged() { var r = await api.ListCustomers(new CustomersListRequestModel { perPage = 1, page = 1 }); Live.Ok(r.status, r.message); Assert.True(r.data.Count <= 1); }
        [Fact] public async Task Deactivate_authorization() { var p = await Live.NewCharge(); var r = await api.DeactivateCustomerAuthorization(p.data.authorization.authorization_code); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LivePlansAndSubscriptions
    {
        private readonly PaystackPlan plans = new(Live.Key);
        private readonly PaystackSubscription subs = new(Live.Key);

        [Fact]
        public async Task Plan_lifecycle()
        {
            var p = await plans.CreatePlan(new PlanRequestModel { name = Live.Unique("plan"), amount = 50000, interval = "monthly" });
            Live.Ok(p.status, p.message);
            var f = await plans.FetchPlans(p.data.plan_code);
            Live.Ok(f.status, f.message);
            var u = await plans.UpdatePlan(p.data.plan_code, "renamed plan", 60000, "monthly");
            Live.Ok(u.status, u.message);
            Assert.Equal(60000, (await plans.FetchPlans(p.data.plan_code)).data.amount);
            var u2 = await plans.UpdatePlan(p.data.plan_code, new PlanRequestModel { name = "renamed again", amount = 70000, interval = "monthly" });
            Live.Ok(u2.status, u2.message);
        }
        [Fact] public async Task Plan_list() { var r = await plans.ListPlans(); Live.Ok(r.status, r.message); }
        [Fact] public async Task Plan_list_paged() { var r = await plans.ListPlans(new PlanListRequestModel { perPage = 1, page = 1 }); Live.Ok(r.status, r.message); }

        [Fact]
        public async Task Subscription_lifecycle()
        {
            var paid = await Live.NewCharge();
            var p = await plans.CreatePlan(Live.Unique("plan"), 50000, "monthly");
            Live.Ok(p.status, p.message);
            var s = await subs.CreateSubscription(paid.data.customer.customer_code, p.data.plan_code);
            Live.Ok(s.status, s.message);
            var d = await subs.DisableSubscription(s.data.subscription_code, s.data.email_token);
            Live.Ok(d.status, d.message);
        }
        [Fact]
        public async Task Subscription_fetch()
        {
            var paid = await Live.NewCharge();
            var p = await plans.CreatePlan(Live.Unique("plan"), 50000, "monthly");
            var s = await subs.CreateSubscription(paid.data.customer.customer_code, p.data.plan_code);
            Live.Ok(s.status, s.message);
            var f = await subs.FetchSubscription(s.data.subscription_code);
            Live.Ok(f.status, f.message);
            Assert.Equal(p.data.plan_code, f.data.plan.plan_code);
        }
        [Fact] public async Task Subscription_list() { var r = await subs.ListSubscription(); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LivePages
    {
        private readonly PaystackPage api = new(Live.Key);

        [Fact]
        public async Task Lifecycle()
        {
            var slug = Live.Unique("sdk");
            var c = await api.CreatePage(new PageRequestModel { name = "sdk page", slug = slug });
            Live.Ok(c.status, c.message);
            var f = await api.FetchPages(slug);
            Live.Ok(f.status, f.message);
            var u = await api.UpdatePage(slug, "sdk page 2", "changed", 50000, false);
            Live.Ok(u.status, u.message);
            Assert.False((await api.FetchPages(slug)).data.active);
        }
        [Fact] public async Task Create_basic() { var r = await api.CreatePage(Live.Unique("page")); Live.Ok(r.status, r.message); }
        [Fact] public async Task List() { var r = await api.ListPages(); Live.Ok(r.status, r.message); }
        [Fact] public async Task List_paged() { var r = await api.ListPages(new PageListRequestModel { perPage = 1, page = 1 }); Live.Ok(r.status, r.message); }
        [Fact] public async Task Slug() { var r = await api.CheckSlug(Live.Unique("slug")); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveInvoices
    {
        private readonly PaystackInvoice api = new(Live.Key);
        private static string Due => DateTime.UtcNow.AddDays(7).ToString("yyyy-MM-dd");
        private static async Task<string> Customer() { var c = await new PaystackCustomer(Live.Key).CreateCustomer(Live.Email()); Live.Ok(c.status, c.message); return c.data.customer_code; }

        [Fact]
        public async Task Lifecycle()
        {
            var customer = await Customer();
            var c = await api.CreateInvoice(new InvoiceRequestModel { customer = customer, due_date = Due, amount = 50000, description = "sdk test", draft = true, send_notification = false });
            Live.Ok(c.status, c.message);
            var code = c.data.request_code;
            var v = await api.ViewInvoice(code); Live.Ok(v.status, v.message);
            var u = await api.UpdateInvoice(code, new InvoiceRequestModel { customer = customer, due_date = Due, amount = 60000, description = "changed", draft = true, send_notification = false }); Live.Ok(u.status, u.message);
            var fin = await api.FinalizeInvoice(code, false); Live.Ok(fin.status, fin.message);
            var ver = await api.VerifyInvoice(code); Live.Ok(ver.status, ver.message);
            var a = await api.ArchiveInvoice(code); Live.Ok(a.status, a.message);
        }
        [Fact] public async Task Create_basic_and_notify() { var c = await api.CreateInvoice(await Customer(), Due, 50000); Live.Ok(c.status, c.message); var n = await api.SendNotification(c.data.request_code); Live.Ok(n.status, n.message); }
        [Fact] public async Task List() { var r = await api.ListInvoices(); Live.Ok(r.status, r.message); }
        [Fact] public async Task List_filtered() { var r = await api.ListInvoices(new InvoiceListRequestModel { currency = "NGN" }); Live.Ok(r.status, r.message); }
        [Fact] public async Task Totals() { var r = await api.InvoiceTotals(); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveMoneyOut
    {
        [Fact]
        public async Task Recipient_and_transfer()
        {
            var recipients = new PaystackTransferRecipient(Live.Key);
            var c = await recipients.CreateTransferRecipient(new TransferRecipientRequestModel { name = "Sdk Test", account_number = "1000000001", bank_code = "057", currency = "NGN" });
            Live.Ok(c.status, c.message);
            var t = await new PaystackTransfer(Live.Key).InitiateTransfer(10000, c.data.recipient_code);
            Live.OkOrNotAllowed(t.status, t.message);
            var f = await new PaystackTransfer(Live.Key).FetchTransfer(t.data.transfer_code);
            Live.Ok(f.status, f.message);
        }
        [Fact] public async Task Recipient_basic() { var r = await new PaystackTransferRecipient(Live.Key).CreateTransferRecipient("nuban", "Sdk Test", "1000000001", "057"); Live.Ok(r.status, r.message); }
        [Fact] public async Task Recipient_list() { var r = await new PaystackTransferRecipient(Live.Key).ListTransferRecipients(); Live.Ok(r.status, r.message); }
        [Fact] public async Task Transfer_list() { var r = await new PaystackTransfer(Live.Key).ListTransfers(); Live.Ok(r.status, r.message); }
        [Fact] public async Task Transfer_list_paged() { var r = await new PaystackTransfer(Live.Key).ListTransfers(new GeneralListRequestModel { perPage = 1, page = 1 }); Live.Ok(r.status, r.message); }
        [Fact]
        public async Task Bulk_transfer()
        {
            var c = await new PaystackTransferRecipient(Live.Key).CreateTransferRecipient("nuban", "Sdk Test", "1000000001", "057");
            Live.Ok(c.status, c.message);
            var r = await new PaystackTransfer(Live.Key).InitiateBulkTransfer(new List<TransferInitiationRequestModel> { new() { amount = 10000, recipient = c.data.recipient_code, reference = Live.Unique("bulk"), source = "balance", reason = "sdk test" } });
            Live.OkOrNotAllowed(r.status, r.message);
        }
        [Fact] public async Task Balance() { var r = await new PaystackTransfersControl(Live.Key).CheckBalance(); Live.Ok(r.status, r.message); }
        [Fact] public async Task Ledger() { var r = await new PaystackTransfersControl(Live.Key).CheckBalanceLedger(); Live.Ok(r.status, r.message); }
        [Fact] public async Task Settlements() { var r = await new PaystackSettlement(Live.Key).FetchSettlement(); Live.Ok(r.status, r.message); }
        [Fact] public async Task Settlements_filtered() { var r = await new PaystackSettlement(Live.Key).FetchSettlement(new SettlementRequestModel { from = DateTime.UtcNow.AddDays(-30), to = DateTime.UtcNow }); Live.Ok(r.status, r.message); }

        [Fact]
        public async Task Bulk_charge()
        {
            var api = new PaystackBulkCharge(Live.Key);
            var paid = await Live.Paid.Value;
            var c = await api.InitiateBulkCharge(new List<ChargePaymentRequestModel> { new() { authorization_code = paid.data.authorization.authorization_code, amount = "20000" } });
            Live.Ok(c.status, c.message);
            var f = await api.FetchBulkChargeBatch(c.data.batch_code); Live.Ok(f.status, f.message);
            var l = await api.FetchChargesInBatch(c.data.batch_code); Live.Ok(l.status, l.message);
        }
        [Fact] public async Task Bulk_charge_list() { var r = await new PaystackBulkCharge(Live.Key).ListBulkChargeBatches(); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveSubAccounts
    {
        private readonly PaystackSubAccount api = new(Live.Key);

        [Fact]
        public async Task Lifecycle()
        {
            var c = await api.CreateSubAccount(new SubAccountModel { business_name = Live.Unique("sub"), settlement_bank = "057", account_number = "0000000000", percentage_charge = 5.5f });
            Live.OkOrNotAllowed(c.status, c.message);
            var f = await api.FetchSubAccount(c.data.subaccount_code); Live.Ok(f.status, f.message);
            var u = await api.UpdateSubAccount(c.data.subaccount_code, "sdk renamed", "057", "0000000000", 6); Live.Ok(u.status, u.message);
        }
        [Fact] public async Task List() { var r = await api.ListSubAccounts(); Live.Ok(r.status, r.message); }
        [Fact] public async Task List_paged() { var r = await api.ListSubAccounts(new ListSubAccountsRequestModel { perPage = 1, page = 1 }); Live.Ok(r.status, r.message); }
    }

    [Trait("Category", "Live"), Collection("Live")]
    public class LiveMisc
    {
        [Fact] public async Task Banks() { var r = await new PaystackListedBanks(Live.Key).ListBanks(); Live.Ok(r.status, r.message); Assert.Contains(r.data, b => b.code == "057"); }
        [Fact] public async Task Card_bin() { var r = await new PaystackVerification(Live.Key).ResolveCardBin(539983); Live.Ok(r.status, r.message); }
        [Fact] public async Task Account_number() { var r = await new PaystackVerification(Live.Key).ResolveAccountNumber("1000000001", "057"); Live.OkOrNotAllowed(r.status, r.message); }

        /// <summary>Writes back the value it just read, so the account setting does not change.</summary>
        [Fact]
        public async Task Session_timeout()
        {
            var api = new PaystackControlPanel(Live.Key);
            var g = await api.FetchPaymentSessionTimeout(); Live.Ok(g.status, g.message);
            var u = await api.UpdatePaymentSessionTimeout(g.data.payment_session_timeout); Live.Ok(u.status, u.message);
            Assert.Equal(g.data.payment_session_timeout, u.data.payment_session_timeout);
        }
    }
}
