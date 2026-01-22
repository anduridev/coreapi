namespace NeoBankContainers.Services.Core.API.WrapperModel
{
    public class AdminSweepAddress
    {
        public string AddressType { get; set; }
        public string Amount { get; set; }
        public string VaultId { get; set; }
        public string Coin { get; set; }
        public string NetWork { get; set; }
        public string NetworkId { get; set; }
        public string Address { get; set; }
        public string NativeGasAmount { get; set; }
    }


    public class AveniaWalletConfig
    {
        public string Id { get; set; }
        public string Chain { get; set; }
        public string WalletAddress { get; set; }
    }
}
