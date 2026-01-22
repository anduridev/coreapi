using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Transaction.Entites;

namespace Core.API.Modules.Transaction.Mapping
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
            builder.Property(c => c.price_change_percentage_24h);
        }
    }
}
