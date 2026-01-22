namespace NeoBankContainers.Services.Core.API.Modules.Wallet.ViewModel
{
    
    public class PhysicalApplyCardVM
    {
        public Guid CustomerId { get; set; }
        public Guid CardId { get; set; }
        public string? EnvelopeNumber { get; set; }
        public string? CardNumber { get; set; }
        public string? HandHoldingIdPhoto { get; set; }

    }
}
