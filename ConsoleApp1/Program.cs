using PayStackDotNetSDK.Methods.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using PayStackDotNetSDK.Methods.TransferRecipients;
using PayStackDotNetSDK.Models.TransferRecipients;

namespace ConsoleApp1
{
    class Program
    {
        // Set the "paystackkey" environment variable to your Paystack test secret key. Never put a key in this file.
        private static readonly string Key = System.Environment.GetEnvironmentVariable("paystackkey");

        static void Main(string[] args)
        {
            if (string.IsNullOrWhiteSpace(Key))
            {
                Console.WriteLine("Set the paystackkey environment variable first.");
                return;
            }
            // VerifyTransaction();
            CreateTransferRecipient();
            Console.ReadKey();
        }
        private static async void VerifyTransaction()
        {
            var paystackTransactionAPI = new PaystackTransaction(Key);
            var response = await paystackTransactionAPI.VerifyTransaction("reference");
            var json = new JavaScriptSerializer().Serialize(response);
            Console.WriteLine(json);
        }

        private static async void CreateTransferRecipient()
        {
            PaystackTransferRecipient transferRecipient = new PaystackTransferRecipient(Key);
            TransferRecipientRequestModel requestModel = new TransferRecipientRequestModel {
                 account_number = "", bank_code = "",  name="", description= "Test User",
                  currency = "NGN"
            };
            var response = await transferRecipient.CreateTransferRecipient(requestModel);
            var json = new JavaScriptSerializer().Serialize(response);
            Console.WriteLine(json);
        }
    }
}
