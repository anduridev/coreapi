using System;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class FiatWalletsVm
    {
        public string? Coin { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<CardDetails> CardDetails { get; set; }
    }
    public class CardDetails
    {
        public string? Name { get; set; }
        public string? Number { get; set; }
        public string? Logo { get; set; }
        public decimal? Balance { get; set; }
    }
}