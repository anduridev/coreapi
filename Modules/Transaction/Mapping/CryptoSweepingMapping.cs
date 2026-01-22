using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class CryptoSweepingMapping : IEntityTypeConfiguration<CryptoSweepingEntity>
    {
        public void Configure(EntityTypeBuilder<CryptoSweepingEntity> builder)
        {
            builder.ToTable("CryptoSweeping", "Finance");
            builder.Property(e => e.Id).HasColumnName("Id").IsRequired();
            builder.Property(e => e.CustomerId).HasColumnName("CustomerId").IsRequired();
            builder.Property(e => e.TransactionId);
            builder.Property(e => e.Amount).HasPrecision(36, 18);
            builder.Property(e => e.SourceVaultAccountId);
            builder.Property(e => e.SourceAddress);
            builder.Property(e => e.DestinationAddress);
            builder.Property(e => e.WalletCode);
            builder.Property(e => e.Network);
            builder.Property(e => e.CoinNetworkId);
            builder.Property(e => e.State);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.CreatedBy);
            builder.Property(e => e.CreatedDate);            
            builder.Property(e => e.TransactionHash); 
            builder.Property(e => e.ContractAddress); 
            builder.Property(e => e.IsGasFilled); 
            builder.Property(e => e.DestinationVaultId); 
        }
    }
}
