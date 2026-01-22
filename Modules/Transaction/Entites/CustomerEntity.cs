using Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class CustomerEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? BusinessName { get; set; }
        public string? AccountType { get; set; }
        public string? MemberShipType { get; set; }
        public string? VaultAccountId { get; set; }
        public string? SenderId { get; set; }
        public string? ReferralCode { get; set; }
        public Guid? ReferralCustomerId { get; set; }
        public decimal? ReferralPercentage { get; set; }
        public string? ReferralValue { get; set; }
        public bool? IsCustomCommission { get; set; }
        public bool? IsSubscribed { get; set; }
        public Guid? CommissionMasterId { get; set; }
        public string? AffiliateReferralCode { get; set; }
        public Guid? ParentId { get; set; }
        public string? AccountName { get; set; }
        public string? Reference { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneCode { get; set; }
        public string? PhoneNo { get; set; }
        public string? State { get; set; }
        public string? KYCState { get; set; }
        public string? KycRemarks { get; set; }
        public string? ReKYC { get; set; }
        public string? SecretKey { get; set; }
        public string? PaymentStatus { get; set; }
        public decimal? RegisteredAmount { get; set; }
        public virtual List<InvoiceEntity>? InvoiceEntities { get; set; }
    }
}
