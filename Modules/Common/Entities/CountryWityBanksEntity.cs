namespace Core.API.Modules.Common.Entities
{
    public class CountryWityBanksEntity
    {
        public Guid Id { get; set; }
        public string? Provider { get; set; }
        public string? Country { get; set; }
        public int Status { get; set; }
        public string? BankName { get; set; }
        public string? BranchName { get; set; }
        public string? MestaBankCode { get; set; }
        public string? EasyLinkBankCode { get; set; }
        public string? MestaBranchCode { get; set; }
        public string? EasyLinkBranchCode { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
