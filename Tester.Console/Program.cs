using PayStackDotNetSDK.Methods.Transactions;
using Newtonsoft.Json;

namespace Tester.Console
{
    class Program
    {
        // Set the "paystack_test" environment variable to your Paystack test secret key. Never put a key in this file.
        private static readonly string Key = System.Environment.GetEnvironmentVariable("paystack_test");

        static void Main(string[] args)
        {
            if (string.IsNullOrWhiteSpace(Key))
            {
                System.Console.WriteLine("Set the paystack_test environment variable first.");
                return;
            }
            System.Console.WriteLine("");


        }
        private static async void VerifyTransaction()
        {
            var paystackTransactionAPI = new PaystackTransaction(Key);
            var response = await paystackTransactionAPI.VerifyTransaction("T262788937392358");
            var json = JsonConvert.SerializeObject(response);
            //contentDiv.InnerText = json;
        }
    }
}
