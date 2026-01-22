using Core.API.Modules.Transaction.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Transaction.Mapping
{
    public class ActivationCodesMap : IEntityTypeConfiguration<ActivationCodesEntity>
    {
        public void Configure(EntityTypeBuilder<ActivationCodesEntity> builder)
        {
            builder.ToTable("ActivationCodes", "Cards");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CardNo);
            builder.Property(c => c.TradeNo);
            builder.Property(c => c.Values);
            builder.Property(c => c.Type);
            builder.Property(c => c.TransactionTime);
            builder.Property(c => c.ExpirationTime);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.ModifiedBy);
          
        }
    }
}
