namespace Core.API.Modules.Transaction.Entites
{
    public class ProviderCustomerEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Provider { get; set; }
        public string? ReferenceId { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? KycReferenceId { get; set; }
        public string? KycStatus { get; set; }
        public Guid? ProductId { get; set; }
        public string? CompanyId { get; set; }
        public string? Remarks { get; set; }
    }
}
