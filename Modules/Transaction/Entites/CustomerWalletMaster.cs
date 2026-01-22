using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class CustomerWalletMaster
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Currency { get; set; }
        public string? CurrencyCode { get; set; }
        public string? Type { get; set; }
        public decimal? Available { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? AppName { get; set; }
        [ConcurrencyCheck]
        public string? ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString();
    }
}
