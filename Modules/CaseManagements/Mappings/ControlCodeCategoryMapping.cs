using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class ControlCodeCategoryMapping : IEntityTypeConfiguration<ControlCodeCategoryEntity>
    {
        public void Configure(EntityTypeBuilder<ControlCodeCategoryEntity> builder)
        {
            builder.ToTable("ControlCodeCategory", "Common");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.Code).IsRequired();
            builder.Property(ci => ci.UserCreated);
            builder.Property(ci => ci.CreatedDate);
            builder.Property(ci => ci.ModifiedBy);
            builder.Property(ci => ci.ModifiedDate);
            builder.Property(ci => ci.Status);
            builder.Property(ci => ci.Remarks);


        }
    }
}
