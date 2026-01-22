using System.ComponentModel.DataAnnotations;
using System;
using System.Text.Json.Serialization;
using Newtonsoft.Json.Converters;
using Yellowblock.Utils;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Entities
{
    public class CustomerEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public string? Title { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? BusinessName { get; set; }
        public string? FullName { get; set; }
        public string? Gender { get; set; }
        public DateTime? DOB { get; set; }
        public string? Country { get; set; }
        public string? PhoneCode { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public bool? IsEmailVerified { get; set; }
        public DateTime? IncorporationDate { get; set; }
        public string? WebsiteUrls { get; set; }
        public string? AccountType { get; set; }
        public string? Role { get; set; }
        public string? State { get; set; }
        public string? VaultAccountId { get; set; }
        public string? Mnemonic { get; set; }
        public string? WalletAddress { get; set; }
        public string? SenderId { get; set; }
        public string? PaymentAddress { get; set; }
        public Guid? AccountManager { get; set; }
        public int? CustomerSteps { get; set; }
        public string? KYCState { get; set; }
        public string? SecretKey { get; set; }
        public string? Reference { get; set; }
        public string? ReferralCode { get; set; }
        public Guid? ReferralCustomerId { get; set; }
        public string? ReferralLogo { get; set; }
        public decimal? ReferralPercentage { get; set; }
        public string? ReferralValue { get; set; }
        public bool? IsCustomCommission { get; set; }
        public Guid? RoleId { get; set; }
        public decimal? SecurityPercentage { get; set; }
        public string? SecurityLevel { get; set; }
        public string? ProfilePic { get; set; }
        public string? Language { get; set; }
        public string? Currency { get; set; }
        public string? Theme { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UserCreated { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public string? MemberShipType { get; set; }
        public string? KycLevel { get; set; }
        [Required]
        [JsonConverter(typeof(StringEnumConverter))]
        public RecordStatus Status { get; set; }
        public Guid? CommissionMasterId { get; set; }
        public bool? IsSubscribed { get; set; }
        public string? AffiliateReferralCode { get; set; }
        public Guid? ParentId { get; set; }
        public string? Position { get; set; }
        public decimal? PVPoints { get; set; }
        public decimal? Amount { get; set; }
        public Guid? PlacementAccId { get; set; }
        public string? Web3AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? AMLStatus { get; set; }
        public bool? ISTp { get; set; }
        public virtual List<AddressEntity>? AddressEntities { get; set; }
        public int? MaxEmailVerificationAttempts { get; set; }
        public int? MaxPhoneVerificationAttempts { get; set; }
        public string? ReKYC { get; set; }
        public string? KycRemarks { get; set; }
        public string? RiskLevel { get; set; }
        public string? PooledAccount { get; set; }
        public string? DocumentState { get; set; }
        public string? PaymentStatus { get; set; }
        public string? ReferralLink { get; set; }

    }
}
