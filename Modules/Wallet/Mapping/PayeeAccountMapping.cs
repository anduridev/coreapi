using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class PayeeAccountMapping : IEntityTypeConfiguration<PayeeAccountEntity>
    {
        public void Configure(EntityTypeBuilder<PayeeAccountEntity> builder)
        {
            builder.ToTable("PayeeAccounts", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.FavouriteName);
            builder.Property(c => c.TransferType);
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
            builder.Property(c => c.AccNoorWalletAddress);
            builder.Property(c => c.WalletCode);
            builder.Property(c => c.Network);
            builder.Property(c => c.IsAgree);
            builder.Property(c => c.BeneficiaryName);
            builder.Property(c => c.Relation);
            builder.Property(c => c.BankName);
            builder.Property(c => c.SwiftRouteBICNumber);
            builder.Property(c => c.BankBranch);
            builder.Property(c => c.BIC);
            builder.Property(c => c.IBAN);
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
            builder.Property(c => c.BeneficiaryId);
            builder.Property(c => c.AppName);
            builder.Property(c => c.PaymentType);
            builder.Property(c => c.PaymentInfo);
            builder.Property(c => c.StableCoinPayout);
            builder.Property(c => c.IsCoolingPeriod);
            builder.Property(c => c.IsOnTheGo);
        }

    }
}
