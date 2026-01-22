using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class CommonFaqsMapping : IEntityTypeConfiguration<CommonFaqsEntity>
    {
        public void Configure(EntityTypeBuilder<CommonFaqsEntity> builder)
        {
            builder.ToTable("FAQ", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Question).IsRequired();
            builder.Property(c => c.Answer).IsRequired();
            builder.Property(c => c.Category);
            builder.Property(c => c.Status);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.ModifiedBy);
            builder.Property(c => c.Recorder);
        }
    }
}