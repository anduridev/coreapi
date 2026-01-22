using Core.API.Modules.Team.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Team.Mappings
{
    public class AspNetUserClaimsMapping : IEntityTypeConfiguration<AspNetUserClaimsEntity>
    {
        public void Configure(EntityTypeBuilder<AspNetUserClaimsEntity> builder)
        {
            builder.ToTable("AspNetUserClaims", "dbo");
            builder.Property(x => x.Id);
            builder.Property(x => x.UserId);
            builder.Property(x => x.ClaimType);
            builder.Property(x => x.ClaimValue);

            builder.HasOne(x => x.AspNetUsersEntity)
    .WithMany(x => x.AspNetUserClaims)
    .HasForeignKey(x => x.UserId);
        }
    }
}
