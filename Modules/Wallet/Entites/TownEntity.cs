namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Entites
{
    public class TownEntity
    {
        public Guid Id { get; set; }
        public Guid? CountryId { get; set; }
        public Guid? TownRefId { get; set; }
        public string? City { get; set; }
        public string? Town { get; set; }
        public string? State { get; set; }
        public string? ProductId { get; set; }

        public virtual CountryEntity? CountryEntity { get; set; }

    }
}
