using System;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CustomerBankAccounts
    {
        public Guid Id { get; set; }
        public string? Currency { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal Amount { get; set; }
        public decimal CurrentBalance { get; set; }
        public string? Logo { get; set; }
        public string? State { get; set; }
    }
    public class Accounts
    {
        public decimal Total { get; set; }
        public List<CustomerBankAccounts> BankAccounts { get; set; }
    }
}