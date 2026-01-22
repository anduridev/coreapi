namespace Core.API.Modules.Team.Entities
{
    public class CommissionsMasterEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public decimal? Amount { get; set; }
        public int? Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public Guid? AffiliateCustomerId { get; set; }
        public string? AffiliateReferralCode { get; set; }
        public string? Description { get; set; }
        public int? RecOrder { get; set; }
        public decimal? DividendAmount { get; set; }
        public int? ShareHolderAmount { get; set; }
        public bool? IsDefault { get; set; }
    }
}