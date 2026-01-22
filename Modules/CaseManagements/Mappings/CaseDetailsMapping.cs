using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class CaseDetailsMapping : IEntityTypeConfiguration<CaseDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<CaseDetailsEntity> builder)
        {
            builder.ToTable("CaseDetails", "Support");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.CaseId);
            builder.Property(x => x.IsChecked);
            builder.Property(x => x.DocumentName);
            builder.Property(x => x.State);
        }
    }
}
