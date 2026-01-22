namespace Core.API.Modules.Kyc.ViewModel
{
    public class KycSummary
    {
        public Guid Id { get; set; }
        public string? CardName { get; set; }
        public string? Provider { get; set; }
        public DateTime? Date { get; set; }
        public string? Status { get; set; }
        public Guid ProductId { get; set; }
    }
}