using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Entities
{
    public class MemberComplianceEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? RiskLevel { get; set; }
        public decimal? AccumulatedDeposit { get; set; }
        public decimal? AmountThreshold { get; set; }
    }
}
