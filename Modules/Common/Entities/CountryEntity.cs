namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class CountryEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Nationality { get; set; }
        public string? MobileCode { get; set; }
        public string? IsoTwo { get; set; }
        public string? IsoThree { get; set; }
        public string? PaymentInfo { get; set; }
        public int? IsoNumber { get; set; }
        public Guid? CountryRefId { get; set; }
        public int? Status { get; set; }
        public int? IsSupportedCurrency { get; set; }
        public string? MestaCurrencySupport { get; set; }
        public string? FlagUrl { get; set; }
        public string? State { get; set; }
        public string? StateCode { get; set; }
        public string? RiskFactor { get; set; }
        public virtual List<TownEntity>? TownEntities { get; set; }
    }
}