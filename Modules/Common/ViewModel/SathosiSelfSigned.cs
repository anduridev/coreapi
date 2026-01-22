using Newtonsoft.Json;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class SathosiSelfSigned
    {
        public string? Coin { get; set; }
        public string? Network { get; set; }
        public Guid? CustomerId { get; set; }
        public string? WalletAddress { get; set; }
        public string? Hash { get; set; }
        public string? Message { get; set; }
        public string? ProofType { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? TransactionId { get; set; }
        public Guid? PayeeId { get; set; }
        public string? CreatedBy { get; set; }
        public Guid? IframId { get; set; }
        public decimal? Amount { get; set; }

    }

    public class SathoshiHashRes
    {
        public string? from { get; set; }
        public string? to { get; set; }
        public long? total { get; set; }
        public long? confirmations { get; set; }
        public string? contractRet { get; set; }
        public ContractData? contractData { get; set; }
        public List<string>? addresses { get; set; }
        public string? value { get; set; }
    }
    public class CommonNetworksRes
    {
        public string? FromAddress { get; set; }
        public string? ToAddress { get; set; }
        public decimal? amount { get; set; }
        public bool isSuccessful { get; set; }
    }
    public class ContractData
    {
        public decimal amount { get; set; }
        public string? to_address { get; set; }
        public string? owner_address { get; set; }
    }

    public class UtilaPayloadData
    {
        public UtilaTransaction? Transaction { get; set; }
    }

    public class UtilaTransaction
    {
        public List<UtilaTransfer>? Transfers { get; set; }
    }

    public class UtilaTransfer
    {
        public string? Amount { get; set; } 
    }

    public class FireblocksData
    {
        public decimal Amount { get; set; }
    }

    public class FireblocksPayload
    {
        public FireblocksData? Data { get; set; }
    }
    public class DfnsPayload
    {
        public DfnsData? Data { get; set; }
    }

    public class DfnsData
    {
        public BlockchainEvent? BlockchainEvent { get; set; }
    }

    public class BlockchainEvent
    {
        public string? Value { get; set; }
        public Metadata? Metadata { get; set; }
    }

    public class Metadata
    {
        public Asset? Asset { get; set; }
    }


    public class Asset
    {
        public int Decimals { get; set; }
    }

    namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
    {
        // ------------------ Fireblocks ------------------
        public class FireBlocksPayloads
        {
            public string type { get; set; }
            public FireBlocksData data { get; set; }
        }

        public class FireBlocksData
        {
            public string txHash { get; set; }
            public string sourceAddress { get; set; }
        }

        // ------------------ DFNS ------------------
        public class DFNSPayload
        {
            public DFNSData Data { get; set; }
        }

        public class DFNSData
        {
            public DFNSBlockchainEvent BlockchainEvent { get; set; }
        }

        public class DFNSBlockchainEvent
        {
            public string TxHash { get; set; }
            public string From { get; set; }
            public string To { get; set; }
            public decimal Value { get; set; }
            public int Decimals { get; set; }
        }

        // ------------------ Utila ------------------
        public class UTPayload
        {
            public UTTransaction Transaction { get; set; }
        }

        public class UTTransaction
        {
            public string Hash { get; set; }
            public List<UTTransfer> Transfers { get; set; }
        }

        public class UTTransfer
        {
            public string Amount { get; set; }
            public UTAddress SourceAddress { get; set; }
        }

        public class UTAddress
        {
            public string Value { get; set; }
        }
    }


}
