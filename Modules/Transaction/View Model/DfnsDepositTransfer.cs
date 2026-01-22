namespace NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model
{
    public class DfnsDepositTransfer
    {
        public string id { get; set; }
        public string kind { get; set; }
        public DateTime date { get; set; }
        public Data1 data { get; set; }
        public int deliveryAttempt { get; set; }
        public int timestampSent { get; set; }
    }
    public class AssetData
    {
        public string symbol { get; set; }
        public int decimals { get; set; }
    }

    public class BlockchainEvent
    {
        public string kind { get; set; }
        public string walletId { get; set; }
        public string orgId { get; set; }
        public string network { get; set; }
        public string direction { get; set; }
        public DateTime timestamp { get; set; }
        public int blockNumber { get; set; }
        public string txHash { get; set; }
        public string from { get; set; }
        public string to { get; set; }
        public decimal value { get; set; }
        public decimal fee { get; set; }
        public Metadata metadata { get; set; }
        public string symbol { get; set; }
        public int decimals { get; set; }
    }

    public class Data1
    {
        public BlockchainEvent blockchainEvent { get; set; }
        public Wallet wallet { get; set; }
    }

    public class Fee
    {
        public string symbol { get; set; }
        public int decimals { get; set; }
    }

    public class Metadata
    {
        public AssetData asset { get; set; }
        public Fee fee { get; set; }
    }

    public class SigningKey
    {
        public string id { get; set; }
        public string publicKey { get; set; }
        public string scheme { get; set; }
        public string curve { get; set; }
    }

    public class Wallet
    {
        public string id { get; set; }
        public string network { get; set; }
        public string status { get; set; }
        public SigningKey signingKey { get; set; }
        public string address { get; set; }
        public string name { get; set; }
        public DateTime dateCreated { get; set; }
        public bool custodial { get; set; }
        public List<object> tags { get; set; }
    }
    public class VaultModel
    {
        public string Network { get; set; }
        public string WalletId { get; set; }
        public string WalletAddress { get; set; }
    }
    public class AutoSweep
    {
        public bool? IsSweepCrypto { get; set; }
        public bool? IsDepositSweep { get; set; }
    }
}
