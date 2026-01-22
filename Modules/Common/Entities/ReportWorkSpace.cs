namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class ReportWorkSpace
    {
        public System.Guid Id { get; set; }
        public System.Guid WorkSpaceId { get; set; }
        public string? Environment { get; set; }
        public string? WorkSpaceName { get; set; }
    }
}
