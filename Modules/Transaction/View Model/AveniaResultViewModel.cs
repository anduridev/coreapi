namespace Core.API.Modules.Transaction.View_Model
{
    public class AveniaResultViewModel
    {
        public EventData? Event { get; set; }
    }
    public class EventData
    {
        public Guid Id { get; set; }
        public string? AccountId { get; set; }
        public string? Subscription { get; set; }
        public EventDataContent Data { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? EventType { get; set; }
    }

    public class EventDataContent
    {
        public TicketData Ticket { get; set; }                
        public KycAttempt Attempt { get; set; }              
        public string Type { get; set; }
    }

    public class TicketData
    {
        public string? Id { get; set; }
        public string ExternalId { get; set; }
        public Guid WorkspaceId { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
        public string FailureReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public QuoteData Quote { get; set; }
        public BrazilianFiatSenderInfo BrazilianFiatSenderInfo { get; set; }
        public BlockchainReceiverInfo BlockchainReceiverInfo { get; set; }
    }
    public class QuoteData
    {
        public string InputCurrency { get; set; }
        public string InputPaymentMethod { get; set; }
        public string InputAmount { get; set; }
        public string OutputCurrency { get; set; }
        public string OutputPaymentMethod { get; set; }
        public string OutputAmount { get; set; }
        public string MarkupCurrency { get; set; }
        public string MarkupAmount { get; set; }
        public string SendMethod { get; set; }
        public bool InputThirdParty { get; set; }
        public bool OutputThirdParty { get; set; }
        public string BasePrice { get; set; }
        public List<AppliedFee> AppliedFees { get; set; }
        public string PairName { get; set; }
        public string OutputBrCode { get; set; }
        public string TicketRefundId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class BlockchainReceiverInfo
    {
        public string WalletAddress { get; set; }
        public string WalletChain { get; set; }
        public string WalletMemo { get; set; }
        public string TxHash { get; set; }
    }
    public class BrazilianFiatSenderInfo
    {
        public string ReferenceLabel { get; set; }
        public string AdditionalData { get; set; }
        public string Name { get; set; }
        public string TaxId { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public string EndToEndId { get; set; }
    }
    public class AppliedFee
    {
        public string Type { get; set; }
        public string Description { get; set; }
        public string Amount { get; set; }
        public string Currency { get; set; }
        public bool Rebatable { get; set; }
    }
    public class KycAttempt
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? LevelName { get; set; }
        public KycSubmissionData? SubmissionData { get; set; }
        public string? Status { get; set; }
        public string? Result { get; set; }
        public string? ResultMessage { get; set; }
        public string? InternalRejectionReason { get; set; }
        public bool Retryable { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class KycSubmissionData
    {
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? CountryOfTaxId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? State { get; set; }
        public string? StreetAddress { get; set; }
        public string? TaxIdNumber { get; set; }
        public Guid? UploadedDocumentId { get; set; }
        public Guid? UploadedSelfieId { get; set; }
        public string? ZipCode { get; set; }
    }
    public class AveniaAccountInfoViewModel
    {
        public string Id { get; set; }
        public AccountInfoViewModel AccountInfo { get; set; }
        public List<WalletViewModel> Wallets { get; set; }
        public string PixKey { get; set; }
        public string BrCode { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class AccountInfoViewModel
    {
        public string Id { get; set; }
        public string CountrySubdivisionTaxResidence { get; set; }
        public string AccountType { get; set; }
        public string Name { get; set; }
        public string CountryTaxResidence { get; set; }
        public string IdentityStatus { get; set; }
        public string FullName { get; set; }
        public DateTime Birthdate { get; set; }
        public string TaxId { get; set; }
    }

    public class WalletViewModel
    {
        public string Id { get; set; }
        public string WalletAddress { get; set; }
        public string Chain { get; set; }
    }
}
