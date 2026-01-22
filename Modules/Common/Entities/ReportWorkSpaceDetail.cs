namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class ReportWorkSpaceDetail
    {
        public System.Guid Id { get; set; }
        public System.Guid MasterId { get; set; }
        public System.Guid ReportId { get; set; }
        public string? ReportName { get; set; }
        public Nullable<System.Guid> DataSetId { get; set; }
        public string? Environment { get; set; }
    }
}
