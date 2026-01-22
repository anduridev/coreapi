using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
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
            builder.Property(ci => ci.ModifiedDate);
        }
    }
}
