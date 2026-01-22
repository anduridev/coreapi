using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Memberships.Entities;

namespace Core.API.Modules.Memberships.Mapping
{
    public class CommissionsMasterMappings : IEntityTypeConfiguration<CommissionsMasterEntity>
    {
        public void Configure(EntityTypeBuilder<CommissionsMasterEntity> builder)
        {
            builder.ToTable("CommissionsMaster", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Name);
            builder.Property(c => c.Type);
            builder.Property(c => c.Amount);
            builder.Property(c => c.AffiliateReferralCode);
            //builder.Property(c => c.ReferralBonus);
            builder.Property(c => c.IsDefault);
            builder.Property(c => c.IsVaultSetUp);
            builder.Property(c => c.IsCardsSetUp);
            builder.Property(c => c.IsPaymentsSetUp);
            builder.Property(c => c.IsExchangeSetUp);
            builder.Property(c => c.IsBankSetUp);
            builder.Property(c => c.Description);
            builder.Property(c => c.Status);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.ModifiedBy);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.AffiliateCustomerId);
            builder.Property(c => c.RecOrder);    
        }
    }
}
