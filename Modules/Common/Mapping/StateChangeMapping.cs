using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class StateChangeMapping : IEntityTypeConfiguration<StateChangeEntity>
    {
        public void Configure(EntityTypeBuilder<StateChangeEntity> builder)
        {
            builder.ToTable("StateChange", "Common");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.Status);
            builder.Property(ci => ci.Type);
            builder.Property(ci => ci.FromState);
            builder.Property(ci => ci.ToStates);
        }
    }
}
