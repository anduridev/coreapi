using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class DocRepositoryMapping : IEntityTypeConfiguration<DocRepositoryEntity>
    {
        public void Configure(EntityTypeBuilder<DocRepositoryEntity> builder)
        {
            builder.ToTable("DocRepository", "Support");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x=>x.CustomerId);
            builder.Property(x => x.ScreenName);
            builder.Property(x => x.TableName);
            builder.Property(x => x.Url);
            builder.Property(x => x.FileName);
            builder.Property(x => x.BlobFileName);
            builder.Property(x => x.DocTypeId);
            builder.Property(x => x.Status);
            builder.Property(x => x.State);
            builder.Property(x => x.DocType);
            builder.Property(x => x.Remarks);
            builder.Property(x => x.FileSize);
            builder.Property(x => x.CreatedDate);
        }
    }
}
