using Core.API.Modules.Transaction.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Transaction.Mapping
{
    public class ProviderCustomerMapping : IEntityTypeConfiguration<ProviderCustomerEntity>
    {
        public void Configure(EntityTypeBuilder<ProviderCustomerEntity> builder)
        {

            builder.ToTable("ProviderCustomers", "Member");
            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.Provider);
            builder.Property(c => c.ReferenceId);
            builder.Property(c => c.CreatedBy);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.ModifiedBy);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.KycReferenceId);
            builder.Property(c => c.KycStatus);
            builder.Property(c => c.Remarks);

            builder.Property(c => c.ProductId);
            builder.Property(c => c.CompanyId);
        }
    }
}
