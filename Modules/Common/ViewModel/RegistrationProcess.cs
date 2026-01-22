using Newtonsoft.Json;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class RegistrationProcess
    {
        public bool IsKycRequired { get; set; }
        public bool IsEmailApprovalRequired { get; set; }
        public bool IsPhNoApprovalRequired { get; set; }
        public string? ReferralValueType { get; set; }
        public bool IsReferralRequiredOrNot { get; set; }
        public bool IsReferralMandatory { get; set; }

        public bool IsAddressRequiredWhileSignup { get; set; }
        public bool IsApprovalRequireWhileSignup { get; set; }
        public bool IsInitialKycRequired { get; set; }
        public bool IsInitialVaultRequired { get; set; }
        public bool DisplayNetworkPosition { get; set; }
        public bool IsNetworkPositionRequired { get; set; }
        public bool? IsPackageMode { get; set; }
        public bool? IsInitialSubscriptionRequired { get; set; }
        public bool? IsCustAdminApproval { get; set; }
        public string? kycType { get; set; }
        public ChooseAccountConfig? ChooseAccount { get; set; }
        public bool? IsSumsubShowOnPending { get; set; }
        public bool? IsAssignPersonalRoleOnInvite { get; set; }
        public bool? IsWalletsRequired { get; set; }
        public bool? IsPaymentRequired { get; set; }
        public bool? IsInitialPaymentRequired { get; set; }
        public bool? IsInitialExternalDocmentRequired { get; set; }
        public bool? IsExternalDocmentRequired { get; set; }
        public bool? IsShowReferral { get; set; }
    }
    public class ArthaPayLogos
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
    }

    public class ChooseAccountConfig
    {
        public ChooseAccountType? Web { get; set; }

        public ChooseAccountType? Mobile { get; set; }
    }
    public class ChooseAccountType
    {
        public string? ChooseAccount { get; set; }
    }

    public class KycRequirementModel
    {
        public string? Provider { get; set; }
        public string? Name { get; set; }
    }
}
