using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities
{
    public class ExchangeApiRatesEntity
    {
        public int Id { get; set; }    
        public string? FromCoin { get; set; }    
        public string? ToCoin { get; set; }    
        public decimal Rate { get; set; }    
        public DateTime?  Date { get; set; }    
    }
}
