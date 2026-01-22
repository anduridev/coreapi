namespace Core.API.Modules.Transaction.View_Model
{
    public class RecentTransaction
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Action { get; set; }
        public string? Amount { get; set; }
        public string? CurrecncyCode { get; set; }
        public DateTime? Date { get; set; }
        public string? Status { get; set; }
        public string? TxSubType { get; set; }
        public string? ActionType { get; set; }
        public string? Network { get; set; }
        public string? Address { get; set; }
        public bool? isWhiteListed { get; set; }
    }
}
