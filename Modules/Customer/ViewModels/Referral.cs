namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;

public class Referral
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
   // public ReferralType Type { get; set; }
    public string? Type { get; set; }

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneCode { get; set; }
    public string? PhoneNo { get; set; }
}

public class ReferralCode
{
    public string? Code { get; set; }
}

public enum ReferralType
{
    Personal,
    Business,
    Employee,
    Affiliate
}