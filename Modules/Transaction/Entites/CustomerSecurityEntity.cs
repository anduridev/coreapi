using System;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class CustomerSecurityEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? SecurityType { get; set; }
        public bool? IsEnable { get; set; }
    }
}
