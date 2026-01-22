using System.ComponentModel.DataAnnotations;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{
    public class AssetAddressModel
    {
        public string? Address { get; set; }

    }
    public class AddWallets
    {
        [Required]
        public Guid CustomerId { get; set; }
        [Required]
        public string? CoinCode { get; set; }
        [Required]
        public string? NetWork { get; set; }
    }

   
}
