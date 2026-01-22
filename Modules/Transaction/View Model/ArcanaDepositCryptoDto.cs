using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{
    public class ArcanaDepositCryptoDto
    {
        public bool confirmed { get; set; }
        public string chainId { get; set; }
        public List<object> abi { get; set; }
        public string streamId { get; set; }
        public string tag { get; set; }
        public int retries { get; set; }
        public Block block { get; set; }
        public List<Log> logs { get; set; }
        public List<Tx> txs { get; set; }
        public List<object> txsInternal { get; set; }
        public List<Erc20Transfer> erc20Transfers { get; set; }
        public List<object> erc20Approvals { get; set; }
        public List<object> nftTokenApprovals { get; set; }
        public NftApprovals nftApprovals { get; set; }
        public List<object> nftTransfers { get; set; }
        public List<object> nativeBalances { get; set; }

    }
    public class Log
    {
        public string logIndex { get; set; }
        public string transactionHash { get; set; }
        public string address { get; set; }
        public string data { get; set; }
        public string topic0 { get; set; }
        public string topic1 { get; set; }
        public string topic2 { get; set; }
        public string topic3 { get; set; }
        public List<string> triggered_by { get; set; }
    }
    public class Block
    {
        public string number { get; set; }
        public string hash { get; set; }
        public string timestamp { get; set; }
    }
    public class NftApprovals
    {
        public List<object> ERC721 { get; set; }
        public List<object> ERC1155 { get; set; }
    }


    public class Tx
    {
        public string? hash { get; set; }
        public string? gasPrice { get; set; }
        public string? fromAddress { get; set; }
        public string? toAddress { get; set; }
        public string? value { get; set; }

    }



   

    public class Erc20Transfer
    {
        public string? transactionHash { get; set; }
        public string? logIndex { get; set; }
        public string? contract { get; set; }
        public List<string?> triggered_by { get; set; } = new List<string?>();
        public string? from { get; set; }
        public string? to { get; set; }
        public string? value { get; set; }
        public string? tokenName { get; set; }
        public string? tokenSymbol { get; set; }
        public string? tokenDecimals { get; set; }
        public string? logo { get; set; }
        public string? thumbnail { get; set; }
        public bool possibleSpam { get; set; }
        public bool verifiedCollection { get; set; }
        public string? valueWithDecimals { get; set; }
    }

    

   
   








}
