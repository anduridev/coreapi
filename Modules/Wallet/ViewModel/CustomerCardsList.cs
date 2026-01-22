namespace NeoBankContainers.Services.Core.API.Modules.Wallet.ViewModel
{

    public class CustomerQuickLinks
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? EnvelopeNumber { get; set; }
        public string? CardNumber { get; set; }
        public string? HandHoldingIdPhoto { get; set; }
    }

   
}
