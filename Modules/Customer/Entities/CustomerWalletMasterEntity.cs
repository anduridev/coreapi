using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Entities
{
    public class CustomerWalletMasterEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Currency { get; set; }
        public string? CurrencyCode { get; set; }
        public string? Type { get; set; }
        public decimal? Available { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? AppName { get; set; }
    }
}
