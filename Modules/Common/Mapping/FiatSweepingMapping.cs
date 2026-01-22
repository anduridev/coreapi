using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class FiatSweepingMapping : IEntityTypeConfiguration<FiatSweepingEntity>
    {
        public void Configure(EntityTypeBuilder<FiatSweepingEntity> builder)
        {
            builder.ToTable("FiatSweeping", "Finance");
            {
                builder.Property(e => e.Id).IsRequired();
                builder.Property(e => e.CustomerId);
                builder.Property(e => e.TransactionId);
                builder.Property(e => e.Amount);
                builder.Property(e => e.SourceAccountId);
                builder.Property(e => e.DestinationAccountId);
                builder.Property(e => e.State);
                builder.Property(e => e.Remarks);
                builder.Property(e => e.CreatedBy);
                builder.Property(e => e.CreatedDate);
                builder.Property(e => e.RetryCount);
            }
        }
    }
}
