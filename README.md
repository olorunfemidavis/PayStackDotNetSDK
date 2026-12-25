# PayStackDotNetSDK

[![NuGet](https://img.shields.io/nuget/vpre/PayStackDotNetSDK)](https://www.nuget.org/packages/PayStackDotNetSDK) [![Release](https://img.shields.io/github/v/release/olorunfemidavis/PayStackDotNetSDK?include_prereleases)](https://github.com/olorunfemidavis/PayStackDotNetSDK/releases)

A .NET library for the [Paystack](https://paystack.com) API. Take payments, issue refunds, run subscriptions, send transfers and check webhooks from C#.

Works with .NET Framework 4.6.1 or higher, and with .NET Core 2.0 up to .NET 11.

## Install

```
dotnet add package PayStackDotNetSDK
```

## Your API key

Get your keys from the Developers page of your Paystack dashboard. Use the test key (`sk_test_`) while you build, and the live key (`sk_live_`) only in production.

Keep the key out of your code. The examples here read it from an environment variable:

```csharp
var key = Environment.GetEnvironmentVariable("paystack_key");
```

## Take a payment

Amounts are in the smallest unit of the currency, so 500000 kobo is ₦5,000.

```csharp
using PayStackDotNetSDK.Methods.Transactions;
using PayStackDotNetSDK.Models.Transactions;

var transactions = new PaystackTransaction(key);

var payment = await transactions.InitializeTransaction(new TransactionRequestModel
{
    email = "customer@example.com",
    amount = 500000,
    reference = "order-1001",
    callback_url = "https://example.com/paid",
    metadata = new Metadata
    {
        extra = new Dictionary<string, object> { ["cart_id"] = 398 }
    }
});

if (payment.status)
{
    // Send the customer here to pay.
    var checkoutPage = payment.data.authorization_url;
}
else
{
    Console.WriteLine(payment.message);
}
```

When the customer returns, check the payment before you give them anything:

```csharp
var result = await transactions.VerifyTransaction("order-1001");

if (result.status && result.data.status == "success" && result.data.amount == 500000)
{
    var cartId = result.data.metadata.extra["cart_id"];
    // Paid in full.
}
```

`result.status` only says that the request worked. `result.data.status` says whether the customer paid.

## Charge a returning customer

A successful card payment gives you an authorization code that you can charge again:

```csharp
if (result.data.authorization.reusable)
{
    var charge = await transactions.ChargeAuthorization(
        result.data.authorization.authorization_code,
        result.data.customer.email,
        250000);
}
```

## Refund a payment

```csharp
using PayStackDotNetSDK.Methods.Refunds;
using PayStackDotNetSDK.Models.Refunds;

var refund = await new PaystackRefund(key).CreateRefund(new CreateRefundRequestModel
{
    transaction = "order-1001",
    amount = 100000,
    merchant_note = "Item out of stock"
});
```

To refund the full amount, use `CreateRefund("order-1001")`.

## Split a payment

Share a payment between your account and a subaccount:

```csharp
using System.Collections.Generic;
using PayStackDotNetSDK.Methods.Splits;
using PayStackDotNetSDK.Methods.Transactions;
using PayStackDotNetSDK.Models.Splits;
using PayStackDotNetSDK.Models.Transactions;

var split = await new PaystackSplit(key).CreateSplit(new SplitRequest
{
    name = "Shop and rider",
    type = "percentage",
    currency = "NGN",
    subaccounts = new List<SplitShare> { new SplitShare { subaccount = "ACCT_xxx", share = 20 } }
});

var payment = await new PaystackTransaction(key).InitializeTransaction(new TransactionRequestModel
{
    email = "customer@example.com",
    amount = 500000,
    split_code = split.data.split_code
});
```

## Give a customer an account number

```csharp
using PayStackDotNetSDK.Methods.DedicatedAccounts;
using PayStackDotNetSDK.Models.DedicatedAccounts;

var account = await new PaystackDedicatedAccount(key).CreateDedicatedAccount(new DedicatedAccountRequest
{
    customer = "CUS_xxx",
    preferred_bank = "wema-bank" // use "test-bank" with a test key
});

if (account.status)
{
    // Show account.data.bank.name and account.data.account_number to the customer.
}
```

Paystack must approve your business for this feature first.

## Webhooks

Paystack calls your webhook when something happens, such as a payment. Check that the call really came from Paystack before you use it. Always pass the raw request body, before any JSON parsing.

```csharp
using PayStackDotNetSDK.Helpers;

app.MapPost("/paystack/webhook", async (HttpRequest request) =>
{
    using var buffer = new MemoryStream();
    await request.Body.CopyToAsync(buffer);
    var body = buffer.ToArray();

    if (!PaystackWebhook.VerifyLegacy(body, request.Headers[PaystackWebhook.LegacySignatureHeader], key))
        return Results.Unauthorized();

    var webhook = PaystackWebhook.Parse(body);
    if (webhook.Event == "charge.success")
    {
        var paid = webhook.ReadData<PayStackDotNetSDK.Models.Transactions.Data>();
        // Paystack can send the same event twice. Skip references you have already handled.
    }
    return Results.Ok();
});
```

If you created a webhook signing secret (`whsec_`) in your dashboard, your events also carry a newer header. Prefer it, because it also stops old events from being sent again:

```csharp
var genuine = PaystackWebhook.Verify(body, request.Headers[PaystackWebhook.SignatureHeader], signingSecret);
```

## What is covered

Create the class with your key, then call its methods. Every method is async and returns `status`, `message` and, for most calls, `data`.

| Paystack feature | Class | Namespace |
|---|---|---|
| Transactions | `PaystackTransaction` | `PayStackDotNetSDK.Methods.Transactions` |
| Charges | `PaystackCharge` | `PayStackDotNetSDK.Methods.Charges` |
| Bulk charges | `PaystackBulkCharge` | `PayStackDotNetSDK.Methods.BulkCharges` |
| Refunds | `PaystackRefund` | `PayStackDotNetSDK.Methods.Refunds` |
| Customers | `PaystackCustomer` | `PayStackDotNetSDK.Methods.Customers` |
| Plans | `PaystackPlan` | `PayStackDotNetSDK.Methods.Plans` |
| Subscriptions | `PaystackSubscription` | `PayStackDotNetSDK.Methods.Subscription` |
| Payment requests (invoices) | `PaystackInvoice` | `PayStackDotNetSDK.Methods.Invoices` |
| Payment pages | `PaystackPage` | `PayStackDotNetSDK.Methods.Pages` |
| Subaccounts | `PaystackSubAccount` | `PayStackDotNetSDK.Methods.Subaccounts` |
| Settlements | `PaystackSettlement` | `PayStackDotNetSDK.Methods.Settlements` |
| Transfer recipients | `PaystackTransferRecipient` | `PayStackDotNetSDK.Methods.TransferRecipients` |
| Transfers | `PaystackTransfer` | `PayStackDotNetSDK.Methods.Transfers` |
| Balance and transfer OTP | `PaystackTransfersControl` | `PayStackDotNetSDK.Methods.TransfersControls` |
| Account and card checks | `PaystackVerification` | `PayStackDotNetSDK.Methods.Verifications` |
| Banks | `PaystackListedBanks` | `PayStackDotNetSDK.Methods.Banks` |
| Payment session timeout | `PaystackControlPanel` | `PayStackDotNetSDK.Methods.ControlPanels` |
| Transaction splits | `PaystackSplit` | `PayStackDotNetSDK.Methods.Splits` |
| Dedicated virtual accounts | `PaystackDedicatedAccount` | `PayStackDotNetSDK.Methods.DedicatedAccounts` |
| Direct debit | `PaystackDirectDebit` | `PayStackDotNetSDK.Methods.DirectDebits` |
| Disputes | `PaystackDispute` | `PayStackDotNetSDK.Methods.Disputes` |
| Preauthorization (South Africa) | `PaystackPreauthorization` | `PayStackDotNetSDK.Methods.Preauthorizations` |
| Webhook endpoints | `PaystackWebhookEndpoint` | `PayStackDotNetSDK.Methods.Webhooks` |
| Webhook events and resends | `PaystackWebhookEvent` | `PayStackDotNetSDK.Methods.Webhooks` |
| Countries and states | `PaystackMiscellaneous` | `PayStackDotNetSDK.Methods.Miscellaneous` |
| Terminals | `PaystackTerminal` | `PayStackDotNetSDK.Methods.Terminals` |
| Virtual terminals | `PaystackVirtualTerminal` | `PayStackDotNetSDK.Methods.VirtualTerminals` |
| Products | `PaystackProduct` | `PayStackDotNetSDK.Methods.Products` |
| Storefronts | `PaystackStorefront` | `PayStackDotNetSDK.Methods.Storefronts` |
| Orders | `PaystackOrder` | `PayStackDotNetSDK.Methods.Orders` |
| Apple Pay domains | `PaystackApplePay` | `PayStackDotNetSDK.Methods.ApplePay` |
| Webhook checks | `PaystackWebhook` | `PayStackDotNetSDK.Helpers` |

Some features need approval from Paystack or work only in some countries. When yours is not allowed, `status` is false and `message` says why.

The [Paystack API reference](https://paystack.com/docs/api/) explains every field.

## Good to know

- Amounts are `int` in most models, so a single value above 2,147,483,647 kobo (about ₦21.4 million) cannot be read.
- `PublishStorefront` changes your live account, even when you use a test key.
- `CheckAuthorization` no longer works, because Paystack removed that feature.
- Fetch a customer by email or customer code. Paystack no longer accepts the numeric id.

## What changed

See the [changelog](https://github.com/olorunfemidavis/PayStackDotNetSDK/wiki/Changelog).

## Repository layout

| Folder | What is in it |
|---|---|
| `src/PayStackDotNetSDK` | The library |
| `tests/PayStackDotNetSDK.Tests` | Offline and live tests |
| `samples/ConsoleSample` | Small command line sample on .NET 11 |
| `samples/WebFormsSample` | ASP.NET Web Forms sample on .NET Framework 4.8 |

## Build and test

You need the .NET 11 SDK. `WebFormsSample` also needs Visual Studio on Windows.

```
dotnet test tests/PayStackDotNetSDK.Tests --filter "Category!=Live"
```

To also run the live tests, set the `paystack_test` environment variable to your `sk_test_` key and leave out the filter. They create test customers, plans, charges and refunds in that account. Live keys are refused.

The samples read the same variable:

```
dotnet run --project samples/ConsoleSample -- banks
```

## Help

Found a problem or need something that is missing? [Open an issue](https://github.com/olorunfemidavis/PayStackDotNetSDK/issues).

## Credits and license

By [Olorunfemi Davis](https://github.com/olorunfemidavis). Some parts came from [Paystack.Net.SDK](https://github.com/developerslearnit/Paystack.Net.SDK) by Mark Adesina.

[MIT License](LICENSE).
