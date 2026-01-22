namespace NeoBankContainers.Services.Core.API.Modules.Kyc.ViewModel
{

    public class KycDocDetaails
    {
        public Guid Id { get; set; }
        public string? DocType { get; set; }
        public int? Recorder { get; set; }
        public string? Url { get; set; }
    }

    public class KybDocuments : KycDocDetaails
    {

    }
}
