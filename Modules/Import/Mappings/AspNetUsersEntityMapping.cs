using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Import.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Import.Mappings
{
    public class AspNetUsersEntityMapping : IEntityTypeConfiguration<AspNetUsersEntity>
    {
        public void Configure(EntityTypeBuilder<AspNetUsersEntity> builder)
        {
            builder.ToTable("AspNetUsers");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.UserName);
            builder.Property(ci => ci.Email);
            builder.Property(ci => ci.PhoneNumber);
            builder.Property(ci => ci.PhoneNumberConfirmed);
            builder.Property(ci => ci.TwoFactorEnabled);
            builder.Property(ci => ci.EmailConfirmed);
            builder.Property(ci => ci.LockoutEnabled);
            builder.Property(ci => ci.LockoutEnd);
        }
    }
}
