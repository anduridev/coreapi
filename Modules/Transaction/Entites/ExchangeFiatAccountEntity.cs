using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class ExchangeFiatAccountEntity
    {
        public Guid Id { get; set; }
        public Guid ProductPairId { get; set; }
        public string? Name { get; set; }
        public string? Currency { get; set; }
        public string? Network { get; set; }
        public string? BankAddress { get; set; }
        public string? AccountOrIbanNumber { get; set; }
        public string? RoutingNumber { get; set; }
        public string? SwiftOrBicCode { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? BeneficiaryAddress { get; set; }
        public string? BeneficiaryReferenceNumber { get; set; }
        public RecordStatus? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
