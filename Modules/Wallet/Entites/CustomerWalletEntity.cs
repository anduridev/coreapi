using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Entites
{
    public class CustomerWalletEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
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
        public string? ProviderProgramId { get; set; }
        public string? AccountHolderStatus { get; set; }
        public string? AccountId { get; set; }
        public string? BBAN { get; set; }
        public string? BIC { get; set; }
        public string? BankCountry { get; set; }
        public string? BankStatus { get; set; }
        public int? Status { get; set; }
        public string? Resonforcancelation { get; set; }
        public string? Logo { get; set; }
        public string? State { get; set; }

        public string? CurrencyType { get; set; }
        public string? CardTradeNo { get; set; }

        public int? Recorder { get; set; }
        public Guid? AddressId { get; set; }
        public Guid? AssignedTo { get; set; }
        public string? EnvelopeNumber { get; set; }
        public string? AdminState { get; set; }
        public bool? IHaveCard { get; set; }
        public string? AdditioanldocforActiveCard { get; set; }
        public string? AppName { get; set; }

        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsDefault { get; set; }
        public string? DfnsCoinNetwork { get; set; }
        public string? ContractAddress { get; set; }
        public string? BankVAId { get; set; }
        public string? Frequency { get; set; }
        public decimal? DailyLimit { get; set; }
        public string? BankDetails { get; set; }
        public string? KycState { get; set; }
        public decimal? HoldAmount { get; set; }
        [ConcurrencyCheck]
        public string? ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString();

        public virtual List<TransactionEntity>? TransactionEntities { get; set; }
        public virtual CustomerWalletMasterEntity? CustomerWalletMasterEntity { get; set; }
    }
}