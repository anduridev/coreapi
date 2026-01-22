using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.ViewModel
{
    public class Fiat
    {
        public Guid FiatWalletId { get; set; }
        [Required(ErrorMessage = "payeeid is required.")]
        public Guid PayeeId { get; set; }
        [Required(ErrorMessage = "Amount is required.")]
        public decimal Amount { get; set; }
        public string? Metadata { get; set; }
    }

    public class FiatWithdrawSummary : Fiat
    {
        public decimal? EffectiveFee { get; set; }
        public decimal? ReceiveAmount { get; set; }

        public string? WhitelistName { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? PaymentType { get; set; }
        public string? AccountNumber { get; set; }
        public string? HolderName { get; set; }
        public string? Timer { get; set; }
        public string? BankName { get; set; }
    }
}