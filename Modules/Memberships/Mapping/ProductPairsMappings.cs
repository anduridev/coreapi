using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Memberships.Entities;


namespace Core.API.Modules.Memberships.Mapping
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
            builder.Property(c => c.Status);
            builder.Property(c => c.Explorer);
            builder.Property(c => c.Logo);
        }
    
    }
}
