using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Team.Entities;

namespace Core.API.Modules.Team.Mappings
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