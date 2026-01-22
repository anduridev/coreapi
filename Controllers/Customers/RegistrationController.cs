using Core.API.Modules.Customer.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.CardsModule.Security.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using ILogger = Serilog.ILogger;
using RoleStatus = Core.API.Modules.Customer.ViewModels.RoleStatus;
using UserRoles = Core.API.Modules.Customer.ViewModels.UserRoles;
using RegisterRequest = Core.API.Modules.Customer.ViewModels.RegisterRequest;

namespace NeoBankContainers.Services.Core.API.Controllers.Customers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class RegistrationController : BaseController
    {
        private readonly ILogger _logger;
        private readonly ICustomerApplicationService _customerAppService;

        //public const string Feature_Roles = "Roles";
        //public const string Permission_view = "View";
        //public const string Admin_App = "Admin";
        //public const string Feature_users = "users";
        //public const string Permission_add = "add";
        public RegistrationController(ICustomerApplicationService customerAppService, ILogger logger)
        {
            _customerAppService = customerAppService;
            _logger = logger;
        }

        #region Used

        #region Settings Users

        [HttpGet("v1/admin/settings/users")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Users([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(SecurityLoggers.UsersExecutionStarted);
            var result = await _customerAppService.Users();
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/settings/users/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UserDetails(Guid id)
        {
            _logger.Information(SecurityLoggers.FitchingUsersDataByIdExecutionStarted);
            return Ok(await _customerAppService.UserDetails(id));
        }

        [HttpPost("v1/admin/settings/users")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> SaveUser(UserRoles userRole)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(SecurityLoggers.UserRoleCreationModelObject, userRole);

                _logger.Information(SecurityLoggers.UserRoleCreationExecutionStarted, userRole);
                return Ok(await _customerAppService.UserRole(userRole, Guid.Empty));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/admin/settings/users/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateUser(Guid id, UserRoles userRole)
        {
            _logger.Information(SecurityLoggers.UpdateUserRoleModelObject, userRole);
            if (ModelState.IsValid)
            {
                _logger.Information(SecurityLoggers.UpdateUserRoleExecutionStarted, userRole);
                return Ok(await _customerAppService.UserRole(userRole, id));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/admin/settings/{id}/enable")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateUserEnable(RoleStatus model, Guid id)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(SecurityLoggers.UserActiveInactiveExecutionStarted);
                return Ok(await _customerAppService.RoleStatusUpdate(model, id, "enable"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/admin/settings/{id}/disable")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateUserDisable(RoleStatus model, Guid id)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(SecurityLoggers.UserActiveInactiveExecutionStarted);
                return Ok(await _customerAppService.RoleStatusUpdate(model, id, "disable"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        #endregion Settings Users

        #region Registartion

        [HttpPost("v1/referrals/verify")]
        // [Authorize(Roles = "Affiliate,Business,Personal,Employee,Customer")]
        public async Task<IActionResult> GetVerifyReferralCode(ReferralCode referralCode)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerAppService.VerifyReferralCode(referralCode, customerId));
        }

        [HttpPost("v1/admin/referrals/verify")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult GetAdminVerifyReferralCode(ReferralCode referralCode)
        {
            return Ok(_customerAppService.VerifyReferralCode(referralCode, Guid.Empty));
        }

        [HttpPost("v1/customers/register/personal")]
        //  [Authorize(Roles = "Affiliate,Business,Personal,Employee,Customer")]
        public async Task<ActionResult> PersonalAccounts([FromBody] Personal personal)
        {
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _customerAppService.SavePersonalAccount(personal, customerId, false, "Personal"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPost("v1/customers/register/business")]
        // [Authorize(Roles = "Affiliate,Business,Personal,Employee,Customer")]
        public async Task<ActionResult> Accounts([FromBody] Business business)
        {
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _customerAppService.SaveBusinessAccount(business, customerId, false, "Business"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpGet("v1/customer")]
        //  [Authorize(Roles = "Affiliate,Business,Personal,Employee,Customer")]
        public async Task<ActionResult> GetCustomerDetails()
        {
            _logger.Information(CommonConstants.MemberDetailsByUserId_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var data = await _customerAppService.GetCustomerDetails(customerId);
            _logger.Information(CommonConstants.MemberDetailsByUserId_Execution_Completed);
            return Ok(data);
        }

        [HttpPut("v1/customers/accounts/close")]
        //  [Authorize(Roles = "Affiliate,Business,Personal,Employee,Customer")]
        public async Task<ActionResult> DeleteAccount()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerAppService.CloseAccount(customerId));
        }
        [HttpPost("v1/agent/documents")]
        [Authorize(Roles = "Agent")]
        public async Task<ActionResult> AgentDocuments([FromBody] StudentDocuments studentDocuments)
        {
            _logger.Information(CommonConstants.AgentDocumentsStartedInRegisterController);
            return Ok(await _customerAppService.AgentDocuments(studentDocuments));
        }
        [HttpPost("v1/student/documents")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> StudentDocuments([FromBody] StudentDocuments studentDocuments)
        {
            _logger.Information(CommonConstants.AgentDocumentsStartedInRegisterController);
            studentDocuments.Id= PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerAppService.AgentDocuments(studentDocuments));
        }
        [HttpPut("v1/agent/documents/approve")]
        [Authorize(Roles = "Agent")]
        public async Task<ActionResult> DocumentApprove([FromBody] ApproveDocuments approveDocuments)
        {
            _logger.Information(CommonConstants.DocumentApproveStartedInRegisterController, approveDocuments);
            return Ok(await _customerAppService.DocumentApprove(approveDocuments));
        }
        [HttpPut("v1/admin/agent/documents/approve")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> AdminDocumentApprove([FromBody] ApproveDocuments approveDocuments)
        {
            _logger.Information(CommonConstants.DocumentApproveStartedInRegisterController, approveDocuments);
            return Ok(await _customerAppService.DocumentApprove(approveDocuments));
        }
        #endregion Registartion

        #endregion Used



        #region Mlm
        [HttpGet]
        [Route("v1/customerreferrals/{customerId}/{search}")]
        public IActionResult CustomerReferrals(Guid customerId, string search)
        {
            try
            {
                _logger.Information(CommonConstants.CustomerReferrals_Execution_Started ?? "");
                return Ok(_customerAppService.CustomerReferrals(customerId, search));
            }
            catch (DomainException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CustomerReferrals };
                _logger.Error(CommonConstants.ErrorOccurred_In_CustomerReferrals ?? "", ex, additinalproperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CustomerReferrals };
                _logger.Error(CommonConstants.ErrorOccurred_In_CustomerReferrals ?? "", ex, additinalproperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        [HttpGet]
        [Route("v1/sponsordetails/{search}")]
        public IActionResult SponsorDetails(string search)
        {
            try
            {
                _logger.Information(LoggerMessages.SponsorDetails_Execution_Started);
                var customer = PermissionAuthrization.fetchCustomerData();
                return Ok(_customerAppService.SponsorDetails(customer.CustomerId, search));
            }
            catch (DomainException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CustomerReferrals };
                _logger.Error(LoggerMessages.ErrorOccurred_In_SponsorDetails, ex, additinalproperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CustomerReferrals };
                _logger.Error(LoggerMessages.ErrorOccurred_In_SponsorDetails, ex, additinalproperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }



        [HttpGet]
        [Route("v1/admin/sponsordetails/{search}")]
        public IActionResult AdminSponsorDetails(string search)
        {
            try
            {
                _logger.Information(LoggerMessages.SponsorDetails_Execution_Started);
                return Ok(_customerAppService.SponsorDetails(null, search));
            }
            catch (DomainException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CustomerReferrals };
                _logger.Error(LoggerMessages.ErrorOccurred_In_SponsorDetails, ex, additinalproperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CustomerReferrals };
                _logger.Error(LoggerMessages.ErrorOccurred_In_SponsorDetails, ex, additinalproperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        #endregion Mlm

        #region Web3Calls
        [AllowAnonymous]
        [HttpGet("v1/web3/registration")]
        public async Task<IActionResult> customerCreation(string address)
        {
            _logger.Verbose(SecurityLoggers.GetAuthorizationToken_Execution_Started);
            var newtoken = JwtToken.ReadArcanaJWTToken();
            return Ok(await _customerAppService.customerCreation(newtoken.Email, address));
        }
        [AllowAnonymous]
        [HttpGet("v1/web3/token")]
        public async Task<IActionResult> GenerateJwtToken()
        {
            return Ok(await _customerAppService.GenerateJwtToken());
        }

        #endregion Web3Calls


        #region Activity
        [AllowAnonymous]
        [HttpPost("activity/registration")]
        public async Task<string> ActivityRegistration(ActivitiesDtos activitiesDto)
        {
            return await _customerAppService.ActivityRegistration(activitiesDto);
        }
        #endregion

        #region mfa calls

        [AllowAnonymous]
        [HttpPost]
        [Route("v1/Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            _logger.Verbose(CommonLoggers.Register_Method_Request_Came_In_Controller, request);
            _logger.Information(CommonLoggers.Register_Method_Request_Came_In_Controller, request);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.Validate_Register_Method_Request_Came_In_Controller, request);
                return BadRequest(ModelState);
            }
            var result = await _customerAppService.RegisterAsync(request);
            return Ok(new { userId = result.UserId });
        }
        
        [HttpPost]
        [Route("v1/Token")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            _logger.Verbose(CommonLoggers.Token, model);
            _logger.Information(CommonLoggers.Token, model);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var token = await _customerAppService.LoginAsync(model);
            return Ok(token);
        }

        [HttpPost]
        [Route("v1/mfa/associate")]
        [AllowAnonymous]
        public async Task<IActionResult> Mfaassociate([FromBody] Mfaassociate mfaassociate)
        {
            _logger.Verbose(CommonLoggers.mfaassociate, mfaassociate);
            _logger.Information(CommonLoggers.mfaassociate, mfaassociate);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var token = await _customerAppService.TokenassocMfa(mfaassociate);
            return Ok(token);
        }

        [HttpPost]
        [Route("v1/mfa/Token")]
        [AllowAnonymous]
        public async Task<IActionResult> MfaVerfiyToken([FromBody] MfaToken mfaToken)
        {
            _logger.Verbose(CommonLoggers.mfaToken, mfaToken);
            _logger.Information(CommonLoggers.mfaToken, mfaToken);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var token = await _customerAppService.TokenMfa(mfaToken);
            return Ok(token);
        }

        [HttpPost]
        [Route("v1/Forgotpassword")]
        [AllowAnonymous]
        public IActionResult Forgotpassword(ForgotPassword forgotPassword)
        {
            _logger.Verbose(CommonLoggers.ForgotPassword, forgotPassword);
            _logger.Information(CommonLoggers.ForgotPassword, forgotPassword);
            _customerAppService.Forgotpassword(forgotPassword);
            return Ok();
        }
        #endregion fma calls

        #region Login
        [HttpPost]
        [Route("Token")]
        [AllowAnonymous]
        public async Task<IActionResult> AthoLogin([FromBody] LoginViewModel model)
        {
            _logger.Verbose(CommonLoggers.Token, model);
            _logger.Information(CommonLoggers.Token, model);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var token = await _customerAppService.LoginAsync(model);
            return Ok(token);
        }
        #endregion

        #region referralRegister
        [AllowAnonymous]
        [HttpPost]
        [Route("v2/Registration")]
        public async Task<IActionResult> Registration(RegisterRequest request)
        {
            _logger.Verbose(CommonLoggers.Register_Method_Request_Came_In_Controller, request);
            _logger.Information(CommonLoggers.Register_Method_Request_Came_In_Controller, request);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.Validate_Register_Method_Request_Came_In_Controller, request);
                return BadRequest(ModelState);
            }
            var result = await _customerAppService.RegistrationAsyncnew(request);
            return Ok(new { userId = result.UserId });
        }

        [HttpGet]
        [Route("v1/RefferalLink")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Customer")]
        public async Task<IActionResult> RefferalLink()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _customerAppService.RefferalLink(customerId);
            return Ok(result);
        }

        [HttpGet]
        [Route("v1/Generateshortlink")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Customer")]
        public async Task<IActionResult> Generateshortlink()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _customerAppService.Generateshortlink(customerId);
            return Ok(result);
        }

        [HttpGet]
        [Route("v1/Admin/Generateshortlink/{customerId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminGenerateshortlink(Guid customerId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _customerAppService.Generateshortlink(customerId);
            return Ok(result);
        }
        #endregion
    }
}