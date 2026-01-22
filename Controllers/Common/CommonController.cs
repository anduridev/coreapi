using Core.API.Modules.Common.ViewModel;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Common.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using NeoBankContainers.Services.Core.API.Modules.Team.Infra;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Context;
using System.Data.SqlClient;
using System.Text;
using Yellowblock.OtherParties;
using Yellowblock.OtherParties;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using Address = Core.API.Modules.Common.ViewModel.Address;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.Common
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class CommonController : ControllerBase
    {
        private readonly ICommonApplicationService _commonAppService;
        private readonly ILogger _logger;

        public CommonController(ICommonApplicationService commonAppService, ILogger logger)
        {
            _commonAppService = commonAppService;
            _logger = logger;
        }

        public const string Feature_Vaults = "Vaults";
        public const string Feature_AuditLogs = "AuditLogs";
        public const string Feature_Notices = "Notices";
        public const string Feature_Customers = "Customers";
        public const string Permission_Affiliate = "Affiliate";
        public const string Feature_Reports = "Reports";
        public const string Feature_Payees = "Payees";
        public const string Admin_App = "Admin";
        public const string Permission_view = "View";
        public const string Customer_App = "Customer";
        public const string Feature_Import = "Import";

        #region Used Controller

        #region Lookups


        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPut("clearcache")]
        public async Task<IActionResult> Clearcache(string keys)
        {
            var cache = HttpContext.RequestServices.GetRequiredService<IRedisCacheManager>();

            foreach (var rawKey in keys.Split(","))
            {
                await cache.RemoveAsync(rawKey.Trim());
            }

            return Ok("Cleared");
        }


        [HttpGet("v1/transactions/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "transactions:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AllTransactionsLookups()
        {
            _logger.Verbose(CommonLoggers.TransactionsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("TransactionStatus,TransactionScreen,CardTypeLookup");
            return jsonList;
        }


        [HttpGet("v1/payments/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "payments:lookup")]
        public async Task<ActionResult> paymentlookup()
        {
            _logger.Verbose(CommonLoggers.PaymentsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("paymentlookup,fiatCurrency,cryptoCurrency,PayoutFiat,AddressProof,PayOutBusinessTypes,BusinessRegistrationProof,DocumentTypes,Occupation");
            return Ok(jsonList);
        }



        [HttpGet("v2/countries/lookup")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "countries:lookup")]
        public async Task<ActionResult> countrieslookup()
        {
            _logger.Verbose(CommonLoggers.PaymentsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("Country");
            return Ok(jsonList);
        }

        [HttpGet("v2/countryWithStates/lookup")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "countryWithStates:lookup")]
        public async Task<ActionResult> countryWithStateslookup()
        {
            _logger.Verbose(CommonLoggers.PaymentsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("countryWithStates");
            return Ok(jsonList);
        }

        [HttpGet("v2/PhoneCodes/lookup")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "PhoneCodes:lookup")]
        public async Task<ActionResult> PhoneCodeslookup()
        {
            _logger.Verbose(CommonLoggers.PaymentsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("PhoneCodes");
            return Ok(jsonList);
        }

        [HttpGet("v1/cards/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "cards:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AllCardsLookups()
        {
            _logger.Verbose(CommonLoggers.CardsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("CardTypeLookup,BeneficiaryTypes");
            return jsonList;
        }

        [HttpGet("v1/payees/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "payees:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AllPayeesLookups()
        {
            _logger.Verbose(CommonLoggers.PayeesLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("fiatCurrency,networks,cryptoCurrency,documentTypes,paymentTypes,ThirdParty-WalletSource,FirstParty-WalletSource,ProofTypes,BusinessTypes,PayeeAccountTypes,Relationships,RemittancePurposes");
            return jsonList;
        }

        [HttpGet("v1/registration/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,customer")]
        [ValidateRedisCache(Key = "registration:lookup")]
        public async Task<ActionResult> registrationlookup()
        {
            _logger.Verbose(CommonLoggers.RegistrationLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("Gender,AccountTypes");
            return Ok(jsonList);
        }

        [HttpGet("v1/teams/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "teams:lookup")]
        public async Task<ActionResult> teamslookup()
        {
            _logger.Verbose(CommonLoggers.TeamsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("TeamStatus,TeamMemberTransactionLookUp");
            return Ok(jsonList);
        }

        [HttpGet("v1/kyc/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "kyc:lookup")]
        public async Task<ActionResult> kyclookup()
        {
            _logger.Verbose(CommonLoggers.KycLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("KycDocumentTypes,KybDocumentTypes,countryWithTowns,Gender,KybDetailSections");
            return Ok(jsonList);
        }

        [HttpGet("v1/addresses/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "addresses:lookup")]
        public async Task<ActionResult> Addresseslookup()
        {
            _logger.Verbose(CommonLoggers.AddressesLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("countryWithTowns");
            return Ok(jsonList);
        }

        [HttpGet("v1/referrals/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "referrals:lookup")]
        public async Task<ActionResult> referralslookup()
        {
            _logger.Verbose(CommonLoggers.ReferralsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("ReferralStatus,TeamMemberTransactionLookUp,TeamStatuses");
            return Ok(jsonList);
        }

        [HttpGet("v1/memberships/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [ValidateRedisCache(Key = "memberships:lookup")]
        public async Task<ActionResult> membershiplookup()
        {
            _logger.Verbose(CommonLoggers.MembershipLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("AccountTypes");
            return Ok(jsonList);
        }


        [HttpGet("v1/affiliate/transactions/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //[ValidateRedisCache(Key = "affiliate:transactions:lookup", TtlSeconds = 86400)]
        public async Task<ActionResult> affiliatetransactions()
        {
            _logger.Verbose(CommonLoggers.AffiliateTransactionsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("TransactionStatus,Bonus Types");
            return Ok(jsonList);
        }

        [HttpGet("v1/coupons/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> affiliatecoupons()
        {
            _logger.Verbose(CommonLoggers.AffiliatecouponsLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("CouponStatusTypes");
            return Ok(jsonList);
        }

        [HttpGet("v1/student/registration/lookup")]
        [ValidateRedisCache(Key = "student:registration:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> StudentRegistrationLookups()
        {
            _logger.Verbose(CommonLoggers.StudentLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("Universities,ProgramType,Role");
            return jsonList;
        }


        [HttpGet("v1/admin/orders/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> affiliateorders()
        {
            _logger.Verbose(CommonLoggers.AffiliateOrdersLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("OrderState");
            return Ok(jsonList);
        }

        [HttpGet("v1/admin/transactions/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:transactions:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AllAdminTransactionsLookups()
        {
            _logger.Verbose(CommonLoggers.AllAdminTransactionsLookupsExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("TransactionScreen,TransactionTypesLookUp");
            return jsonList;
        }

        [HttpGet("v1/admin/cards/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:cards:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AdminCardsLookups()
        {
            _logger.Verbose(CommonLoggers.AffiliateOrdersLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("CardTypeLookup");
            return jsonList;
        }

        [HttpGet("v1/admin/cases/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        //[ValidateRedisCache(Key = "admin:cases:lookup", TtlSeconds = 86400)]
        public async Task<IDictionary<string, List<JsonViewModel>>> AllCasesTransactionsLookups()
        {
            _logger.Verbose(CommonLoggers.All_CasesTransactions_Lookups_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("CaseTemplate,TransactionScreen");
            return jsonList;
        }

        [HttpGet("v1/admin/dashboard/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:dashboard:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> YearDashboardLookups()
        {
            _logger.Verbose(CommonLoggers.Year_Dashboard_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("Years");
            return jsonList;
        }

        [HttpGet("v1/admin/features/customers/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:features:customers:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> CustomersDashboardLookups()
        {
            _logger.Verbose(CommonLoggers.Customers_Dashboard_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("CustomerState");
            return jsonList;
        }

        [HttpGet("v1/admin/memberships/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:memberships:lookup")]
        public async Task<ActionResult> AdminMembershipLookups()
        {
            _logger.Verbose(CommonLoggers.Admin_Membership_Lookups_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("AccountTypes,CommissionReferralType");
            return Ok(jsonList);
        }

        [HttpGet("v1/admin/payees/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:payees:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AdminPayeesLookups()
        {
            _logger.Verbose(CommonLoggers.Admin_Payees_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("TransactionScreen");
            return jsonList;
        }

        //[HttpGet("v1/admin/users/lookup")]
        //[Authorize(Roles = "Admin,Finance,Support,Compliance")]
        //[ValidateRedisCache(Key = "admin:users:lookup", TtlSeconds = 86400)]
        //public async Task<IDictionary<string, List<JsonViewModel>>> AdminUsersLookups()
        //{
        //    _logger.Verbose(CommonLoggers.AdminUser_Lookup_Execution_Started);
        //    var jsonList = await _commonAppService.GetJsonList("PhoneCodes");
        //    return jsonList;
        //}


        [HttpGet("v1/features/{name}/status/{fromstatus}/next")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> stateChange(string name, string fromstatus)
        {
            _logger.Verbose(CommonLoggers.StateChangeLU_Execution_Started);
            return Ok(await _commonAppService.StateChangeLU(name, fromstatus));
        }
        [HttpGet("v1/addresses")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetAddress()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _commonAppService.GetAddress(customerId));
        }
        [HttpGet("v1/admin/imports/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:imports:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> ImportLookUp()
        {
            PermissionAuthrization.CheckAuthrization(Feature_Import, Permission_view, Admin_App);

            _logger.Verbose(CommonLoggers.Import_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("ImportTypes");
            return jsonList;
        }

        [HttpGet("v1/admin/auditlogs/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:auditlogs:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AuditLogsLookup()
        {
            _logger.Verbose(CommonLoggers.AuditLogs_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("Features,TimeSpan,Admin,User");
            _logger.Information(LoggerMessages.GetJsonListExecutionCompleted);
            return jsonList;
        }

        [HttpGet("v1/admin/exchange/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:exchange:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AllExchangeLookups()
        {
            _logger.Verbose(CommonLoggers.AllExchange_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("ExchangeTransactionLookUp,LiquidityProvider");
            return jsonList;
        }

        [HttpGet("v1/admin/banks/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:banks:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> AllBanksLookups()
        {
            _logger.Verbose(CommonLoggers.AllBanks_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("fiatCurrency");
            return jsonList;
        }

        [HttpGet("v1/admin/customers/teams/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:customers:teams:lookup")]
        public async Task<ActionResult> Adminteamslookup()
        {
            _logger.Verbose(CommonLoggers.Admin_teams_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("TeamMemberTransactionLookUp");
            return Ok(jsonList);
        }

        [HttpGet("v1/paymenttypes")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> PaymentTypesLookup(string currency)
        {
            _logger.Verbose(CommonLoggers.PaymentTypes_Lookup_Execution_Started);
            var jsonList = await _commonAppService.PaymenttypeJson(currency);
            return Ok(jsonList);
        }

        [HttpGet("v1/transactiontypes")]
        public async Task<IActionResult> TransactionTypes()
        {
            _logger.Verbose(CommonLoggers.TransactionTypes_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("Payment");
            return Ok(jsonList);
        }


        [HttpGet("v1/banks/lookup")]
        [ValidateRedisCache(Key = "banks:lookup", TtlSeconds = 86400)]
        public async Task<IActionResult> BanksLookUp(string countryCode)
        {
            _logger.Verbose(CommonLoggers.PayeesLookupExecutionStarted);
            var data = await _commonAppService.GetBanks(countryCode);
            return Ok(data);
        }

        [HttpGet("v1/payee/currencywithcountries")]
        public async Task<IActionResult> PayeeLookUp()
        {
            _logger.Verbose(CommonLoggers.PayeesLookupExecutionStarted);
            var data = await _commonAppService.GetPayee();
            return Ok(data);
        }

        [HttpGet("v1/payee/lookup")]
        public async Task<IActionResult> PayeeLookUp(string country)
        {
            _logger.Verbose(CommonLoggers.PayeesLookupExecutionStarted);
            var data = await _commonAppService.GetPayeeData(country);
            return Ok(data);
        }

        [HttpPut("v1/admin/compliance/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AmlStateChange(AMLStatusSummary aMLStatusSummary)
        {
            _logger.Verbose(CommonLoggers.StateChangeLU_Execution_Started);
            return Ok(await _commonAppService.AMLStateChange(aMLStatusSummary));
        }

        [HttpGet("v1/addresstypes")]
        public async Task<IActionResult> AddressTypes()
        {
            _logger.Verbose(CommonLoggers.TransactionTypes_Execution_Started);
            var jsonList = await _commonAppService.GetAddressList("AddressType");
            return Ok(jsonList);
        }

        [HttpGet("v1/admin/banks/account/lookup")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [ValidateRedisCache(Key = "admin:banks:account:lookup")]
        public async Task<IDictionary<string, List<JsonViewModel>>> BankAccountsLookups()
        {
            _logger.Verbose(CommonLoggers.Customers_Dashboard_Lookup_Execution_Started);
            var jsonList = await _commonAppService.GetJsonList("BankAccountState");
            return jsonList;
        }
        [HttpGet("v1/paymentscheme/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> PaymentSchemes()
        {
            _logger.Verbose(CommonLoggers.PaymentSchemesExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("BankPaymentSchemes,PayOutCryptoPaymentSchemes");
            return Ok(jsonList);
        }


        [HttpGet("v1/DepositTransaction/lookup")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> DepositTransaction()
        {
            _logger.Verbose(CommonLoggers.PaymentSchemesExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("BankPaymentSchemes,PayOutCryptoPaymentSchemes");
            return Ok(jsonList);
        }
        #endregion Lookups

        #region Reports

        [HttpGet("v1/admin/reports")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult Reports(string module)
        {
            _logger.Verbose(CommonLoggers.GetReportsExecutionStarted, module);
            return Ok(_commonAppService.Reports(module));
        }

        [HttpGet("v1/admin/embedreport")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> EmbedReportAPI(string reportName)
        {
            _logger.Verbose(CommonLoggers.GetEmbdedReportsExecutionStarted, reportName);
            PbiReportModel data = await _commonAppService.EmbedReport_API(reportName);
            return Ok(data);
        }

        #endregion Reports

        #region Address

        [HttpGet("v1/customer/addresses")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee,Agent")]
        public async Task<ActionResult> Addresses([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(CommonLoggers.GetAddress_Grid_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _commonAppService.Addresses(customerId);
            return Ok(await result.ToDataSourceResultAsync(request));
        }
        [HttpPost("v1/customer/address")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> CustomerAddressSave([FromBody] Address addressVm)
        {
            _logger.Verbose(CommonLoggers.Customer_AddressSave_Execution_Started, addressVm);
            _logger.Debug(CommonLoggers.Validating_CustomerAddressSave_ForCustomerId, addressVm);
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _commonAppService.CustomerAddressSave(customerId, addressVm));
            }
            _logger.Information(CommonLoggers.Customer_AddressSave_Execution_Started, addressVm);
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/customer/address")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> UpdateCustomerAddress(Address updateAddress)
        {
            _logger.Verbose(CommonLoggers.Update_CustomerAddress_Execution_Started, updateAddress);
            _logger.Debug(CommonLoggers.Validating_Update_CustomerAddressSave_ForCustomerId, updateAddress);
            if (ModelState.IsValid)
            {
                _logger.Information(CommonLoggers.Update_CustomerAddress_Execution_Started, updateAddress);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _commonAppService.UpdateCustomerAddress(customerId, updateAddress));
            }

            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpGet("v1/admin/customers/{id}/addresses")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> CustomerAddresses([DataSourceRequest] DataSourceRequest request, Guid id)
        {
            _logger.Verbose(CommonLoggers.Get_CustomerAddresses_Execution_Started, id);
            var result = await _commonAppService.CustomerAddresses(id);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/customers/addresses/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> AddressDetails(Guid id)
        {
            _logger.Verbose(CommonLoggers.AddressView_Execution_Started, id);
            return Ok(await _commonAppService.AddressDetails(id));
        }

        [HttpPut("v1/admin/customers/{id}/affiliate")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        //[Permission(Feature_Customers, Permission_Affiliate, Admin_App)]
        public async Task<IActionResult> UpdateBusinessStatus(Guid id)
        {
            _logger.Verbose(CommonLoggers.UpdateBusinessStatus_Execution_Started, id);
            _logger.Debug(CommonLoggers.Validate_UpdateBusinessStatus, id);
            return Ok(await _commonAppService.UpdateBusinessStatus(id));
        }

        [HttpGet("v1/faq")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> SecurityQuestions()
        {
            _logger.Verbose(CommonLoggers.Security_QuestionsLu_Execution_Started);
            return Ok(await _commonAppService.GetFaq());
        }

        #endregion Address

        #region Cases

        [HttpGet("v1/admin/cases/status/{fromStatus}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult CasesStatuses(string fromStatus)
        {
            _logger.Information(TeamLoggers.ReferralsStatusLu);
            return Ok(_commonAppService.StatechangeLU("Customer,Payees,Transaction", fromStatus));
        }

        #endregion Cases

        #region Preview call

        [HttpGet("v1/filePreview/{id}")]
        public IActionResult FilePreview(Guid id)
        {
            _logger.Information(LoggerMessages.FilePreviewExecutionStarted);
            return Ok(_commonAppService.FilePreview(id));
        }

        [HttpGet("v1/admin/filePreview/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult AdminFilePreview(Guid id)
        {
            _logger.Information(LoggerMessages.FilePreviewExecutionStarted);
            return Ok(_commonAppService.FilePreview(id));
        }

        #endregion Preview call

        #region Notes

        [HttpGet("v1/admin/notices")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult Notices([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Information("Get the Notes details List");
            return Ok(_commonAppService.Notices().ToDataSourceResult(request));
        }

        [HttpPost("v1/admin/notice")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> SaveNotes(Notice notesModel)
        {
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _commonAppService.SaveNotes(notesModel, customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }
        [HttpPut("v1/admin/notice")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> UpdateNotes(Notice notesModel)
        {
            if (ModelState.IsValid)
            {
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _commonAppService.UpdateNotes(notesModel, customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpGet("v1/admin/notices/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetNoteDetails(Guid id)
        {
            _logger.Information("Get the Note details", id);
            return Ok(await _commonAppService.GetNoteDetails(id));
        }

        [HttpPut("v1/admin/notices/{id}/enable")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> UpdateNoticeEnable(Guid id)
        {
            if (ModelState.IsValid)
            {
                _logger.Information("Update the Note details", id);
                return Ok(await _commonAppService.UpdateNoticeStatus(id, "enable"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/admin/notices/{id}/disable")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<ActionResult> UpdateNoticeDisable(Guid id)
        {
            if (ModelState.IsValid)
            {
                _logger.Information("Update the Note details", id);
                return Ok(await _commonAppService.UpdateNoticeStatus(id, "disable"));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }


        [HttpGet("v1/notices")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> GetNotices()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _commonAppService.GetNotes(customerId));

        }


        #endregion Notes

        #region AuditLogs

        [HttpGet("v1/admin/auditlogs")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult GetAuditLogs([DataSourceRequest] DataSourceRequest request, string TimeSpan, Guid? UserId, string Type, string Feature, DateTime? FromDate, DateTime? ToDate)
        {
            Feature = Feature == CommonConstants.BuyAndSell ? CommonConstants.Buy_Sell : Feature;
            DateTime? fDate = null;
            DateTime? tDate = DateTime.Now;
            fDate = _commonAppService.GeneratingDate(TimeSpan, fDate);

            if (TimeSpan == CommonConstants.Custom)
            {
                fDate = FromDate;
                tDate = ToDate;
            }
            else
            {
                fDate = _commonAppService.GeneratingDate(TimeSpan, fDate);
            }

            var data = _commonAppService.GetAdminLogsK(fDate, tDate, UserId, Type, Feature);
            return Ok(data.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/auditlogs/{id}/info")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult AuditlogInfo(Guid id)
        {
            _logger.Information(LoggerMessages.AuditlogInfoStarted, id);
            return Ok(_commonAppService.AuditlogInfo(id));
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        [HttpPost("v1/auditlog/login")]
        public async Task<IActionResult> AuditlogLogin(/*Login login*/)
        {
            string payload;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
            }

            _logger.Information(LoggerMessages.AuditlogInfoStarted);
            await _commonAppService.AuditlogLogin(payload);
            return Ok();
        }

        [HttpPost("v1/auditlog/logout")]
        public IActionResult UserAuditlogLogout(Login login)
        {
            _logger.Information(LoggerMessages.AuditlogInfoStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            login.Id = customerId;
            _commonAppService.AuditlogLogout(login);
            return Ok();
        }
        [HttpPost("v1/admin/auditlog/logout")]
        public IActionResult AdminAuditlogLogout(Login login)
        {
            _logger.Information(LoggerMessages.AuditlogInfoStarted);
            _commonAppService.AuditlogLogout(login);
            return Ok();
        }
        #endregion AuditLogs

        [HttpGet("v1/currencies/{productId}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> Currencies(string type, Guid productId)
        {
            var currency = await _commonAppService.FiatCurrencies(type, productId);
            return Ok(currency);
        }

        #endregion Used Controller


        [HttpGet("v1/admin/kytscores")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetKYTScore()
        {
            _logger.Verbose(CommonLoggers.GetKYTScoreExecutionStarted);
            var result = await _commonAppService.GetKYTScore();

            if (result == null)
            {
                return NotFound(new { message = "KYT scores not found." });
            }

            return Ok(result);
        }


        [HttpPut("v1/admin/kytscores")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateKYTScore([FromBody] KYTScore score)
        {
            _logger.Verbose(CommonLoggers.UpdateKYTScoreExecutionStarted);
            if (score == null)
                return BadRequest("Invalid KYT score data.");

            var updated = await _commonAppService.UpdateKYTScore(score);
            if (!updated)
                return NotFound("KYT score configuration not found.");

            return Ok("KYT score updated successfully.");
        }



        [AllowAnonymous]
        [HttpGet("v1/MobileVersion/Cards")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> MobileVersions()
        {
            _logger.Verbose(LoggerMessages.MobileVersionExecutionStarted);
            return Ok(await _commonAppService.MobileVersions());

        }

        [AllowAnonymous]
        [HttpPut("v1/MobileVersion/Cards/{Id}")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<UpdateMobileVersion> UpdateMobileVersion(Guid Id, UpdateMobileVersion updateMobileVersion)
        {

            _logger.Verbose(LoggerMessages.MobileVersionExecutionStarted);
            return await _commonAppService.UpdateMobileVersion(Id, updateMobileVersion);
        }


        #region Mlm
        [HttpGet]
        [Route("v1/customer/{id}/address")]
        public async Task<ActionResult> AddressView(Guid id)
        {
            _logger.Information(LoggerMessages.AddressViewExecutionStarted, id);
            return Ok(await _commonAppService.AddressView(id));
        }
        #endregion Mlm

        #region TermsAndConditions
        [HttpGet("v1/Aggrement")]
        public async Task<TermsAndConditions> TermsAndConditions(string Type)
        {
            _logger.Verbose(CommonLoggers.UpdateKYTScoreExecutionStarted);

            return await _commonAppService.TermsAndConditions("Aggrement");

        }
        [HttpGet("v1/PrivacyPolicy")]
        public async Task<TermsAndConditions> BussinessTermsAndConditions(string Type)
        {
            _logger.Verbose(CommonLoggers.UpdateKYTScoreExecutionStarted);

            return await _commonAppService.TermsAndConditions("PrivacyPolicy");

        }
        #endregion TermsAndConditions
        #region HelpCenterPolicy
        [HttpGet("v1/m/HelpCenter")]
        public async Task<TermsAndConditions> HelpCenterPolicy()
        {
            _logger.Verbose(CommonLoggers.UpdateKYTScoreExecutionStarted);

            return await _commonAppService.TermsAndConditions("Help Center");

        }
        #endregion HelpCenterPolicy















        #region Cards Privacy policy & Terms
        [HttpGet("v1/cards/E-SignConsent")]
        public async Task<TermsAndConditions> CardsESignConsent()
        {
            _logger.Verbose(CommonLoggers.UpdateKYTScoreExecutionStarted);

            return await _commonAppService.TermsAndConditions("CardsE-SignConsent");

        }
        [HttpGet("v1/card/Terms")]
        public async Task<TermsAndConditions> CardsTerms()
        {
            _logger.Verbose(CommonLoggers.UpdateKYTScoreExecutionStarted);

            return await _commonAppService.TermsAndConditions("CardsTerms");

        }
        [HttpGet("v1/cards/PrivacyPolicy")]
        public async Task<TermsAndConditions> CardsPrivacyPolicy()
        {
            _logger.Verbose(CommonLoggers.UpdateKYTScoreExecutionStarted);

            return await _commonAppService.TermsAndConditions("CardsPrivacyPolicy");

        }
        #endregion  Cards Privacy policy & Terms

        [HttpGet("v1/admin/provider/balance/{feature}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetProviderBalance(string feature)
        {
            var result = await _commonAppService.GetProviderBalanceAsync(feature);

            if (result == null || !result.Any())
                return NotFound("No providers found");

            return Ok(result);
        }

        #region University
        [HttpGet("v1/student/university")]
        public async Task<List<JsonViewModel>> UniversityLookups(string country)
        {
            _logger.Information(CommonLoggers.UniversityLookupsExecutionStarted);
            var result = await _commonAppService.UniversityLookups(country);
            return result;


        }
        #endregion


        #region Gender lookup
        [HttpGet("v1/registration/gender")]
       // [Authorize(Roles = "Affiliate,Business,Personal,Employee,Customer")]
        [ValidateRedisCache(Key = "registration:gender")]
        public async Task<ActionResult> Genderlookup()
        {
            _logger.Verbose(CommonLoggers.RegistrationLookupExecutionStarted);
            var jsonList = await _commonAppService.GetJsonList("Gender");
            return Ok(jsonList);
        }

        #endregion
    }
}