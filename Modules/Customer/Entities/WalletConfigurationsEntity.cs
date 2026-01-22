namespace Core.API.Modules.Customer.Entities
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
        public bool? IsDefault { get; set; }
    }
}