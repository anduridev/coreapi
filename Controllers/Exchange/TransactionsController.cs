using Core.API.Modules.Transaction.View_Model;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Infra;
using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Transaction.ApplicationSerivce;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Infra;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using Yellowblock.Utils;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly ITransactionApplicationService _transactionAppService;
        public const string Feature_transactions = "Transactions";
        public const string Feature_Banks = "Banks";
        public const string Permission_view = "View";
        public const string Customer_App = "Customer";
        public const string Feature_Vaults = "Vaults";
        public const string Admin_App = "Admin";

        public TransactionsController(ITransactionApplicationService transactionAppService, ILogger logger)
        {
            _transactionAppService = transactionAppService;
            _logger = logger;
        }

        #region Used Transactions

        //[HttpGet("v1/transactions")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //public async Task<IActionResult> Transactions([DataSourceRequest] DataSourceRequest request, string? module, string status, string search, DateTime? startDate, DateTime? endDate, Guid? vaultId, string? action)
        //{
        //    _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
        //    var screenName = module ?? string.Empty;
        //    var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //    return Ok((await _transactionAppService.GetTransactions(customerId, screenName, status, search, startDate, endDate, null, vaultId, action)).ToDataSourceResult(request));
        //}


        [HttpGet("v1/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult transactionsNew([DataSourceRequest] DataSourceRequest request, string? module, string status, string search, DateTime? startDate, DateTime? endDate, Guid? vaultId, string? action)
        {
            _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
            var screenName = module ?? string.Empty;
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok((_transactionAppService.GetTransactionsNew(customerId, screenName, status, search, startDate, endDate, null, vaultId, action)).ToDataSourceResult(request));
        }       

        [HttpGet("v1/m/wallet/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WalletTransactions([DataSourceRequest] DataSourceRequest request, string? currency, string? search)
        {
            _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok((await _transactionAppService.GetWalletTransactions(customerId, currency, "wallets", search)).ToDataSourceResult(request));
        }

        //MLM Transactions
        [HttpGet("v1/affiliate/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult AffiliateTransactions([DataSourceRequest] DataSourceRequest request, Guid id, string? bonusType, string status, string search, DateTime? startDate, DateTime? endDate)
        {
            _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            if (id != Guid.Empty)
                customerId = id;
            return Ok((_transactionAppService.GetTransactionsNew(customerId, null, status, search, startDate, endDate, bonusType, Guid.Empty, null)).ToDataSourceResult(request));
        }

        [HttpGet("v1/affiliate/recenttransactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult AffiliateTransactions([DataSourceRequest] DataSourceRequest request/*, Guid id string? bonusType, string status, string search, DateTime? startDate, DateTime? endDate*/)
        {
            _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok((_transactionAppService.GetTransactionsNew(customerId, null, "all", "null", null, null, "all", Guid.Empty, null)).ToDataSourceResult(request));
        }

        [HttpGet("v1/affiliate/bonus/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult BonusTransactions([DataSourceRequest] DataSourceRequest request, Guid id, string? bonusType, string status, string search, DateTime? startDate, DateTime? endDate)
        {
            _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            if (id != Guid.Empty)
                customerId = id;
            return Ok((_transactionAppService.GetTransactionsNew(customerId, TransactionConstants.Bonus, status, search, startDate, endDate, bonusType, Guid.Empty, null)).ToDataSourceResult(request));
        }

        [HttpGet("v1/transactions/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> TransactionDetails(Guid id)
        {
            _logger.Information(WalletConstant.TransactionPreviewExecutionStarted, id);
            return Ok(await _transactionAppService.TransactionDetails(id));
        }

        [HttpGet("v1/admin/transactions/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerTransactionDetails(Guid id)
        {
            _logger.Information(WalletConstant.TransactionPreviewExecutionStarted, id);
            return Ok(await _transactionAppService.TransactionDetails(id));
        }

        [HttpGet("v1/transactions/kpis")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetTransactionKpis()
        {
            _logger.Information(DashBoardLoggers.GetReferralsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _transactionAppService.GetTransactionKpis(customerId));
        }

        [HttpGet("v1/admin/transactions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminTransaction([DataSourceRequest] DataSourceRequest request, string type, string txSource, Guid customerId)
        {
            bool isAdmin = customerId != null && customerId != Guid.Empty ? true : false;
            var result = (await _transactionAppService.CustomerTransaction(type, txSource, customerId, isAdmin)).ToDataSourceResult(request);
            return Ok(result);
        }

        [HttpGet("v1/transactions/recent")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetRecentTransactions(int pageSize, int pageNo)
        {
            _logger.Information(DashBoardLoggers.RecentTransactionsMethodExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _transactionAppService.GetRecentTransactions(customerId, pageSize, pageNo);
            return Ok(result);
        }

        [HttpGet("v1/admin/transactions/recent")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetAdminRecentTransactions(int pageSize, int pageNo)
        {
            _logger.Information(DashBoardLoggers.RecentTransactionsMethodExecutionStarted);
            var result = await _transactionAppService.GetRecentTransactions(Guid.Empty, pageSize, pageNo);
            return Ok(result);
        }
        [HttpGet("v1/admin/customers/{id}/transactions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerTransaction([DataSourceRequest] DataSourceRequest request, string type, string txSource, Guid id)
        {
            var result = await _transactionAppService.CustomerTransaction(type, txSource, id, true);
            return Ok(result.ToDataSourceResult(request));
        }



        [HttpGet("v1/admin/compliance/transactions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult ComplianceAdminTransaction([DataSourceRequest] DataSourceRequest request, string type, string txSource, Guid customerId)
        {
            var result = _transactionAppService.CustomerComplianceTransaction(type, txSource, customerId);
            return Ok(result.ToDataSourceResult(request));
        }




        [HttpGet("v1/admin/customers/{id}/compliance/transactions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult CustomerComplianceTransaction([DataSourceRequest] DataSourceRequest request, string type, string txSource, Guid id)
        {
            var result = _transactionAppService.CustomerComplianceTransaction(type, txSource, id);
            return Ok(result.ToDataSourceResult(request));
        }




        [HttpGet("v1/transaction/download")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> TemplatesTranction(Guid id)
        {
            _logger.Information(WalletConstant.TemplatesTranctionExecutionStarted);
            return Ok(await _transactionAppService.TemplatesTranction(id));
        }


        [HttpGet("v1/admin/transaction/download")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminTemplatesTranction(Guid id)
        {
            _logger.Information(WalletConstant.TemplatesTranctionExecutionStarted);
            return Ok(await _transactionAppService.TemplatesTranction(id));
        }

        [HttpGet("v1/customerwalletLu")]
        public async Task<IActionResult> CustomerWalletLu()
        {
            _logger.Verbose(WalletConstant.CustomerWalletLu_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _transactionAppService.CustomerWalletLu(customerId));

        }

        [HttpPut("v1/transaction/note")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> AddNote([FromBody] TransactionNote model)
        {
            _logger.Verbose(CommonConstants.AddNoteExecutionStarted);
            var result = await _transactionAppService.AddNote(model);

            if (!result)
                return NotFound("Transaction not found");

            return Ok("Remarks added succeesfully");
        }


        #endregion Used Transactions




        [HttpGet("v1/admin/Transaction/kpi/{customerId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerTransactionKPI(Guid customerId)
        {
            return Ok(await _transactionAppService.CustomerKPI(customerId));
        }


        //[HttpGet("v1/admin/Transaction/kpi")]
        //[Authorize(Roles = "Admin,Finance,Support,Compliance")]
        //public async Task<IActionResult> CustomersTransactionKPI()
        //{
        //    return Ok(await _transactionAppService.CustomerKPI());
        //}



        [AllowAnonymous]
        [HttpPost]
        [Route("v1/AMLRiskScoreUpdate")]
        public async Task<IActionResult> AMLRiskScoreUpdate(AmlServiceBusModelDto aMLServiceBusModelDto)
        {
            _logger.Information("AMLRiskScoreUpdate Excution Staredted");
            return Ok(await _transactionAppService.AMLRiskScoreUpdate(aMLServiceBusModelDto));

        }



        [HttpGet]
        [Route("v1/admin/Transaction/RiskScore/{Id}/{Provider}/{ScreenName}")]
        public async Task<IActionResult> GetTransactionRiskScoreByTxId(Guid Id, string Provider, string ScreenName)
        {
            return Ok(await _transactionAppService.GetTransactionRiskScoreByTxId(Id, Provider, ScreenName));
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("AMLRecheck")]
        public async Task<IActionResult> AMLRecheck(Guid id)
        {
            return Ok(await _transactionAppService.AMLRecheck(id));
        }

        [HttpPut("v1/admin/retry")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> RetryTransaction(RetryModel retryModel)
        {
            return Ok(await _transactionAppService.RetryTransaction(retryModel));
        }

        [HttpPost]
        [Route("Transaction/FundsReversal")]
        [Authorize(Roles = "Admin,Compliance,Operations")]
        public async Task<IActionResult> FundsReversal(FundsReversalModel fundsReversal)
        {
            _logger.Verbose(TransactionConstants.FundsReversal_Method_Executed_Started, fundsReversal);
            return Ok(await _transactionAppService.FundsReversal(fundsReversal));
        }









        [HttpPut("v1/DepositTransaction/StateChange")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> DepositTransactionStateChange([FromBody] DepositStateChange depositStateChange)
        {
            return Ok(await _transactionAppService.DepositTransactionStateChange(depositStateChange));
        }

        #region new calls for payments and dashboard
        [HttpGet("v1/wallets/payments/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> PaymentsTransactions([DataSourceRequest] DataSourceRequest request, string? currency,string? search)
        {
            _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok((await _transactionAppService.GetWalletTransactions(customerId, currency, "payments",search)).ToDataSourceResult(request));
        }

        [HttpGet("v2/m/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult transactionsNew([DataSourceRequest] DataSourceRequest request, string status, string search, DateTime? startDate, DateTime? endDate, Guid? vaultId, string? action)
        {
            _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var screenName = "payments,wallets,banks";
            return Ok((_transactionAppService.GetTransactionsNew(customerId, screenName, status, search, startDate, endDate, null, vaultId, action)).ToDataSourceResult(request));
        }
        #endregion

    }
}