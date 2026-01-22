using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Mapping
{
    public class PayeeAccountsDetailsMappings : IEntityTypeConfiguration<PayeeAccountsDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<PayeeAccountsDetailsEntity> builder)
        {
            builder.ToTable("PayeeAccountsDetails", "Common");
            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.TypeId);
            builder.Property(c => c.ModuleName);
            builder.Property(c => c.ProviderName);
            builder.Property(c => c.ProviderRequestJson);
            builder.Property(c => c.ProviderRefId);
            builder.Property(c => c.ProviderStatus);
            builder.Property(c => c.FailedRemarks);
            builder.Property(c => c.Remarks);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.ModifiedDate);



        }
    }
}
