using Core.API.Modules.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Common.Mapping
{
    public class CallBackLogsMapping : IEntityTypeConfiguration<CallBackLogsEntity>
    {
        public void Configure(EntityTypeBuilder<CallBackLogsEntity> builder)
        {
            builder.ToTable("CallbackLogs", "dbo");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CreatorUserId);
            builder.Property(c => c.CreationTime);
            builder.Property(c => c.Source);
            builder.Property(c => c.Payload);
        }
    }
}