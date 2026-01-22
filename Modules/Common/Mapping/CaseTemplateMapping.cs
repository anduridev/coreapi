using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Common.Entities;

namespace Core.API.Modules.Common.Mapping
{
    public class CaseTemplateMapping : IEntityTypeConfiguration<CasesTemplateEntities>
    {
        public void Configure(EntityTypeBuilder<CasesTemplateEntities> builder)
        {
            builder.ToTable("CasesTemplate", "Support");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.TemplateName);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.ModifiedBy);
            builder.Property(x => x.Remarks);
            builder.Property(x => x.ModifiedDate);
        }
    }
}
