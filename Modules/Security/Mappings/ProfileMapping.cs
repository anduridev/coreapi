using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Security.Entities;

namespace NeoBankContainers.Services.Core.API.Security.Mappings
{
    public class ProfileMapping : IEntityTypeConfiguration<ProfileEntity>
    {
        public void Configure(EntityTypeBuilder<ProfileEntity> builder)
        {
            builder.ToTable("Address", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Gender);
            builder.Property(c => c.Dob);
            builder.Property(c => c.IdIssuranceCountry);
            builder.Property(c => c.DocumentType);
            builder.Property(c => c.DocumentNumber);
            builder.Property(c => c.ExpirationDate);
            builder.Property(c => c.FrontIdPhoto);
            builder.Property(c => c.HandHoldingPhoto);
            builder.Property(c => c.EmergencyContact);

            builder.HasOne(p => p.Customer)
       .WithMany(b => b.ProfileEntities)
       .HasForeignKey(b => b.CustomerId);
        }
    }

}
