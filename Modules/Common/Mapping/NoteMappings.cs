using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class NoteMappings : IEntityTypeConfiguration<NotesEntity>
    {
        public void Configure(EntityTypeBuilder<NotesEntity> builder)
        {
            builder.ToTable("Notes", "Common");
            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Name);
            builder.Property(c => c.FromDate);
            builder.Property(c => c.ToDate);
            builder.Property(c => c.Note);
            builder.Property(c => c.Status);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.ModifiedBy);
        }
    }
}
