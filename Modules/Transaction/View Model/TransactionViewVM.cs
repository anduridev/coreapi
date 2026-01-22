using NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model;

namespace NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model
{


    public class AdminTransaction : Transactions
    {
        public Guid? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? AccountNumberOrAddress { get; set; }
        public string? Module { get; set; }
        public string? Currency { get; set; }
        public decimal? BeforeAmount { get; set; }
        public decimal? AfterAmount { get; set; }
        public decimal? Commission { get; set; }
        public decimal? FlatFee { get; set; }
        public decimal? FreightFee { get; set; }
        public decimal? TotalComission { get; set; }
        public decimal? OurCost { get; set; }
        public decimal? Profit { get; set; }
        public decimal? AffilateFee { get; set; }
        public decimal? NetProfit { get; set; }
        public decimal? CompanyProfit { get; set; }
        public string? TransactionReference { get; set; }
        public string? SenderName { get; set; }
        public string? SenderBankName { get; set; }
        public string? SenderBankAccountNumber { get; set; }
        public string? Remarks { get; set; }
        public string? CommissionInfo { get; set; }
        public string? AMLStatus { get; set; }
        //public bool? IsFundsReversal { get; set; }
        public string? RiskScoreProvider { get; set; }
        public decimal? Riskscore { get; set; }
        public string? Action { get; set; }
        public string? ActionType { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Explorer { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? PostSettlementAmount { get; set; }
        public decimal? TotalReferalAmount { get; set; }
        public decimal? NetProfitInBase { get; set; }
        public decimal? CompanyProfitInBase { get; set; }
        public DateTime? PostSettlementDate { get; set; }
        public int? RetryCount { get; set; }
        public string? MerchantName { get; set; }

        public string? TowalletCode { get; set; }
        public decimal? ToValueBefore { get; set; }
        public decimal? ToValue { get; set; }
        public decimal? TovalueAfter { get; set; }
    }

}
