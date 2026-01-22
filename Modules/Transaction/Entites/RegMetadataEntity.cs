namespace Core.API.Modules.Transaction.Entites
{
    public class RegMetadataEntity
    {
        public Guid Id { get; set; }
        public Guid? DocId { get; set; }
        public string? DocType { get; set; }
        public string? AddressorHash { get; set; }
        public string? ProviderId { get; set; }
        public string? Provider { get; set; }
        public string? State { get; set; }
        public string? ResponseJson { get; set; }
        public decimal? Riskscore { get; set; }
        public string? PdfReport { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
