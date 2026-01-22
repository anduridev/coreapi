using Core.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Models
{
    public class ProviderCustomersMapping : IEntityTypeConfiguration<ProviderCustomersEntity>
    {
        public void Configure(EntityTypeBuilder<ProviderCustomersEntity> builder)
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

        }
    }
}
