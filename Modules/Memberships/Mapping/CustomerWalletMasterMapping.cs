using Core.API.Modules.Memberships.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Memberships.Mapping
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

        }
    }

}
