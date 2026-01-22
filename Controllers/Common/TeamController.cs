using Core.API.Modules.Kyc.ViewModel;
using Core.API.Modules.Team.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Team.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Team.Infra;
using NeoBankContainers.Services.Core.API.Modules.Team.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using System.Collections;
using Yellowblock.Utils;
using static NeoBankContainers.Services.Core.API.Controllers.Common.TeamController;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.Common
{
    [Route("api")]
    [ApiController]
    //[Authorize]
    public class TeamController : ControllerBase
    {
        private readonly ITeamApplicationService _teamApplicationService;
        private readonly ILogger _logger;
        public TeamController(ITeamApplicationService teamAppService, ILogger logger)
        {
            _teamApplicationService = teamAppService;
            _logger = logger;
        }

        #region Used

        #region Team

        [HttpPost("v1/teams/invite")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> InviteToTeam(Invite inviteVM)
        {
            _logger.Verbose(TeamLoggers.InviteToTeamExecutionStartedInController, inviteVM);
            _logger.Debug(TeamLoggers.ValidatingInviteToTeam, inviteVM);
            if (!ModelState.IsValid)
            {
                _logger.Warning(TeamLoggers.InviteToTeamValidationFailed, ModelState);
                return BadRequest(ModelState);
            }
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Information(TeamLoggers.InviteToTeamExecutionStarted);
            return Ok(await _teamApplicationService.InviteToTeam(inviteVM, customerId,false));
        }

        [HttpGet("v1/teams/members")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> Teams([DataSourceRequest] DataSourceRequest request, string status, string search)
        {
            _logger.Verbose(TeamLoggers.TeamsExecutionStartedInController, status, search);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _teamApplicationService.Teams(customerId, status, search);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpPut("v1/teams/members/{id}/enable")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> Enable(Guid id)
        {
            _logger.Verbose(TeamLoggers.TeamEnableExecutionStartedInController, id);
            _logger.Debug(TeamLoggers.ValidatingTeamEnable, id);
            if (!ModelState.IsValid)
            {
                _logger.Warning(TeamLoggers.TeamEnableValidationFailed, ModelState);
                return BadRequest(ModelState);
            }
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Information(TeamLoggers.TeamEnableExecutionStarted);
            return Ok(await _teamApplicationService.UpdateMemberStatus(id, customerId, "active"));
        }

        [HttpPut("v1/teams/members/{id}/disable")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> Disable(Guid id)
        {
            _logger.Verbose(TeamLoggers.TeamDisableExecutionStartedInController, id);
            _logger.Debug(TeamLoggers.ValidatingTeamDisable, id);
            if (!ModelState.IsValid)
            {
                _logger.Warning(TeamLoggers.TeamDisableValidationFailed, ModelState);
                return BadRequest(ModelState);
            }
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Information(TeamLoggers.TeamDisableExecutionStarted);
            return Ok(await _teamApplicationService.UpdateMemberStatus(id, customerId, "inactive"));
        }

        [HttpGet("v1/teams/members/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> TeamsDetails(Guid id)
        {
            _logger.Verbose(TeamLoggers.TeamDetailsExecutionStartedInController, id);
            return Ok(await _teamApplicationService.ReferralDetails(id));
        }

        [HttpGet("v1/teams/members/{id}/cards")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> Cards([DataSourceRequest] DataSourceRequest request, Guid id, string search)
        {
            _logger.Verbose(TeamLoggers.CardsExecutionStartedInController, id, search);
            var result = await _teamApplicationService.Cards(id, search);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/teams/members/{id}/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> Transactions([DataSourceRequest] DataSourceRequest request, Guid id, string type, string search, DateTime? fromdate = null, DateTime? todate = null)
        {
            _logger.Verbose(TeamLoggers.TransactionsExecutionStartedInController, id, type, search, fromdate, todate);
            var result = await _teamApplicationService.Transactions(id, type, search, fromdate, todate);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/teams/member/cards/history/{type}/{CardId?}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult CardHistory([DataSourceRequest] DataSourceRequest request, string type, Guid? CardId = null)
        {
            _logger.Verbose(TeamLoggers.CardHistoryExecutionStartedInController, type);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_teamApplicationService.CardHistory(customerId, type, CardId).ToDataSourceResult(request));
        }

        [HttpGet("v1/teams/member/cards/{id}/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult CardTransactions([DataSourceRequest] DataSourceRequest request, Guid id)
        {
            _logger.Verbose(TeamLoggers.CardTransactionsExecutionStartedInController, id);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_teamApplicationService.CardTransactions(customerId, id).ToDataSourceResult(request));
        }

        [HttpGet("v1/teams/member/{id}/transactions")] // need to correct it
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> TransactionDetails(Guid id)
        {
            _logger.Verbose(TeamLoggers.TransactionDetailsExecutionStartedInController, id);
            return Ok(await _teamApplicationService.TransactionDetails(id));
        }

        [HttpGet("v1/teams/kpi")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetTeamsKpi()
        {
            _logger.Verbose(TeamLoggers.GetTeamsKpiExecutionStartedInController);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _teamApplicationService.GetTeamsKpis(customerId));
        }

        [HttpGet("v1/students/registration")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        public StudentResponse StudentsRegistration()
        {
            return new StudentResponse
            {
                FirstName = "John",
                LastName = "Doe",
                Gender = "Male",
                PhoneNumber = 9192936546,
                Country = "India"
            };
        }

        [HttpGet("v1/members/id/cards/kpi")] // members/id/cards/kpi
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CardKpi(Guid id)
        {
            _logger.Verbose(TeamLoggers.CardKpiExecutionStartedInController, id);
            return Ok(await _teamApplicationService.CardKpis(id));
        }

        [HttpGet("v1/admin/customers/{customerId}/teams")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminTeams([DataSourceRequest] DataSourceRequest request, Guid customerId, string status, string search)
        {
            _logger.Verbose(TeamLoggers.AdminTeamsExecutionStartedInController, customerId, status, search);
            var result = await _teamApplicationService.Teams(customerId, status, search);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/customers/teams/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminTeamDetails(Guid id)
        {
            _logger.Verbose(TeamLoggers.AdminTeamDetailsExecutionStartedInController, id);
            return Ok(await _teamApplicationService.ReferralDetails(id));
        }

        [HttpGet("v1/admin/customers/teams/{id}/cards")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminCards([DataSourceRequest] DataSourceRequest request, Guid id, string search)
        {
            _logger.Verbose(TeamLoggers.AdminCardsExecutionStartedInController, id, search);
            var result = await _teamApplicationService.Cards(id, search);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/customers/teams/{id}/transactions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminMemberTransactions([DataSourceRequest] DataSourceRequest request, Guid id, string type, string search, DateTime? fromdate = null, DateTime? todate = null)
        {
            _logger.Verbose(TeamLoggers.AdminMemberTransactionsExecutionStartedInController, id, type, search, fromdate, todate);
            var result = await _teamApplicationService.Transactions(id, type, search, fromdate, todate);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/teams/member/cards/{id}/transactions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult AdminCardsTransactions([DataSourceRequest] DataSourceRequest request, Guid id)
        {
            _logger.Verbose(TeamLoggers.AdminCardsTransactionsExecutionStartedInController, id);
            //var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_teamApplicationService.CardTransactions(Guid.Empty, id).ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/teams/member/cards/history/{type}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult AdminTeamGetCardHistory([DataSourceRequest] DataSourceRequest request, string type)
        {
            _logger.Verbose(TeamLoggers.AdminTeamGetCardHistoryExecutionStartedInController, type);
            //var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_teamApplicationService.CardHistory(Guid.Empty, type).ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/customers/{id}/teams/cards/kpi")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminCardKpi(Guid id)
        {
            _logger.Verbose(TeamLoggers.AdminCardKpiExecutionStartedInController, id);
            return Ok(await _teamApplicationService.CardKpis(id));
        }

        [HttpGet("v1/cards/employees")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> Employees(string search)
        {
            _logger.Verbose(TeamLoggers.EmployeesExecutionStartedInController, search);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _teamApplicationService.Employees(customerId, search));
        }
        [HttpPut("v1/teams/kyc/{id}")]
        [Authorize(Roles = "Business")]
        public async Task<IActionResult> UpdateKYCState(KycStateUpdate kYCState, Guid id)
        {
            _logger.Verbose(TeamLoggers.EmployeeUpdateKYCStateExecutionStarted, kYCState);
            _logger.Debug(TeamLoggers.EmployeeUpdateKYCStateExecutionStarted, kYCState);
            if (!ModelState.IsValid)
            {
                _logger.Warning(TeamLoggers.ErrorOccurredInEmployeeUpdateKYCState, ModelState);
                return BadRequest(ModelState);
            }
            var result = await _teamApplicationService.KycState(kYCState, id);
            return Ok(result);
        }


        [HttpGet("v1/teams/kycTest")]
        public async Task<IActionResult> kycTest(KycStateUpdate kYCState, Guid id)
        {

            return Ok();
        }

        #endregion Team

        #region Referrals

        [HttpGet("v1/referrals")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult Referrals([DataSourceRequest] DataSourceRequest request, string? status, string? search, DateTime? startDate = null, DateTime? endDate = null)
        {
            _logger.Verbose(TeamLoggers.ReferralsKendoExecutionStarted, status, search, startDate, endDate);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_teamApplicationService.Referrals(customerId, status, search, startDate, endDate).ToDataSourceResult(request));
        }


        [HttpGet("v1/referrals/kpi")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ReferralsKpi()
        {
            _logger.Verbose(TeamLoggers.ReferralsKpi);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _teamApplicationService.ReferralsKpi(customerId));
        }

        [HttpGet("v1/referrals/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ReferralDetails(Guid id)
        {
            _logger.Verbose(TeamLoggers.GetReferralsExecutionStartedInController, id);
            return Ok(await _teamApplicationService.ReferralDetails(id));
        }

        [HttpGet("v1/referrals/{id}/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ReferralTransactions(Guid id, [DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(TeamLoggers.ReferrerTransactionsStarted);
            var result = await _teamApplicationService.ReferralTransactions(id);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/referral/customer/{id}/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ReferralsTransactions(Guid id, [DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(TeamLoggers.ReferrerTransactionsStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _teamApplicationService.ReferralsTransactions(id, customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/referrers/{id}/kpi")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> ReferrerKpis(Guid id)
        {
            _logger.Verbose(TeamLoggers.ReferrerKpisExecutionStarted, id);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _teamApplicationService.ReferrerKpis(id, customerId));
        }

        [HttpGet("v1/admin/custoemrs/{id}/referrals/kpi")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Profile(Guid id)
        {
            _logger.Verbose(TeamLoggers.ProfileViewExecutionStartedInController, id);
            return Ok(await _teamApplicationService.ProfileView(id));
        }

        [HttpPut("v1/admin/customers/{id}/referrals")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerReferral(CustomerReferral customerReferral, Guid id)
        {
            _logger.Verbose(TeamLoggers.CustomerReferralUpdate_Execution_Started, customerReferral, id);
            _logger.Debug(TeamLoggers.ValidateCustomerReferralUpdate, customerReferral, id);
            if (!ModelState.IsValid)
            {
                _logger.Warning(TeamLoggers.CustomerReferralUpdateValidationFailed, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(TeamLoggers.CustomerReferralUpdateExecutionStartedInController);
            return Ok(await _teamApplicationService.CustomerReferral(customerReferral, id));
        }

        [HttpPut("v1/admin/customers/{id}/referralCommissions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Referralcommissions(CustomerReferralCommissions referralCommissions, Guid id)
        {
            _logger.Verbose(TeamLoggers.Referralcommissions_Execution_Started, referralCommissions, id);
            _logger.Debug(TeamLoggers.ValidateReferralcommissions, referralCommissions, id);
            if (!ModelState.IsValid)
            {
                _logger.Warning(TeamLoggers.ReferralcommissionsValidationFailed, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(TeamLoggers.ReferralcommissionsExecutionStartedInController);
            return Ok(await _teamApplicationService.Referralcommissions(referralCommissions, id));
        }

        [HttpGet("v1/admin/customers/{id}/referrals")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Referrals([DataSourceRequest] DataSourceRequest request, Guid? id/*, Guid? referralId = null*/)
        {
            _logger.Verbose(TeamLoggers.CustomerReferralExecutionStarted, id);
            var result = await _teamApplicationService.Referrals(id/*, referralId*/);
            return Ok(result.ToDataSourceResult(request));
        }

        #endregion Referrals

        #endregion Used

        #region Agent Calls

        [HttpPost("v1/agent/students/invite")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> InviteAgent(Invite inviteVM)
        {
            _logger.Verbose(TeamLoggers.InviteToTeamExecutionStartedInController, inviteVM);
            _logger.Debug(TeamLoggers.ValidatingInviteToTeam, inviteVM);
            if (!ModelState.IsValid)
            {
                _logger.Warning(TeamLoggers.InviteToTeamValidationFailed, ModelState);
                return BadRequest(ModelState);
            }
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Information(TeamLoggers.InviteToTeamExecutionStarted);
            return Ok(await _teamApplicationService.InviteToTeam(inviteVM, customerId,true));
        }

        [HttpGet("v1/agent/students")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> Agents([DataSourceRequest] DataSourceRequest request, string search)
        {
            _logger.Verbose(TeamLoggers.TeamsExecutionStartedInController, search);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _teamApplicationService.Teams(customerId, TeamConstants.all, search);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/agent/students/{id}/profile")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> GetAgentProfile(Guid id)
        {
            _logger.Information(TeamLoggers.AgentProfileStarted);
            return Ok(await _teamApplicationService.GetStudentProfile(id));
        }

        [HttpGet("v1/agent/kpi")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> GetStudentKpis()
        {
            _logger.Information(TeamLoggers.GetAgentKpiExecutionStartedInController);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _teamApplicationService.GetAgentKpis(customerId));
        }

        [HttpPost("v1/student/paymentintent")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CreatePaymentIntent([FromBody] CreatePaymentIntentRequest request)
        {
            _logger.Information(TeamLoggers.CreateStudentPaymentIntentExecutionStartedInController, request);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _teamApplicationService.CreatePaymentIntent(request, customerId);
            return Ok(result);
        }

        [HttpPut("v1/agent/paymentstatechange")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> PaymentStateChange([FromBody] StudentPaymentStateChange request)
        {
            _logger.Information(TeamLoggers.StudentPaymentStateChangeExecutionStartedInController, request);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _teamApplicationService.PaymentStateChange(request);
            return Ok(result);
        }

        [HttpPut("v1/admin/agent/paymentstatechange")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> PaymentAdminStateChange([FromBody] StudentPaymentStateChange request)
        {
            _logger.Information(TeamLoggers.StudentPaymentStateChangeExecutionStartedInController, request);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _teamApplicationService.PaymentStateChange(request);
            return Ok(result);
        }
        #endregion Agent Calls
    }
}