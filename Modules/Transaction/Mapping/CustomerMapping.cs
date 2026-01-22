using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class CustomerMapping : IEntityTypeConfiguration<CustomerEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerEntity> builder)
        {
            builder.ToTable("Customer", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(ci => ci.UserId);
            builder.Property(ci => ci.UserName);
            builder.Property(ci => ci.FullName);
            builder.Property(ci => ci.BusinessName);
            builder.Property(ci => ci.AccountType);
            builder.Property(ci => ci.ReferralCode);
            builder.Property(ci => ci.ReferralCustomerId);
            builder.Property(ci => ci.MemberShipType);
            builder.Property(ci => ci.IsSubscribed);
            builder.Property(ci => ci.CommissionMasterId);
            builder.Property(ci => ci.ReferralPercentage);
            builder.Property(ci => ci.ReferralValue);
            builder.Property(ci => ci.IsCustomCommission);
            builder.Property(ci => ci.VaultAccountId);
            builder.Property(ci => ci.ParentId);
            builder.Property(ci => ci.AccountName);
            builder.Property(ci => ci.Reference);
            builder.Property(ci => ci.FirstName);
            builder.Property(ci => ci.LastName);
            builder.Property(ci => ci.PhoneCode);
            builder.Property(ci => ci.PhoneNo);
            builder.Property(ci => ci.State);
            builder.Property(ci => ci.KYCState);
            builder.Property(ci => ci.KycRemarks);
            builder.Property(ci => ci.ReKYC);
        }
    }
}

