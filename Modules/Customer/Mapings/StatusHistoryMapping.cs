using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
{
    public class StatusHistoryMapping : IEntityTypeConfiguration<StatusHistory>
    {
        public void Configure(EntityTypeBuilder<StatusHistory> builder)
        {
            builder.ToTable("StatusHistory", "Common");
            builder.Property(x => x.ID).IsRequired();
            builder.Property(x => x.TypeId).IsRequired();
            builder.Property(x => x.Type);
            builder.Property(x => x.Status);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.PayLoad);
            builder.Property(x => x.CustomerSubStatus);

        }
    }
}
