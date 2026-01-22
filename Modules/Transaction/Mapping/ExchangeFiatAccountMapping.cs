using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class ExchangeFiatAccountMapping : IEntityTypeConfiguration<ExchangeFiatAccountEntity>
    {
        public void Configure(EntityTypeBuilder<ExchangeFiatAccountEntity> builder)
        {
            builder.ToTable("ExchangeFiatAccounts", "Master");

            builder.Property(e => e.Id).IsRequired();
            builder.Property(e => e.ProductPairId);
            builder.Property(e => e.Name);
            builder.Property(e => e.Currency);
            builder.Property(e => e.Network);
            builder.Property(e => e.BankAddress);
            builder.Property(e => e.AccountOrIbanNumber);
            builder.Property(e => e.RoutingNumber);
            builder.Property(e => e.SwiftOrBicCode);
            builder.Property(e => e.BeneficiaryName);
            builder.Property(e => e.BeneficiaryAddress);
            builder.Property(e => e.BeneficiaryReferenceNumber);
            builder.Property(e => e.Status);
            builder.Property(e => e.CreatedDate);
            builder.Property(e => e.ModifiedDate);
            builder.Property(e => e.CreatedBy);
            builder.Property(e => e.ModifiedBy);
            builder.Property(e => e.Country);
            builder.Property(e => e.State);
            builder.Property(e => e.PostalCode);
        }
    }
}
