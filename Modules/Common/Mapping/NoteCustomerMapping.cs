using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class NoteCustomerMapping : IEntityTypeConfiguration<NotesCustomerEntity>
    {
        public void Configure(EntityTypeBuilder<NotesCustomerEntity> builder)
        {
            builder.ToTable("NoteCustomers", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.NoteId);
            builder.Property(c => c.Status);
        }
    }
}
