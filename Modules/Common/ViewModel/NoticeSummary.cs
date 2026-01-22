using System.Text.Json.Serialization;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class NoticeSummary
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RecordStatus? Status { get; set; }
    }

    public class Notice : NoticeSummary
    {

        public string? Note { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public List<Guid>? CustomerIds { get; set; }
        public List<string>? CustomerName { get; set; }
        public string? Metadata { get; set; }
    }
    public class NotesModel
    {
        public Guid Id { get; set; }
        public string? Tittle { get; set; }
        public string? Content { get; set; }
    }
}
