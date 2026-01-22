using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings
{
    public class CasesMapping : IEntityTypeConfiguration<CasesEntity>
    {
        public void Configure(EntityTypeBuilder<CasesEntity> builder)
        {
            builder.ToTable("Cases", "Support");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.CaseNumber);
            builder.Property(x => x.CaseTitle);
            builder.Property(x => x.CustomerCaseTitle);
            builder.Property(x => x.CustomerId);
            builder.Property(x => x.TypeId);
            builder.Property(x => x.IsReqforDoc);
            builder.Property(x => x.IsCrypto);
            builder.Property(x => x.Remarks);
            builder.Property(x => x.State);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.ModifiedDate);
            builder.Property(x => x.ModifiedBy);
            builder.Property(x => x.Status);
            builder.Property(x => x.Type);
            builder.Property(x => x.AppName);
            builder.Property(x => x.Reason);
        }
    }
}
