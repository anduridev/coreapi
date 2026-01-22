using Newtonsoft.Json;

namespace Core.API.Modules.Wallet.ViewModel
{
    public class ProviderBalancesMasterDto
    {
        public decimal TotalUsdt { get; set; }  
        public decimal TotalUsd { get; set; }
        public List<ProviderBalanceDetailDto> Details { get; set; } = new();
    }

    public class ProviderBalanceDetailDto
    {


        public string Currency { get; set; } = default!;
        public string Provider { get; set; } = default!;
        public decimal Amount { get; set; }
        public decimal ConvertedAmount { get; set; } 
        public string ConvertedCurrency { get; set; } = default!;
    }

    public class ProviderBalanceApiResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public ProviderBalanceData Data { get; set; }
    }

    public class ProviderBalanceData
    {
        public decimal Balance { get; set; }
    }
    public class AveniaBalanceResponse
    {
        [JsonProperty("balances")]
        public Dictionary<string, string> Balances { get; set; } = new();
    }

    public class BrlBalances
    {
        public decimal Total { get; set; }
        public Dictionary<string, decimal> Coins { get; set; } = new();
    }
    public class ProviderSummary
    {
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public decimal DatabaseBalance { get; set; }
        public DateTime? LastFetchedDate { get; set; }
        public List<ProviderDetail> Details { get; set; }
    }

    public class ProviderDetail
    {
        public string Coin { get; set; }
        public string? Icon { get; set; }
        public decimal ProviderBalance { get; set; }
    }
}
