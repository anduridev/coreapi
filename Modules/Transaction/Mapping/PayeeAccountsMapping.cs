using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
{
    public class PayeeAccountsMapping : IEntityTypeConfiguration<PayeeAccountsEntity>
    {
        public void Configure(EntityTypeBuilder<PayeeAccountsEntity> builder)
        {
            builder.ToTable("PayeeAccounts", "Common");
            builder.Property(e => e.Id).HasColumnName("Id").IsRequired();
            builder.Property(e => e.CustomerId).HasColumnName("CustomerID").IsRequired();
            builder.Property(e => e.FavouriteName).HasColumnName("FavouriteName").HasMaxLength(100);
            builder.Property(e => e.TransferType).HasColumnName("TransferType").HasMaxLength(100);
            builder.Property(e => e.AccNoorWalletAddress).HasColumnName("AccNoorWalletAddress").HasMaxLength(256);
            builder.Property(e => e.WalletCode).HasColumnName("WalletCode").HasMaxLength(50);
            builder.Property(e => e.BeneficiaryName).HasColumnName("BeneficiaryName").HasMaxLength(100);
            builder.Property(e => e.IBAN).HasColumnName("IBAN").HasMaxLength(50);
            builder.Property(e => e.BeneficiaryId);

            builder.Property(c => c.FirstName);
            builder.Property(c => c.LastName);
            builder.Property(c => c.Email);
            builder.Property(c => c.PhoneNumber);
            builder.Property(c => c.Address);
            builder.Property(c => c.City);
            builder.Property(c => c.State);
            builder.Property(c => c.Country);
            builder.Property(c => c.PostalCode);
            builder.Property(c => c.CurrencyType);
            builder.Property(c => c.Network);
            builder.Property(c => c.IsAgree);
            builder.Property(c => c.Relation);
            builder.Property(c => c.BankName);
            builder.Property(c => c.SwiftRouteBICNumber);
            builder.Property(c => c.BankBranch);
            builder.Property(c => c.ABARoutingCode);
            builder.Property(c => c.UKShortCode);
            builder.Property(c => c.ProviderType);
            builder.Property(c => c.Documents);
            builder.Property(c => c.AdminDocuments);
            builder.Property(c => c.RejectReason);
            builder.Property(c => c.WhiteListState);
            builder.Property(c => c.WhiteilstRemarks);
            builder.Property(c => c.UserCreated);
            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.ModifiedBy);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.Status);
            builder.Property(c => c.AppName);
            builder.Property(c => c.PaymentType);
            builder.Property(c => c.PaymentInfo);
            builder.Property(c => c.StableCoinPayout);
            builder.Property(t => t.AMLStatus);
            builder.Property(t => t.RiskScore);
            builder.Property(t => t.AMLProvider);

        }
    }
}
