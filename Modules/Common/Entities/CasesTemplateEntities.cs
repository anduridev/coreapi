namespace Core.API.Modules.Common.Entities
{
    public class CasesTemplateEntities
    {
        public Guid Id { get; set; }
        public string? TemplateName { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? Remarks { get; set; }
    }
}
