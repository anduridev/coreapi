using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Mapping
{
    public class CompanyInformationMapping : IEntityTypeConfiguration<CompanyInformation>
    {
        public void Configure(EntityTypeBuilder<CompanyInformation> builder)
        {
            builder.ToTable("CompanyInformation ", "KYC");
            builder.Property(x => x.Id);
            builder.Property(x => x.UserProfileId);
            builder.Property(x => x.ApplicantId);
            builder.Property(x => x.Name);
            builder.Property(x => x.RegistrationNumber);
            builder.Property(x => x.Country);
            builder.Property(x => x.Address);
            builder.Property(x => x.Type);
            builder.Property(x => x.Email);
            builder.Property(x => x.PhoneNo);
            builder.Property(x => x.TaxId);
            builder.Property(x => x.RegistrationLocation);
            builder.Property(x => x.PostalAddress);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.FirstName);
            builder.Property(x => x.LastName);
            builder.Property(x => x.MiddleName);
            builder.Property(x => x.Gender);
            builder.Property(x => x.Nationality);
            builder.Property(x => x.Street);
            builder.Property(x => x.State);
            builder.Property(x => x.BuildingNumber);
            builder.Property(x => x.Town);
            builder.Property(x => x.PostCode);
            builder.Property(x => x.Website);
           
            builder.Property(x => x.FlatNumber);
            builder.Property(x => x.DateofIncorporation);

            builder.Property(x => x.IsDefault);
            builder.Property(x => x.Line2);
            builder.Property(x => x.Provider);
            builder.Property(x => x.CompanyType);
            builder.Property(x => x.Industry);

        }
    }
}
