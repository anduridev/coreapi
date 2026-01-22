using Core.API.Modules.Customer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Customer.Mapings
{
    public class Web3CallBackLogsMapping : IEntityTypeConfiguration<Web3CallBackLogsEntity>
    {
        public void Configure(EntityTypeBuilder<Web3CallBackLogsEntity> builder)
        {
            builder.ToTable("Web3CallBackLogs", "dbo");

            builder.Property(e => e.Id).IsRequired();

            builder.Property(e => e.AppName);

            builder.Property(e => e.Type);

            builder.Property(e => e.Amount);

            builder.Property(e => e.TxHash);

            builder.Property(e => e.Payload);

            builder.Property(e => e.Status);

            builder.Property(e => e.CreatedDate);
        }
    }
}
