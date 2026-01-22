namespace Core.API.Modules.Common.ViewModel
{
    public class KYTScore
    {
        public int Payee { get; set; }
        public int WithdrawCrypto { get; set; }
        public int DepositCrypto { get; set; }
        public bool IsAmlEnabled { get; set; }
    }


    public class SupportEmailVM
    {
        public string? SupportEmail { get; set; }
    
    }
}
