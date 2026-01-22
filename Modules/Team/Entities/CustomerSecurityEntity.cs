namespace Core.API.Modules.Team.Entities
{
    public class CustomerSecurityEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? SecurityType { get; set; }
        public bool? IsEnable { get; set; }
    }
}
