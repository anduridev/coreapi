namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class JsonListEntity
    {
        public Guid Id { get; set; }
        public string? ModuleName { get; set; }
        public string? ScreenName { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? JsonData { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public bool? Status { get; set; }
    }
}