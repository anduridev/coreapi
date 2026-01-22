using Core.API.Modules.Common.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Common.Mapping
{
    public class MobileVersionsMapping : IEntityTypeConfiguration<MobileVersionsEntity>
    {
        public void Configure(EntityTypeBuilder<MobileVersionsEntity> builder)
        {
            builder.ToTable("MobileVersion", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.ScreenName);
            builder.Property(c => c.JsonVersion);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.ModifiedBy);
        }
    }
}
