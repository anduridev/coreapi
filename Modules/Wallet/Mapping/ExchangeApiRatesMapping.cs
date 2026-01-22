using Core.API.Modules.Wallet.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Wallet.Mapping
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
