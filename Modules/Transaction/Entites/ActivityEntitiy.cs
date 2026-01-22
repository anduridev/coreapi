namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class ActivityEntitiy
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? TypeId { get; set; }
        public string? Feature { get; set; }
        public string? Action { get; set; }
        public string? RouteMethod { get; set; }
        public string? Payload { get; set; }
        public string? Remarks { get; set; }
        public int? RetryCount { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? DeveloperRemarks { get; set; }
        public string? Url { get; set; }
        public int? Recorder { get; set; }
        public string? ProviderResponse { get; set; }
    }
}
