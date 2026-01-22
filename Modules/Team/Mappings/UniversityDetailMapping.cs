using Core.API.Modules.Team.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Team.Mappings
{
    public class UniversityDetailMapping : IEntityTypeConfiguration<UniversityDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<UniversityDetailsEntity> builder)
        {
            builder.ToTable("UniversityDetails", "Member");
            builder.Property(x => x.Id);
            builder.Property(x => x.CustomerId);
            builder.Property(x => x.ApplicantType);
            builder.Property(x => x.CurrentUniversity);
            builder.Property(x => x.IntendedStartDate);
            builder.Property(x => x.UniversityOrInstitution);
            builder.Property(x => x.ProgramType);
            builder.Property(x => x.AdditionalMessage);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.DestinationCountry);
            builder.Property(x => x.Documents);
        }
    }
}
