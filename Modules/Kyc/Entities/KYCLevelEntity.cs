namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Entities
{
    public class KycLevelEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public int? Level { get; set; }
        public int? Status { get; set; }
    }
}
