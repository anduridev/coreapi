using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Import.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Import.Mappings
{
    public class ImportMappings : IEntityTypeConfiguration<ImportEntities>
    {
        public void Configure(EntityTypeBuilder<ImportEntities> builder)
        {

            builder.ToTable("Import", "Import");
            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.FilePath);
            builder.Property(c => c.FileName);
            builder.Property(c => c.TotalCount);
            builder.Property(c => c.FailedCount);
            builder.Property(c => c.State);
            builder.Property(c => c.Remarks);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.CreatedDate);

        }
    }
}
