using Yellowblock.Utils;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Entities
{
    public class CommissionsMasterEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public decimal? Amount { get; set; }
        public string? AffiliateReferralCode { get; set; }
      //  public decimal? ReferralBonus { get; set; }
        public bool? IsDefault { get; set; }
        public bool? IsVaultSetUp { get; set; }
        public bool? IsCardsSetUp { get; set; }
        public bool? IsPaymentsSetUp { get; set; }
        public string? Description { get; set; }
        public RecordStatus Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
    }
}

