using Core.API.Modules.Wallet.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Wallet.Mapping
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
