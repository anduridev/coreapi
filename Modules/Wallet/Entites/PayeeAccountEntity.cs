using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Entites
{
    public class PayeeAccountEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? FavouriteName { get; set; }
        public string? TransferType { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }

        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? CurrencyType { get; set; }
        public string? AccNoorWalletAddress { get; set; }
        public string? WalletCode { get; set; }
        public string? Network { get; set; }
        public bool? IsAgree { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? Relation { get; set; }
        public string? BankName { get; set; }
        public string? SwiftRouteBICNumber { get; set; }

        public string? BankBranch { get; set; }
        public string? BIC { get; set; }
        public string? IBAN { get; set; }
        public string? ABARoutingCode { get; set; }
        public string? UKShortCode { get; set; }
        public string? ProviderType { get; set; }
        public string? Documents { get; set; }
        public string? AdminDocuments { get; set; }
        public string? RejectReason { get; set; }
        public string? WhiteListState { get; set; }
        public string? WhiteilstRemarks { get; set; }
        public string? UserCreated { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public RecordStatus? Status { get; set; }
        public Guid? BeneficiaryId { get; set; }
        public string? AppName { get; set; }
        public string? PaymentType { get; set; }
        public string? PaymentInfo { get; set; }
        public string? AccountType { get; set; }
        public bool? StableCoinPayout { get; set; }
        public bool? IsCoolingPeriod { get; set; }
        public bool? IsOnTheGo { get; set; }
        public string? HolderName { get; set; }
        public string? BranchCode { get; set; }
        public string? BankCode { get; set; }
        public string? BankAddress { get; set; }
        public string? BankCountry { get; set; }
    }
}
