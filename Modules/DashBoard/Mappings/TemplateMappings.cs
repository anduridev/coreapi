using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Mappings
{
    public class TemplateMappings : IEntityTypeConfiguration<TemplateEntity>
    {
        public void Configure(EntityTypeBuilder<TemplateEntity> builder)
        {
            builder.ToTable("Template", "Common");
            builder.Property(x => x.Id);
            builder.Property(x => x.Code);
            builder.Property(x => x.Subject);
            builder.Property(x => x.TemplateContent);
            builder.Property(x => x.Type);
            builder.Property(x => x.AppName);
            builder.Property(x => x.ScreenName);
            builder.Property(x=>x.Status);

        }
    }
}
