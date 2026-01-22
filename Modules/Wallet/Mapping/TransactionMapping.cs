using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class TransactionMapping : IEntityTypeConfiguration<TransactionEntity>
    {
        public void Configure(EntityTypeBuilder<TransactionEntity> builder)
        {
            builder.ToTable("Transaction", "Finance");

            builder.Property(t => t.Id).IsRequired();
            builder.Property(t => t.CustomerId);
            builder.Property(t => t.CustomerWalletId);
            builder.Property(t => t.PayReceiveABId);
            builder.Property(t => t.MerchantId);
            builder.Property(t => t.TxDate);
            builder.Property(t => t.TxId);
            builder.Property(t => t.TxRef);
            builder.Property(t => t.TxSource);
            builder.Property(t => t.TxType);
            builder.Property(t => t.TxSubType);
            builder.Property(t => t.TxWallet);
            builder.Property(t => t.TxWith);
            builder.Property(t => t.AccNoOrCryptoAddress);
            builder.Property(t => t.Network);
            builder.Property(t => t.RateinBase).HasPrecision(36, 18);
            builder.Property(t => t.Price).HasPrecision(36, 18);
            builder.Property(t => t.Volume).HasPrecision(36, 18);
            builder.Property(t => t.Before).HasPrecision(36, 18);
            builder.Property(t => t.Amount).HasPrecision(36, 18);
            builder.Property(t => t.ReceivedAmount).HasPrecision(36, 18);
            builder.Property(t => t.After).HasPrecision(36, 18);
            builder.Property(t => t.Comission).HasPrecision(36, 18);
            builder.Property(t => t.Fee).HasPrecision(36, 18);
            builder.Property(t => t.FlatFee).HasPrecision(36, 18);
            builder.Property(t => t.Profit).HasPrecision(36, 18);
            builder.Property(t => t.Remarks);
            builder.Property(t => t.State);
            builder.Property(t => t.CreatedDate);
            builder.Property(t => t.CreatedBy);
            builder.Property(t => t.ModifiedBy);
            builder.Property(t => t.ModifiedDate);
            builder.Property(t => t.TxTradeNo);
            builder.Property(t => t.TxActionFrom);
            builder.Property(t => t.Action);
            builder.Property(t => t.ProductId);
            builder.Property(t => t.Note);
            builder.Property(t => t.SourceWallet);
            builder.Property(t => t.OurCost).HasPrecision(36, 18);
            builder.Property(t => t.SellOrderId);
            builder.Property(t => t.FirstRechargeFee).HasPrecision(36, 18);
            builder.Property(t => t.TotalComission).HasPrecision(36, 18);
            builder.Property(t => t.FreightFee).HasPrecision(36, 18);
            builder.Property(t => t.NetProfitInBase).HasPrecision(36, 18);
            builder.Property(t => t.CompanyProfitInBase).HasPrecision(36, 18);
            builder.Property(t => t.TypeId);
            builder.Property(t => t.FirstRechargeFee);
            builder.Property(t => t.ProductType);
            builder.Property(t => t.SenderName);
            builder.Property(t => t.SenderAccountNumber);
            builder.Property(t => t.SenderBankName);
            builder.Property(t => t.AffilateCustomerId);
            builder.Property(t => t.PaymentType);
            builder.Property(t => t.AMLStatus);
            builder.Property(t => t.TransactionReferenceId);
            builder.Property(t => t.AffilateFee).HasPrecision(36, 18);
            builder.Property(t => t.AffilateFeePercentage).HasPrecision(36, 18);
            builder.Property(t => t.NetProfit).HasPrecision(36, 18);

            builder.Property(t => t.TXActionType);
            builder.Property(t => t.IpAddress);
            builder.Property(t => t.CustomerWalletMasterId);
            builder.Property(x => x.TotalReferelAmount).HasPrecision(36, 18);

            builder.Property(x => x.ReferenceLevels);
            builder.Property(x => x.ReferenceType);
            builder.Property(x => x.CompanyProfit).HasPrecision(36, 18);


            builder.HasOne(p => p.CustomerWalletEntity).WithMany(b => b.TransactionEntities).HasForeignKey(b => b.CustomerWalletId);

        }
    }
}
