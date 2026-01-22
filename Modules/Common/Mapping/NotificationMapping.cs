using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class NotificationMapping : IEntityTypeConfiguration<NotificationEntity>
    {
        public void Configure(EntityTypeBuilder<NotificationEntity> builder)
        {
            builder.ToTable("Notifications", "Common");

            builder.Property(x => x.Id);
            builder.Property(x => x.CustomerId);
            builder.Property(x => x.NotifiedDate);
            builder.Property(x => x.Action);
            builder.Property(x => x.Message);
            builder.Property(x => x.IsRead);
            builder.Property(x => x.ReadDate);
            builder.Property(x => x.App);
            builder.Property(x => x.NotificationType);
        }
    }
}
