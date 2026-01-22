using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
{
    public class UserProfileMapping : IEntityTypeConfiguration<UserProfileEntity>
    {
        public void Configure(EntityTypeBuilder<UserProfileEntity> builder)
        {
            builder.ToTable("UserProfile", "Kyc");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.ApplicantId);
            builder.Property(ci => ci.ExternalUserId);
            builder.Property(ci => ci.Type);
            builder.Property(ci => ci.Email);
            builder.Property(ci => ci.PhoneNo);
            builder.Property(ci => ci.Country);
            builder.Property(ci => ci.Line1);
            builder.Property(ci => ci.Line2);
            builder.Property(ci => ci.Street);
            builder.Property(ci => ci.City);
            builder.Property(ci => ci.State);
            builder.Property(ci => ci.CreatedDate);
            builder.Property(ci => ci.DOB);
            builder.Property(ci => ci.FirstName);
            builder.Property(ci => ci.LastName);
           
        }
    }
}
