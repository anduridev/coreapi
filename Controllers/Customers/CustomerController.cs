using Core.API.Modules.Customer.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Infra;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using Yellowblock.OtherParties;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.Customers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerApplicationService _customerApplicationService;
        private readonly ILogger _logger;

        public CustomerController(ICustomerApplicationService customerApplicationService, ILogger logger)
        {
            _customerApplicationService = customerApplicationService;
            _logger = logger;
        }

        #region Used

        #region Profile

        [HttpGet("v1/customers/profile/personal")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        public async Task<ActionResult> GetPersonalProfile()
        {
            _logger.Information(CommonConstants.MemberDetailsByUserId_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var data = await _customerApplicationService.GetPersonalProfile(customerId);
            return Ok(data);
        }

        [HttpGet("v1/customers/profile/business")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        public async Task<ActionResult> GetBusinessProfile()
        {
            _logger.Information(CommonConstants.MemberDetailsByUserId_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var data = await _customerApplicationService.GetBusinessProfile(customerId);
            return Ok(data);
        }
        [HttpPost("v1/verifications/email/resend")]  //VerifyEmail changed ResendVerificationMail
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,customer")]
        public IActionResult VerifyEmail()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_customerApplicationService.VerifyEmail(customerId));
        }

        #endregion Profile

        #region Admin

        [HttpGet("v1/admin/customers/lookup")]  //customers lookup in search
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetWalletUserName(string name)
        {
            _logger.Information(LoggerMessages.GetuserNameExecutionStarted, name);
            return Ok(await _customerApplicationService.GetuserName(false, name, "All"));
        }
        [HttpGet("v1/admin/customers/lookup/approved")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetApprovedCustomers(string name)
        {
            _logger.Information(LoggerMessages.GetuserNameExecutionStarted, name);
            return Ok(await _customerApplicationService.GetuserName(false, name, "Approved"));
        }

        [HttpGet("v1/admin/customers/{id}/profile")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetCustomerProfile(Guid id)
        {
            _logger.Information(LoggerMessages.CustomerProfileStarted);
            return Ok(await _customerApplicationService.GetCustomerProfile(id));
        }

        [HttpPut("v1/admin/customers/profile")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateCustomerProfile(PersonalProfile customerVM)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.CustomerProfileStarted, customerVM);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _customerApplicationService.UpdateCustomerProfile(customerVM, customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        #endregion Admin

        #region Used

        [HttpPut("customers/referral")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CustomerReferralUpdate(CustomerReferralUpdate customerReferral)
        {
            _logger.Information(WalletConstant.CustomerReferralUpdate_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerApplicationService.CustomerReferralUpdate(customerReferral, customerId));
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("customers/pending/{CustomerId}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CustomersPending(string CustomerId)
        {
            _logger.Information(WalletConstant.Customerstatusloggingtime);

            return Ok(await _customerApplicationService.CustomersPending(CustomerId));
        }

        [HttpGet("Customer/StateChange/Notes")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CustomerStateChange()
        {
            _logger.Information(WalletConstant.CustomerReferralUpdate_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerApplicationService.CustomerStateChange(customerId));
        }

        [HttpGet("customers/affiliate")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetAffiliateCustomers([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Information(WalletConstant.GetAffiliateCustomers_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _customerApplicationService.GetAffiliateCustomers(customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpPut("theme")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        public async Task<IActionResult> UpdateTheme(UpdateTheme updateTheme)
        {
            var result = await _customerApplicationService.UpdateTheme(updateTheme);
            return Ok(result);
        }
        [HttpPut("admin/theme")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminUpdateTheme(UpdateTheme updateTheme)
        {
            var result = await _customerApplicationService.UpdateTheme(updateTheme);
            return Ok(result);
        }
        [HttpPut("business/logo")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> UpdateBusinessLogo(UpdateLogoVM updateLogo)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _customerApplicationService.UpdateLogo(updateLogo, customerId);
            return Ok(result);
        }

        [HttpPut("account/state")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CloseAccount()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _customerApplicationService.UpdateAccountState(customerId);
            return Ok(result);
        }

        [HttpPut("kyc/status")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> UpdateKYCState(KycStateVM kYCState)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _customerApplicationService.UpdateKYCState(kYCState, customerId);
            return Ok(result);
        }

        [HttpGet("customers/dashBoard")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult CustomerHomeScreens()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_customerApplicationService.CustomerHomeScreens(customerId));
        }

        [HttpPut("customers/delete")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> DeleteCustomer(Guid customerId)
        {
            return Ok(await _customerApplicationService.DeleteCustomer(customerId));
        }

        [HttpGet("customers/approved")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult GetApprovedCustomers([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Information(LoggerMessages.GetCustomerskycExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_customerApplicationService.GetApprovedCustomers(customerId).ToDataSourceResult(request));
        }

        [HttpGet("customers/refferals/{reference}")] // Using
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ManageAccountRefferals([DataSourceRequest] DataSourceRequest request, string reference)
        {
            _logger.Information(LoggerMessages.ManageAccountRefferalsMethodExecutionStarted);
            var result = await _customerApplicationService.ManageAccountRefferals(reference);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("addaddressinstream/{address}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> addaddressinstream(string address)
        {
            _logger.Information(WalletConstant.GetAuthorizationToken_Execution_Started);
            return Ok(await _customerApplicationService.addaddressinstream(address));
        }

        [HttpPut("CustomerCurrency/{Currency}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CustomerCurrencyUpdate(string Currency)
        {
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _customerApplicationService.CustomerCurrencyUpdate(customerId, Currency));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpGet("customers/personalinfo")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> PersonalInfo()
        {
            _logger.Information(WalletConstant.GetAuthorizationToken_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerApplicationService.PersonalInfo(customerId));
        }

        #endregion Used

        #region Credits

        [HttpPut("SaveCredits")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> SaveCredits(SaveCreditsVM saveCreditsVM)
        {
            _logger.Error(WalletConstant.SaveCreditExecutionStarted, saveCreditsVM);
            return Ok(await _customerApplicationService.SaveCredits(saveCreditsVM));
        }
        #region CustomerReferral
        [HttpGet("CustomerReferral/{referralCode}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CustomerReferral(string referralCode)
        {
            _logger.Information(WalletConstant.GetReferralCode_Execution_Started);
            return Ok(await _customerApplicationService.CustomerReferral(referralCode));
        }

        [HttpGet("v1/admin/customerReferral/{referralCode}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminCustomerReferral(string referralCode)
        {
            _logger.Information(WalletConstant.GetReferralCode_Execution_Started);
            return Ok(await _customerApplicationService.CustomerReferral(referralCode));
        }
        #endregion
        [HttpPut("Customers/{ReferralCode}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CustomerUpdate(string referralCode)
        {
            _logger.Information(WalletConstant.CustomerReferralUpdate_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerApplicationService.CustomerUpdate(customerId, referralCode));
        }

        [HttpGet("customers/reference")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> MyReferralCode()
        {
            _logger.Information(WalletConstant.CustomerReferralUpdate_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerApplicationService.MyReferralCode(customerId));
        }

        [HttpGet("customers/referrals/{customerId}/{ReferralId?}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> Referrals([DataSourceRequest] DataSourceRequest request, Guid customerId, Guid? referralId = null)
        {
            _logger.Information(WalletConstant.CustomerReferralUpdate_Execution_Started);

            var result = await _customerApplicationService.Referrals(customerId, referralId);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpPut("Customer/Credit")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> SaveCustomerCredit(CustomerCredits customerCredits)
        {
            _logger.Information(WalletConstant.SaveCustomerCreditExecutionStarted, customerCredits);
            return Ok(await _customerApplicationService.SaveCustomerCredit(customerCredits));
        }

        [HttpGet("Customer/Credit")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetCustomerCredit()
        {
            _logger.Error(WalletConstant.GetCustomerCreditExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerApplicationService.GetCustomerCredit(customerId));
        }

        [HttpGet("CustomerLogs/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> GetCustomerCreditLogs(Guid id)
        {
            _logger.Information(WalletConstant.GetCustomerCreditLogsExecutionStarted, id);
            return Ok(await _customerApplicationService.GetCustomerCreditLogs(id));
        }

        #endregion Credits

        #region Customers Admin

        [HttpGet("v1/admin/customers/users/lookup")] // need to write in common controller
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminUser(string? name)
        {
            _logger.Information(LoggerMessages.GetuserNameExecutionStarted);
            return Ok(await _customerApplicationService.GetuserName(true, name,"All"));
        }


        [HttpGet("v1/admin/customers")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetCustomerskyc([DataSourceRequest] DataSourceRequest request, Guid? id, string? state, DateTime? fromDate = null, DateTime? toDate = null)
        {
            _logger.Information(LoggerMessages.GetCustomerskycExecutionStarted);
            var result = await (await _customerApplicationService.GetCustomerskyc(id, state ?? "all", fromDate, toDate)).ToDataSourceResultAsync(request);

            foreach (var item in (IEnumerable<Modules.Customer.ViewModels.Customer>)result.Data)
            {
                if (!string.IsNullOrEmpty(item.Email))
                    item.Email = AesEncryptDecrypt.EncryptString(item.Email);

                if (!string.IsNullOrEmpty(item.PhoneNumber))
                    item.PhoneNumber = AesEncryptDecrypt.EncryptString(item.PhoneNumber);
            }

            return Ok(result);
        }

        [HttpGet("v1/admin/customers/{id}/verification")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetVerificationFields(Guid id)
        {

            return Ok(await _customerApplicationService.GetVerificationFields(id));
        }

        [HttpPut("v1/admin/customers/{id}/verification/phone")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> PhoneVerification(Guid id) // split calls
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.VerificationExecutionStarted);
                return Ok(await _customerApplicationService.Verifications(id, "phone"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/admin/customers/{id}/verification/email")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> EmailVerification(Guid id) // split calls
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.VerificationExecutionStarted);
                return Ok(await _customerApplicationService.Verifications(id, "email"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }


        [HttpPut("v1/admin/customers/{id}/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> StateUpdate(CustomerState customerStatusVm, Guid id)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.StateUpdateExecutionStarted, customerStatusVm);
                return Ok(await _customerApplicationService.StateUpdate(customerStatusVm, id));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }


        [HttpGet("v1/admin/onboarding")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> KycKybList([DataSourceRequest] DataSourceRequest request,string? status,string? type,string country, DateTime? fromDate = null, DateTime? toDate = null)
        {
            _logger.Verbose(LoggerMessages.Kyc_Execution_Started);
            var result = await _customerApplicationService.KycKybList(status, type, country, fromDate, toDate);
            var finalResult = result.ToDataSourceResult(request);
            return Ok(finalResult);
        }
       

        [HttpGet("v1/admin/onboarding/{customerId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerKycKyb(Guid customerId)
        {
            var isBusiness = await _customerApplicationService.CustomerType(customerId);
            if (isBusiness)
            {
                return Ok(await _customerApplicationService.CompanyKybDetails(customerId));
            }
            else
            {
                return Ok(await _customerApplicationService.CustomerKycInfomation(customerId));
            }
        }

        #endregion Customers Admin

        #endregion Used



        #region Mlm and Blaze

        [HttpGet]
        [Route("v1/placements/accounts")]
        public async Task<IActionResult> GetMembership([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                _logger.Information(WalletConstant.GetMembership_Execution_Started);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                var result = await _customerApplicationService.GetMembership(customerId);
                return Ok(result.ToDataSourceResult(request));
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }



        [HttpPost]
        [Route("v1/placements/account")]
        public async Task<IActionResult> SaveMembership(SaveMembershipsVM saveMembershipVM)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            saveMembershipVM.Id = customerId;

            _logger.Information("SaveMembership API called for CustomerId: {CustomerId} with payload: {@Payload}", customerId, saveMembershipVM);

            try
            {
                _logger.Information(LoggerMessages.SaveMembershipExecutionStarted);

                if (!ModelState.IsValid)
                {
                    var errorMessage = string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
                    _logger.Warning("SaveMembership validation failed for CustomerId: {CustomerId} with errors: {Errors}", customerId, errorMessage);
                    return BadRequest(errorMessage);
                }

                var result = await _customerApplicationService.SaveMembership(saveMembershipVM, false, "Create Account");

                _logger.Information("SaveMembership completed successfully for CustomerId: {CustomerId}", customerId);

                return Ok(result);

            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        [HttpGet]
        [Route("v1/membershipLu")] //myaccounts
        public async Task<IActionResult> MebershipLu()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _customerApplicationService.MembershipLu(customerId));
        }

        #region Blaze and Mlm
        [HttpGet]
        [Route("v1/admin/referrals/details")]
        public IActionResult GetAdminReferralMemberDetails(string referralCode, string email)
        {
            try
            {
                return Ok(_customerApplicationService.GetReferralMemberDetails(referralCode, email));
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.AdminReferralMembers };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.AdminReferralMembers };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        [HttpPost]
        [Route("v1/Admin/Create/Membership")]
        public async Task<IActionResult> AdminCreateMembership(SaveMembershipsVM saveMembershipVM)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    return Ok(await _customerApplicationService.SaveMembership(saveMembershipVM, true, null));
                }
                catch (DomainException ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                    _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                    throw new DomainException(ex.Message);
                }
                catch (Exception ex)
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                    _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                    throw new ExchangeSystemException(ex.Message);
                }
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }
        #endregion Blaze and Mlm

        [HttpPost]
        [Route("v1/create/membership")]
        public async Task<IActionResult> CreateMembership(SaveMembershipsVM saveMembershipVM)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _logger.Information(LoggerMessages.CreateMembership);
                    return Ok(await _customerApplicationService.SaveMembership(saveMembershipVM, true, "Create Membership"));
                }
                return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
            }
            catch (DomainException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CreateMembership };
                _logger.Error(LoggerMessages.ErrorOccurred_In_CreateMembership, ex, additinalproperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CreateMembership };
                _logger.Error(LoggerMessages.ErrorOccurred_In_CreateMembership, ex, additinalproperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }
        #endregion Mlm and Blaze

        #region Blades
        [HttpGet("v1/customers/experience/{year}")]
        [ValidateRedisCache(Key = "customer:experience:{year}", TtlSeconds = 1800)]
        public async Task<IActionResult> CustomerExperience(string year)
        {
            var result = await _customerApplicationService.CustomerExperience(year);
            return Ok(result);
        }

        [HttpGet("v1/customers/movement/{year}")]
        [ValidateRedisCache(Key = "customer:movement:{year}", TtlSeconds = 1800)]
        public async Task<IActionResult> CustomerMovement(string year)
        {
            var result = await _customerApplicationService.CustomerMovement(year);
            return Ok(result);
        }
        [HttpGet("v1/customers/years")]
        [ValidateRedisCache(Key = "customer:years", TtlSeconds = 1800)]
        public IActionResult CustomerYearsLu()
        {
            var result = _customerApplicationService.CustomerYearsLu();
            return Ok(result);

        }
        #endregion

        #region ReKyc
        [HttpPut("v1/admin/customers/{id}/rekyc")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> RekycStateUpdate(CustomerState customerStatusVm, Guid id)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.StateUpdateExecutionStarted, customerStatusVm);
                return Ok(await _customerApplicationService.RekycStateUpdate(customerStatusVm, id));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        #endregion

        #region PooledAccountSatus
        [HttpPut("v1/admin/customers/{id}/pooledaccount/enable")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> PooledAccountenable( Guid id)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.StateUpdateExecutionStarted );
                return Ok(await _customerApplicationService.PooledAccountSatus("Enabled", id));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }
        [HttpPut("v1/admin/customers/{id}/pooledaccount/disable")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> PooledAccountdisable( Guid id)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.StateUpdateExecutionStarted);
                return Ok(await _customerApplicationService.PooledAccountSatus("Disabled" ,id));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }
        #endregion





        #region History
        [HttpGet("v1/admin/customers/histroy/{customerId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerHistrory(Guid customerId)
        {

            return Ok(await _customerApplicationService.CustomerHistrory(customerId));
        }
        #endregion
    }
}