namespace NeoBankContainers.Services.Core.API.Modules.Security.Entities
{
    public class GridMetaDataEntity
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? ScreenName { get; set; }
        public string? Url { get; set; }
        public string? APIMethod { get; set; }
        public string? GridMetaData { get; set; }
        public bool? IsModified { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? Status { get; set; }
    }
}
