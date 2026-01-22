using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;
namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{

    public class JsonListMapping : IEntityTypeConfiguration<JsonListEntity>
    {
        public void Configure(EntityTypeBuilder<JsonListEntity> builder)
        {
            builder.ToTable("JsonList", "Common");
            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.ModuleName);
            builder.Property(ci => ci.ScreenName);
            builder.Property(ci => ci.Code);
            builder.Property(ci => ci.Name);
            builder.Property(ci => ci.JsonData);
            builder.Property(ci => ci.ModifiedDate);
            builder.Property(ci => ci.ModifiedBy);
            builder.Property(ci => ci.Status);
        }
    }

}

