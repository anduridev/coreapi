namespace Core.API.Modules.Common.Entities
{
    public class MobileVersionsEntity
    {
        public Guid Id { get; set; }
        public string? ScreenName { get; set; }
        public string? JsonVersion { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
