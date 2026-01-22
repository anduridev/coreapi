using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CustomerTransactionDetails
    {
        public Guid Id { get; set; }
        public decimal? Amount { get; set; }
        public decimal? FeeComissions { get; set; }
        public decimal? FeeConverted { get; set; }
    }
}
