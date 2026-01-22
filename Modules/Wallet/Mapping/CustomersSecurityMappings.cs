using Core.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class CustomersSecurityMappings : IEntityTypeConfiguration<CustomersSecurityEntity>
    {
        public void Configure(EntityTypeBuilder<CustomersSecurityEntity> builder)
        {
            builder.ToTable("CustomerSecurity", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.SecurityType);
            builder.Property(c => c.IsEnable);
        }
    }
}