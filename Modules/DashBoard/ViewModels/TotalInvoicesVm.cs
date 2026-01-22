using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class DashBoardKpisVm
    {
        public string? Name { get; set; }
        public decimal? Value { get; set; }
        public bool IsCount { get; set; }
    }


    public class DashBoardCardsKpisVm
    {
        public string? Name { get; set; }
        public string? Value { get; set; }
        public bool IsCount { get; set; }
    }
    public class PaymentKpisVm
    {
        public int TotalInvoices { get; set; }
        public int Approved { get; set; }
        public int AwaitingPayment { get; set; }
        public decimal? PayIn { get; set; }
        public decimal? PayOut { get; set; }
    }
    public class TotalCardsVm
    {
        public string? Name { get; set; }
        public string? Number { get; set; }
        public string? CardType { get; set; }
        public string? AssignedTo { get; set; }
        public decimal? Available { get; set; }
        public string? Status { get; set; }
        public string? Logo { get; set; }
    }
    public class RecentTransactionsVm
    {
        public string? Name { get; set; }
        public string? Action { get; set; }
        public DateTime? Date { get; set; }
        public string? Status { get; set; }
    }
    public class CardsVm
    {
        public int TotalCards { get; set; }
        public int PhysicalCards { get; set; }
        public int VirtualCards { get; set; }
    }

    public class VaultsVm
    {
        public string? Name { get; set; }
        public decimal? Value { get; set; }
        public bool? IsCount { get; set; }
    }

    
}