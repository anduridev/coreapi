namespace Core.API.Modules.Transaction.Entites
{
    public class ProviderBalanceEntity
    {
        public Guid Id { get; set; }
        public string? ModuleName { get; set; }
        public string? ProviderName { get; set; }
        public decimal? ProviderBalance { get; set; }
        public decimal? DBBalance { get; set; }
        public string? ProviderBalanceDetails { get; set; }
        public string? DBBalanceDetails { get; set; }
        public DateTime? LastFetchedAt { get; set; }
    }

}
