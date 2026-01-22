using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class DashBoardModel
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? WalletCode { get; set; }
        public decimal? Avilable { get; set; }
        public decimal? BaseValue { get; set; }
        public decimal? ConvertedValue { get; set; }
        public string? Logo { get; set; }
        public int? Recorder { get; set; }
        public decimal percent_change_1h { get; set; }
    }
    public class DashBoardCustomerGraphModel
    {
        public string? Days { get; set; }  
        public decimal? Amount { get; set; } 
        public string? Color { get; set; }    
        public string? FillColor { get; set; }
    }
    public class DashBoardCardsGraphModel
    {
        public string? Days { get; set; }             
        public decimal? TopUpAmount { get; set; }    
        public decimal? ConsumeAmount { get; set; }
        public string? TopUpColor { get; set; }      
        public string? ConsumeColor { get; set; } 
        public string? FillColor { get; set; } 
    }
}
