using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;

namespace Core.API.Modules.Transaction.View_Model
{
    public class UtilaTransactionModel
    {
        public Transaction transaction { get; set; }
        public ReferencedResources referencedResources { get; set; }
        public ReferencedAddressesInfo referencedAddressesInfo { get; set; }

    }
    public class SourceAddress
    {
        public string value { get; set; }
    }

    public class Transaction
    {
        public string name { get; set; }
        public string type { get; set; }
        public string subType { get; set; }
        public string state { get; set; }
        public string direction { get; set; }
        public string note { get; set; }
        public string network { get; set; }
        public string hash { get; set; }
        public string blockNumber { get; set; }
        public List<Transfer> transfers { get; set; }
        public List<AddressBalanceChange> addressBalanceChanges { get; set; }
        public List<object> tokenAllowances { get; set; }
        public List<object> designatedSigners { get; set; }
        public TronTransaction tronTransaction { get; set; }
        public DateTime createTime { get; set; }
        public DateTime mineTime { get; set; }
        public DateTime confirmTime { get; set; }
    }

    public class Transfer
    {
        public SourceAddress sourceAddress { get; set; }
        public DestinationAddress destinationAddress { get; set; }
        public double? amount { get; set; }
        public string asset { get; set; }
        public MiningPrice miningPrice { get; set; }
    }

    public class TronTransaction
    {
        public Fee fee { get; set; }
    }
    public class Address
    {
        public string value { get; set; }
    }

    public class AddressBalanceChange
    {
        public Address address { get; set; }
        public List<BalanceChange> balanceChanges { get; set; }
    }

    public class BalanceChange
    {
        public string amount { get; set; }
        public string amountAbs { get; set; }
        public bool negative { get; set; }
        public string asset { get; set; }
        public Price price { get; set; }
    }

    public class ConvertedValue
    {
        public string amount { get; set; }
        public string currencyCode { get; set; }
    }

    public class DestinationAddress
    {
        public string value { get; set; }
    }

    public class Fee
    {
        public string usedSun { get; set; }
        public ConvertedValue convertedValue { get; set; }
    }

    public class MiningPrice
    {
        public string amount { get; set; }
        public string currencyCode { get; set; }
    }

    public class Price
    {
        public string amount { get; set; }
        public string currencyCode { get; set; }
    }

    public class ReferencedAddressesInfo
    {
    }

    public class ReferencedResources
    {
    }
}
