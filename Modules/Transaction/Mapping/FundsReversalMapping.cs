using Core.API.Modules.Transaction.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Transaction.Mapping
{
    public class FundsReversalMapping : IEntityTypeConfiguration<FundsReversalEntity>
    {
        public void Configure(EntityTypeBuilder<FundsReversalEntity> builder)
        {
            builder.ToTable("FundsReversal", "Transaction");

            builder.HasKey(fr => fr.Id);

            builder.Property(fr => fr.Id).HasColumnName("Id").IsRequired();
            builder.Property(fr => fr.TransactionId).HasColumnName("TransactionId").IsRequired();
            builder.Property(fr => fr.Address).HasColumnName("Address").IsRequired().HasMaxLength(255);
            builder.Property(fr => fr.Amount).HasColumnName("Amount").IsRequired().HasPrecision(36, 18);
            builder.Property(fr => fr.TransactionType).HasColumnName("TransactionType").IsRequired().HasMaxLength(50);
            builder.Property(fr => fr.Currency).HasColumnName("Currency").IsRequired().HasMaxLength(50);
            builder.Property(fr => fr.Network).HasColumnName("Network").IsRequired().HasMaxLength(100);
            builder.Property(fr => fr.Hash).HasColumnName("Hash").HasMaxLength(100);
            builder.Property(fr => fr.Attachments).HasColumnName("Attachments");
            builder.Property(fr => fr.Remarks).HasColumnName("Remarks").HasMaxLength(500);
            builder.Property(fr => fr.CreatedBy).HasColumnName("CreatedBy").HasMaxLength(100);
            builder.Property(fr => fr.CreatedDate).HasColumnName("CreatedDate");
            builder.Property(fr => fr.ModifiedBy).HasColumnName("ModifiedBy").HasMaxLength(100);
            builder.Property(fr => fr.ModifiedDate).HasColumnName("ModifiedDate");
            builder.Property(fr => fr.State).HasColumnName("State").HasMaxLength(50);



        }
    }
}
