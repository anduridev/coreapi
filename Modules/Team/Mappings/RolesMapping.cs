using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Team.Entities;

namespace Core.API.Modules.Team.Mappings
{
    public class RolesMapping : IEntityTypeConfiguration<RolesEntity>
    {
        public void Configure(EntityTypeBuilder<RolesEntity> builder)
        {
            builder.ToTable("Role", "Security");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Role);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.ModifiedDate);
            builder.Property(x => x.ModifiedBy);
            builder.Property(x => x.Remarks);
            builder.Property(x => x.Status);
            builder.Property(x => x.AppId);
        }
    }
}