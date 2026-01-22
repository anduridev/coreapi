using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class UserAccountSummery
    {
        public Guid Id { get; set; }
        public string? Currency { get; set; }
        public decimal? SavingAmount { get; set; }
        public decimal? DepositAmount { get; set; }       
    }
}
