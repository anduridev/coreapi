using Newtonsoft.Json;

namespace Core.API.Modules.Common.ViewModel
{
    public class FiatRepublicPayee
    {
        public PayeeAddress address { get; set; }
        public BankDetails bankDetails { get; set; }
        public string currency { get; set; }
        public string type { get; set; }
        public string endUserId { get; set; }
        public string name { get; set; }
        public string dob { get; set; }
        public string abaRouteCodes { get; set; }
    }
    public class AdditionalDetails
    {
        public string DOB { get; set; }
    }
    public class BankDetails
    {
        public string accountNumber { get; set; }
        public string bic { get; set; }
        public string iban { get; set; }
        public string bankAddressCountry { get; set; }
        public string bankName { get; set; }
        public string bankAddressLine1 { get; set; }
        public string bankAddressCity { get; set; }
        public string bankAddressPostalCode { get; set; }
        public string accountType { get; set; }
    }
    public class PayeeRoutingCodes
    {
        public string type { get; set; }
        public string value { get; set; }
    }
    public class PayeeAddress
    {
        public string line1 { get; set; }
        public string line2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string postalCode { get; set; }
        public string country { get; set; }
    }
    public class KrakenResponse
    {
        public string id { get; set; }
        public string status { get; set; }
        public bool isUploadSuccessful { get; set; }
        public string ResponseJson { get; set; }
    }

    public class ExternalWalletResponse
    {
        [JsonProperty("id")]
        public string id { get; set; }
        [JsonProperty("balance")]
        public decimal balance { get; set; }
        [JsonProperty("lockedAmount")]
        public decimal lockedAmount { get; set; }
        [JsonProperty("status")]
        public string status { get; set; }
        [JsonProperty("remarks")]
        public string remarks { get; set; }
        [JsonProperty("message")]
        public string message { get; set; }
    }

    public class ErrorResponse
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }
    }
}
