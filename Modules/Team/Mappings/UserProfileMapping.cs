using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Team.Entities;

namespace Core.API.Modules.Team.Mappings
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
            builder.Property(ci => ci.CreatedDate);
            builder.Property(ci => ci.Line1);
            builder.Property(ci => ci.Line2);
            builder.Property(ci => ci.Street);
            builder.Property(ci => ci.City);
            builder.Property(ci => ci.State);
            builder.Property(ci => ci.Gender);
            builder.Property(ci => ci.UserData);
            builder.Property(ci => ci.EmergencyContact);
            builder.Property(ci => ci.DOB);
            builder.Property(ci => ci.EmergencyContactPerson);
            builder.Property(ci => ci.PostalCode);
            builder.Property(ci => ci.FirstName);
            builder.Property(ci => ci.LastName);
            builder.Property(ci => ci.FullName);
            builder.Property(ci => ci.DocExpireDate);
            builder.Property(ci => ci.DocumentNumber);
            builder.Property(ci => ci.IdIssuingCountry);
        }
    }
}
