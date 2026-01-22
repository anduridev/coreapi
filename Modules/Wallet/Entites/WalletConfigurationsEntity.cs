namespace Core.API.Modules.Wallet.Entites
{
    public class WalletConfigurationsEntity
    {
        public Guid Id { get; set; }
        public string? Provider { get; set; }
        public string? WalletCode { get; set; }
        public string? Network { get; set; }
        public string? WalletName { get; set; }
        public string? CoinNetworkId { get; set; }
        public string? CurrencyType { get; set; }
        public string? Logo { get; set; }
        public int? Status { get; set; }
        public decimal? SelfSignedMinValue { get; set; }
        public decimal? SelfSignedMaxValue { get; set; }
        public string? SelfSignedToAddress { get; set; }
        public bool? IsNativeCoin { get; set; }
        public string? UtilaNetwork { get; set; }
        public string? ProviderGasCoinId { get; set; }
    }
}
