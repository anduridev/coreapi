using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CustomerCryptoWallets
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public string? WalletCode { get; set; }
        public string? WalletName { get; set; }
        public string? Logo { get; set; }
        public decimal Amount { get; set; }
        public string? BaseCurrency { get; set; }
        public decimal Percentage { get; set; }
    }
}
