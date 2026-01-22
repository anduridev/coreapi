namespace Core.API.Modules.AML.Models
{
    public class RiskscoreResponseDto
    {
        public decimal? Riskscore { get; set; }
        public string? Uid { get; set; }
        public string? Status { get; set; }
        public int Count { get; set; }
        public string? PdfReport { get; set; }
        public string? Json { get; set; }
        public string? Provider { get; set; }
        public string? Description { get; set; }
    }


    public class AmlResponseRoot
    {
        public bool result { get; set; }
        public int balance { get; set; }
        public bool devModeUsed { get; set; }
        public string? description { get; set; }
        public AmlResponseData? data { get; set; }
    }

    public class AmlResponseData
    {
        public decimal riskscore { get; set; }
        public string? address { get; set; }
        public string? pdfReport { get; set; }
        public string? uid { get; set; }
        public string? status { get; set; }
    }

    public class AMLRecheckDto
    {
        public string? ProviderId { get; set; }

    }

}
