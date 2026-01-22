using Core.API.Modules.Wallet.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Wallet.Mapping
{
    public class LoyaltyWalletMappping : IEntityTypeConfiguration<LoyaltyWallet>
    {
        public void Configure(EntityTypeBuilder<LoyaltyWallet> builder)
        {
            builder.ToTable("Wallets", "Loyalty");
            builder.Property(x => x.Id);
            builder.Property(x => x.AccountId).IsRequired();
            builder.Property(x => x.CurrencyCode);
            builder.Property(x => x.Balance).HasPrecision(18, 8);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.ModifiedBy);
            builder.Property(x => x.ModifiedDate);
        }
    }
}
