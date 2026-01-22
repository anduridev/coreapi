using Yellowblock.Utils;

namespace Core.API.Modules.Memberships.ViewModel
{
    public class FeeDetails
    {
        public string? Action { get; set; }

        public List<ActionDetails>? ActionDetails { get; set; }
    }

    public class ActionDetails
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string? Name { get; set; }
        public string? Action { get; set; }
        public string? IssuingFee { get; set; }
        public string? MaintenanceFee { get; set; }
        public string? CardCancellationFee { get; set; }
        public string? Network { get; set; }
        public string? Logo { get; set; }
        public string? CurrencyType { get; set; }
        public string? Fee { get; set; }
        public string? Currency { get; set; }
        public bool? IsCoinwiseExchangeComissions { get; set; }
        public decimal? RefMinFee { get; set; }
        public decimal? RefMaxFee { get; set; }
        public string? RefType { get; set; }
        public bool? IsRefMinMax { get; set; }
        public string? Levels { get; set; }

    }
}
