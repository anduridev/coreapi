using Core.API.Modules.Transaction.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Transaction.Mapping
{
    public class MerchantTransactionEntityMap : IEntityTypeConfiguration<MerchantTransactionEntity>
    {
        public void Configure(EntityTypeBuilder<MerchantTransactionEntity> builder)
        {
            builder.ToTable("MerchantTransactions", "Finance");

      
            builder.Property(x => x.Id)
                   .IsRequired();

            builder.Property(x => x.TxId)
                   .HasMaxLength(100);

            builder.Property(x => x.TxTradeNo)
                  .HasMaxLength(100);

            builder.Property(x => x.TxRef)
                   .HasMaxLength(100);

            builder.Property(x => x.TxSource)
                   .HasMaxLength(100);

            builder.Property(x => x.TxType)
                   .HasMaxLength(100);

            builder.Property(x => x.TxSubType)
                   .HasMaxLength(100);

            builder.Property(x => x.Currency)
                   .HasMaxLength(100);

            builder.Property(x => x.Network)
                   .HasMaxLength(100);

            builder.Property(x => x.BalanceBefore)
                   .HasColumnType("decimal(32,8)");

            builder.Property(x => x.BalanceAfter)
                   .HasColumnType("decimal(32,8)");

            builder.Property(x => x.State)
                   .HasMaxLength(100);

            builder.Property(x => x.Status);

            builder.Property(x => x.Remarks)
                   .HasMaxLength(1000);

            builder.Property(x => x.Provider)
                   .HasMaxLength(100);

            builder.Property(x => x.CreatedDate);

            builder.Property(x => x.CreatedBy)
                   .HasMaxLength(100);

            builder.Property(x => x.ModifiedDate);

            builder.Property(x => x.ModifiedBy)
                   .HasMaxLength(100);
        }
    }
}
