using Core.API.Modules.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace Core.API.Modules.Common.Mapping
{
    public class TemplateEntityMapping: IEntityTypeConfiguration<TemplateEntity>
    {
        public void Configure(EntityTypeBuilder<TemplateEntity> builder)
        {
            builder.ToTable("Template", "Common");
            builder.Property(x => x.Id);
            builder.Property(x => x.Code);
            builder.Property(x => x.Subject);
            builder.Property(x => x.TemplateContent);
            builder.Property(x => x.AdminTemplateContent);
            builder.Property(x => x.Status);
            builder.Property(x => x.Type);
            builder.Property(x => x.ScreenName);
            builder.Property(x => x.AppName);
            builder.Property(x => x.State);
            builder.Property(x => x.Action);
        }
    }
}
