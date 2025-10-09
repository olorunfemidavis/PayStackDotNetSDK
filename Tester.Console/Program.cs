using PayStackDotNetSDK.Methods.Refunds;
using PayStackDotNetSDK.Methods.Transactions;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Transactions;
using System;
using System.Threading.Tasks;

namespace Tester.ConsoleApp
{
    class Program
    {
        private static readonly string secretKey = "sk_test_f20e1eae3d1ebed0f3ecf3285daeb17d8ebf6535";

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Paystack SDK Test ===\n");

            var paystack = new PaystackTransaction(secretKey);

            // Step 1: Initialize transaction with metadata
            var metadata = new Metadata
            {
                CustomFields = new System.Collections.Generic.List<CustomField>
    {
        new CustomField("Customer ID", "CUST-2345", "12345"),
        new CustomField("Referrer", "Twitter Campaign", "Twitter")
    }
            };


            var response = await paystack.InitializeTransaction(new TransactionRequestModel
            {
                email = "customer@example.com",
                amount = 10000, // ₦100
                metadata = metadata
            });

            Console.WriteLine("\n=== Initialize Response ===");
            Console.WriteLine($"Status: {response.status}");
            Console.WriteLine($"Auth URL: {response.data.authorization_url}");
            Console.WriteLine($"Reference: {response.data.reference}");

            Console.WriteLine("\nOpen the authorization URL to complete the payment...");
            Console.ReadLine();

            // Step 2: Verify transaction
            var verifyResponse = await paystack.VerifyTransaction(response.data.reference);
            Console.WriteLine("\n=== Verify Response ===");
            Console.WriteLine($"Status: {verifyResponse.status}");
            Console.WriteLine($"Amount: {verifyResponse.data.amount}");
            Console.WriteLine($"Customer Email: {verifyResponse.data.customer.email}");

            // Step 3: Refund transaction
            var refundInstance = new PaystackRefund(secretKey);
            var refundResponse = await refundInstance.CreateRefund(verifyResponse.data.reference);

            Console.WriteLine("\n=== Refund Response ===");
            Console.WriteLine($"Status: {refundResponse.status}");
            Console.WriteLine($"Message: {refundResponse.message}");

            Console.WriteLine("\n✅ SDK Test Completed — Press any key to exit...");
            Console.ReadKey();
        }
    }
}
