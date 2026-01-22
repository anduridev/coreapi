using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Customer.ViewModels;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels;
using Yellowblock.Utils;
using CustomerNotes = NeoBankContainers.Services.Core.API.Modules.Common.ViewModel.CustomerNotes;
using RegisterRequest = Core.API.Modules.Customer.ViewModels.RegisterRequest;
using RoleStatus = Core.API.Modules.Customer.ViewModels.RoleStatus;
using UserRoles = Core.API.Modules.Customer.ViewModels.UserRoles;


namespace NeoBankContainers.Services.Core.API.Modules.Customer.ApplicationService
{
    public interface ICustomerApplicationService
    {
        #region Security Users

        Task<IQueryable<UsersSummary>> Users();

        Task<Users> UserDetails(Guid id);

        Task<bool> UserRole(UserRoles model, Guid userroleId);

        Task<string> RoleStatusUpdate(RoleStatus model, Guid id, string type);

        #endregion Security Users

        #region Used

        Task<CustomerState> StateUpdate(CustomerState customerStatusVm, Guid id);

        Task<string> CustomerReferralUpdate(CustomerReferralUpdate customerReferral, Guid customerId);

        Task<CustomerNotes> CustomerStateChange(Guid CustomerId);

        Task<string> CustomersPending(string CustomerIds);

        Task<IQueryable<AffiliateUsers>> GetAffiliateCustomers(Guid customerId);

        Task<string> UpdateTheme(UpdateTheme updateCustomerTheme);

        Task<string> UpdateLogo(UpdateLogoVM updateLogo, Guid customerId);

        Task<string> UpdateAccountState(Guid customerId);

        Task<string> UpdateKYCState(KycStateVM kYCState, Guid customerId);

        Task<IQueryable<ViewModels.Customer>> GetCustomerskyc(Guid? id, string state, DateTime? fromDate = null, DateTime? toDate = null);
        //Task<IQueryable<ViewModels.Customer>> GetCustomerskyc([DataSourceRequest] DataSourceRequest request, Guid? id, string state, DateTime? fromDate = null, DateTime? toDate = null);

        Task<PersonalProfile> UpdateCustomerProfile(PersonalProfile customerVM, Guid customerId);

        Task<AdminProfile> GetCustomerProfile(Guid id);

        string GetConfiguration(string type);

        Task<string> DeleteCustomer(Guid customerId);

        string VerifyEmail(Guid customerId);

       Task< Referral> VerifyReferralCode(ReferralCode referralCode,Guid customerId);

        CustomerScreensVm CustomerHomeScreens(Guid customerId);

        IQueryable<ApprovedCustomersGridVM> GetApprovedCustomers(Guid customerId);

        Task<Verification> GetVerificationFields(Guid customerId);

        Task<IQueryable<ManageAccountRefferalGrid>> ManageAccountRefferals(string reference);

        Task<string> customerCreation(string web3AccountId, string address);

        Task<string> addaddressinstream(string address);

        Task<string> CustomerCurrencyUpdate(Guid customerId, string currency);

        Task<AddressInfoVM> PersonalInfo(Guid CustomerId);

        Task<ReferralCodeModel> CustomerReferral(string referralCode);

        Task<ReferralUpdate> CustomerUpdate(Guid customerId, string referralCode);

        Task<string> MyReferralCode(Guid customerId);

        Task<IQueryable<Referrals>> Referrals(Guid customerId, Guid? referralId = null);

        #endregion Used

        #region Credits

        Task<CustomerCreditVM> GetCustomerCredit(Guid customerId);

        Task<bool> SaveCustomerCredit(CustomerCredits customerCredits);

        Task<bool> SaveCredits(SaveCreditsVM saveCreditsVM);

        Task<List<CustomerAuditLogs>> GetCustomerCreditLogs(Guid id);

        #endregion Credits

        #region Registration

        Task<CustomerProfile> GetCustomerDetails(Guid customerId);

        Task<string> CloseAccount(Guid customerId);

        Task<string> SavePersonalAccount(Personal personal, Guid customerId, bool isAdmin, string accountType);

        Task<string> SaveBusinessAccount(Business business, Guid customerId, bool isAdmin, string accountType);

       
        Task<PersonalProfile> GetPersonalProfile(Guid customerId);

        Task<BusinessProfile> GetBusinessProfile(Guid customerId);
        Task<string> GenerateJwtToken();
        Task<RegisterResponse> RegistrationAsyncnew(RegisterRequest request);

        #endregion Registration

        #region New Changes

        Task<List<UserNames<Guid?>>> GetuserName(bool isAdmin, string? name,string state);

        Task<bool> Verifications(Guid id, string type);

        #endregion New Changes



        #region Mlm and Blaze
        Task<IQueryable<MembershipsGridVM>> GetMembership(Guid customerId);
        Task<string> SaveMembership(SaveMembershipsVM saveMembershipVM, bool isRegister, string? type = null);
        Task<List<MembershipLuModel>> MembershipLu(Guid customerId);
        ReferralMemberDetails GetReferralMemberDetails(string referalCode, string email);
        IQueryable<CustomerReferralsVm> CustomerReferrals(Guid customerId, string? search);
        IQueryable<SponsorDetail> SponsorDetails(Guid? customerId, string search);
        #endregion Mlm and Blaze



        #region Activity
        Task<string> ActivityRegistration(ActivitiesDtos activitiesDto);
        #endregion

        #region Blades
        Task<ExperienceBlade> CustomerExperience(string year);
        Task<MovementBlade> CustomerMovement(string year);
        List<YearsLookup> CustomerYearsLu();
        Task<CustomerState> RekycStateUpdate(CustomerState customerStatusVm, Guid id);
        Task<List<CustomerHistory>> CustomerHistrory(Guid customerId);
        #endregion

        #region mfa calls
        Task<RegisterResponse> RegisterAsync(RegisterRequest request);
        Task<string> LoginAsync(LoginViewModel model);
        Task<string> TokenassocMfa(Mfaassociate mfaassociate);
        Task<string> TokenMfa(MfaToken mfaToken);
        string Forgotpassword(ForgotPassword forgotPassword);
        Task<List<NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.KycKybSummary>> KycKybList(string? status, string? type, string country, DateTime? fromDate = null, DateTime? toDate = null);
        Task<bool> CustomerType(Guid customerId);
        Task<KycInfoData> CustomerKycInfomation(Guid customerId);
        Task<NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.KybData> CompanyKybDetails(Guid customerId);
        Task<string> PooledAccountSatus(string type, Guid id);
        Task<string> AgentDocuments(StudentDocuments studentDocuments);
        Task<string> DocumentApprove(ApproveDocuments approveDocuments);
        Task<RegisterResponse> RegistrationAsync(RegisterRequest request);
        Task<string?> RefferalLink(Guid id);
        Task<string?> Generateshortlink(Guid customerId);

        #endregion mfa calls
    }
}