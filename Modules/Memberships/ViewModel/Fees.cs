namespace Core.API.Modules.Memberships.ViewModel
{
    public class Fees
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        //public decimal? ReferralBonus { get; set; }
        public decimal? MembershipPrice { get; set; }
        public bool? CanUpgrade { get; set; }
        public bool? hasFee { get; set; }
        public bool? HideMembership { get; set; }
    }
    public class MembershipSettings
    {
        public bool HideMembership { get; set; }
    }
    public class PayeeCoolingPeriod
    {
        public string? CoolingPeriod { get; set; }
    }
}
