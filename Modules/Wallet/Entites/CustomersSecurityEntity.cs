namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Entites
{
    public class CustomersSecurityEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? SecurityType { get; set; }
        public bool? IsEnable { get; set; }
    }
}