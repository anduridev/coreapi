using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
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
            builder.Property(t => t.ProductId);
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
            builder.Property(t => t.After).HasPrecision(36, 18);
            builder.Property(t => t.Comission).HasPrecision(36, 18);
            builder.Property(t => t.Fee).HasPrecision(36, 18);
            builder.Property(t => t.NetAmount).HasPrecision(36, 18);
            builder.Property(t => t.Profit).HasPrecision(36, 18);
            builder.Property(t => t.Remarks);
            builder.Property(t => t.State);
            builder.Property(t => t.Note);
            builder.Property(t => t.CreatedDate);
            builder.Property(t => t.CreatedBy);
            builder.Property(t => t.TxTradeNo);
            builder.Property(t => t.TxActionFrom);
            builder.Property(t => t.Action);
            builder.Property(t => t.DepositRefId);
            builder.Property(t => t.Status);
            builder.Property(t => t.TypeId);
            builder.Property(t => t.SourceWallet);
            builder.Property(t => t.OurCost).HasPrecision(36, 18);
            builder.Property(t => t.SellOrderId);
            builder.Property(t => t.AffilateFee).HasPrecision(36, 18);
            builder.Property(t => t.AffilateFeePercentage).HasPrecision(36, 18);
            builder.Property(t => t.TotalComission).HasPrecision(36, 18);
            builder.Property(t => t.FreightFee).HasPrecision(36, 18);
            builder.Property(t => t.PaymentType);
            builder.Property(t => t.AffilateCustomerId);
            builder.Property(t => t.MerchantId);
            builder.Property(t => t.ProductType);
            builder.Property(t => t.FlatFee).HasPrecision(36, 18);
            builder.Property(t => t.NetProfitInBase).HasPrecision(36, 18);
            builder.Property(t => t.CompanyProfitInBase).HasPrecision(36, 18);
            builder.Property(t => t.CommissionJson);
            builder.Property(t => t.SenderName);
            builder.Property(t => t.SenderBankName);
            builder.Property(t => t.SenderAccountNumber);
            builder.Property(t => t.TransactionStatus);
            builder.Property(t => t.TransactionReferenceId);
            builder.Property(t => t.PreSettlementAmount);
            builder.Property(t => t.PreSettlementDate);
            builder.Property(t => t.AMLStatus);
            builder.Property(t => t.RiskScore);
            builder.Property(t => t.AMLProvider);
            builder.Property(t => t.ModifiedDate);


            builder.Property(t => t.MerchantName);
            builder.Property(t => t.MccCode);
            builder.Property(t => t.MccCategory);
            builder.Property(t => t.RetryCount);
            builder.Property(t => t.PaymentStatus);
            builder.Property(x => x.IsFundsReversal);
            builder.Property(x => x.TXActionType);
            builder.Property(x => x.CustomerWalletMasterId);
            builder.Property(x => x.TotalReferelAmount).HasPrecision(25, 8);
            builder.Property(x => x.ReferenceLevels);
            builder.Property(x => x.ReferenceType);
            builder.Property(x => x.FirstRechargeFee).HasPrecision(36, 18);
            builder.Property(x => x.ToValue).HasPrecision(36, 18);
            builder.Property(x => x.ToValueBefore).HasPrecision(36, 18);
            builder.Property(x => x.ToValueAfter).HasPrecision(36, 18);
            builder.Property(x => x.CompanyProfit).HasPrecision(36, 18);
            builder.Property(t => t.MarchantCountry);

        }
    }
}
