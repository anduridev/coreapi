using NeoBankContainers.Services.Core.API.Modules.Team.Entities;
using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Entites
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
        public decimal? HoldAmount { get; set; }
        public string? Logo { get; set; }

        [ConcurrencyCheck]
        public string? ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString();

        public virtual List<CustomerWallet>? CustomerWalletEntities { get; set; }
    }
}