namespace NeoBankContainers.Services.Core.API.Modules.Security.ViewModels
{
    public class GridMetaDataViewModel
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? ScreenName { get; set; }
        public string? GridMetaData { get; set; }
    }

    public class MetaDataReqModel
    {
        public string? data { get; set; }
    }
}
