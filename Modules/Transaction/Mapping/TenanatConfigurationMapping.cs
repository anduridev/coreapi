using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Transaction.Entites;

namespace Core.API.Modules.Transaction.Mapping
{
    public class TenanatConfigurationMapping : IEntityTypeConfiguration<TenantConfigurationEntity>
    {
        public void Configure(EntityTypeBuilder<TenantConfigurationEntity> builder)
        {
            builder.ToTable("TenantConfigurations", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Name);
            builder.Property(c => c.ValueOrJson);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.Status);
        }
    }
}
