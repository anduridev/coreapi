using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class CustomerAuditLogs
    {

        public Guid  id { get; set; }
        public Guid  CustomerId { get; set; }
        public string?  Remarks { get; set; }
        public DateTime?  Date { get; set; }
    }
}
