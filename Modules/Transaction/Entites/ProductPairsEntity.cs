using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class ProductPairsEntity
    {
        public Guid Id { get; set; }
        public Guid? ProductId { get; set; }
        public string? Provider { get; set; }
        public string? ProviderId { get; set; }
        public string? ProviderAddress { get; set; }
        public string? Pair { get; set; }
        public string? PairName { get; set; }
        public string? Network { get; set; }
        public string? CoinNetworkId { get; set; }
        public bool? IsGasStationEnabled { get; set; }
        public string? GasCoinNetworkId { get; set; }
        public string? Logo { get; set; }
        public string? Explorer { get; set; }
        public RecordStatus Status { get; set; }
    }
}
