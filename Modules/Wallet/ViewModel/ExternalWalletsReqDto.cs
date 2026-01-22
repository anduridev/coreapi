using Newtonsoft.Json;

namespace Core.API.Modules.Wallet.ViewModel
{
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

        [JsonProperty("assets")]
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
}
