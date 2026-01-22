using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Mappings
{
    public class MarketDataMapping : IEntityTypeConfiguration<MarketDataEntity>
    {
        public void Configure(EntityTypeBuilder<MarketDataEntity> builder)
        {
            builder.ToTable("Marketdata", "MarketData");

            builder.Property(m => m.Id).IsRequired();
            builder.Property(m => m.WalletName);
            builder.Property(m => m.WalletCode);
            builder.Property(m => m.ClosingRate);
            builder.Property(m => m.Volume);
            builder.Property(m => m.H_24h);
            builder.Property(m => m.L_24h);
            builder.Property(m => m.MarketCap);
            builder.Property(m => m.PercentChange_24h);
            builder.Property(m => m.Date); 
            builder.Property(m => m.Logo); 
            builder.Property(m => m.SparkLine);
        }
    }
}
