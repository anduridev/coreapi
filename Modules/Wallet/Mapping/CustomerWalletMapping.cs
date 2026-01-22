using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class CustomerWalletMapping : IEntityTypeConfiguration<CustomerWalletEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerWalletEntity> builder)
        {
            builder.ToTable("CustomerWallet", "Member");

            builder.Property(w => w.Id).IsRequired();
            builder.Property(w => w.WalletId);
            builder.Property(w => w.Network);
            builder.Property(w => w.AccNoOrCryptoAddress);
            builder.Property(w => w.CoinNetworkId);
            builder.Property(w => w.Amount).HasPrecision(36, 18);
            builder.Property(w => w.ProductId);
            builder.Property(w => w.Currency);
            builder.Property(w => w.Type);
            builder.Property(w => w.Provider);
            builder.Property(w => w.CardType);
            builder.Property(w => w.ProviderProgramId);
            builder.Property(w => w.AccountHolderStatus);
            builder.Property(w => w.AccountId);
            builder.Property(w => w.BBAN);
            builder.Property(w => w.BIC);
           
            builder.Property(w => w.BankCountry);
            builder.Property(w => w.BankStatus);
            builder.Property(w => w.Status);
            builder.Property(w => w.Resonforcancelation);
            builder.Property(w => w.Logo);
            builder.Property(w => w.State);
            builder.Property(w => w.CreatedBy);
            builder.Property(w => w.CreatedDate);
            builder.Property(w => w.ModifiedDate);
            builder.Property(w => w.ModifiedBy);
            builder.Property(w => w.CustomerId);
            builder.Property(w => w.CurrencyType);
            builder.Property(w => w.CardTradeNo);
            builder.Property(w => w.ProductName);
            builder.Property(w => w.Recorder);
          //  builder.Property(w => w.MerchantId);
            builder.Property(w => w.AddressId);
            builder.Property(w => w.EnvelopeNumber);
            builder.Property(w => w.IHaveCard);
            builder.Property(w => w.AdminState);
            builder.Property(w => w.AdditioanldocforActiveCard);
            builder.Property(w => w.AppName);
            builder.Property(w => w.AssignedTo);
            builder.Property(w => w.IsDefault);
            builder.Property(w => w.DfnsCoinNetwork);
            builder.Property(w => w.ContractAddress);
            builder.Property(w => w.BankVAId);
            builder.Property(w => w.BankDetails);
            builder.Property(w => w.HoldAmount);

            builder.Property(p => p.ConcurrencyStamp)
              .IsConcurrencyToken()
              .HasMaxLength(36);




            builder.HasOne(p => p.CustomerWalletMasterEntity)
        .WithMany(b => b.CustomerWalletEntities)
        .HasForeignKey(b => b.WalletId);



        }
    }
}
