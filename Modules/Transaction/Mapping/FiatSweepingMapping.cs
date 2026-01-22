using Core.API.Modules.Transaction.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Transaction.Mapping
{
    public class FiatSweepingMapping : IEntityTypeConfiguration<FiatSweepingEntity>
    {
        public void Configure(EntityTypeBuilder<FiatSweepingEntity> builder)
        {
            builder.ToTable("FiatSweeping", "Finance");
            {
                builder.Property(e => e.Id).IsRequired();

                builder.Property(e => e.CustomerId).IsRequired();
                builder.Property(e => e.TransactionId).IsRequired();
                builder.Property(e => e.TxDate).HasColumnType("datetime2");
                builder.Property(e => e.Amount).HasColumnType("decimal(36,18)");
                builder.Property(e => e.SourceAddress).HasMaxLength(200);
                builder.Property(e => e.DestinationAddress).HasMaxLength(200);
                builder.Property(e => e.FromCurrency).HasMaxLength(200);
                builder.Property(e => e.ToCurrency).HasMaxLength(50);
                builder.Property(e => e.TransactionReference).HasMaxLength(200);
                builder.Property(e => e.RetryCount);
                builder.Property(e => e.State).HasMaxLength(50);
                builder.Property(e => e.Provider).HasMaxLength(100);
                builder.Property(e => e.ProviderState).HasMaxLength(50);
                builder.Property(e => e.Remarks).HasMaxLength(500);
                builder.Property(e => e.CreatedDate).HasColumnType("datetime2");
                builder.Property(e => e.ModifiedDate).HasColumnType("datetime2");
            }
        }
    }
}
