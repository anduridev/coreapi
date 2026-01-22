namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class SelfSignedModel
    {
        public Guid Id { get; set; }
        public string? ProofType { get; set; }
        public string? FromAddress { get; set; }
        public string? ToAddress { get; set; }
        public string? Status { get; set; }
        public string? Asset { get; set; }
        //public string? Code { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? TxDate { get; set; }
        public decimal? Amount { get; set; }
    }

    public class AdminSathoshiSweepAddress
    {
        public string? AddressType { get; set; }
        public string? Amount { get; set; }
        public string? VaultId { get; set; }
        public string? Coin { get; set; }
        public string? NetWork { get; set; }
        public string? NetworkId { get; set; }
        public string? Address { get; set; }
        public decimal? SelfSignedMinValue { get; set; }
        public decimal? SelfSignedMaxValue { get; set; }
    }
}
