using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class AuditLogMapping : IEntityTypeConfiguration<AuditLogEntity>
    {
        public void Configure(EntityTypeBuilder<AuditLogEntity> builder)
        {
            builder.ToTable("AuditLogs", "Common");
            builder.Property(e => e.Id).IsRequired();
            builder.Property(e => e.CustomerId).IsRequired();
            builder.Property(e => e.Date);
            builder.Property(e => e.Product);
            builder.Property(e => e.Action);
            builder.Property(e => e.TypeId);
            builder.Property(e => e.State);
            builder.Property(e => e.CountryName);
            builder.Property(e => e.IpAddress);
            builder.Property(e => e.ActionState);
            builder.Property(e => e.Info);
            builder.Property(e => e.DeviceInfo);
            builder.Property(e => e.Description);
            builder.Property(e => e.SystemError);
            builder.Property(e => e.IsUserAction);
            builder.Property(e => e.RetryCount);
        }
    }

}
