

namespace Core.API.Modules.Memberships.ViewModel
{
    public class Commissions
    {
        public string? ProductName { get; set; }
        public List<Actions>? Actions { get; set; }
    }
    public class Actions
    {
        public string? Action { get; set; }
        public int? RecOrder { get; set; }
        public List<CommissionDetails>? Data { get; set; }
    }

    public class CommissionDetails
    {
        public Guid Id { get; set; }
        public Guid? ProductId { get; set; }
        public decimal? MinFee { get; set; }
        public decimal? MaxFee { get; set; }
        public decimal? FlatFee { get; set; }
        public decimal? PRMinFee { get; set; }
        public decimal? PRMaxFee { get; set; }
        public decimal? PRFlatFee { get; set; }
        public string? Name { get; set; }
        public bool? IsMinMax { get; set; }
        public bool? IsFlat { get; set; }
        public decimal? IssuingFee { get; set; }
        public decimal? PRIssuingFee { get; set; }
        public decimal? MaintenanceFee { get; set; }
        public decimal? PRMaintenanceFee { get; set; }
        public decimal? CardCancellationFee { get; set; }
        public decimal? PRCardCancellationFee { get; set; }
        public string? Network { get; set; }
        public string? Logo { get; set; }
        public string? CurrencyType { get; set; }
        public string? Currency { get; set; }
        public int? RecOrder { get; set; }
        public string? Channel { get; set; }
        public bool? IsCoinwiseExchangeComissions { get; set; }
        public decimal? RefMinFee { get; set; }
        public decimal? RefMaxFee { get; set; }
        public string? RefType { get; set; }
        public bool? IsRefMinMax { get; set; }
        public string? Levels { get; set; }
    }

    public class CommissionRecords
    {
        public string? AppName { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public decimal? MinFee { get; set; }
        public decimal? MaxFee { get; set; }
        public decimal? FlatFee { get; set; }
        public decimal? PRMinFee { get; set; }
        public decimal? PRMaxFee { get; set; }
        public decimal? PRFlatFee { get; set; }
        public bool? IsMinMax { get; set; }
        public bool? IsFlat { get; set; }
        public decimal? IssuingFee { get; set; }
        public decimal? PRIssuingFee { get; set; }
        public decimal? MaintenanceFee { get; set; }
        public decimal? PRMaintenanceFee { get; set; }
        public decimal? CardCancellationFee { get; set; }
        public decimal? PRCardCancellationFee { get; set; }
        public Guid? ProductId { get; set; }
        public Guid Id { get; set; }
        public Guid? CommissionsMasterId { get; set; }
        public string? Network { get; set; }
        public string? Logo { get; set; }
        public string? CurrencyType { get; set; }
        public string? Currency { get; set; }
        public string? ApplicableFor { get; set; }
        public string? MembershipApplicableFor { get; set; }
        public int? RecOrder { get; set; }
        public string? Channel { get; set; }
        public bool? IsCoinwiseExchangeComissions { get; set; }

        public decimal? RefMinFee { get; set; }
        public decimal? RefMaxFee { get; set; }
        public string? RefType { get; set; }
        public bool? IsRefMinMax { get; set; }
        public string? Levels { get; set; }
    }

}
