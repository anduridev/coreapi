using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Mappings
{
    public class CryptoExchangeApiRatesMapping : IEntityTypeConfiguration<CryptoExchangeApiRatesEntity>
    {
        public void Configure(EntityTypeBuilder<CryptoExchangeApiRatesEntity> builder)
        {
            builder.ToTable("CryptoExchangeApiRates", "MarketData");
            builder.Property(x => x.Id);
            builder.Property(x => x.Currency);
            builder.Property(x => x.OneCoinValue);
            builder.Property(x => x.Type);
            builder.Property(x => x.Date);
        }
    }
}