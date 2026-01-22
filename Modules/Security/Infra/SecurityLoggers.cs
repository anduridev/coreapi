namespace NeoBankContainers.Services.Core.API.CardsModule.Security.Infra
{
    public static class SecurityLoggers
    {

        public const string PhoneVerificationExecutionStarted = "PhoneVerification Execution Started:{@verify}";
        public const string ValidatingPhoneVerification = "Validating PhoneVerification:{@verify}";
        public const string InvalidPhoneVerificationReceived = "Invalid PhoneVerification Received:{@ModelState}";
        public const string PhoneVerification_Execution_Started = "PhoneVerification Execution Started:{@verify}";
        public const string PhoneVerificationExecutionStartedInService = "PhoneVerification Execution Started In Service";
        public const string ValidatePhoneVerification = "Validate Phone Verification";
        public const string PhoneVerificationExecutionCompletedInService = "PhoneVerification Execution Completed In Service";


        public const string SendOtpExecutionStarted = "SendOtp Execution Started";
        public const string ValidatingSendOtp = "Validating SendOtp";
        public const string InvalidSendOtpReceived = "Invalid SendOtp Received :{@ModelState}";
        public const string SendOtp_Execution_Started = "SendOtp Execution Started";
        public const string SendOTPExecutionStartedInService = "SendOTP Execution Started In Service";
        public const string ValidateSendOTP = "Validate SendOTP";


        public const string FetchingRoles = "Fetching Roles";
        public const string GetRolesExecutionStartedInService = "Get Roles Execution Started In Service";
        public const string RetriveGetRoles = "Retrive GetRoles";
        public const string Admin_Roles_Execution_Completed_In_Service = "Admin Roles Execution Completed In Service";


        public const string UsersExecutionStarted = "Users Execution Started";
        public const string ServiceUsersStarted = "Service Users Started";
        public const string RetriveUsers = "Retrive Users";


        public const string GetRolePermissionsExecutionStarted = "Get RolePermissions Execution Started";
        public const string ErrorOccurredInGetRolePermissions = "Error Occurred In RolePermissions";
        public const string RoleSaveExecutionStarted = "Role save execution started";
        public const string RoleSaveObject = "Role save execution started:{@roleSaveModel}";
        public const string ErrorOccuredInRoleSave = "An error occured while saving the role";
        public const string UserActiveInactiveObject = "User ActiveInactive Object:{@model}";
        public const string UserActiveInactiveExecutionStarted = "User ActiveInactive execution started";
        public const string EoorOccuredInUserActiveInactive = "An error occured while updating active inactive";


        public const string UserRoleCreationModelObject = "User Role  Creation Model Object";
        public const string UserRoleCreationExecutionStarted = "User Role Creation Execution Started";
        public const string ErrorOccurredInSaveUserRole = "Error Occurred In Save User Role";
        public const string ErroroccuredinUserRolecreationModelObject = "Erroro ccured in UserRole creation Model Object";
        public const string UpdateMobileVersionMethodExecutionStarted = "Update Mobile Version Method Execution Started";
        public const string UpdateMobileVersionExecutionStarted = "Update Mobile Version Execution Started";
        public const string GetMobileVersionMethodExecutionStarted = "Get Mobile Version Method Execution Started";
        public const string UpdateUserRoleExecutionStarted = "Update UserRole Execution Started : {@userRole}";
        public const string UpdateUserRoleModelObject = "Update UserRole Model Object : {@userRole}";
        public const string ErroroccuredinUpdateUserRoleModelObject = "Error occured in Update UserRole Model Object : {@userRole}";
        public const string FitchingUsersDataByIdTracePointStarted = "Fitching Users Data By Id Execution Started ";
        public const string FitchingUsersDataByIdExecutionStarted = "Fitching Users Data By Id Execution Started ";
        public const string GetStartedCheckUser = "Get Started Check User ";
        public const string GetUsersRolesByRoleIdExecutionStarted = "Get UsersRoles By RoleId Execution Started";

        public const string AdminAppsExecutionStarted = "AdminApps Execution Started";
        public const string AdminAppsExecutionCompleted = "AdminApps Execution Completed";
        public const string ErrorOccurredInAdminApps = "ErrorOccurred In AdminApps";
        public const string ErrorMessage = "An error occured. Exception : {ex}; {ErrorCode} ";
        public const string ErrorOccurredInFaceRecognition = "Error Occurred In FaceRecognition ";
        public const string ErrorOccurredInSecurityQuestionsEnable = "Error Occurred In SecurityQuestionsEnable";

        public const string ResetPassword_Execution_Started = "Reset password execution started";
        public const string ResetPassword_Execution_Started_In_service = "Reset password execution started in service";
        public const string ResetPassword_Execution_Completed = "ResetPassword execution completed";
        public const string OTPVerification_Execution_Started = "OTPVerification execution started";
        public const string Delete_GridMetaData_Execution_Started_In_SecurityApplicationservice = "Delete_GridMetaData_Execution_Started_In_SecurityApplicationservice";
        public const string ErrorOccurred_In_SecurityApplicationServiceDelete_GridMetaData = "ErrorOccurred_In_SecurityApplicationServiceDelete_GridMetaData";


        #region DigitalBankAdmin
        

        public const string MenuLinks_Execution_Started = "MenuLinks execution started";
        public const string MenuLinks_Execution_Started_In_service = "MenuLinks execution started in Security service";
        public const string MenuLinks_Execution_Completed_In_service = "MenuLinks execution completed in Security service";
        public const string ErrorOccurred_In_MenuLinks = "Error Occurred In MenuLinks";
        
        public const string CustomerMenuLinks_Execution_Started = "CustomerMenuLinks execution started";
        public const string CustomerMenuLinks_Execution_Started_In_service = "CustomerMenuLinks execution started in Security service";
        public const string CustomerMenuLinks_Execution_Completed_In_service = "CustomerMenuLinks execution completed in Security service";
        public const string ErrorOccurred_In_CustomerMenuLinks = "Error Occurred In CustomerMenuLinks";



        public const string Admin_Permissions_Execution_Started = "Permissions execution started";
        public const string Admin_Permissions_Execution_Completed = "Permissions execution completed";
        public const string Admin_Permissions_Execution_Started_In_Service = "Permissions execution started In Security Service";
        public const string AdminPermissionsStartedInService = "Admin Permissions Started In Service";
        public const string RetriveAdminPermissions = "Retrive Admin Permissions";
        public const string Admin_Permissions_Execution_Completed_In_Service = "Permissions execution completed In Security Service";
        public const string ErrorOccurred_In_Permissions = "Error Occurred In Permissions";

        public const string SecutityController_GridMetaData_Execution_Started = "SecutityController GridMetaData execution started";
        public const string SecurityController_ErrorOccurred_In_GridMetaData = "SecurityController Error Occurred In GridMetaData";
        public const string GridMetaData_Execution_Started_In_Security_Application_service = "GridMetaData execution started in Secutity Application service";
        public const string GridMetaData_Execution_Completed_In_service = "GridMetaData execution completed in service";
        public const string ErrorOccurred_In_SecurityApplicationService_Grid_MetaData = "Error Occurred In SecurityApplication Service GridMetaData";



        public const string GridMetaDataUpdate_Execution_Started = "GridMetaDataUpdate execution started";
        public const string GridMetaDataUpdate_Execution_Object = "GridMetaDataUpdate object : {@metaData}";
        public const string GridMetaDataUpdate_Execution_Completed = "GridMetaDataUpdate execution completed";
        public const string ErrorOccurred_In_GridMetaDataUpdate = "Error occurred in GridMetaDataUpdate";
        #endregion DigitalBankAdmin

        public const string GetAuthorizationToken_Execution_Started = "GetAuthorizationToken_Execution_Started";
        public const string GetWalletCodeStartedinController = "GetWalletCode_Started_in_Controller";
        public const string GetWalletCodeLookupStartedInApplicationService = "GetWalletCodeLookup_Started_In_ApplicationService";
        public const string GetWalletCodeLookupCompletedInApplicationService = "GetWalletCodeLookup_Completed_In_ApplicationService";
        public const string ErrorOccuredInAuthorizationToken = "Error Occured In AuthorizationToken";
    }
}