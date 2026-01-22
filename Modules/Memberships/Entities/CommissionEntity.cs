namespace Core.API.Modules.Memberships.Entities
{
    public class CommissionEntity
    {
        public Guid Id { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? CustomerId { get; set; }
        public string? MembershipType { get; set; }
        public string? AppName { get; set; }
        public string? Action { get; set; }
        public string? Currency { get; set; }
        public string? CurrencyType { get; set; }
        public bool? IsMinMax { get; set; }
        public decimal? MinFee { get; set; }
        public decimal? MaxFee { get; set; }
        public decimal? PRMinFee { get; set; }
        public decimal? PRMaxFee { get; set; }
        public decimal? PRFlatFee { get; set; }
        public bool? IsFlat { get; set; }
        public decimal? FlatFee { get; set; }

        public decimal? IssuingFee { get; set; }
        public decimal? PRIssuingFee { get; set; }
        public decimal? CommonCardIssuingFee { get; set; }
        public decimal? PRCommonCardIssuingFee { get; set; }

        public decimal? FreightFee { get; set; }
        public decimal? MaintenanceFee { get; set; }
        public decimal? PRMaintenanceFee { get; set; }
        public decimal? NonEEAConsumptionFee { get; set; }
        public decimal? PRNonEEAConsumptionFee { get; set; }

        public decimal? RechargeMinFee { get; set; }
        public decimal? PRRechargeMinFee { get; set; }
        public decimal? RechargeMaxFee { get; set; }
        public decimal? PRRechargeMaxFee { get; set; }

        public decimal? ATMBalanceInquiryFee { get; set; }
        public decimal? PRATMBalanceInquiryFee { get; set; }

        public decimal? CardCancellationFee { get; set; }
        public decimal? PRCardCancellationFee { get; set; }

        public decimal? TransactionFee { get; set; }
        public decimal? PRTransactionFee { get; set; }

        public decimal? MinLimit { get; set; }
        public decimal? PRMinLimit { get; set; }
        public decimal? MaxLimit { get; set; }
        public decimal? PRMaxLimit { get; set; }



        public decimal? AccountBalanceLimit { get; set; }
        public decimal? PRAccountBalanceLimit { get; set; }
        public decimal? MonthlyRechargeLimit { get; set; }
        public decimal? PRMonthlyRechargeLimit { get; set; }
        public decimal? DailyRechargeLimit { get; set; }
        public decimal? PRDailyRechargeLimit { get; set; }
        public decimal? DailyPaymentLimit { get; set; }
        public decimal? PRDailyPaymentLimit { get; set; }
        public decimal? ATMDailyWithdrawalLimit { get; set; }
        public decimal? PRATMDailyWithdrawalLimit { get; set; }

        public decimal? SpendingLimit { get; set; }
        public decimal? PRSpendingLimit { get; set; }


        public decimal? RechargeMinLimit { get; set; }
        public decimal? PRRechargeMinLimit { get; set; }
        public decimal? RechargeMaxLimit { get; set; }
        public decimal? PRRechargeMaxLimit { get; set; }
        public decimal? FirstRechargeAmount { get; set; }
        public decimal? PRFirstRechargeAmount { get; set; }

        public decimal? AtmWithdrawlFee { get; set; }
        public decimal? PRAtmWithdrawlFee { get; set; }


        public DateTime? CreatedDate { get; set; }
        public string? UserCreated { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public string? Remarks { get; set; }
        public int Status { get; set; }
        public int? RecOrder { get; set; }
        public Guid? CommissionsMasterId { get; set; }
        public string? Channel { get; set; }
        public string? SharedApps { get; set; }

        public decimal? RefMinFee { get; set; }
        public decimal? RefMaxFee { get; set; }
        public string? RefType { get; set; }
        public bool? IsRefMinMax { get; set; }
        public bool? IsFixedFee { get; set; }
        public string? Levels { get; set; }

    }
}