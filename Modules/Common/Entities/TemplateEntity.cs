namespace Core.API.Modules.Common.Entities
{
    public class TemplateEntity
    {
        public Guid? Id { get; set; }
        public string? Code { get; set; }
        public string? Subject { get; set; }
        public string? TemplateContent { get; set; }
        public string? Type { get; set; }
        public string? AppName { get; set; }
        public string? ScreenName { get; set; }
        public string? AdminTemplateContent { get; set; }
        public string? State { get; set; }
        public string? Action { get; set; }
        public int? Status { get; set; }
    }

}
