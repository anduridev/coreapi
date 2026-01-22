using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class ControlCodeMapping : IEntityTypeConfiguration<ControlCodeEntity>
    {
        public void Configure(EntityTypeBuilder<ControlCodeEntity> builder)
        {
            builder.ToTable("ControlCode", "Common");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.ControlCodeCategoryId).IsRequired();
            builder.Property(ci => ci.CodeKey).IsRequired();

            builder.Property(ci => ci.CodeValue).IsRequired();
            builder.Property(ci => ci.CreatedDate);
            builder.Property(ci => ci.ModifiedDate);

            builder.Property(ci => ci.UserCreated);

            builder.Property(ci => ci.ModifiedBy);

            builder.Property(ci => ci.Text);
            builder.Property(ci => ci.No);
            builder.Property(ci => ci.RecOrder);

            builder.HasOne(p => p.ControlCodeCategory)
            .WithMany(b => b.ControlCodes)
            .HasForeignKey(b => b.ControlCodeCategoryId);
        }
    }
}
