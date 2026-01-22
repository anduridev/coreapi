using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class CustomerWalletMasterMapping : IEntityTypeConfiguration<CustomerWalletMasterEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerWalletMasterEntity> builder)
        {
            builder.ToTable("CustomerWalletMaster", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.Currency);
            builder.Property(c => c.CurrencyCode);
            builder.Property(c => c.Type);
            builder.Property(c => c.Available).HasPrecision(36, 18);
            builder.Property(c => c.Status);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.AppName);
            builder.Property(c => c.HoldAmount);
            builder.Property(c => c.Logo);
            builder.Property(p => p.ConcurrencyStamp)
          .IsConcurrencyToken()
          .HasMaxLength(36);

        }
    }

}
