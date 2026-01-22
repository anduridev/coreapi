using Yellowblock.Utils;

namespace Core.API.Modules.Customer.Entities
{
    public class MlmProductsEntities
    {
        public Guid Id { get; set; }
        public Guid? CommissionsMasterId { get; set; }
        public string? MemberShip { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Logo { get; set; }
        public decimal? ActualPrice { get; set; }
        public decimal? CurrentPrice { get; set; }
        public decimal? Discount { get; set; }
        public decimal? PVPoints { get; set; }
        public RecordStatus Status { get; set; }
        public int? RecOrder { get; set; }
        public string? Note { get; set; }
        public string? UserCreated { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencySymbol { get; set; }
        public bool? IsPublished { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public int? TotalStock { get; set; }
        public int? AvailableStock { get; set; }
        public string? CountryRestrictions { get; set; }
    }
}
