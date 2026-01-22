using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class CaseAssignersMapping : IEntityTypeConfiguration<CaseAssignaersEntity>
    {
        public void Configure(EntityTypeBuilder<CaseAssignaersEntity> builder)
        {
            builder.ToTable("CaseAssigners", "Support");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.UserId);
            builder.Property(x => x.Type);
            builder.Property(x => x.TypeId);
            builder.Property(x => x.CreatedDate);
            builder.HasOne(x => x.CasesEntity).WithMany(x => x.caseAssignaersEntities).HasForeignKey(x => x.TypeId);
        }
    }
}
