using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Security.Entities;

namespace NeoBankContainers.Services.Core.API.Security.Mappings
{
    public class CustomerSecurityMapping : IEntityTypeConfiguration<CustomerSecurityEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerSecurityEntity> builder)
        {
            builder.ToTable("CustomerSecurity", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.SecurityType);
            builder.Property(c => c.IsEnable);
        }
    }
}