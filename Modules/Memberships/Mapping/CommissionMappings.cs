using Core.API.Modules.Memberships.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Memberships.Mapping
{

    public class CommissionMappings : IEntityTypeConfiguration<CommissionEntity>
    {
        public void Configure(EntityTypeBuilder<CommissionEntity> builder)
        {

            builder.ToTable("Commissions", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.ProductId);
            builder.Property(c => c.CustomerId);
            builder.Property(c => c.MembershipType).IsRequired().HasMaxLength(50);
            builder.Property(c => c.AppName).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Action).HasMaxLength(50);
            builder.Property(c => c.Currency).HasMaxLength(5);
            builder.Property(c => c.CurrencyType).HasMaxLength(20);
            builder.Property(c => c.IsMinMax);
            builder.Property(c => c.MinFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.MaxFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRMinFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRMaxFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.IsFlat);
            builder.Property(c => c.FlatFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRFlatFee).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.IssuingFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRIssuingFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.CommonCardIssuingFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRCommonCardIssuingFee).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.FreightFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.MaintenanceFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRMaintenanceFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.NonEEAConsumptionFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRNonEEAConsumptionFee).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.RechargeMinFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRRechargeMinFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.RechargeMaxFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRRechargeMaxFee).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.ATMBalanceInquiryFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRATMBalanceInquiryFee).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.CardCancellationFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRCardCancellationFee).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.TransactionFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRTransactionFee).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.MinLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRMinLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.MaxLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRMaxLimit).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.AccountBalanceLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRAccountBalanceLimit).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.MonthlyRechargeLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRMonthlyRechargeLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.DailyRechargeLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRDailyRechargeLimit).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.DailyPaymentLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRDailyPaymentLimit).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.ATMDailyWithdrawalLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRATMDailyWithdrawalLimit).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.SpendingLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRSpendingLimit).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.RechargeMinLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRRechargeMinLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.RechargeMaxLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRRechargeMaxLimit).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.FirstRechargeAmount).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRFirstRechargeAmount).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.AtmWithdrawlFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.PRAtmWithdrawlFee).HasColumnType("decimal(36, 18)");

            builder.Property(c => c.CreatedDate).HasColumnType("datetime2(7)");
            builder.Property(c => c.UserCreated).HasMaxLength(100);
            builder.Property(c => c.ModifiedDate).HasColumnType("datetime2(7)");
            builder.Property(c => c.ModifiedBy).HasMaxLength(100);
            builder.Property(c => c.Remarks).HasMaxLength(256);
            builder.Property(c => c.Status);
            builder.Property(c => c.RecOrder);
            builder.Property(c => c.CommissionsMasterId);
            builder.Property(c => c.Channel);
            builder.Property(c => c.SharedApps);
            builder.Property(c => c.RefMinFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.RefMaxFee).HasColumnType("decimal(36, 18)");
            builder.Property(c => c.RefType);
            builder.Property(c => c.IsFixedFee);
            builder.Property(c => c.IsRefMinMax);
            builder.Property(c => c.Levels);
        }
    }
}
