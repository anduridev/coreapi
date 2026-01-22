using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class ProductPairsMappings : IEntityTypeConfiguration<ProductPairsEntity>
    {
        public void Configure(EntityTypeBuilder<ProductPairsEntity> builder)
        {
            builder.ToTable("ProductPairs", "Master");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.ProductId);
            builder.Property(c => c.Provider);
            builder.Property(c => c.ProviderId);
            builder.Property(c => c.ProviderAddress);
            builder.Property(c => c.Pair);
            builder.Property(c => c.PairName);
            builder.Property(c => c.Network);
            builder.Property(c => c.CoinNetworkId);
            builder.Property(c => c.IsGasStationEnabled);
            builder.Property(c => c.GasCoinNetworkId);
            builder.Property(c => c.Action);
            builder.Property(c => c.PayeeAccountTypes);
            builder.Property(c => c.Note);
            builder.Property(c => c.Status);
            builder.Property(c => c.TransactionAdditionalFields);
        }
    }
}
