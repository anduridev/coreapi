using Core.API.Modules.Security.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Security.ViewModels;

namespace NeoBankContainers.Services.Core.API.CardsModule.Security.ApplicationService
{
    public interface ISecurityApplicationService
    {
        #region Used

        void ResetPassword(Guid customerId);

        Modules.Security.ViewModels.Role RolePermissions(string appName);

        Task<IQueryable<RoleResponse>> GetRoles();

        bool VerifyGoogleCode(Guid customerId, Verify verify);

        string EnableGoogleAuth(Guid customerId);

        Task<FeatureModel?> AdminPermissions(Guid id);

        Task<bool> SendOTP(Guid customerId, bool isResendOTP);

        Task<bool> SendEmailOtp(Guid customerId);

        Task<string> VerifyEmailOtp(Guid customerId, string code);

        Task<SecurityChanges> GetVerificationFields(Guid customerId);

        Task<string> UpdateSecurity(SecurityChanges securityChanges, Guid customerId,string type);

        Task<string> PhoneVerification(Guid customerId, string? code);

        Task<List<MenuLinksViewModel>> MenuLinks(Guid customerId);

        Task<GridMetaDataViewModel> GetGridMetaData(string screenName, Guid customerId);

        Task<MetadataVM> SaveLayout(MetadataVM model);

        Task<bool> ResetLayOut(string screenName, Guid userId);

        Task<List<AppsLu<Guid>>> GetApps();

        Task<Role> GetRolePermission(Guid id);


        string RoleStatusUpdate(RoleStatus model, Guid roleId);

        #endregion Used

        Task<string> RoleSave(RoleSaveModel roleSaveModel);
        Task<string> PhVerification(Guid customerId, string? code);
    }
}