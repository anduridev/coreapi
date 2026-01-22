namespace Core.API.Modules.Customer.ViewModels
{
    public class MembershipsGridVM
    {
        public Guid Id { get; set; }
        public Guid? MembershipId { get; set; }
        public string? Name { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? MembershipType { get; set; }
        public string? State { get; set; }
        public string? Reference { get; set; }
        public decimal? PVPoints { get; set; }
        public decimal? Amount { get; set; }
    }
}