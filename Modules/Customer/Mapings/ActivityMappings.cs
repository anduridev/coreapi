using Core.API.Modules.Customer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Diagnostics;

namespace Core.API.Modules.Customer.Mapings
{
    public class ActivityMappings : IEntityTypeConfiguration<ActivityEntities>
    {
        public void Configure(EntityTypeBuilder<ActivityEntities> builder)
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
        }
    }
}
