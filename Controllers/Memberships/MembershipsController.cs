using Core.API.Modules.Memberships.AppilicationService;
using Core.API.Modules.Memberships.Infra;
using Core.API.Modules.Memberships.ViewModel;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using ILogger = Serilog.ILogger;
using Core.API.Modules.Memberships.Context;
using Core.API.Modules.Memberships.Entities;

namespace Core.API.Controllers.Memberships
{
    [Route("api")]
    [ApiController]
    public class MembershipsController : ControllerBase
    {
        private readonly IMembershipsApplicationService _membershipsApplicationService;
        private readonly ILogger _logger;
        private readonly MembershipsContext _memberContext;

        public MembershipsController(IMembershipsApplicationService membershipsApplicationService, ILogger logger, MembershipsContext memberContext)
        {
            _membershipsApplicationService = membershipsApplicationService;
            _logger = logger;
            _memberContext = memberContext;
        }

        #region Ravi

        [HttpGet("v1/memberships")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetMembershipK([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Information(MembershipLoggers.MembershipKMethodExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _membershipsApplicationService.MembershipK(customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        // next api/v1/Common/AccountTypeLookup

        [HttpPost("v1/membership")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<string> SaveMembership(Membership memberShip)
        {
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return await _membershipsApplicationService.SaveMembership(memberShip, customerId);
        }

        [HttpGet("v1/membership/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetMembership(Guid id)
        {
            _logger.Information(MembershipLoggers.GetMembershipMethodExecutionStarted);
            return Ok(await _membershipsApplicationService.GetMembership(id));
        }

        [HttpPut("v1/membership")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<string> UpdateMembership(Membership updateMembership)
        {
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return await _membershipsApplicationService.UpdateMembership(updateMembership, customerId);
        }

        [HttpPut("v1/membership/{id}/state/enable")] //enable and disable 2 calls split
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<string> EnableMembershipStatus(/*MembershipStatus membershipActiveinactiveVM, */Guid id)
        {
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started);
            return await _membershipsApplicationService.MemberShipActiveInactive(RecordStatus.Active, id);
        }

        [HttpPut("v1/membership/{id}/state/disable")] //enable and disable 2 calls split
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<string> DisableMembershipStatus(/*MembershipStatus membershipActiveinactiveVM,*/ Guid id)
        {
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started);
            return await _membershipsApplicationService.MemberShipActiveInactive(RecordStatus.Inactive, id);
        }

        [HttpPut("v1/memberships/{id}/default")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<string> SetDefault(Guid id)
        {
            _logger.Information(MembershipLoggers.SetAsDefault_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return await _membershipsApplicationService.SaveSetAsDefault(id, customerId);
        }

        [HttpGet("v1/membership/fee/{id}/{appName}")] // discussion
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> FeeDetails(Guid id, string appName)//discuss appname ui passsing or not
        {
            _logger.Information(MembershipLoggers.CommissionsMethodExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _membershipsApplicationService.FeeDetails(id, customerId, appName);
            return Ok(result);
        }
        [HttpPost("v1/membership/fees")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<string> membership(AdminMembership saveVaults, string? appName)
        {
            try
            {
                _logger.Information(MembershipLoggers.Save_Vaults_Exection_Started);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return await _membershipsApplicationService.SaveVaults(saveVaults, appName, customerId);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.SaveVaults };
                _logger.Error(MembershipLoggers.ErrorOccurredInCommissions, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.SaveVaults };
                _logger.Error(MembershipLoggers.ErrorOccurredInCommissions, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        #endregion Ravi

        #region Fee

        [HttpGet("v1/fees")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFees()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Information(MembershipLoggers.FeeMethodExecutionStarted);
            var result = await _membershipsApplicationService.GetFees(customerId);
            return Ok(result);
        }

        [HttpGet("v1/upgrade/fees/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFees(Guid id)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Information(MembershipLoggers.FeeMethodExecutionStarted);
            var result = await _membershipsApplicationService.GetFees(customerId, id);
            return Ok(result);
        }

        [HttpGet("v1/charges")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFeesDeatils(string module)
        {
            _logger.Information(MembershipLoggers.FeeDetailsMethodExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _membershipsApplicationService.GetFeeDetails(customerId, module);
            return Ok(result);
        }

        [HttpGet("v1/upgrade/fees/{id}/details")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFeesDeatils(Guid id, string module)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Information(MembershipLoggers.FeeDetailsMethodExecutionStarted);
            var result = await _membershipsApplicationService.GetFeeDetails(customerId, module, id);
            return Ok(result);
        }

        [HttpGet("v1/memberships/upgrade")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFeeCommissions()
        {
            _logger.Information(MembershipLoggers.FeeMethodExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _membershipsApplicationService.Memberships(customerId);
            return Ok(result);
        }

        [HttpGet("v1/memberships/upgrade/vaults")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetMerchants()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _membershipsApplicationService.GetVaults(customerId);
            return Ok(result);
        }

        [HttpPost("v1/memberships/upgrade/fee")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> MembershipConfirm(Upgrade upgradeMembership) //UpgradeMembership
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _membershipsApplicationService.Confirm(upgradeMembership, customerId);
            return Ok(result);
        }

        [HttpPost("v1/memberships/upgrade/payment")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> UpgradeMembership(Upgrade upgradeMembership)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _membershipsApplicationService.UpgradeMembership(upgradeMembership, customerId);
            return Ok(result);
        }

        [HttpGet("v1/exchangeRate")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public decimal ExchangeRate(string fromAsset, string toAsset, decimal amount)
        {
            return _membershipsApplicationService.ExchangeRate(fromAsset, toAsset, amount);
        }

        #endregion Fee

        #region Admin

        [HttpGet("v1/admin/memberships")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Memberships([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Information(MembershipLoggers.MembershipKMethodExecutionStarted);
            var result = await _membershipsApplicationService.AdminMemberships();
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet]
        [Route("v1/admin/memberships/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetAdminMembership(Guid id)
        {
            _logger.Information(MembershipLoggers.GetMembershipMethodExecutionStarted);
            return Ok(await _membershipsApplicationService.GetAdminMembership(id));
        }

        [HttpPut("v1/admin/memberships/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<string> MembershipUpdate(Membership membershipDetail, Guid id)
        {
            var permissionData = PermissionAuthrization.fetchCustomerData();
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started);
            return await _membershipsApplicationService.MembershipUpdate(membershipDetail, id,permissionData.CustomerId);
        }

        [HttpPut("v1/admin/memberships/{id}/enable")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<string> EnableCommissions(Guid id)
        {
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started);
            return await _membershipsApplicationService.CommissionsActiveInactive(RecordStatus.Active, id);
        }

        [HttpPut("v1/admin/memberships/{id}/disable")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<string> DisableCommissions(Guid id)
        {
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started);
            return await _membershipsApplicationService.CommissionsActiveInactive(RecordStatus.Inactive, id);
        }

        [HttpPut("v1/admin/memberships/{id}/default")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<string> CommisionsSetDefault(Guid id)
        {
            _logger.Information(MembershipLoggers.SetAsDefault_Execution_Started);
            return await _membershipsApplicationService.SetAsDefault(id);
        }

        [HttpGet("v1/admin/memberships/{id}/fees")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CommissionsDetails(Guid id, string appName)
        {
            _logger.Information(MembershipLoggers.CommissionsMethodExecutionStarted);
            var result = await _membershipsApplicationService.CommissionsDetails(id, appName,null);
            return Ok(result);
        }

        [HttpGet("v1/admin/memberships/{id}/customer/{customerId}/fees")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerCommissionsDetails(Guid id, string appName,Guid? customerId)
        {
            _logger.Information(MembershipLoggers.CommissionsMethodExecutionStarted);
            var result = await _membershipsApplicationService.CommissionsDetails(id, appName,customerId);
            return Ok(result);
        }

        [HttpGet("v1/admin/customer/{id}/commissions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetAdminFees(Guid id)
        {
            _logger.Information(MembershipLoggers.FeeMethodExecutionStarted);
            var result = await _membershipsApplicationService.GetFees(id);
            return Ok(result);
        }

        [HttpGet("v1/admin/customer/{id}/commissions/charges")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetAdminFeesDeatils(string module, Guid id)
        {
            _logger.Information(MembershipLoggers.FeeDetailsMethodExecutionStarted);
            var result = await _membershipsApplicationService.GetFeeDetails(id, module);
            return Ok(result);
        }



        //[HttpGet("v1/admin/customer/{id}/commissions/charges")]
        //[Authorize(Roles = "Admin,Finance,Support,Compliance")]
        //public async Task<IActionResult> GetAdminFeesDeatils(string module, Guid id)
        //{
        //    _logger.Information(MembershipLoggers.FeeDetailsMethodExecutionStarted);
        //    var result = await _membershipsApplicationService.GetFeeDetails(id, module);
        //    return Ok(result);
        //}



        [HttpPost("v1/admin/membership/fees")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<string> SaveVaults(AdminMembership saveVaults, string appName)
        {
            _logger.Information(MembershipLoggers.Save_Vaults_Exection_Started);
            return await _membershipsApplicationService.SaveVaults(saveVaults, appName,null);
        }



        [HttpPost("v1/admin/customers/{customerId}/membership/fees")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<string> SaveCustomerVaults(AdminMembership saveVaults, string appName,Guid? customerId)
        {
            _logger.Information(MembershipLoggers.Save_Vaults_Exection_Started);
            return await _membershipsApplicationService.SaveVaults(saveVaults, appName, customerId);
        }

        #endregion Admin
    }
}