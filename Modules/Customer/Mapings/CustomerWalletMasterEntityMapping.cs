using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
{
    public class CustomerWalletMasterEntityMapping : IEntityTypeConfiguration<CustomerWalletMasterEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerWalletMasterEntity> builder)
        {
            builder.ToTable("CustomerWalletMaster", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.Currency);
            builder.Property(c => c.CurrencyCode);
            builder.Property(c => c.Type);
            builder.Property(c => c.Available);
            builder.Property(c => c.Status);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.AppName);

        }
    }
}
