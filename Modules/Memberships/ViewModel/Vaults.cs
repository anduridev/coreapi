namespace Core.API.Modules.Memberships.ViewModel
{
    public class Vaults
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public bool? IsDefault { get; set; }
        public List<Details>? Details { get; set; }
    }
    public class Details
    {
        public string? Coin { get; set; }
        public string? Code { get; set; }
        public List<CoinNetworks>? Networks { get; set; }
    }



    public class CoinNetworks
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public decimal? Balance { get; set; }
    }
}
