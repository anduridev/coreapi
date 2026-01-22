using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class AddressMapping : IEntityTypeConfiguration<AddressEntity>
    {
        public void Configure(EntityTypeBuilder<AddressEntity> builder)
        {
            builder.ToTable("Address", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            //builder.Property(c => c.FirstName);
            //builder.Property(c => c.LastName);
            builder.Property(c => c.FavoriteName);
            builder.Property(c => c.State);
            builder.Property(c => c.City);
            builder.Property(c => c.Country);
            builder.Property(c => c.AddressLine1);
            builder.Property(c => c.AddressLine2);
            builder.Property(c => c.PostalCode);
            builder.Property(c => c.PhoneNumber);
            builder.Property(c => c.PhoneCode);
            builder.Property(c => c.Email);
            builder.Property(c => c.IsDefault);
            //builder.Property(c => c.Town).HasColumnName("town");
            builder.Property(c => c.IsDummyAddress);
            builder.Property(c => c.AddressType);

            builder.HasOne(p => p.Customer)
       .WithMany(b => b.AddressEntities)
       .HasForeignKey(b => b.CustomerId);
        }
    }
}