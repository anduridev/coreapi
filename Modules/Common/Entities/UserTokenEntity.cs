namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class UserTokenEntity
    {
        public Guid? Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? AppName { get; set; }
        public string? TokenId { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
