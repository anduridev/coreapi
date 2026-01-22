using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class WalletConfigurationsMapping : IEntityTypeConfiguration<WalletConfigurationsEntity>
    {
        public void Configure(EntityTypeBuilder<WalletConfigurationsEntity> builder)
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
            builder.Property(x => x.IsNativeCoin);
        }
    }
}
