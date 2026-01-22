using Core.API.Modules.Kyc.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Kyc.Mapping
{
    public class StatusHistoryMapping: IEntityTypeConfiguration<StatusHistory>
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
