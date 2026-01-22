using System.Data;
using Core.API.Modules.Security.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using NeoBankContainers.Services.Core.API.CardsModule.Security.ApplicationService;
using NeoBankContainers.Services.Core.API.CardsModule.Security.Infra;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using NeoBankContainers.Services.Core.API.Modules.Security.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using Yellowblock.OtherParties;
using Yellowblock.Utils;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.Common
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class SecurityController : ControllerBase
    {
        private readonly ISecurityApplicationService _securityApplicationService;
        private readonly ILogger _logger;
        public const string Feature_users = "users";
        public const string Feature_dashboard = "Dashboard";
        public const string Permission_add = "add";
        public const string Permission_view = "View";
        public const string Admin_App = "Admin";
        public const string Customer_App = "Customer";
        public const string Feature_Roles = "Roles";

        public SecurityController(ISecurityApplicationService securityApplicationService, ILogger logger)
        {
            _securityApplicationService = securityApplicationService;
            _logger = logger;
        }

        #region Security

        [HttpGet("v1/security/settings")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        public async Task<ActionResult> GetVerificationFields()
        {
            _logger.Information(LoggerMessages.Verificationfields);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _securityApplicationService.GetVerificationFields(customerId));
        }

        [HttpPut("v1/security/2fa")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        public async Task<ActionResult> UpdateSecurity(SecurityChanges securityChanges)
        {
            _logger.Information(LoggerMessages.UpdateSecurityObject, securityChanges);
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                _logger.Information(LoggerMessages.UpdateSecurityTracePointExecutionStarted);

                return Ok(await _securityApplicationService.UpdateSecurity(securityChanges, customerId,"2fa"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/security/verifications")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> UpdateEmailAndPhoneVerification(SecurityChanges securityChanges)
        {
            _logger.Information(LoggerMessages.UpdateSecurityObject, securityChanges);
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                _logger.Information(LoggerMessages.UpdateSecurityTracePointExecutionStarted);

                return Ok(await _securityApplicationService.UpdateSecurity(securityChanges, customerId,"verifications"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPost("v1/security/password/reset")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        public IActionResult ResetPassword()
        {
            _logger.Information(SecurityLoggers.ResetPassword_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _securityApplicationService.ResetPassword(customerId);
            return Ok();
        }

        [HttpPost("v1/admin/security/password/reset")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult AdminResetPassword()
        {
            _logger.Information(SecurityLoggers.ResetPassword_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _securityApplicationService.ResetPassword(customerId);
            return Ok();
        }

        [HttpPost("v1/confirmations/phone/send")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> SendOtp()
        {
            _logger.Verbose(SecurityLoggers.SendOtpExecutionStarted);
            _logger.Debug(SecurityLoggers.ValidatingSendOtp);
            if (!ModelState.IsValid)
            {
                _logger.Warning(SecurityLoggers.InvalidSendOtpReceived, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(SecurityLoggers.SendOtp_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _securityApplicationService.SendOTP(customerId, false));
        }

        [HttpPost("v1/confirmations/phone/resend")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ResendOtp()
        {
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _securityApplicationService.SendOTP(customerId, true));
            }
        }

        [HttpPost("v1/confirmations/phone/verify")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> PhoneVerification(Verify verify)
        {
            _logger.Verbose(SecurityLoggers.PhoneVerificationExecutionStarted, verify);
            _logger.Debug(SecurityLoggers.ValidatingPhoneVerification, verify);
            if (!ModelState.IsValid)
            {
                _logger.Warning(SecurityLoggers.InvalidPhoneVerificationReceived, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(SecurityLoggers.PhoneVerification_Execution_Started, verify);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _securityApplicationService.PhoneVerification(customerId, verify.Code));
        }

        [HttpPost("v1/confirmations/email/send")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> SendEmailOtp()
        {
            _logger.Information(WalletConstant.SendEmailOTPData);
            var customerData = PermissionAuthrization.fetchCustomerData();
            return Ok(await _securityApplicationService.SendEmailOtp(customerData.CustomerId));
        }

        [HttpPost("v1/confirmations/email/resend")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ReSendEmailOtp()
        {
            _logger.Information(WalletConstant.SendEmailOTPData);
            var customerData = PermissionAuthrization.fetchCustomerData();
            return Ok(await _securityApplicationService.SendEmailOtp(customerData.CustomerId));
        }

        [HttpPost("v1/confirmations/email/verify")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> VerifyEmailOtp(Verify verify)
        {
            _logger.Information(WalletConstant.EmailOTPVerification, verify.Code);
            var customerData = PermissionAuthrization.fetchCustomerData();
            return Ok(await _securityApplicationService.VerifyEmailOtp(customerData.CustomerId, verify.Code));
        }

        [HttpPut("v1/settings/2fa/google/enable")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult EnableGoogleAuth()
        {
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(_securityApplicationService.EnableGoogleAuth(customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut]
        [Route("v1/VerifyGoogleAuthenticator")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult GoogleAuthenticator(Verify verify)
        {
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(_securityApplicationService.VerifyGoogleCode(customerId, verify));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpGet("v1/admin/security/roles/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetRolePermission(Guid id)
        {
            PermissionAuthrization.CheckAuthrization(Feature_Roles, Permission_view, Admin_App);

            _logger.Information(SecurityLoggers.GetRolePermissionsExecutionStarted, id);
            return Ok(await _securityApplicationService.GetRolePermission(id));
        }

        #endregion Security

        #region MenuLinks
        [AllowAnonymous]
        [HttpGet("v1/security/menu")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        //[ValidateRedisCache(Key = "menu:{role}", TtlSeconds = 86400)]
        public async Task<IActionResult> MenuLinks()
        {
            _logger.Information(SecurityLoggers.MenuLinks_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _securityApplicationService.MenuLinks(customerId));
        }
        [HttpGet("v1/admin/security/menu")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminMenuLinks()
        {
            _logger.Information(SecurityLoggers.MenuLinks_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _securityApplicationService.MenuLinks(customerId));
        }


        [HttpGet("v1/security/permissions/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        [ValidateRedisCache(Key = "menu:permissions:{id}", TtlSeconds = 86400)]
        public async Task<IActionResult> Permissions(Guid id)
        {
            _logger.Information(SecurityLoggers.Admin_Permissions_Execution_Started);
            return Ok(await _securityApplicationService.AdminPermissions(id));
        }

        [HttpGet("v1/admin/security/permissions/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminPermissions(Guid id)
        {
            _logger.Information(SecurityLoggers.Admin_Permissions_Execution_Started);
            return Ok(await _securityApplicationService.AdminPermissions(id));
        }

        #endregion MenuLinks

        #region Admin Roles

        [HttpGet("v1/admin/security/roles")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Roles([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(SecurityLoggers.FetchingRoles);
            PermissionAuthrization.CheckAuthrization(Feature_Roles, Permission_view, Admin_App);
            var roles = await _securityApplicationService.GetRoles();
            return Ok(roles.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/security/apps")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Apps()
        {
            PermissionAuthrization.CheckAuthrization(Feature_Roles, Permission_view, Admin_App);

            _logger.Information(SecurityLoggers.GetUsersRolesByRoleIdExecutionStarted);
            return Ok(await _securityApplicationService.GetApps());
        }

        [HttpGet("v1/admin/security/rolepermissions/{appName}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult RolePermissions(string appName)
        {
            _logger.Information(SecurityLoggers.GetRolePermissionsExecutionStarted, appName);
            return Ok(_securityApplicationService.RolePermissions(appName));
        }

        [HttpPut("v1/admin/security/{roleId}/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult RoleStatusUpdate(RoleStatus model, Guid roleId)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(SecurityLoggers.UserActiveInactiveExecutionStarted, model);
                return Ok(_securityApplicationService.RoleStatusUpdate(model, roleId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        #endregion Admin Roles

        #region gridmetadata

        [HttpGet("v1/gridmetadata")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GridMetaData(string screenName)
        {
            _logger.Information(SecurityLoggers.SecutityController_GridMetaData_Execution_Started, screenName);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _securityApplicationService.GetGridMetaData(screenName, customerId));
        }

        [HttpPut("v1/gridmetadata")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GridMetaDataUpdate(string screenName, MetaDataReqModel metaData)
        {
            _logger.Information(SecurityLoggers.GridMetaDataUpdate_Execution_Object, metaData);
            _logger.Information(SecurityLoggers.GridMetaDataUpdate_Execution_Started, screenName, metaData);
            string ConString = CommonConnection.DBConnection;
            using (SqlConnection connection = new SqlConnection(ConString))
            {
                string query = $"update [Common].[GridMetaData] set GridMetaData='{metaData.data}' where ScreenName='{screenName}'";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                await cmd.ExecuteNonQueryAsync();
                connection.Close();
            }
            _logger.Information(SecurityLoggers.GridMetaDataUpdate_Execution_Completed, screenName, metaData);
            return Ok(metaData.data);
        }

        #endregion gridmetadata

        #region savelayout

        [HttpPost("v1/layouts/save")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> SaveLayout(MetadataVM model)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.SaveGridMetadataExecutionStarted);
                var data = await _securityApplicationService.SaveLayout(model);
                _logger.Information(LoggerMessages.SaveGridMetadataExecutionCompleted);
                return Ok(data);
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpDelete("v1/layouts/{userId}/reset/{screenName}")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ResetLayOut(string screenName, Guid userId)
        {
            _logger.Information(LoggerMessages.DeleteGridMetadataExecutionStarted);
            var data = await _securityApplicationService.ResetLayOut(screenName, userId);
            _logger.Information(LoggerMessages.DeleteGridMetadataExecutionCompleted);
            return Ok(data);
        }

        #endregion savelayout


        [HttpPost("v1/admin/security/role")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        //[Route("Role")]
        public async Task<IActionResult> SaveRole(RoleSaveModel roleSaveModel)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(SecurityLoggers.RoleSaveExecutionStarted, roleSaveModel);
                return Ok(await _securityApplicationService.RoleSave(roleSaveModel));

            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }


        #region commented

        //#region Anusha
        //[HttpGet]
        //[Route("SecurityQuestions")]
        //public IActionResult SecurityQuestions()
        //{
        //    try
        //    {
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        return Ok(_securityApplicationService.SecurityQuestions(customerId));
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (ExchangeSystemException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //[HttpPost]
        //[Route("SecurityQuestions")]
        //public IActionResult SaveSecurityQuestions(List<CustomerSecurityQuestions> customerSecurityQuestions)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //            return Ok(_securityApplicationService.SaveSecurityQuestions(customerId, customerSecurityQuestions));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    else
        //    {
        //        return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //    }
        //}

        //[HttpPut]
        //[Route("UpdateSecurityQuestions")]
        //public IActionResult UpdateSecurityQuestions(List<SecurityQuestions> securityQuestions)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //            return Ok(_securityApplicationService.UpdateSecurityQuestions(customerId, securityQuestions));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    else
        //    {
        //        return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //    }
        //}
        //#endregion Anusha

        //#region    Prasanna
        ////using
        //[HttpPut]
        //[Route("EnableGoogleAuth")]
        //public IActionResult EnableGoogleAuth()
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //            return Ok(_securityApplicationService.EnableGoogleAuth(customerId));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}

        //[HttpGet]
        //[Route("SecurityQuestions")]
        //public IActionResult SecurityQuestions()
        //{
        //    try
        //    {
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        return Ok(_securityApplicationService.SecurityQuestions(customerId));
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (ExchangeSystemException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //[HttpPut]
        //[Route("VerifyGoogleAuthenticator/{code}")]
        //public IActionResult GoogleAuthenticator(string code)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //            return Ok(_securityApplicationService.VerifyGoogleCode(customerId, code));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}

        //[HttpPut]
        //[Route("GoogleAuthenticator")]
        //public IActionResult GoogleAuthenticator(EnableSecurity enableSecurity)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //            return Ok(_securityApplicationService.EnableSecurity(customerId, enableSecurity));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}

        //[HttpPut]
        //[Route("FaceRecognition")]
        //public IActionResult FaceRecognition(EnableSecurity enableSecurity)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //            return Ok(_securityApplicationService.EnableSecurity(customerId, enableSecurity));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additionalProperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additionalProperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.ErrorOccurredInFaceRecognition, ex, additionalProperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}

        //[HttpPut]
        //[Route("SecurityQuestionsEnable")]
        //public IActionResult SecurityQuestionsEnable(EnableSecurity enableSecurity)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //            return Ok(_securityApplicationService.EnableSecurity(customerId, enableSecurity));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.ErrorOccurredInSecurityQuestionsEnable, ex, additinalproperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}

        //[HttpGet]
        //[Route("SecurityInfo")]
        //public IActionResult SecurityInfo()
        //{
        //    try
        //    {
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        return Ok(_securityApplicationService.SecurityInfo(customerId));
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (ExchangeSystemException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}
        //#endregion

        //[HttpGet]
        //[Route("customers/reset/password")]
        //public IActionResult ResetPWD()
        //{
        //    try
        //    {
        //        _logger.Information(SecurityLoggers.ResetPassword_Execution_Started);
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        _securityApplicationService.ResetPWD(customerId);
        //        return Ok();
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additionalProperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (ExchangeSystemException ex)
        //    {
        //        var additionalProperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //#region Roles and Permissions

        //[HttpGet]
        //[Route("RolesLu")]
        //public IActionResult RolesLookup()
        //{
        //    try
        //    {
        //        return Ok(_securityApplicationService.RolesLookup());
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(SecurityConstants.ErrorMessage, ex, additinalproperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (ExchangeSystemException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //[HttpGet]
        //[Route("Users")]
        //[Role("Admin")]
        //public IActionResult UserRoleK([DataSourceRequest] DataSourceRequest request)
        //{
        //    PermissionAuthrization.CheckAuthrization(Feature_Roles, Permission_view, Admin_App);
        //    try
        //    {
        //        return Ok(_securityApplicationService.UserRoleK().ToDataSourceResult(request));
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(SecurityConstants.ErrorMessage, ex, additinalproperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (ExchangeSystemException ex)
        //    {
        //        var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //        _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //[HttpPut]
        //[Route("Users/{id}")]
        //public async Task<IActionResult> UpdateUserRole(Guid id, UserRole userRole)
        //{
        //    _logger.Information(SecurityLoggers.UpdateUserRoleModelObject, userRole);
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _logger.Information(SecurityLoggers.UpdateUserRoleExecutionStarted, userRole);
        //            return Ok(await _securityApplicationService.SaveUserRole(userRole, id));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additionalProperties = new { ErrorCode = ErrorCode.Security, Id = id };
        //            _logger.Error(SecurityConstants.ErrorMessage, ex, additionalProperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additionalProperties = new { ErrorCode = ErrorCode.Security, Id = id };
        //            _logger.Error(SecurityLoggers.EoorOccuredInUserActiveInactive, ex, additionalProperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}
        //[HttpGet]
        //[Route("Users/{id}")]
        //[Role("Admin")]
        //public IActionResult GetUserRoleById(Guid id)
        //{
        //    PermissionAuthrization.CheckAuthrization(Feature_Roles, Permission_view, Admin_App);
        //    try
        //    {
        //        _logger.Information(SecurityLoggers.FitchingUsersDataByIdExecutionStarted);
        //        return Ok(_securityApplicationService.GetUserRole(id));
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additionalProperties = new { ErrorCode = ErrorCode.Cards, Id = id };
        //        _logger.Error(SecurityConstants.ErrorMessage, ex, additionalProperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (ExchangeSystemException ex)
        //    {
        //        var additionalProperties = new { ErrorCode = ErrorCode.Cards, Id = id };
        //        _logger.Error(SecurityConstants.ErrorMessage, ex, additionalProperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}
        //[HttpGet]
        //[Route("IsExist/{name}/{type}")]
        //public IActionResult CheckUser(string name, string type = null)
        //{
        //    try
        //    {
        //        _logger.Error(SecurityLoggers.GetStartedCheckUser);
        //        return Ok(_securityApplicationService.CheckUser(name, type));
        //    }
        //    catch (DomainException ex)
        //    {
        //        _logger.Information(ex.Message);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error(SecurityLoggers.ErrorMessage + ex.Message);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}
        //[HttpPost]
        //[Route("Users")]
        //public async Task<IActionResult> SaveUserRole(UserRole userRole)
        //{
        //    PermissionAuthrization.CheckAuthrization(Feature_users, Permission_add, Admin_App);

        //    if (ModelState.IsValid)
        //    {
        //        _logger.Information(SecurityLoggers.UserRoleCreationModelObject, userRole);
        //        try
        //        {
        //            _logger.Information(SecurityLoggers.UserRoleCreationExecutionStarted, userRole);
        //            return Ok(await _securityApplicationService.SaveUserRole(userRole, Guid.Empty));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additionalProperties = new { ErrorCode = ErrorCode.Cards, Id = userRole };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additionalProperties = new { ErrorCode = ErrorCode.Cards, Id = userRole };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}
        //[HttpGet]
        //[Route("Users/Roles/{RoleId}")]
        //public async Task<IActionResult> GetUsersRoles(Guid RoleId)
        //{
        //    try
        //    {
        //        _logger.Information(SecurityLoggers.GetUsersRolesByRoleIdExecutionStarted);
        //        return Ok(await _securityApplicationService.RoleLookup(RoleId));
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additionalProperties = new { ErrorCode = ErrorCode.Cards, Id = RoleId };
        //        _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (ExchangeSystemException ex)
        //    {
        //        var additionalProperties = new { ErrorCode = ErrorCode.Cards, Id = RoleId };
        //        _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}
        //#endregion

        //[HttpGet]
        //[Route("customers/otp/send/{type}")]
        //public async Task<IActionResult> SendOTP(string type)
        //{
        //    try
        //    {
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        bool isResendOTP = (type.ToLower() != "send");
        //        return Ok(await _securityApplicationService.SendOTP(customerId, isResendOTP));
        //    }
        //    catch (DomainException ex)
        //    {
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error("400 status code " + ex.Message);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}
        //[HttpGet]
        //[Route("customers/otp/verify/{code}")]
        //public async Task<IActionResult> OTPVerification(string code)
        //{
        //    try
        //    {
        //        _logger.Information(SecurityLoggers.OTPVerification_Execution_Started);
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        return Ok(await _securityApplicationService.OTPVerification(customerId, code));
        //    }
        //    catch (DomainException ex)
        //    {
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error("400 status code " + ex.Message);
        //        throw new ExchangeSystemException(ex.Message);
        //    }

        //}

        //[HttpGet]
        //[Route("PhoneVerification/{code}")]
        //public async Task<IActionResult> PhoneVerification(string code)
        //{
        //    try
        //    {
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        return Ok(await _securityApplicationService.PhoneVerification(customerId, code));
        //    }
        //    catch (DomainException ex)
        //    {
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error("400 status code " + ex.Message);
        //        throw new ExchangeSystemException(ex.Message);
        //    }

        //}

        //#region Security
        //[HttpGet]//using
        //[Route("customers/verifications")]

        //public async Task<ActionResult> GetVerificationFields()
        //{
        //    try
        //    {
        //        _logger.Information(LoggerMessages.Verificationfields);
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        return Ok(await _securityApplicationService.GetVerificationFields(customerId));
        //    }
        //    catch (DomainException ex)
        //    {
        //        _logger.Error(LoggerMessages.ErrorOccuredatVerificationfields, ex.Message);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error("400 status code " + ex.Message);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //[HttpGet]
        //[Route("getReferralDetails/customer/{id}")]
        //public async Task<IActionResult> GetReferralDetails(Guid id)
        //{
        //    try
        //    {
        //        _logger.Information(LoggerMessages.Fetching_The_Referrral_Details);
        //        return Ok(await _securityApplicationService.GetReferralDetails(id));
        //    }
        //    catch (DomainException ex)
        //    {
        //        _logger.Error(ex.Message, LoggerMessages.Error_Occured_In_the_Referral_Details);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error("400 status code " + ex.Message);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //#endregion

        //#region DigitalBankAdmin

        //[HttpGet]
        //[Route("Customer/MenuLinks/{roleId}")]
        //public async Task<List<CustomerMenuLinksViewModel>> CustomerMenuLinks(Guid roleId)
        //{
        //    try
        //    {
        //        _logger.Information(SecurityLoggers.CustomerMenuLinks_Execution_Started);
        //        List<CustomerMenuLinksViewModel> lstcustomerMenuLinksViewModel = new List<CustomerMenuLinksViewModel>
        //        {
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("c8bf815d-e3c5-469b-b32d-245977ac5feb"),
        //                FeatureName = "Dashboard",
        //                ScreenName = "Dashboard",
        //                Permissionkey = "Customer_Dashboard",
        //                IsEnabled = true,
        //                ClassName = "icon dashboard",
        //                Icon = "fa-dashboard",
        //                Path = "/dashboard",
        //                ParentId = null,
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("7bc37ab7-d18e-40fc-af0f-e2499db665a4"),
        //                FeatureName = "Wallets",
        //                ScreenName = "Wallets",
        //                Permissionkey = "Customer_Wallets",
        //                IsEnabled = true,
        //                ClassName = "icon wallets",
        //                Icon = "fa-wallet",
        //                Path = "/wallets",
        //                ParentId = null,
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("50410C93-82C4-4455-B828-EEC7FAEE4B3F"),
        //                FeatureName = "Wallets",
        //                ScreenName = "Crypto",
        //                Permissionkey = "Customer_Wallets_Crypto",
        //                IsEnabled = true,
        //                ClassName = "icon wallets-crypto",
        //                Icon = "fa-wallet",
        //                Path = "/wallets/crypto",
        //                ParentId = Guid.Parse("7bc37ab7-d18e-40fc-af0f-e2499db665a4"),
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("bc7c3357-e06c-4a7e-a752-76179076ebbe"),
        //                FeatureName = "Payments",
        //                ScreenName = "Payments",
        //                Permissionkey = "Customer_Payments",
        //                IsEnabled = true,
        //                ClassName = "icon payments",
        //                Icon = "fa-credit-card",
        //                Path = "/payments",
        //                ParentId = null,
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("7a57d469-74f7-4b0d-b1b9-b0f99d56f8d4"),
        //                FeatureName = "Payments",
        //                ScreenName = "Pay-Ins",
        //                Permissionkey = "Customer_Payments_Pay-Ins",
        //                IsEnabled = true,
        //                ClassName = "icon pay-in",
        //                Icon = "fa-arrow-circle-up",
        //                Path = "/payments/payins",
        //                ParentId = Guid.Parse("bc7c3357-e06c-4a7e-a752-76179076ebbe"),
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("5f47729e-d8fe-4a9e-8851-9a5b5c63cbd4"),
        //                FeatureName = "Payments",
        //                ScreenName = "Pay-Outs",
        //                Permissionkey = "Customer_Payments_Pay-Outs",
        //                IsEnabled = true,
        //                ClassName = "icon payout",
        //                Icon = "fa-arrow-circle-down",
        //                Path = "/payments/payouts",
        //                ParentId = Guid.Parse("bc7c3357-e06c-4a7e-a752-76179076ebbe"),
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("5f47729e-d8fe-4a9e-8851-9a5b5c63cbd5"),
        //                FeatureName = "Payments",
        //                ScreenName = "Batch Pay-Outs",
        //                Permissionkey = "Customer_Payments_Batch_Pay-Outs",
        //                IsEnabled = true,
        //                ClassName = "icon batchpayout",
        //                Icon = "fa-arrow-circle-down",
        //                Path = "/payments/batchpayouts",
        //                ParentId = Guid.Parse("bc7c3357-e06c-4a7e-a752-76179076ebbe"),
        //                IsAnalytics = false
        //            },

        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("b740674f-7e4c-4c5f-8bb0-cfbd38c10ac0"),
        //                FeatureName = "Cards",
        //                ScreenName = "Cards",
        //                Permissionkey = "Customer_Cards",
        //                IsEnabled = true,
        //                ClassName = "icon cards",
        //                Icon = "fa-credit-card",
        //                Path = "/cards",
        //                ParentId = null,
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("2224666A-9AAE-4B30-8BEB-FC048E9B78F8"),
        //                FeatureName = "Cards",
        //                ScreenName = "My Cards",
        //                Permissionkey = "Customer_Cards_My_Cards",
        //                IsEnabled = true,
        //                ClassName = "icon my-cards",
        //                Icon = "fa-id-card",
        //                Path = "/cards/mycards",
        //                ParentId = Guid.Parse("b740674f-7e4c-4c5f-8bb0-cfbd38c10ac0"),
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("3FD6FD06-6481-4EBC-8DFA-EBBC85998872"),
        //                FeatureName = "Cards",
        //                ScreenName = "Apply Cards",
        //                Permissionkey = "Customer_Cards_Apply_Cards",
        //                IsEnabled = true,
        //                ClassName = "icon apply-cards",
        //                Icon = "fa-credit-card",
        //                Path = "/cards/apply",
        //                ParentId = Guid.Parse("b740674f-7e4c-4c5f-8bb0-cfbd38c10ac0"),
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("8D68E8D3-B69D-4300-8E64-048FBE721FCA"),
        //                FeatureName = "Cards",
        //                ScreenName = "Quick Links",
        //                Permissionkey = "Customer_Cards_Quick_Links",
        //                IsEnabled = true,
        //                ClassName = "icon cards-quick-links",
        //                Icon = "fa-id-card",
        //                Path = "/cards/quicklinks",
        //                ParentId = Guid.Parse("b740674f-7e4c-4c5f-8bb0-cfbd38c10ac0"),
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("8d0f32f5-2a3a-4558-881d-5c115c0df4d9"),
        //                FeatureName = "Payees",
        //                ScreenName = "Payees",
        //                Permissionkey = "Customer_Payees",
        //                IsEnabled = true,
        //                ClassName = "icon payees",
        //                Icon = "fa-users",
        //                Path = "/payees",
        //                ParentId = null,
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("9f0a6dd9-930a-4139-95f5-9a14aa378e45"),
        //                FeatureName = "Transactions",
        //                ScreenName = "Transactions",
        //                Permissionkey = "Customer_Transactions",
        //                IsEnabled = true,
        //                ClassName = "icon transactions",
        //                Icon = "fa-exchange-alt",
        //                Path = "/transactions",
        //                ParentId = null,
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("44a4e8b0-8f62-4bc9-a800-c1ad90694d32"),
        //                FeatureName = "Settings",
        //                ScreenName = "Settings",
        //                Permissionkey = "Customer_Settings",
        //                IsEnabled = true,
        //                ClassName = "icon settings",
        //                Icon = "fa-cogs",
        //                Path = "/settings",
        //                ParentId = null,
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("b0e6ecce-b902-4b6f-bada-bf342035a2c6"),
        //                FeatureName = "Settings",
        //                ScreenName = "Team",
        //                Permissionkey = "Customer_Settings_Team",
        //                IsEnabled = true,
        //                ClassName = "icon settings-team",
        //                Icon = "fa-users",
        //                Path = "/settings/team",
        //                ParentId = Guid.Parse("44a4e8b0-8f62-4bc9-a800-c1ad90694d32"),
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("4c256e19-8038-4ad9-9f4e-b42c136f8566"),
        //                FeatureName = "Settings",
        //                ScreenName = "Roles",
        //                Permissionkey = "Customer_Settings_Roles",
        //                IsEnabled = true,
        //                ClassName = "icon settings-roles",
        //                Icon = "fa-user-tag",
        //                Path = "/settings/roles",
        //                ParentId = Guid.Parse("44a4e8b0-8f62-4bc9-a800-c1ad90694d32"),
        //                IsAnalytics = false
        //            },
        //            new CustomerMenuLinksViewModel
        //            {
        //                Id = Guid.Parse("74194133-5c00-4c6a-a02a-281c2e6928eb"),
        //                FeatureName = "Employees",
        //                ScreenName = "Employees",
        //                Permissionkey = "Customer_Employees",
        //                IsEnabled = true,
        //                ClassName = "icon employees",
        //                Icon = "fa-users",
        //                Path = "/settings/employees",
        //                ParentId = Guid.Parse("44a4e8b0-8f62-4bc9-a800-c1ad90694d32"),
        //                IsAnalytics = false
        //            }
        //        };
        //        return await Task.FromResult(lstcustomerMenuLinksViewModel);
        //    }
        //    catch (DomainException ex)
        //    {
        //        _logger.Error(ex.Message, SecurityLoggers.ErrorOccurred_In_CustomerMenuLinks);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error("400 status code " + ex.Message);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //#endregion DigitalBankAdmin

        //#region Menu Link Update

        //#endregion

        //[HttpPut("v1/security/admin/{roleId}/state")]
        ////[Route("Status")]
        //public IActionResult ActiveInActive(ActiveInactive model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _logger.Information(SecurityLoggers.UserActiveInactiveExecutionStarted, model);
        //            return Ok(_securityApplicationService.ActiveInactive(model));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additionalProperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityConstants.ErrorMessage, ex, additionalProperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additionalProperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.EoorOccuredInUserActiveInactive, ex, additionalProperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}

        //[HttpPut("GoogleAuthenticator")]
        //public IActionResult GoogleAuthenticator(EnableSecurity enableSecurity)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //            return Ok(_securityApplicationService.EnableSecurity(customerId, enableSecurity));
        //        }
        //        catch (DomainException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(WalletConstant.ErrorMessage, ex, additinalproperties);
        //            throw new DomainException(ex.Message);
        //        }
        //        catch (ExchangeSystemException ex)
        //        {
        //            var additinalproperties = new { ErrorCode = ErrorCode.Security };
        //            _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
        //            throw new ExchangeSystemException(ex.Message);
        //        }
        //    }
        //    return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //}

        #endregion commented

        #region OnBoardingPhVerification
        [HttpPost("v1/phone/verify")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> PhVerification(Verify verify)
        {
            _logger.Verbose(SecurityLoggers.PhoneVerificationExecutionStarted, verify);
            _logger.Debug(SecurityLoggers.ValidatingPhoneVerification, verify);
            if (!ModelState.IsValid)
            {
                _logger.Warning(SecurityLoggers.InvalidPhoneVerificationReceived, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(SecurityLoggers.PhoneVerification_Execution_Started, verify);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _securityApplicationService.PhVerification(customerId, verify.Code));
        }
        #endregion
    }
}