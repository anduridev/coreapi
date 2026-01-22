namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CustomerDashBoardWallets
    {
        public decimal? TotalAccounts { get; set; }
        public decimal? CryptoAmount { get; set; }
        public decimal? BankAmount { get; set; }
        public decimal? CardsAmount { get; set; }
        public string? Logo { get; set; }
        public int CryptoCount { get; set; }
        public int CardsCount { get; set; }
        public int AccountsCount { get; set; }
        public string? BaseCurrency { get; set; }
    }
}
