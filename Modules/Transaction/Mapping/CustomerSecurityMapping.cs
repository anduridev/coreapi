using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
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
