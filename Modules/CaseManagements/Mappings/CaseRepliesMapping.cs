using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class CaseRepliesMapping : IEntityTypeConfiguration<CaseRepliesEntity>
    {
        public void Configure(EntityTypeBuilder<CaseRepliesEntity> builder)
        {
            builder.ToTable("CaseReplies", "Support");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.DocumentDetailId);
            builder.Property(ci => ci.Path);
            builder.Property(ci => ci.Reply);
            builder.Property(ci => ci.RepliedBy);
            builder.Property(ci => ci.RepliedDate);
            builder.Property(ci => ci.IsCustomer);
        }
    }
}
