using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
{
    public class CustomerMapping : IEntityTypeConfiguration<CustomerEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerEntity> builder)
        {
            builder.ToTable("Customer", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(ci => ci.UserId);
            builder.Property(ci => ci.UserName);
            builder.Property(ci => ci.Title);
            builder.Property(ci => ci.FirstName);
            builder.Property(ci => ci.MiddleName);
            builder.Property(ci => ci.LastName);
            builder.Property(ci => ci.BusinessName);
            builder.Property(ci => ci.FullName);
            builder.Property(ci => ci.Gender);
            builder.Property(ci => ci.DOB);
            builder.Property(ci => ci.Country);
            builder.Property(ci => ci.PhoneCode);
            builder.Property(ci => ci.PhoneNo);
            builder.Property(ci => ci.Email);
            builder.Property(ci => ci.IsEmailVerified);
            builder.Property(ci => ci.IncorporationDate);
            builder.Property(ci => ci.WebsiteUrls);
            builder.Property(ci => ci.AccountType);
            builder.Property(ci => ci.Role);
            builder.Property(ci => ci.State);
            builder.Property(ci => ci.VaultAccountId);
            builder.Property(ci => ci.Mnemonic);
            builder.Property(ci => ci.WalletAddress);
            builder.Property(ci => ci.SenderId);
            builder.Property(ci => ci.PaymentAddress);
            builder.Property(ci => ci.AccountManager);
            builder.Property(ci => ci.CustomerSteps);
            builder.Property(ci => ci.KYCState);
            builder.Property(ci => ci.SecretKey);
            builder.Property(ci => ci.Reference);
            builder.Property(ci => ci.ReferralCode);
            builder.Property(ci => ci.ReferralCustomerId);
            builder.Property(ci => ci.ReferralLogo);
            builder.Property(ci => ci.ReferralPercentage);
            builder.Property(ci => ci.ReferralValue);
            builder.Property(ci => ci.IsCustomCommission);
            builder.Property(ci => ci.RoleId);
            builder.Property(ci => ci.SecurityPercentage);
            builder.Property(ci => ci.SecurityLevel);
            builder.Property(ci => ci.ProfilePic);
            builder.Property(ci => ci.Language);
            builder.Property(ci => ci.Currency);
            builder.Property(ci => ci.Theme);
            builder.Property(ci => ci.Remarks);
            builder.Property(ci => ci.CreatedDate);
            builder.Property(ci => ci.UserCreated);
            builder.Property(ci => ci.ModifiedDate);
            builder.Property(ci => ci.ModifiedBy);
            builder.Property(ci => ci.Status);
            builder.Property(ci => ci.MemberShipType);
            builder.Property(ci => ci.KycLevel);
            builder.Property(ci => ci.RiskLevel);
            builder.Property(ci => ci.CommissionMasterId);
            builder.Property(ci => ci.Web3AccountId);
            builder.Property(ci => ci.IsSubscribed);
            builder.Property(ci => ci.AccountName);
            builder.Property(ci => ci.ISTp);
            builder.Property(ci => ci.MaxEmailVerificationAttempts);
            builder.Property(ci => ci.MaxPhoneVerificationAttempts);
            builder.Property(ci => ci.ReKYC);
            builder.Property(ci => ci.KycRemarks);
            builder.Property(ci => ci.PooledAccount);
            builder.Property(ci => ci.DocumentState);
            builder.Property(ci => ci.PaymentStatus);
            builder.Property(ci => ci.ReferralLink);
        }
    }
}
