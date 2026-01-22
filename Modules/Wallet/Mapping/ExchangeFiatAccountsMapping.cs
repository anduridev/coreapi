using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class ExchangeFiatAccountsMapping : IEntityTypeConfiguration<ExchangeFiatAccountsEntity>
    {
        public void Configure(EntityTypeBuilder<ExchangeFiatAccountsEntity> builder)
        {
            builder.ToTable("ExchangeFiatAccounts", "Master");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.ProductPairId);
            builder.Property(c => c.Name);
            builder.Property(c => c.Currency);
            builder.Property(c => c.Network);
            builder.Property(c => c.BankAddress);
            builder.Property(c => c.AccountOrIbanNumber);
            builder.Property(c => c.RoutingNumber);
            builder.Property(c => c.SwiftOrBicCode);
            builder.Property(c => c.BeneficiaryName);
            builder.Property(c => c.BeneficiaryAddress);
            builder.Property(c => c.BeneficiaryReferenceNumber);
            builder.Property(c => c.Status);
            builder.Property(c => c.AccountName);
            builder.Property(c => c.PostalCode);
       
        }
    }
}
