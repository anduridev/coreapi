namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class CustomerScreensVm
    {
        public decimal? TotalAmount { get; set; }
        public string? BaseCurrency { get; set; }
        public CryptoViewModel? Crypto { get; set; }
        public CardModel? Cards { get; set; }
        public AccountsViewModel? Accounts { get; set; }
        public PaymentsModel? Payments { get; set; }
        public VaultsViewModel? Vaults { get; set; }
    }

    public class CryptoViewModel
    {
        public decimal? TotalAmount { get; set; }
        public string? BaseCurrency { get; set; }
        public int NoOfCoins { get; set; }
        public decimal? CryptoAmount { get; set; }
        public string? CryptoCurrency { get; set; }
    }
    public class CardModel
    {
        public decimal? TotalAmount { get; set; }
        public string? BaseCurrency { get; set; }
        public int NoOfCoins { get; set; }
    }

    public class AccountsViewModel
    {
       public decimal? TotalAmount { get; set; }
        public string? BaseCurrency { get; set; }
        public string? CoinNames { get; set; }
        public int NoOfCoins { get; set; }

    }
    public class PaymentsModel
    {
        public decimal? TotalAmount { get; set; }
        public string? BaseCurrency { get; set; }
        public int NoOfCoins { get; set; }
    }
    public class VaultsViewModel
    {
        public decimal? TotalAmount { get; set; }
        public string? BaseCurrency { get; set; }
        public decimal? CryptoAmount { get; set; }
    }
}