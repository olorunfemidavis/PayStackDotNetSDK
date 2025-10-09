using PayStackDotNetSDK.Methods.Transactions;
using Newtonsoft.Json; // ✅ modern JSON serializer

namespace Tester.Console
{
    class Program
    {
        static async Task Main(string[] args)
        {
            System.Console.WriteLine("🔍 Verifying Paystack transaction...");

            await VerifyTransaction();

            System.Console.WriteLine("✅ Done. Press any key to exit...");
            System.Console.ReadKey();
        }

        private static async Task VerifyTransaction()
        {
            var paystackTransactionAPI = new PaystackTransaction("apikey/secret/key");

            var response = await paystackTransactionAPI.VerifyTransaction("T262788937392358");

            // ✅ Serialize the response object to JSON string
            var json = JsonConvert.SerializeObject(response, Formatting.Indented);

            // ✅ Print to console instead of web element
            System.Console.WriteLine(json);
        }
    }
}
