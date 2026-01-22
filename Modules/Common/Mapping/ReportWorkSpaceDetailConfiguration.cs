using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
     public class ReportWorkSpaceDetailConfiguration : IEntityTypeConfiguration<ReportWorkSpaceDetail>
    {
        public void Configure(EntityTypeBuilder<ReportWorkSpaceDetail> builder)
        {
            builder.ToTable("ReportWorkSpaceDetail", "Report");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.MasterId).IsRequired();
            builder.Property(ci => ci.ReportId);
            builder.Property(ci => ci.ReportName);
            builder.Property(ci => ci.DataSetId);
            builder.Property(ci => ci.Environment);
        }
    }
}
