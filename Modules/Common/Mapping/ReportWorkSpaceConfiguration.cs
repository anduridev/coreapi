using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class ReportWorkSpaceConfiguration : IEntityTypeConfiguration<ReportWorkSpace>
    {
        public void Configure(EntityTypeBuilder<ReportWorkSpace> builder)
        {
            builder.ToTable("ReportWorkSpace", "Report");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.WorkSpaceId).IsRequired();
            builder.Property(ci => ci.Environment);
            builder.Property(ci => ci.WorkSpaceName);
        }
    }
}
