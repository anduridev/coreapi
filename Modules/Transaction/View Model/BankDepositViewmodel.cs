using Newtonsoft.Json;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{
    public class BankDepositViewmodel
    {
        public string id { get; set; }
        [JsonProperty("event")]
        public string Event { get; set; }
        public PaymentData data { get; set; }
        public PreviousValues previousValues { get; set; }
        public long createdAt { get; set; }
    }
    public class VirtualAccountPayload
    {
        public string id { get; set; }
        [JsonProperty("event")]
        public string Event { get; set; }
        public VirtualAccountEventData data { get; set; }
        public object previousValues { get; set; }
        public long createdAt { get; set; }
    }
    public class VirtualAccountEventData
    {
        public string id { get; set; }
        public string businessId { get; set; }
        public string masterFiatAccountId { get; set; }
        public string status { get; set; }
        public string currency { get; set; }
        public Owner owner { get; set; }
        public string label { get; set; }
        public BankDetailsViewModel bankDetails { get; set; }
        public long createdAt { get; set; }
        public long updatedAt { get; set; }
        public object metadata { get; set; }
    }
    public class PaymentData
    {
        public string id { get; set; }
        public Party from { get; set; }
        public Party to { get; set; }
        public string direction { get; set; }
        public string reference { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string paymentScheme { get; set; }
        public string status { get; set; }
        public long createdAt { get; set; }
        public long updatedAt { get; set; }
    }

    public class Party
    {
        public string id { get; set; }
        public string type { get; set; }
    }
    public class Owner
    {
        public string type { get; set; }
        public string id { get; set; }
    }
    public class PreviousValues
    {
        public string id { get; set; }
        public string status { get; set; }
    }
    public class PayeeCallBackData
    {       
        public string id { get; set; }
        [JsonProperty("event")]
        public string Event { get; set; }
        public PayeesData data { get; set; }
    }
    public class PayeesData
    {
        public string id { get; set; }
        public string status { get; set; }
    }
    public class BankDetailsViewModel
    {
        public BankAddressViewModel BankAddress { get; set; }
        public string BankName { get; set; }
        public string AccountHolderName { get; set; }
        public string Country { get; set; }
        public string Bic { get; set; }
        public string AccountNumber { get; set; }
        public List<RoutingCodeViewModel> RoutingCodes { get; set; }
    }

    public class BankAddressViewModel
    {
        public string Line1 { get; set; }
        public string Line2 { get; set; } // nullable
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
    }

    public class RoutingCodeViewModel
    {
        public string Value { get; set; }
        public string Type { get; set; }
    }

    public class EnduserCallBackData
    {
        public string id { get; set; }
        [JsonProperty("event")]
        public string Event { get; set; }
        public EnduserData data { get; set; }
    }
    public class EnduserData
    {
        public string id { get; set; }
        public string status { get; set; }
    }
    public class RegisterPayeesOnBankDto
    {
        public Guid CustomerId { get; set; }
        public Guid CustomerWalletId { get; set; }
    }
}
