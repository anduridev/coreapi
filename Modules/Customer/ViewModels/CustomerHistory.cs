namespace Core.API.Modules.Customer.ViewModels
{
    public class CustomerHistory
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? OldState { get; set; }
        public string? NewState { get; set; }
        public string? Remarks { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime ChangedAtUtc { get; set; }
        public string? Metadata { get; set; }
        public string? Type { get; set; }
    }
}
