namespace Core.API.Modules.Memberships.ViewModel
{
    public class AdminMembership
    {
        public Guid MembershipId { get; set; }
        public string? ModifiedBy { get; set; }
        public string? Metadata { get; set; }
        public List<Comissions>? Comissions { get; set; }
    }

    public class Comissions
    {
        public string? Action { get; set; }
        public List<ComissionsData>? Data { get; set; }
    }

    public class ComissionsData
    {
        public Guid? Id { get; set; }
        public Guid? ProductId { get; set; }
        public string? Currency { get; set; }
        public decimal? MinFee { get; set; }
        public decimal? MaxFee { get; set; }
        public decimal? FlatFee { get; set; }
        public bool? IsMinMax { get; set; }
        public bool? IsFlat { get; set; }
        public decimal? PRMinFee { get; set; }
        public decimal? PRMaxFee { get; set; }
        public decimal? PRFlatFee { get; set; }
        public decimal? IssuingFee { get; set; }
        public decimal? CardCancellationFee { get; set; }
        public decimal? MaintenanceFee { get; set; }
        public decimal? PRIssuingFee { get; set; }
        public decimal? PRCardCancellationFee { get; set; }
        public decimal? PRMaintenanceFee { get; set; }
        public string? CurrencyType { get; set; }
        public decimal? RefMinFee { get; set; }
        public decimal? RefMaxFee { get; set; }
        public string? RefType { get; set; }
        public bool? IsRefMinMax { get; set; }
        public string? Levels { get; set; }
        public string? Network { get; set; }

    }
}
