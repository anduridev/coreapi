using Core.API.Modules.Wallet.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Wallet.Mapping
{
    public class LoyaltyLedgerMapping : IEntityTypeConfiguration<LoyaltyLedgerEntity>
    {
        public void Configure(EntityTypeBuilder<LoyaltyLedgerEntity> builder)
        {
            builder.ToTable("Ledger", "Loyalty");
            builder.Property(x => x.Id);
            builder.Property(x => x.AccountId);
            builder.Property(x => x.TransactionId);
            builder.Property(x => x.SourceId);
            builder.Property(x => x.CurrencyCode);
            builder.Property(x => x.Amount).HasPrecision(18, 8);
            builder.Property(x => x.Source);
            builder.Property(x => x.Description);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.ModifiedBy);
            builder.Property(x => x.ModifiedDate);
            builder.Property(x => x.SourceType);
            builder.Property(x => x.TriggerEvent);
            builder.Property(x => x.Status);
        }
    }
}
