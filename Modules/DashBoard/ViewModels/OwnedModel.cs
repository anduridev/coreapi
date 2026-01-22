namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class OwnedModel
    {
        public CryptoOwnedModel CryptoOwned { get; set; }
        public FiatOwnedModel FiatOwned { get; set; }
    }
    public class CryptoOwnedModel
    {
        public string? Type { get; set; }
        public int TotalOwned { get; set; }
    }
    public class FiatOwnedModel
    {
        public string? Type { get; set; }
        public int TotalOwned { get; set; }
    }
}
