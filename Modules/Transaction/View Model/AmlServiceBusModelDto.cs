namespace NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model
{
    public class AmlServiceBusModelDto
    {
        public Guid TransactionId { get; set; }
        public string? Address { get; set; }
        public string? TxHash { get; set; }
        public string? Direction { get; set; }
        public string? Asset { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Provider { get; set; }
    }

    public class ProviderSetting
    {
        public string Provider { get; set; }
        public int IsEnable { get; set; }
    }

    public class KYTandTravelRuleConfig
    {
        public ProviderSetting KYT { get; set; }
        public ProviderSetting TravelRule { get; set; }
    }

}
