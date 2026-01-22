using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class AutoNumberMapping : IEntityTypeConfiguration<AutoNumberEntity>
    {
        public void Configure(EntityTypeBuilder<AutoNumberEntity> builder)
        {
            builder.ToTable("AutoNumber", "Common");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.ScreenName);
            builder.Property(x => x.Format);
            builder.Property(x => x.GenerateNumber);
        }
    }
}
