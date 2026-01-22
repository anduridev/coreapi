using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Mapping
{
    public class UserProfileMapping : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("UserProfile", "Kyc");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.ApplicantId);
            builder.Property(ci => ci.ExternalUserId);
            builder.Property(ci => ci.Type);
            builder.Property(ci => ci.Email);
            builder.Property(ci => ci.PhoneNo);
            builder.Property(ci => ci.Country);
            builder.Property(ci => ci.CreatedDate);
            builder.Property(ci => ci.Line1);
            builder.Property(ci => ci.Line2);
            builder.Property(ci => ci.Street);
            builder.Property(ci => ci.City);
            builder.Property(ci => ci.State);
            builder.Property(ci => ci.UserData);
            builder.Property(ci => ci.PoaDetails);
            builder.Property(ci => ci.CompanyCheckDetails);
            builder.Property(ci => ci.PostalCode);
        }
    }
}
