using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class ProductsMapping : IEntityTypeConfiguration<ProductsEntity>
    {
        public void Configure(EntityTypeBuilder<ProductsEntity> builder)
        {
            builder.ToTable("Products", "Master");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Type);
            builder.Property(c => c.Provider);
            builder.Property(c => c.Name);
            builder.Property(c => c.Code);
            builder.Property(c => c.AppName);
            builder.Property(c => c.Network);
            builder.Property(c => c.CurrencyType);
            builder.Property(c => c.CoinNetworkId);
            builder.Property(c => c.DfnsCoinNetwork);
            builder.Property(c => c.Explorer);

            builder.Property(c => c.IsAutoSettlemet);
            builder.Property(c => c.SupportedActions);
            builder.Property(c => c.BankFiatAccountId);
            builder.Property(c => c.SharedFeatures);
            builder.Property(c => c.DashBoardProvider);
            builder.Property(c => c.ManagedType);
            builder.Property(c => c.ProviderId);

            builder.Property(c => c.SupportedActions)
                .HasConversion(v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList());
            builder.Property(c => c.SharedFeatures)
                .HasConversion(v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList());
        }
    }
}


