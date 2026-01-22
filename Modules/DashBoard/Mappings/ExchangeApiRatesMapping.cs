using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Mappings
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
