using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PayStackDotNetSDK.Methods.Banks;
using PayStackDotNetSDK.Methods.Plans;
using PayStackDotNetSDK.Methods.Transactions;
using PayStackDotNetSDK.Methods.TransferRecipients;
using PayStackDotNetSDK.Models.TransferRecipients;

namespace ConsoleSample
{
    /// <summary>
    /// Run with one of: banks, plans, pay, verify {reference}, recipient {account number} {bank code}
    /// </summary>
    internal static class Program
    {
        // Set the "paystack_test" environment variable to your Paystack test secret key. Never put a key in this file.
        private static readonly string Key = Environment.GetEnvironmentVariable("paystack_test");

        private static async Task<int> Main(string[] args)
        {
            if (string.IsNullOrWhiteSpace(Key))
            {
                Console.WriteLine("Set the paystack_test environment variable first.");
                return 1;
            }

            object response;
            switch (args)
            {
                case ["banks"]:
                    response = await new PaystackListedBanks(Key).ListBanks();
                    break;
                case ["plans"]:
                    response = await new PaystackPlan(Key).ListPlans();
                    break;
                case ["pay"]:
                    response = await new PaystackTransaction(Key).InitializeTransaction("customer@example.com", 500000);
                    break;
                case ["verify", var reference]:
                    response = await new PaystackTransaction(Key).VerifyTransaction(reference);
                    break;
                case ["recipient", var account, var bank]:
                    response = await new PaystackTransferRecipient(Key).CreateTransferRecipient(new TransferRecipientRequestModel
                    {
                        name = "Test User",
                        account_number = account,
                        bank_code = bank,
                        currency = "NGN"
                    });
                    break;
                default:
                    Console.WriteLine("Use: banks, plans, pay, verify {reference}, or recipient {account number} {bank code}");
                    return 1;
            }

            Console.WriteLine(JsonConvert.SerializeObject(response, Formatting.Indented));
            return 0;
        }
    }
}
