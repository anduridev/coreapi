namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class Notification
    {
        public Guid? Id { get; set; }
        public DateTime? Date { get; set; }
        public string? Message { get; set; }
        public string? Action { get; set; }

    }
}
