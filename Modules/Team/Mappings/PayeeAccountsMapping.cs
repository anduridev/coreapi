using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Team.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Mappings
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
            builder.Property(e => e.FirstName).HasColumnName("FirstName").HasMaxLength(50);
            builder.Property(e => e.LastName).HasColumnName("LastName").HasMaxLength(50);
            builder.Property(e => e.Email).HasColumnName("Email").HasMaxLength(50);
            builder.Property(e => e.PhoneNumber).HasColumnName("PhoneNumber").HasMaxLength(20);
            builder.Property(e => e.Address).HasColumnName("Address").HasMaxLength(256);
            builder.Property(e => e.City).HasColumnName("City").HasMaxLength(50);
            builder.Property(e => e.State).HasColumnName("State").HasMaxLength(50);
            builder.Property(e => e.Country).HasColumnName("Country").HasMaxLength(50);
            builder.Property(e => e.PostalCode).HasColumnName("PostalCode").HasMaxLength(20);
            builder.Property(e => e.CurrencyType).HasColumnName("CurrencyType").HasMaxLength(50);
            builder.Property(e => e.AccNoorWalletAddress).HasColumnName("AccNoorWalletAddress").HasMaxLength(256);
            builder.Property(e => e.WalletCode).HasColumnName("WalletCode").HasMaxLength(50);
            builder.Property(e => e.Network).HasColumnName("Network").HasMaxLength(20);
            builder.Property(e => e.IsAgree).HasColumnName("IsAgree");
            builder.Property(e => e.BeneficiaryName).HasColumnName("BeneficiaryName").HasMaxLength(100);
            builder.Property(e => e.Relation).HasColumnName("Relation").HasMaxLength(100);
            builder.Property(e => e.BankName).HasColumnName("BankName").HasMaxLength(100);
            builder.Property(e => e.SwiftRouteBICNumber).HasColumnName("SwiftRouteBICNumber").HasMaxLength(100);
            builder.Property(e => e.BankBranch).HasColumnName("BankBranch").HasMaxLength(50);
            builder.Property(e => e.BIC).HasColumnName("BIC").HasMaxLength(50);
            builder.Property(e => e.IBAN).HasColumnName("IBAN").HasMaxLength(50);
            builder.Property(e => e.ABARoutingCode).HasColumnName("ABARoutingCode").HasMaxLength(50);
            builder.Property(e => e.UKShortCode).HasColumnName("UKShortCode").HasMaxLength(20);
            builder.Property(e => e.Documents).HasColumnName("Documents").HasMaxLength(4000);
            builder.Property(e => e.AdminDocuments).HasColumnName("AdminDocuments").HasMaxLength(4000);
            builder.Property(e => e.RejectReason).HasColumnName("RejectReason").HasMaxLength(256);
            builder.Property(e => e.WhiteListState).HasColumnName("WhiteListState").HasMaxLength(20);
            builder.Property(e => e.WhiteilstRemarks).HasColumnName("whiteilstRemarks").HasMaxLength(256);
            builder.Property(e => e.UserCreated).HasColumnName("UserCreated").HasMaxLength(100);
            builder.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            builder.Property(e => e.ModifiedBy).HasColumnName("ModifiedBy").HasMaxLength(100);
            builder.Property(e => e.ModifiedDate).HasColumnName("ModifiedDate");
            builder.Property(e => e.Status).HasColumnName("Status");
            builder.Property(e => e.ProviderType).HasColumnName("ProviderType").HasMaxLength(50);
            builder.Property(e => e.AccountType).HasColumnName("AccountType").HasMaxLength(50);
            builder.Property(e => e.BeneficiaryId);
            builder.Property(e => e.PaymentType);
            builder.Property(e => e.PaymentInfo);
        }
    }
}
