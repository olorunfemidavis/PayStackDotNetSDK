using PayStackDotNetSDK.Methods.Transactions;
using System.Web.Script.Serialization;

namespace Tester.Console
{
    class Program
    {
        // Set the "paystackkey" environment variable to your Paystack test secret key. Never put a key in this file.
        private static readonly string Key = System.Environment.GetEnvironmentVariable("paystackkey");

        static void Main(string[] args)
        {
            if (string.IsNullOrWhiteSpace(Key))
            {
                System.Console.WriteLine("Set the paystackkey environment variable first.");
                return;
            }
            System.Console.WriteLine("");


        }
        private static async void VerifyTransaction()
        {
            var paystackTransactionAPI = new PaystackTransaction(Key);
            var response = await paystackTransactionAPI.VerifyTransaction("T262788937392358");
            var json = new JavaScriptSerializer().Serialize(response);
            //contentDiv.InnerText = json;
        }
    }
}
