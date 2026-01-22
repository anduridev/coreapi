using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Mapping
{
    public class PayeeMapping : IEntityTypeConfiguration<PayeeEntity>
    {
        public void Configure(EntityTypeBuilder<PayeeEntity> builder)
        {
            builder.ToTable("PayeeAccounts", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.FavouriteName);
            builder.Property(c => c.TransferType);
            builder.Property(c => c.AccountType);
            builder.Property(c => c.FirstName);
            builder.Property(c => c.MiddleName);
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
            builder.Property(c => c.BankCountry);
            builder.Property(c => c.BankName);
            builder.Property(c => c.SwiftRouteBICNumber);
            builder.Property(c => c.BankBranch);
            builder.Property(c => c.BIC);
            builder.Property(c => c.IBAN);
            builder.Property(c => c.ABARoutingCode);
            builder.Property(c => c.BranchCode);
            builder.Property(c => c.BankCode);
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
            builder.Property(c => c.AnalyticsId);
            builder.Property(c => c.WalletSource);
            builder.Property(c => c.DigitallySigned);

            builder.Property(c => c.ProofType);
            builder.Property(c => c.OtherWallet);
            builder.Property(c => c.AddressType);
            builder.Property(c => c.DateOfBirth);
            builder.Property(c => c.BusinessType);
            builder.Property(c => c.PaymentType);
            builder.Property(c => c.PaymentInfo);
            builder.Property(c => c.DocType);
            builder.Property(c => c.DocFront);
            builder.Property(c => c.DocBack);
            builder.Property(c => c.DocNo);
            builder.Property(c => c.BusinessRegistrationNumber);
            builder.Property(c => c.AppName);
            builder.Property(c => c.PaymentAccountType);
            builder.Property(c => c.CaseId);
            builder.Property(c => c.PhoneCode);
            builder.Property(c => c.StableCoinPayout);
            builder.Property(c => c.Amount);
            builder.Property(c => c.AMLStatus);
            builder.Property(c => c.AMLProvider);
            builder.Property(c => c.Riskscore);
            builder.Property(c => c.IsCoolingPeriod);
            builder.Property(c => c.IsOnTheGo);
            builder.Property(c => c.Street);
            builder.Property(c => c.BankAddress);
            builder.Property(c => c.RemittancePurpose);
            builder.Property(c => c.BankCity);
            builder.Property(c => c.BankPostalCode);
            builder.Property(c => c.Walletsource);
        }
    }
}
