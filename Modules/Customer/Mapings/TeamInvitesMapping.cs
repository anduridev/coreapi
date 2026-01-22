using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
{
    public class TeamInvitesMapping : IEntityTypeConfiguration<TeamInvitesEntity>
    {
        public void Configure(EntityTypeBuilder<TeamInvitesEntity> builder)
        {
            builder.ToTable("TeamInvites", "Member");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.FirstName);
            builder.Property(c => c.LastName);
            builder.Property(c => c.Email);
            builder.Property(c => c.PhoneNo);
            builder.Property(c => c.MembershipType);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.PhoneCode);
        }
    }
}
