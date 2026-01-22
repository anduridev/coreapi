namespace Core.API.Modules.Wallet.Entites
{
    public class OccupationsEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? ProviderId { get; set; }
        public int? Status { get; set; }
    }
}
