namespace Core.API.Modules.Transaction.View_Model
{
    public class FundsReversalModel
    {
        public Guid Id { get; set; }
        public string? Address { get; set; }
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
        public string? Network { get; set; }
        public string? Attachments { get; set; }
        public string? CreatededBy { get; set; }
        public string? Remarks { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
