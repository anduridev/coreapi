namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class PayeeAccountsDetailsEntity
    {
        public Guid Id { get; set; }
        public Guid TypeId { get; set; }
        public string? ModuleName { get; set; }
        public string? ProviderName { get; set; }
        public string? ProviderRequestJson { get; set; }
        public string? ProviderRefId { get; set; }
        public string? ProviderStatus { get; set; }
        public string? FailedRemarks { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
