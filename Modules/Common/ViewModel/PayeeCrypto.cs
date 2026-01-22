using Core.API.Modules.Common.ViewModel;
using Newtonsoft.Json;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class PayeeCrypto : Payee
    {
        public string? BusinessRegistrationNumber { get; set; }
        public string? BusinessType { get; set; }
        public string? WalletSource { get; set; }
        public string? Metadata { get; set; }
        public string? AnalyticsId { get; set; }
        public string? Note { get; set; }
        public string? Type { get; set; }
        public string? Hash { get; set; }
        public string? HolderName { get; set; }
        //public string? Email { get; set; }
        //public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? Street { get; set; }
        //public string? Country { get; set; }
        //public string? State { get; set; }
        //public string? City { get; set; }
        //public string? PostalCode { get; set; }
        public decimal? Amount { get; set; }
    }
    public class ExternalWalletsReqDto
    {
        public string address { get; set; }
        public string tag { get; set; }
    }
    public class ExternalReqDto
    {
        public string name { get; set; }
        public string customerRefId { get; set; }
    }

    public class ExternalWalletResponseDto
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("assets"  )]
        public List<ExternalWalletAssetDto> Assets { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }
    }

    public class ExternalWalletAssetDto
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        // Spec shows string for these; keep as string to avoid parse issues
        [JsonProperty("balance")]
        public string Balance { get; set; }

        [JsonProperty("lockedAmount")]
        public string LockedAmount { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("tag")]
        public string Tag { get; set; }

        [JsonProperty("activationTime")]
        public string ActivationTime { get; set; }
    }
    public class PayeeCryptoViewModel
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? CurrencyType { get; set; }
        public string? FavouriteName { get; set; }
        public string? BusinessType { get; set; }
        public string? BusinessRegistrationNumber { get; set; }
        public string? WalletCode { get; set; }
        public string? Network { get; set; }
        public string? AccNoorWalletAddress { get; set; }
        public string? WhiteilstRemarks { get; set; }
        public string? UserCreated { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public RecordStatus Status { get; set; }
        public string? AddressType { get; set; }
        public string? WalletSource { get; set; }
        public string? OtherWallet { get; set; }
        public string? AnalyticsId { get; set; }
        public string? PaymentType { get; set; }
        public bool? IsCoolingPeriod { get; set; }
        public string? WhiteListState { get; set; }
        public string? AMLStatus { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhoneCode { get; set; }
        public string? BusinessName { get; set; }
        public string? Address { get; set; }
        public string? Street { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? AccountType { get; set; }
        public decimal? Amount { get; set; }
        public string? WhiteListRemarks { get; set; }
        public string? MiddleName { get; set; }
        public string? HolderName { get; set; }
    }

    public class PayeeCryptoDetails
    {
        public Dictionary<string, string>? RecipientDetailsData { get; set; }
        public Dictionary<string, string>? AddressDetailsData { get; set; }
        public Dictionary<string, string>? WalletDetails { get; set; }
        public string? Note { get; set; }
    }

    public class JsonField
    {
        public string field { get; set; } = string.Empty;
        public string label { get; set; } = string.Empty;
        public bool isEnable { get; set; }
    }

    public class JsonConfig
    {
        public List<JsonField> recipient { get; set; } = new List<JsonField>();
        public List<JsonField> address { get; set; } = new List<JsonField>();
    }
}
