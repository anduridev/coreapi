using Google.Protobuf.WellKnownTypes;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using System.Text.Json.Serialization;
using Yellowblock.Utils;

namespace Core.API.Modules.Common.ViewModel
{
    public class Payee
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? FavouriteName { get; set; }  
        public string? Currency { get; set; } 
        public string? Network { get; set; }
        public string? Walletaddress { get; set; }
        public string? CreatedBy { get; set; }
        public string? ProofType { get; set; }
        public string? OtherWallet { get; set; }
        public string? WhiteListState { get; set; }
        public string? WhiteListRemarks { get; set; }
        public string? RejectReason { get; set; }
        public string? AddressType { get; set; }
        public string? AccountType { get; set; }
        public string? RelationCode { get; set; }
        public string? BankCountry { get; set; }
        public string? WalletType { get; set; }
        public string? FirstName { get; set; }
        public string? BusinessName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhoneCode { get; set; }
        public string? Line1 { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RecordStatus? Status { get; set; }
    }
}
