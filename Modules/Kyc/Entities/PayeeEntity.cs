using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Entities
{
    public class PayeeEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? FavouriteName { get; set; }
        public string? TransferType { get; set; }
        public string? AccountType { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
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
        public string? HolderName { get; set; }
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
        public string? BranchCode { get; set; }
        public string? BankCode { get; set; }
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
        public string? AnalyticsId { get; set; }
        public string? WalletSource { get; set; }
        public string? DigitallySigned { get; set; }
        public string? ProofType { get; set; }
        public string? OtherWallet { get; set; }
        public string? AddressType { get; set; }
        public string? RelationCode { get; set; }
        public string? BankCountry { get; set; }
        public string? BusinessRegistrationNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public string? BusinessType { get; set; }
        public string? PaymentType { get; set; }
        public string? PaymentInfo { get; set; }
        public string? DocType { get; set; }
        public string? DocFront { get; set; }
        public string? DocBack { get; set; }
        public string? DocNo { get; set; }
        public string? AppName { get; set; }
        public string? PaymentAccountType { get; set; }

        public Guid? BeneficiaryId { get; set; }
        public string? CaseId { get; set; }
        public string? PhoneCode { get; set; }
        public bool? StableCoinPayout { get; set; }
        public decimal? Amount { get; set; }
        public string? AMLProvider { get; set; }
        public string? AMLStatus { get; set; }
        public string? AMLRemarks { get; set; }
        public string? BankAddress { get; set; }
        public string? BankCity { get; set; }
        public string? BankPostalCode { get; set; }
        public string? RemittancePurpose { get; set; }
        public string? Street { get; set; }
        public decimal? Riskscore { get; set; }
        public bool? IsCoolingPeriod { get; set; }
        public bool IsOnTheGo { get; set; }
        public string? Walletsource { get; set; }
    }
}