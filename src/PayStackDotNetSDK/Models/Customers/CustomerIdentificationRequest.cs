namespace PayStackDotNetSDK.Models.Customers
{
    public class CustomerIdentificationRequest
    {
        public string first_name { get; set; }
        public string middle_name { get; set; }
        public string last_name { get; set; }
        /// <summary>bank_account is the only type Paystack supports for now.</summary>
        public string type { get; set; } = "bank_account";
        public string value { get; set; }
        /// <summary>Two letter code, such as NG</summary>
        public string country { get; set; }
        public string bvn { get; set; }
        public string bank_code { get; set; }
        public string account_number { get; set; }
    }
}
