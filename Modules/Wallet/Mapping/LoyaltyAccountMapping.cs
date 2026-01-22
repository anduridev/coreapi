using Core.API.Modules.Wallet.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Wallet.Mapping
{
    public class LoyaltyAccountMapping : IEntityTypeConfiguration<LoyaltyAccountEntity>
    {
        public void Configure(EntityTypeBuilder<LoyaltyAccountEntity> builder)
        {
            builder.ToTable("Accounts", "Loyalty");
            builder.Property(x => x.Id);
            builder.Property(x => x.CustomerId);
            builder.Property(x => x.ExperiencePoints);
            builder.Property(x => x.TierId);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.ModifiedBy);
            builder.Property(x => x.ModifiedDate);
        }
    }
}
