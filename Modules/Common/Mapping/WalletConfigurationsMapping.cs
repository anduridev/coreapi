using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class WalletConfigurationsMapping : IEntityTypeConfiguration<WalletConfigurations>
    {
        public void Configure(EntityTypeBuilder<WalletConfigurations> builder)
        {
            builder.ToTable("WalletConfigurations", "Master");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Provider);
            builder.Property(x => x.WalletCode);
            builder.Property(x => x.Network);
            builder.Property(x => x.WalletName);
            builder.Property(x => x.CoinNetworkId);
            builder.Property(x => x.CurrencyType);
            builder.Property(x => x.Logo);
            builder.Property(x => x.Status);
            builder.Property(x => x.SelfSignedMinValue);
            builder.Property(x => x.SelfSignedMaxValue);
            builder.Property(x => x.SelfSignedToAddress);
        }
    }
}
