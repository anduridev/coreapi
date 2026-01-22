namespace Core.API.Modules.Memberships.ViewModel
{
    public class UpgradeDetails //UpgradeDetails
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        //public decimal? ReferralBonus { get; set; }
        public bool? IsUpgradable { get; set; } 
        public List<Products>? Products { get; set; }
    }


    public class Products
    {
        public string? ProductName { get; set; }
        public List<ProductType>? ProductType { get; set; }
    }


    public class ProductType
    {
        public string? Name { get; set; }
        public string? Fee { get; set; }

    }



}