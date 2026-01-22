using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Security.Entities;

namespace NeoBankContainers.Services.Core.API.Security.Mappings
{
    public class RolePermissionMapping : IEntityTypeConfiguration<RolePermissionEntity>
    {
        public void Configure(EntityTypeBuilder<RolePermissionEntity> builder)
        {
            builder.ToTable("RolePermission", "Security");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.RoleId);
            builder.Property(x => x.AppName);
            builder.Property(x => x.FeatureName);
            builder.Property(x => x.ScreenName);
            builder.Property(x => x.IsEnabled);
            builder.Property(x => x.Permissions);
            builder.Property(x => x.Permissionkey);
            builder.Property(x => x.Status);
            builder.Property(x => x.RecOrder);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.ModifiedBy);
            builder.Property(x => x.ModifiedDate);
            builder.Property(x => x.ParentId);
            builder.Property(x => x.Path);
            builder.Property(x => x.IsAnalytics);
            builder.Property(x => x.ClassName);
            builder.Property(x => x.IsEnableHelpLink);
            builder.Property(x => x.HelpLinkURL);
        }
    }
}
