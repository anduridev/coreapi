namespace Core.API.Modules.Kyc.ViewModel
{
    public class BlobDetails
    {
        public string? CompressedFile { get; set; }
        public byte[]? CompressedFileBytes { get; set; }
        public string? OriginalFile { get; set; }
        public byte[]? OriginalFileBytes { get; set; }
        public string? FileType { get; set; }
    }
}
