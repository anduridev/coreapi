namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class ProductsEntity
    {
        public Guid Id { get; set; }
        public string? Type { get; set; }
        public string? Provider { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Network { get; set; }
        public string? CoinNetworkId { get; set; }
        public string? CurrencyType { get; set; }
        public string? Logo { get; set; }
        public string? AppName { get; set; }
        public bool? IsAutoSettlemet { get; set; }
        public bool? IsAutoSend { get; set; }

        public string? DfnsCoinNetwork { get; set; }
        public string? Explorer { get; set; }
        public List<string>? SupportedActions { get; set; }
        public string? BankFiatAccountId { get; set; }
        public string? DashBoardProvider { get; set; }
        public string? ManagedType { get; set; }
        public List<string>? SharedFeatures { get; set; }
        public string? ProviderId { get; set; }

    }
}
