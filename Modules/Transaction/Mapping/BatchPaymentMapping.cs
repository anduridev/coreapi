using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class BatchPaymentMapping : IEntityTypeConfiguration<BatchPayment>
    {
        public void Configure(EntityTypeBuilder<BatchPayment> builder)
        {
            builder.ToTable("BatchPayments", "Master");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Status);

        }
    }
}
