using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Security.Entities;
using NeoBankContainers.Services.Core.API.Modules.Security.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Security.Mappings
{
    public class GridMetaDataMapping : IEntityTypeConfiguration<GridMetaDataEntity>
    {
        public void Configure(EntityTypeBuilder<GridMetaDataEntity> builder)
        {
            builder.ToTable("GridMetaData", "Common");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.UserId);
            builder.Property(x => x.ScreenName).HasMaxLength(100);
            builder.Property(x => x.Url).HasMaxLength(1000);
            builder.Property(x => x.APIMethod).HasMaxLength(100);
            builder.Property(x => x.GridMetaData).IsRequired().HasMaxLength(4000);
            builder.Property(x => x.IsModified);
            builder.Property(x => x.CreatedBy).HasMaxLength(100);
            builder.Property(x => x.ModifiedBy).HasMaxLength(100);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.ModifiedDate);
            builder.Property(x => x.Status);
        }
    }

}

