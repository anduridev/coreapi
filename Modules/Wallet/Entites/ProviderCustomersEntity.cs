namespace Core.API.Modules.Wallet.Entites
{
    public class ProviderCustomersEntity
    {
        public Guid? Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Provider { get; set; }
        public string? ReferenceId { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Guid? ProductId { get; set; }
    }
}
