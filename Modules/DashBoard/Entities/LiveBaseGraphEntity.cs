using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities
{
    public class LiveBaseGraphEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? Type { get; set; }
        public decimal AmountInUSD { get; set; }
        public decimal? AmountInBTC { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
