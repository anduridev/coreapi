using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Team.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Mappings
{
    public class ExchangeApiRatesMapping : IEntityTypeConfiguration<ExchangeApiRatesEntity>
    {
        public void Configure(EntityTypeBuilder<ExchangeApiRatesEntity> builder)
        {
            builder.ToTable("ExchangeapiRates", "MarketData");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.FromCoin);
            builder.Property(c => c.ToCoin);
            builder.Property(c => c.Rate);
            builder.Property(c => c.Date);
        }
    }
}
