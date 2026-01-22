using Microsoft.VisualBasic;
using Org.BouncyCastle.Crypto;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class ApprovedCustomersGridVM
    {
        public Guid Id { get; set; }
        public string? State { get; set; }
        public DateTime? Date { get; set; }
        public bool? PhoneVeriffied { get; set; }
        public string? AccountType { get; set; }
        public string? CustomerId { get; set; }
    }
}
