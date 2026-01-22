using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Mapping
{
    public class CompanyBeneficiariesMapping : IEntityTypeConfiguration<CompanyBeneficiaries>
    {
        public void Configure(EntityTypeBuilder<CompanyBeneficiaries> builder)
        {
            builder.ToTable("CompanyBeneficiaries", "Kyc");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.ApplicantId);
            builder.Property(ci => ci.CompanyInfoId);
            builder.Property(ci => ci.Email);
            builder.Property(ci => ci.FirstName);
            builder.Property(ci => ci.MiddleName);
            builder.Property(ci => ci.LastName);
            builder.Property(ci => ci.Dob);
            builder.Property(ci => ci.Nationality);
            builder.Property(ci => ci.CountryOfBirth);
            builder.Property(ci => ci.PhoneNo);
            builder.Property(ci => ci.Street);
            builder.Property(ci => ci.State);
            builder.Property(ci => ci.BuildingNumber);
            builder.Property(ci => ci.Town);
            builder.Property(ci => ci.PostCode);
            builder.Property(ci => ci.Country);
            builder.Property(ci => ci.Type);
            builder.Property(ci => ci.TotalFilesCount);
            builder.Property(ci => ci.CreatedDate);


            builder.HasOne(p => p.CompanyInformation)
          .WithMany(b => b.CompanyBeneficiaries)
          .HasForeignKey(b => b.CompanyInfoId);

        }
    }
}
