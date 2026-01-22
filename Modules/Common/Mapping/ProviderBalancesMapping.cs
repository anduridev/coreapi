using Core.API.Modules.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Common.Mapping
{
    public class ProviderBalancesMapping : IEntityTypeConfiguration<ProviderBalancesEntity>
    {
        public void Configure(EntityTypeBuilder<ProviderBalancesEntity> builder)
        {
            builder.ToTable("ProviderBalances", "Master");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.ModuleName);
            builder.Property(x => x.ProviderName);
            builder.Property(x => x.ProviderBalance);
            builder.Property(x => x.DBBalance);
            builder.Property(x => x.ProviderBalanceDetails);
            builder.Property(x => x.DBBalanceDetails);
            builder.Property(x => x.LastFetchedAt);
        }
    }
}
