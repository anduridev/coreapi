using Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class CustomerWallet
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid WalletId { get; set; }
        public Guid? ProductId { get; set; }
        //public Guid? MerchantId { get; set; }
        public string? Network { get; set; }
        public string? AccNoOrCryptoAddress { get; set; }
        public string? CoinNetworkId { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }
        public string? Type { get; set; }
        public string? Provider { get; set; }
        public string? CardType { get; set; }
        public string? ProductName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? Status { get; set; }
        public string? AccountId { get; set; }
        public string? Logo { get; set; }
        public string? State { get; set; }
        public string? CurrencyType { get; set; }
        public string? CardTradeNo { get; set; }
        public string? DfnsCoinNetwork { get; set; }
        public string? ContractAddress { get; set; }
        public string? ProviderProgramId { get; set; }
        public string? BankVAId { get; set; }
        public string? BankStatus { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? BIC { get; set; }
        public Guid? AssignedTo { get; set; }
        public virtual List<InvoiceEntity>? Invoices { get; set; }
        public string? BankReferenceId { get; set; }
        public string? Resonforcancelation { get; set; }
        public string? BankDetails { get; set; }
        public string? BBAN { get; set; }
        public string? ChainId { get; set; }
        public string? AdminState { get; set; }
        public bool? IHaveCard { get; set; }
        public string? RainDepositAddress { get; set; }
        public string? DailyLimit { get; set; }
        public string? Frequency { get; set; }
        public string? CardsReferenceId { get; set; }
        public Guid? ShippingAddressId { get; set; }
        public decimal? PatchFee { get; set; }
        public string? EnvelopeNumber { get; set; }
        public string? ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString();

    }
}
