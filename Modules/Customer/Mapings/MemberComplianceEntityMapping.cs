using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
{
    public class MemberComplianceEntityMapping : IEntityTypeConfiguration<MemberComplianceEntity>
    {
        public void Configure(EntityTypeBuilder<MemberComplianceEntity> builder)
        {
            builder.ToTable("Compliance", "Member");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.CustomerId);
            builder.Property(ci => ci.RiskLevel);
            builder.Property(ci => ci.AccumulatedDeposit);
            builder.Property(ci => ci.AmountThreshold);


        }
    }
}
