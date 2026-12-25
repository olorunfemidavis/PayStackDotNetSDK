namespace PayStackDotNetSDK.Models.Charges
{
    public class SubmitAddressRequest
    {
        public string address { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string zip_code { get; set; }
        public string reference { get; set; }
    }
}
