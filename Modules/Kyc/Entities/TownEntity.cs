namespace Core.API.Modules.Kyc.Entities
{
    public class TownEntity
    {
        public Guid Id { get; set; }
        public Guid? CountryId { get; set; }
        public Guid? TownRefId { get; set; }
        public string? City { get; set; }
        public string? Town { get; set; }
        public string? State { get; set; }

        public virtual CountryEntity? CountryEntity { get; set; }

    }
}
