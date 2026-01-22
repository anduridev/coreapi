namespace Core.API.Modules.DashBoard.ViewModels
{
    public class WithdrawFiatPayee
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? WalletCode { get; set; }
        public string? NetWork { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? AccoutNumber { get; set; }
        public string? BankName { get; set; }
    }
}
