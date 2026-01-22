using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class CommissionsMasterMappings : IEntityTypeConfiguration<CommissionsMasterEntity>
    {
        public void Configure(EntityTypeBuilder<CommissionsMasterEntity> builder)
        {
            builder.ToTable("CommissionsMaster", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Name);
            //builder.Property(c => c.ReferralBonus);

        }
    }
}