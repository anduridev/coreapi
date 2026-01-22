using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class CaseTemplateMapping:IEntityTypeConfiguration<CasesTemplateEntities>
    {
        public void Configure(EntityTypeBuilder<CasesTemplateEntities> builder)
        {
            builder.ToTable("CasesTemplate", "Support");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x=>x.TemplateName);
            builder.Property(x=>x.CreatedBy);
            builder.Property(x=>x.CreatedDate);
            builder.Property(x=>x.ModifiedBy);
            builder.Property(x=>x.Remarks);
            builder.Property(x=>x.ModifiedDate);
        }
    }
}
