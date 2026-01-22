using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class CustomerMasterMapping : IEntityTypeConfiguration<CustomerWalletMaster>
    {
        public void Configure(EntityTypeBuilder<CustomerWalletMaster> builder)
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
            builder.Property(c => c.AppName);
            builder.Property(p => p.ConcurrencyStamp).IsConcurrencyToken().HasMaxLength(36);
        }
    }

}

