using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class CaseNotificationsMapping : IEntityTypeConfiguration<CaseNotificationsEntity>
    {
        public void Configure(EntityTypeBuilder<CaseNotificationsEntity> builder)
        {
            builder.ToTable("CaseNotifications", "Support");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.CustomerId).IsRequired();
            builder.Property(x => x.DocumentId);
            builder.Property(x => x.Status);
            builder.Property(x => x.IsShow);
            builder.Property(x => x.Date);
        }
    }
}
