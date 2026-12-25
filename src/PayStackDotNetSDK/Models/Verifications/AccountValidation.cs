namespace PayStackDotNetSDK.Models.Verifications
{
    public class AccountValidationRequest
    {
        public string account_name { get; set; }
        public string account_number { get; set; }
        /// <summary>personal or business</summary>
        public string account_type { get; set; }
        public string bank_code { get; set; }
        /// <summary>Two letter code, such as ZA</summary>
        public string country_code { get; set; }
        /// <summary>identityNumber, passportNumber or businessRegistrationNumber</summary>
        public string document_type { get; set; }
        public string document_number { get; set; }
    }

    public class AccountValidation
    {
        public bool verified { get; set; }
        public string verificationMessage { get; set; }
        public bool? accountAcceptsDebits { get; set; }
        public bool? accountAcceptsCredits { get; set; }
        public bool? accountHolderMatch { get; set; }
        public bool? accountOpen { get; set; }
        public bool? accountOpenForMoreThanThreeMonths { get; set; }
    }
}
