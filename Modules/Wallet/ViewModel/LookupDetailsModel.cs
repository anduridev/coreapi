namespace NeoBankContainers.Services.Core.API.Modules.Wallet.ViewModel
{
    public class LookupDetailsModel
    {
        public string? Name { get; set; }
        public Guid Id { get; set; }
        public string? UserName { get; set; }
        public string? AccountNumber { get; set; }
        public string? Email { get; set; }
        public Guid BankId { get; set; }
       
    }
    public class BanksLookup
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public List<LookupDetailsModel>? BankDetails { get; set; }
    }
}
