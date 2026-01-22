using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Import.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Import.Mappings
{
    public class ImportDetailsMappings : IEntityTypeConfiguration<ImportDetailsEntities>
    {
        public void Configure(EntityTypeBuilder<ImportDetailsEntities> builder)
        {
            builder.ToTable("ImportDetails", "Import");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.ImportId);

            builder.Property(e => e.FirstName);

            builder.Property(e => e.LastName);
            builder.Property(e => e.BussinessName);

            builder.Property(e => e.UserName);
            builder.Property(e => e.Email);

            builder.Property(e => e.PhoneNumber);

            builder.Property(e => e.Country);

            builder.Property(e => e.IsBussiness);

            builder.Property(e => e.Remarks);

            builder.Property(e => e.State);

            builder.Property(e => e.SystemRemarks);
        }
    }
}
