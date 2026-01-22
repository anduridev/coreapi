using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;
using System.Diagnostics;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class ActivityMappings : IEntityTypeConfiguration<ActivityEntitiy>
    {
        public void Configure(EntityTypeBuilder<ActivityEntitiy> builder)
        {
            builder.ToTable("Activity", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.TypeId);
            builder.Property(c => c.Feature);
            builder.Property(c => c.Action);
            builder.Property(c => c.RouteMethod);
            builder.Property(c => c.Payload);
            builder.Property(c => c.Remarks);
            builder.Property(c => c.RetryCount);
            builder.Property(c => c.Status);
            builder.Property(c => c.CreatedAt);
            builder.Property(c => c.DeveloperRemarks);
            builder.Property(c => c.Url);
            builder.Property(c => c.Recorder);
            builder.Property(c => c.ProviderResponse);
        }
    }
}
