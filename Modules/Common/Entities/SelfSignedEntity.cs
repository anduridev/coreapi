namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class SelfSignedEntity
    {
        public Guid Id { get; set; }
        public string? Coin { get; set; }
        public string? Network { get; set; }
        public string? Hash { get; set; }
        public string? Message { get; set; }
        public string? Address { get; set; }
        public string? State { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? Type { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? PayeeAccountId { get; set; }
        public string? TransactionId { get; set; }
        public Guid? IframId { get; set; }

    }
}
