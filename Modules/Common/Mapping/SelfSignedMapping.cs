using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;
namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class SelfSignedMapping : IEntityTypeConfiguration<SelfSignedEntity>
    {
        public void Configure(EntityTypeBuilder<SelfSignedEntity> builder)
        {
            builder.ToTable("SelfSigned", "Common");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.Coin);
            builder.Property(ci => ci.Network);
            builder.Property(ci => ci.Hash);
            builder.Property(ci => ci.Message);
            builder.Property(ci => ci.Address);
            builder.Property(ci => ci.State);
            builder.Property(ci => ci.TransactionDate);
            builder.Property(ci => ci.CreatedBy);
            builder.Property(ci => ci.CreatedDate);
            builder.Property(ci => ci.ModifiedBy);
            builder.Property(ci => ci.ModifiedDate);
            builder.Property(ci => ci.Type);
            builder.Property(ci => ci.CustomerId);
            builder.Property(ci => ci.PayeeAccountId);
            builder.Property(ci => ci.TransactionId);
        }
    }
}
