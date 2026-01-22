namespace Core.API.Modules.Wallet.ViewModel
{
    public class WithdrawTranscation
    {
        public Guid? CryptorWalletId { get; set; }
        public Guid? PayeeId { get; set; }
        public decimal? Amount { get; set; }
        public string? Metadata { get; set; }
        public string? CreatedBy { get; set; }
    }
}
