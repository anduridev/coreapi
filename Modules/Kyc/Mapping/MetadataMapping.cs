using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Kyc.Entities;

namespace Core.API.Modules.Kyc.Mapping
{
    public class MetadataMapping : IEntityTypeConfiguration<MetadataEntity>
    {
        public void Configure(EntityTypeBuilder<MetadataEntity> builder)
        {
            builder.ToTable("Metadata", "Common");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Type);
            builder.Property(x => x.TypeId);
            builder.Property(x => x.Data);
            builder.Property(x => x.CreatedDate);
        }
    }
}
