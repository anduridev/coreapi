using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class CustomerCardsOperationsMapping : IEntityTypeConfiguration<CustomerCardsOperationsEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerCardsOperationsEntity> builder)
        {
            builder.ToTable("CustomerCardsOperations", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.DocId);
            builder.Property(c => c.CardId);
            builder.Property(c => c.RequestNumber);
            builder.Property(c => c.RequestedStatus);
            builder.Property(c => c.Remarks);
            builder.Property(c => c.ResponseStatus);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.CreatedBy);

        }
    }
}
