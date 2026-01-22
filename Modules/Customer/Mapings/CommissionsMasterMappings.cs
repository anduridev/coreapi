using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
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
           // builder.Property(c => c.ReferralBonus);
            builder.Property(c => c.IsDefault);
            builder.Property(c => c.IsVaultSetUp);
            builder.Property(c => c.IsCardsSetUp);
            builder.Property(c => c.IsPaymentsSetUp);
            builder.Property(c => c.Description);
            builder.Property(c => c.Status);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.ModifiedBy);
            builder.Property(c => c.ModifiedDate);

        }
    }
}
