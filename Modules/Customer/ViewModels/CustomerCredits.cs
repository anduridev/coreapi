using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class CustomerCredits
    {
        public List<Guid>? CustomerId { get; set; }
        [Required]
        public bool isTopUp { get; set; }
        [Required]
        public decimal CreditValue { get; set; }
        [Required]
        public string? ModifiedBy { get; set; }
    }
}
