namespace Core.API.Modules.Common.Entities
{
    public class CallBackLogsEntity
    {
        public int Id { get; set; }
        public long? CreatorUserId { get; set; }
        public DateTime CreationTime { get; set; }
        public string? Source { get; set; }
        public string? Payload { get; set; }
    }
}