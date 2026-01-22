using System;

namespace NeoBankContainers.Services.Core.API.Modules.Team.ViewModels
{
    public class Referral  // old class - ReferralsDto
    {
        public Guid Id { get; set; }
        public string? RefId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public DateTime? RegisteredDate { get; set; }
        public string? Status { get; set; }
        public string? State { get; set; }
        public string? ProfileImage { get; set; }
    }
    public class ReferralKpi //ReferralsKpis --> old
    {
        public string? Name { get; set; }
        public string? Value { get; set; }
        public bool IsCount { get; set; }
        public bool? IsShowReferral { get; set; }
    }

    public class ReferrerTransaction //ReferrerTransactions --> old
    {
        public Guid Id { get; set; }
        public string? TransactionId { get; set; }
        public DateTime? Date { get; set; }
        public string? TxSource { get; set; }
        public string? Type { get; set; }
        public string? Currency { get; set; }
        public string? Network { get; set; }
        public string? Status { get; set; }
        public decimal? Amount { get; set; }
    }

    public class ReferrelsTransaction 
    {
        public Guid Id { get; set; }
        public string? TransactionId { get; set; }
        public string? Action { get; set; }
        public decimal? TransactionAmount { get; set; }
        public string? Wallet { get; set; }
        public string? Network { get; set; }
        public decimal? ReferralAmount { get; set; }
        public string? Status { get; set; }
    }



    public class ReferralProfile //ProfileVM
    {
        public Guid Id { get; set; }
        public string? CustomerId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }
        public string? IdIssuranceCountry { get; set; }
        public string? Country { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? FrontIdPhoto { get; set; }
        public string? HandHoldingPhoto { get; set; }
        public string? SingaturePhoto { get; set; }
        public long? EmergencyContact { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? Imageurl { get; set; }
        public string? AccountType { get; set; }
        public string? MembershipType { get; set; }
        public string? ProfileImage { get; set; }
        public string? BackDocImage { get; set; }

        public decimal? ReferralCommission { get; set; }
        public string? ReferralCode { get; set; }
        public string? CustomerReferralFullName { get; set; }
        public string? CustomerReferralUserName { get; set; }
        public string? CustomerState { get; set; }
    }
}
