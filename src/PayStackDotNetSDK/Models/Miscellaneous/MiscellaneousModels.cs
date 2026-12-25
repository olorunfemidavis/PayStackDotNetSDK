namespace PayStackDotNetSDK.Models.Miscellaneous
{
    public class Country
    {
        public long id { get; set; }
        public string name { get; set; }
        public string iso_code { get; set; }
        public string default_currency_code { get; set; }
        public string calling_code { get; set; }
        public bool active_for_dashboard_onboarding { get; set; }
        public bool pilot_mode { get; set; }
        public object integration_defaults { get; set; }
        /// <summary>Currencies, features and payment methods for the country</summary>
        public object relationships { get; set; }
    }

    public class State
    {
        public string name { get; set; }
        public string slug { get; set; }
        public string abbreviation { get; set; }
    }
}
