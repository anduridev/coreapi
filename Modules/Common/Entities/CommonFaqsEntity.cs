namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class CommonFaqsEntity
    {
        public Guid Id { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }
        public string? Category { get; set; }
        public int? Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Recorder { get; set; }
    }
}