using NeoBankContainers.Services.Core.API.Modules.Transaction.Infra;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model
{
    public class TransactionViewModel
    {        
        public Guid? CustomerId { get; set; }
        public string? WalletCode { get; set; }
        public string? Network { get; set; }
        [Required(ErrorMessage = TransactionConstants.Please_enter_valid_address)]
        public string? WalletAddress { get; set; }
        public decimal? Amount { get; set; }
        public decimal? FeeComission { get; set; }
        public Guid? AddressbookId { get; set; }
        public string? CreatedBy { get; set; }


    }


   
}
