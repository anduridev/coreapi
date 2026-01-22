namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Entites
{
    public class CountryEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Nationality { get; set; }
        public string? MobileCode { get; set; }
        public string? IsoTwo { get; set; }
        public string? IsoThree { get; set; }
        public int? IsoNumber { get; set; }
        public Guid? CountryRefId { get; set; }
        public int? Status { get; set; }

        public virtual List<TownEntity>? TownEntities { get; set; }
    }
}