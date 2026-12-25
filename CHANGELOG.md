# Changelog

All changes that matter to users of the package, newest first.

## 1.5.0-rc (2026-12-25)

A pre-release with fixes for calls that no longer worked against Paystack, plus most of the newer Paystack features. Please try it and report problems before 1.5.0.

### New

- Transaction splits, dedicated virtual accounts, direct debit, disputes and preauthorization
- Terminals, virtual terminals, products, storefronts, orders and Apple Pay domains
- Webhooks: check that a webhook came from Paystack, manage endpoints, and look at or resend events
- Partial debit, verify transfer, more transfer recipient calls, retry refund, validate customer, submit address, settlement transactions, subscription card update links, countries and states
- Metadata takes any fields you like, through `extra`
- Targets .NET Standard 2.0 and .NET 11

### Fixed

- Reading refunds, metadata and large transaction ids
- Transfer OTP calls went to the wrong address
- Dates in list filters no longer depend on the computer's language
- Newtonsoft.Json is now 13.0.3, which fixes a known security problem

### Changes that may need small edits in your code

These calls already failed against Paystack, so their types had to change:

- `CreateRefund`: `data.transaction` is now an object. Use `data.transaction.id`.
- `FetchRefund` and `ListRefund`: `transaction` is now `long`.
- `ListSubscription` returns `SubscriptionListModel`, and `FetchSubscription` returns `SubscriptionFetchModel`.
- `FinalizeInvoice` returns `InvoiceUpdateResponseModel`.
- Balance ledger: `id` and `model_row` are now `long`.

### Not tested against Paystack yet

Creating splits, virtual accounts, disputes, preauthorization, partial debit, terminals and virtual terminals were only checked offline, because the test account cannot use them.

`PublishStorefront` changes your live account, even when you use a test key.


## 1.4.5-rc (2024-02-22)

- Reads more of the transaction response
- Works with .NET 6

## 1.4.4-rc (2023-06-02)

- Project upgrade and small changes

## 1.4.4 (2018-11-14)

- Fix for GET calls

## 1.4.3 (2018-06-11)

- Fix for GET calls

## 1.4.0 to 1.4.2 (2018-06-08 to 2018-06-10)

- Some methods renamed, and fixes to models
- Examples added on GitHub

## 1.2.0 and 1.3.0 (2018-06-07)

- Most of the Paystack API at the time

## 1.0.0 (2018-06-04)

- First release

Versions before 1.5.0-rc had no changelog. Their entries come from the NuGet release notes and the commit history.
