using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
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
