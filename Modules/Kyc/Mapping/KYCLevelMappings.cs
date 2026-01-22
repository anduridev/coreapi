using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Mapping
{
    public class KycLevelMappings : IEntityTypeConfiguration<KycLevelEntity>
    {
        public void Configure(EntityTypeBuilder<KycLevelEntity> builder)
        {
            builder.ToTable("KYCLevel", "Kyc");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Name);
            builder.Property(x => x.Type);
            builder.Property(x => x.Level);
            builder.Property(x => x.Status);
        }
    }
}
