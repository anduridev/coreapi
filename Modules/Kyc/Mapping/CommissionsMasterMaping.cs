using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Kyc.Entities;

namespace Core.API.Modules.Kyc.Mapping
{
    public class CommissionsMasterMaping : IEntityTypeConfiguration<CommissionsMasterEntity>
    {
        public void Configure(EntityTypeBuilder<CommissionsMasterEntity> builder)
        {
            builder.ToTable("CommissionsMaster", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Name);
            builder.Property(c => c.Type);
            builder.Property(c => c.Amount);
            builder.Property(c => c.Status);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.AffiliateCustomerId);
            builder.Property(c => c.AffiliateReferralCode);
            builder.Property(c => c.ModuleName);
            builder.Property(c => c.Image);
            builder.Property(c => c.Description);
            builder.Property(c => c.RecOrder);
            builder.Property(c => c.DividendAmount);
            builder.Property(c => c.ShareHolderAmount);
        }
    }
}
