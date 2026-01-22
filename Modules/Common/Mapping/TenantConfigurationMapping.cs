using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Common.Entities;

namespace Core.API.Modules.Common.Mapping
{
    public class TenantConfigurationMapping : IEntityTypeConfiguration<TenantConfiguration>
    {
        public void Configure(EntityTypeBuilder<TenantConfiguration> builder)
        {
            builder.ToTable("TenantConfigurations", "Common");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.Name);
            builder.Property(ci => ci.ValueorJson);
            builder.Property(ci => ci.CreatedDate);
            builder.Property(ci => ci.Createdby);
            builder.Property(ci => ci.Status);
        }
    }
}
