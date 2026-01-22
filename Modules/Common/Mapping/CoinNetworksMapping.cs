using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;
namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class CoinNetworksMapping : IEntityTypeConfiguration<CoinNetworksEntity>
    {
        public void Configure(EntityTypeBuilder<CoinNetworksEntity> builder)
        {
            builder.ToTable("CoinNetworks", "Master");
            builder.Property(x => x.Id).HasColumnName("Id").IsRequired();
            builder.Property(x => x.MasterId).HasColumnName("MasterId");
            builder.Property(x => x.Network).HasColumnName("Network");
            builder.Property(x => x.BuyMin).HasColumnName("BuyMin");
            builder.Property(x => x.BuyMax).HasColumnName("BuyMax");
            builder.Property(x => x.SellMin).HasColumnName("SellMin");
            builder.Property(x => x.SellMax).HasColumnName("SellMax");
            builder.Property(x => x.SwapMin).HasColumnName("SwapMin");
            builder.Property(x => x.SwapMax).HasColumnName("SwapMax");
            builder.Property(x => x.SwapMax).HasColumnName("SwapMax");
            builder.Property(x => x.WithdrawMinValue).HasColumnName("WithdrawMinValue");
            builder.Property(x => x.WithdrawMaxValue).HasColumnName("WithdrawMaxValue");
            builder.Property(x => x.DepositNote).HasColumnName("DepositNote");
            builder.Property(x => x.CoinId).HasColumnName("CoinId");
            builder.Property(x => x.Recorder).HasColumnName("Recorder");
            builder.Property(x => x.SweepWalletAddress).HasColumnName("SweepWalletAddress");
            builder.Property(x => x.GasAmount).HasColumnName("GasAmount");
            builder.Property(x => x.Explorer).HasColumnName("Explorer");
            builder.Property(x => x.IsDefault).HasColumnName("IsDefault");
            builder.Property(x => x.KrakenAsset).HasColumnName("KrakenAsset");
            builder.Property(x => x.CoinNetworkId).HasColumnName("CoinNetworkId");
            builder.Property(x => x.KrakenMethod).HasColumnName("KrakenMethod");
            builder.Property(x => x.SelfSignedMaxValue).HasColumnName("SelfSignedMaxValue");
            builder.Property(x => x.SelfSignedMinValue).HasColumnName("SelfSignedMinValue");
            builder.Property(x => x.SelfSignedToAddress).HasColumnName("SelfSignedToAddress");
        }
    }
}
