using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Security.Entities;

namespace Core.API.Modules.Security.Mappings
{
    public class ConfigurationMappings : IEntityTypeConfiguration<ConfigurationEntity>
    {
        public void Configure(EntityTypeBuilder<ConfigurationEntity> builder)
        {
            builder.ToTable("Configurations", "Common");
            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Name);
            builder.Property(c => c.Key);
            builder.Property(c => c.Value);
            builder.Property(c => c.Description);
            builder.Property(c => c.Status);
        }
    }
}
