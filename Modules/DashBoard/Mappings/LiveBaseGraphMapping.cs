using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Mappings
{
    public class LiveBaseGraphMapping : IEntityTypeConfiguration<LiveBaseGraphEntity>
    {
        public void Configure(EntityTypeBuilder<LiveBaseGraphEntity> builder)
        {
            builder.ToTable("LiveBasegraph", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.AmountInUSD);
            builder.Property(c => c.AmountInBTC);
            builder.Property(c => c.Type);
            builder.Property(c => c.CreatedDate);
        }
    }
}
