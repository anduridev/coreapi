using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Security.Entities;

namespace NeoBankContainers.Services.Core.API.Security.Mappings
{
    public class AspNetUsersMapping : IEntityTypeConfiguration<AspNetUsers>
    {
        public void Configure(EntityTypeBuilder<AspNetUsers> builder)
        {
            builder.ToTable("AspNetUsers");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.PhoneNumber);
        }
    }
}
