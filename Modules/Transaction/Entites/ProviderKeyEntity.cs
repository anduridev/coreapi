namespace Core.API.Modules.Transaction.Entites
{
    public class ProviderKeyEntity
    {
        public Guid Id { get; set; }
        public string? PublicKey { get; set; }
        public string? PrivateKey { get; set; }
        public string? ApiKey { get; set; }
        public string? Kid { get; set; }
        public int? Status { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? CreationTime { get; set; }
        public string? Provider { get; set; }
    }

}
