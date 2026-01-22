namespace Core.API.Modules.Transaction.View_Model
{
    public class CustomerTransactionKPI
    {
        public int? TotalTransactionCount { get; set; }
        public decimal? TotalRiskScoreAverage { get; set; }
        public int? TotalTransactioApprovedCount { get; set; }
        public int? TotalTransactionRejectedCount { get; set; }
    }
}
