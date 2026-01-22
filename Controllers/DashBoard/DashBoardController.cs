//using Kendo.Mvc.Extensions;
//using Kendo.Mvc.UI;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using NeoBankContainers.Services.Core.API.Modules.DashBoard.ApplicationService;
//using NeoBankContainers.Services.Core.API.Modules.DashBoard.Infra;
//using NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels;
//using Serilog;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Yellowblock.Utils;
//using Yellowblock.Utils.Infrastructure.Exceptions;
//using ILogger = Serilog.ILogger;

//namespace NeoBankContainers.Services.Core.API.Controllers.DashBoard
//{
//    [Route("api/v1")]
//    [ApiController]
//    [Authorize]
//    public class DashBoardController : BaseController
//    {
//        private readonly ILogger _logger;
//        private readonly IDashBoardApplicationService _dashBoardApplicationService;

//        public const string Feature_dashboard = "Dashboard";
//        public const string Feature_exchange = "Exchange";
//        public const string Feature_Banks = "Banks";
//        public const string Feature_Cards = "Cards";
//        public const string Feature_Vaults = "Vaults";
//        public const string Permission_view = "View";
//        public const string Permission_add = "add";
//        public const string Admin_App = "Admin";
//        public const string Customer_App = "Customer";
//        public DashBoardController(ILogger logger, IDashBoardApplicationService dashBoardApplicationService)
//        {
//            _dashBoardApplicationService = dashBoardApplicationService;
//            _logger = logger;
//        }




//        [HttpGet]
//        [Route("Crypto/{appName}")]// Using
//        public async Task<ActionResult> DashBoardCryptoWallets(string appName = null)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.MemberCryptoExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.DashBoardCryptoWallets(customerId, appName, DashBoardLoggerConstants.crypto));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("Fiat/{appName}")]
//        public async Task<ActionResult> DashBoardFiatWallets(string appName = null)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.MemberFiatExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.DashBoardFiatWallets(customerId, appName, DashBoardLoggerConstants.fiat));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("KPI/User")]  // Using
//        public async Task<ActionResult> KPIWalletsMember()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.KPIMemberTracePointExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.KPIWallet(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("Customer/DashBoardTransactions")]
//        public async Task<IActionResult> DashBoardTransactions([DataSourceRequest] DataSourceRequest request)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.MemberDashBaordTransactionExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                var appname = CommonConnection.Env == "WEB3DEV" ? "Web3Exchange" : "Exchange";
//                var result = await _dashBoardApplicationService.Transactions(appname, customerId);
//                return Ok(result.ToDataSourceResult(request));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("M/Customer/DashBoardTransactions")]
//        public async Task<IActionResult> MobileDashBoardTransactions([DataSourceRequest] DataSourceRequest request)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.MobileDashBoardTransactionsMethodExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                var result = await _dashBoardApplicationService.Transactions(DashBoardLoggerConstants.Exchange, customerId);
//                _logger.Information(DashBoardLoggers.MobileDashBoardTransactionsMethodExecutionCompleted);
//                return Ok(result.ToDataSourceResult(request));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("Bank/DashBoardTransactions")]
//        public async Task<IActionResult> BankDashBoardTransactions([DataSourceRequest] DataSourceRequest request)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.BankDashBaordTransactionExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                var result = await _dashBoardApplicationService.BankDashBoardTransactions(customerId);
//                return Ok(result.ToDataSourceResult(request));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        #region Mobile Calls

//        [HttpGet]
//        [Route("M/DashBoardWallets")]
//        public async Task<ActionResult> DashboardWallets()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.MemberDashBaordTransactionExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.DashboardCustomerWallets(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }



//        [HttpGet]
//        [Route("M/CustomerTransactions")]
//        public ActionResult CustomerTransactions([DataSourceRequest] DataSourceRequest request)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.MemberDashBaordTransactionExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(_dashBoardApplicationService.CustomerDashboardTransactions(customerId).ToDataSourceResult(request));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("M/CustomerCryptoTransactions/{Type}/{search}")]
//        public ActionResult CustomerCryptoTransactions([DataSourceRequest] DataSourceRequest request, string type, string search)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.MemberDashBaordTransactionExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(_dashBoardApplicationService.CustomerCryptoTransactions(customerId, "Crypto", type, search).ToDataSourceResult(request));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }



//        [HttpGet]
//        [Route("M/Customer/TransactionStatus/{TransactionId}")]
//        public ActionResult CustomerTransactionStatus(Guid TransactionId)
//        {
//            try
//            {
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                var customerTransactions = new List<CustomerTransactionStatus>
//                       {
//                           new CustomerTransactionStatus
//                           {
//                               Id = customerId,
//                               TransactionStatus = "Approved",
//                               Date = DateTime.UtcNow
//                           },
//                            new CustomerTransactionStatus
//                           {
//                               Id = customerId,
//                               TransactionStatus = "Pending",
//                               Date = DateTime.UtcNow
//                           },
//                                new CustomerTransactionStatus
//                           {
//                               Id = customerId,
//                               TransactionStatus = "Submitted",
//                               Date = DateTime.UtcNow
//                           },

//                       };
//                return Ok(customerTransactions);
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("M/Customer/TransactionsDetails/{TransactionId}")]
//        public ActionResult CustomerTransactionsDetails(Guid TransactionId)
//        {
//            try
//            {
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                CustomerTransactionDetails customerTransactionDetails = new CustomerTransactionDetails();
//                customerTransactionDetails.Id = customerId;
//                customerTransactionDetails.Amount = 56;
//                customerTransactionDetails.FeeComissions = 3;
//                customerTransactionDetails.FeeConverted = 3;
//                return Ok(customerTransactionDetails);
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }



//        [HttpGet]
//        [Route("M/CryptoDashBoard")]
//        public async Task<ActionResult> CryptoDashBoard()
//        {
//            try
//            {
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.CryptoDashBaordWallets(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }












//        #endregion

//        [HttpGet]
//        [Route("bank/dashboard/summary")]
//        public async Task<IActionResult> BankDashboardSummary()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.BankDashboardSummaryExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.BankDashboardSummary(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("M/bank/dashboard/summary")]
//        public async Task<IActionResult> DashboardSummary()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.BankDashboardSummaryExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.BankDashboardSummary(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

        
//        [HttpGet]
//        [Route("ExchangeDashBoardGraph/{days}")] // Using
//        public async Task<IActionResult> ExchangeDashBoardGraph(string days)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.ExchangeDashBoardGraphMethodExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                string type = CommonConnection.Env == "WEB3DEV" ? "Web3Exchange" : "Exchange";
//                return Ok(await _dashBoardApplicationService.DashBoardGraph(customerId, type, days));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInExchangeDashBoardGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInExchangeDashBoardGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }

//        }
//        [HttpGet]
//        [Route("PaymentDashBoardGraph/{days}")]
//        public async Task<IActionResult> PaymentDashBoardGraph(string days)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.PaymentsDashBoardGraphMethodExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                string type = CommonConnection.Env == "WEB3DEV" ? "Web3Exchange" : "Payments";
//                return Ok(await _dashBoardApplicationService.DashBoardGraph(customerId, type, days));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInPaymentsDashBoardGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInPaymentsDashBoardGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }

//        }


//        [HttpGet]
//        [Route("BankDashBoardGraph/{days}")]
//        public async Task<IActionResult> BankDashBoardGraph(string days)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.BankDashBaordTransactionExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                string type = DashBoardLoggerConstants.Bank;
//                return Ok(await _dashBoardApplicationService.DashBoardGraph(customerId, type, days));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInBankDashBoardGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInBankDashBoardGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("DaysLu/{name}")]// Using
//        public async Task<IDictionary<string, List<JsonDto>>> DaysLu(string name)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.DaysLuMethodExecutionStarted);
//                return await _dashBoardApplicationService.DaysLu(name);
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, Name = name };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInDaysLu, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, Name = name };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInDaysLu, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        #region Wallets 

//        [HttpGet]
//        [Route("Wallets/KPI/User")]
//        public async Task<ActionResult> WalletsKPIMember()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.KPIMemberTracePointExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.WalletsKPI(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("Wallets/DashBoardTransactions")]
//        public async Task<IActionResult> DashBoardWalletTransactions([DataSourceRequest] DataSourceRequest request)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.WalletDashBaordTransactionExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                var result = await _dashBoardApplicationService.WalletDashBoardTransactions(DashBoardLoggerConstants.Wallets, customerId);
//                return Ok(result.ToDataSourceResult(request));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        #endregion

//        [HttpGet]
//        [Route("ExchangeTransactionsLineGraph/{year}")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> GetExchangeTransactionsLineGraph(string year)
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, year);
//                return Ok(await _dashBoardApplicationService.TransactionsLineGraph("Exchange", year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("PaymentsTransactionsLineGraph/{year}")]
//        public async Task<IActionResult> GetPaymentsTransactionsLineGraph(string year)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, year);
//                return Ok(await _dashBoardApplicationService.TransactionsLineGraph("Payments", year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("BankTransactionsLineGraph/{year}")]
//        public async Task<IActionResult> GetBankTransactionsLineGraph(string year)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, year);
//                return Ok(await _dashBoardApplicationService.TransactionsLineGraph("Bank", year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("WalletsTransactionsLineGraph/{year}")]
//        public async Task<IActionResult> GetWalletsTransactionsLineGraph(string year)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, year);
//                return Ok(await _dashBoardApplicationService.TransactionsLineGraph("Wallets", year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("CardsTransactionsLineGraph/{year}")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> GetCardsTransactionsLineGraph(string year)
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, year);
//                return Ok(await _dashBoardApplicationService.TransactionsLineGraph("Cards", year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("ExchangeCryptoBalancesPieChart")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> GetExchangeCryptoBalancesPieChart()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.CryptoBalancesPieChartMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.CryptoBalancesPieChart("exchange", "crypto"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalancesPieChart, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalancesPieChart, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("PaymentsCryptoBalancesPieChart")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> GetPaymentsCryptoBalancesPieChart()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.CryptoBalancesPieChartMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.CryptoBalancesPieChart("payments", "crypto"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalancesPieChart, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalancesPieChart, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("CardsPieChart")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> GetCardsPieChart()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.CryptoBalancesPieChartMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.CardsDashboardPieChart("Cards"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsPieChart, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsPieChart, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("ExchangeFiatBalancesBarGraph")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> GetExchangeFiatBalancesBarGraph()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.FiatBalancesBarGraphMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.FiatBalancesBarGraph("exchange", "fiat"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInFiatBalancesBarGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInFiatBalancesBarGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("BankFiatBalancesBarGraph")]
//        public async Task<IActionResult> GetBankFiatBalancesBarGraph()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.FiatBalancesBarGraphMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.FiatBalancesBarGraph("bank", "fiat"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInFiatBalancesBarGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInFiatBalancesBarGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("CardsBalancesBarGraph")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> GetCardsBalancesBarGraph()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.FiatBalancesBarGraphMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.FiatBalancesBarGraph("cards", "null"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInFiatBalancesBarGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInFiatBalancesBarGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("exchangedashboardkpi")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> ExchangeDashboardkpi()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.Dashboardkpi("Exchange"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("walletsdashboardkpi")]
//        public async Task<IActionResult> WalletsDashboardkpi()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.Dashboardkpi("Wallets"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("cardsdashboardkpi")]
//        public async Task<IActionResult> CardsDashboardkpi()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.Dashboardkpi("Cards"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("bankdashboardkpi")]
//        public async Task<IActionResult> BankDashboardkpi()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.BankDashboardkpi());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("paymentsdashboardkpi")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> PaymentsDashboardkpi()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.Dashboardkpi("Payments"));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("RecentTransactions/{type}")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> ExchangeDashboardRecentTransactions([DataSourceRequest] DataSourceRequest request, string type)
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.RecentTransactionsMethodExecutionStarted);
//                var result = await _dashBoardApplicationService.RecentTransactions(type);
//                return Ok(result.ToDataSourceResult(request));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInRecentTransactions, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInRecentTransactions, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        [HttpGet]
//        [Route("PayeesLu/{name}")]
//        public async Task<IDictionary<string, List<JsonDto>>> PayeesLu(string name)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.DaysLuMethodExecutionStarted);
//                return await _dashBoardApplicationService.DaysLu(name);
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, Name = name };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInDaysLu, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, Name = name };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInDaysLu, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("GasStation")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> GasStation()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.GasStationMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.FireblocksGasStation());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInGasStation, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInGasStation, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("CardsBalances")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> CardsBalances()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.CardsBalancesMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.CardsBalances());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("CryptoBalances")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> CryptoBalances()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.CryptoBalancesMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.CryptoBalances());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInCryptoBalances, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalances, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("ProviderBalance")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public IActionResult ProviderBalance()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.CryptoBalancesMethodExecutionStarted);
//                return Ok(_dashBoardApplicationService.ProviderBalance());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInCryptoBalances, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalances, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }




//        [HttpGet]
//        [Route("CryptoTransactionsGraph/{year}")]
//        [Role("Admin")]
//        [Permission(Feature_dashboard, Permission_view, Admin_App)]
//        public async Task<IActionResult> CryptoTransactionsGraph(string year = null)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.CryptoBalancesMethodExecutionStarted);
//                return Ok(await _dashBoardApplicationService.CryptoTransactionsGraph(year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Warning(DashBoardLoggers.ErrorOccurredInCryptoBalances, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalances, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        #region Blades
//        [HttpGet]
//        [Route("CustomerExperience/{year}")]
//        public async Task<IActionResult> CustomerExperience(string year)
//        {
//            try
//            {
//                return Ok(await _dashBoardApplicationService.CustomerExperience(year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("CustomerMovement/{year}")]
//        public async Task<IActionResult> CustomerMovement(string year)
//        {
//            try
//            {
//                return Ok(await _dashBoardApplicationService.CustomerMovement(year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        [HttpGet]
//        [Route("CardsExperience/{year}")]
//        public async Task<IActionResult> CardsExperience(string year)
//        {
//            try
//            {
//                return Ok(await _dashBoardApplicationService.CardsExperience(year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("CardsMovement/{year}")]
//        public async Task<IActionResult> CardsMovement(string year)
//        {
//            try
//            {
//                return Ok(await _dashBoardApplicationService.CardsMovement(year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("CustomerYearsLu")]
//        public IActionResult CustomerYearsLu()
//        {
//            try
//            {
//                return Ok(_dashBoardApplicationService.CustomerYearsLu());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("CardsYearsLu")]
//        public IActionResult CardsYearsLu()
//        {
//            try
//            {
//                return Ok(_dashBoardApplicationService.CardsYearsLu());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        #endregion

//        [HttpGet]
//        [Route("Payments/Kpis")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        [Permission(Feature_dashboard, Permission_view, Customer_App)]
//        public async Task<IActionResult> GetPaymentKpis()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.GetPaymentKpisExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.GetPaymentKpis(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetPaymentKpis };
//                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetPaymentKpis, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetPaymentKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetPaymentKpis, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//#nullable enable
//        //sudhakar
//        [HttpGet]
//        [Route("Wallets/Fiat/{actiontype?}")]
//        public async Task<IActionResult> GetFiatWallets(string? actiontype = null)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.GetFiatWalletsExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.GetFiatWallets(customerId, actiontype));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetFiatWallets };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetFiatWallets, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetFiatWallets };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetFiatWallets, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        //[HttpGet]
//        //[Route("GetRecentTransactions")] //need to discuss
//        //[Role("Affiliate,Business,Personal,Employee")]
//        //[Permission(Feature_dashboard, Permission_view, Customer_App)]
//        //public async Task<IActionResult> GetRecentTransactions([DataSourceRequest] DataSourceRequest request)
//        //{

//        //    try
//        //    {
//        //        _logger.Information(DashBoardLoggers.RecentTransactionsMethodExecutionStarted);
//        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//        //        var result = await _dashBoardApplicationService.GetRecentTransactions(customerId);
//        //        return Ok(result.ToDataSourceResult(request));
//        //    }
//        //    catch (DomainException ex)
//        //    {
//        //        var additionalProperties = new { ErrorCode = ErrorCode.GetRecentTransactions };
//        //        _logger.Error(DashBoardLoggers.ErrorOccuredInGetRecentTransactions, ex, additionalProperties);
//        //        throw new DomainException(ex.Message);
//        //    }
//        //    catch (ExchangeSystemException ex)
//        //    {
//        //        var additionalProperties = new { ErrorCode = ErrorCode.GetRecentTransactions };
//        //        _logger.Error(DashBoardLoggers.ErrorOccuredInGetRecentTransactions, ex, additionalProperties);
//        //        throw new ExchangeSystemException(ex.Message);
//        //    }
//        //}

//        [HttpGet]
//        [Route("Cards/Kpis")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        [Permission(Feature_Cards, Permission_view, Customer_App)]
//        public async Task<IActionResult> GetCardKpis()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.GetCardKpisExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.GetCardKpis(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetCardKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetCardKpis, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetCardKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetCardKpis, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("Employees/Kpis/{customerId}")]
//        public async Task<IActionResult> GetEmployeeKpis()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.GetAllEmployeesExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.GetEmployeeKpis(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetFiatWallets };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetFiatWallets, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetFiatWallets };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetFiatWallets, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("Referrals/Kpis")]
//        public async Task<IActionResult> GetReferralKpis()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.GetReferralsExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.GetReferralKpis(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetFiatWallets };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetFiatWallets, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetFiatWallets };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetFiatWallets, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("TransactionGraph/{year}")]
//        public async Task<IActionResult> TransactionGraph(string year)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, year);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.TransactionGraph(customerId, year));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("Cards/GetAllCards/{search}")]
//        public async Task<IActionResult> GetAllCards(string search, [DataSourceRequest] DataSourceRequest request)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.GetAllCardsExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok((await _dashBoardApplicationService.GetAllCards(customerId, search)).ToDataSourceResult(request));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("GetAdvertisements/{screenName}")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        public async Task<IActionResult> GetAdvertisements(string screenName)
//        {
//            PermissionAuthrization.CheckAuthrization(Feature_Cards, Permission_view, Customer_App);
//            try
//            {
//                _logger.Information(DashBoardLoggers.GetAdvertisementsExecutionStarted);
//                return Ok(await _dashBoardApplicationService.GetAdvertisements(screenName));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
       


//        [HttpGet]
//        [Route("PaymentsDashboardGraph")]
//        public async Task<IActionResult> PaymentsDashboardGraph()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.GetCustomerBalancesExecutionStarted);
//                return Ok(await _dashBoardApplicationService.PaymentsDashboardGraph());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        [HttpGet]
//        [Route("PaymentsDashboardGraph/{days}")]
//        public async Task<IActionResult> PaymentsDashboardGraph(string days)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, days);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.PaymentsDashboardGraph(customerId, days));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("CardsDashboardGraph")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        [Permission(Feature_Cards, Permission_view, Customer_App)]
//        public async Task<IActionResult> CardsDashboardGraph()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.GetCustomerBalancesExecutionStarted);
//                return Ok(await _dashBoardApplicationService.CardsDashboardGraph());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        [HttpGet]
//        [Route("CardsDashboardGraph/{days}")]
//        public async Task<IActionResult> CardsDashboardGraph(string days)
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, days);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.CardsDashboardGraph(customerId, days));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("ClientLogo")]
//        public async Task<IActionResult> ClientLogo()
//        {
//            try
//            {
//                _logger.Information(DashBoardLoggers.GetCustomerBalancesExecutionStarted);
//                return Ok(await _dashBoardApplicationService.ClientLogo());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (ExchangeSystemException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

//        [HttpGet]
//        [Route("MainDashboardGraph/{days}")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        [Permission(Feature_dashboard, Permission_view, Customer_App)]
//        public async Task<IActionResult> MainDashboardGraph(string days)
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, days);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.MainDashboardGraph(customerId, days));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        [HttpGet]
//        [Route("vaults/graph/{days}")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        [Permission(Feature_Vaults, Permission_view, Customer_App)]
//        public async Task<IActionResult> VaultsDashboardGraph(string days)
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStarted, days);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.VaultsDashboardGraph(customerId, days));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("TrendingCoins")]
//        public async Task<IActionResult> TopTrendingCoins()
//        {
//            try
//            {
//                return Ok(await _dashBoardApplicationService.TrendingCoins());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTrendingCoins, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTrendingCoins, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("TopGainers")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        //[Permission(Feature_exchange, Permission_view, Customer_App)]
//        public async Task<IActionResult> TopGainers()
//        {
//            PermissionAuthrization.CheckAuthrization(Feature_exchange, Permission_view, Customer_App);
//            try
//            {
//                return Ok(await _dashBoardApplicationService.TopGainers());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTopGainers, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
//                _logger.Error(DashBoardLoggers.ErrorOccurredInTopGainers, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("TopGainers/{coin}")]
//        public async Task<IActionResult> TopGainers(string coin)
//        {
//            try
//            {
//                return Ok(await _dashBoardApplicationService.TopGainersDetails(coin));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("GlobalMarketData")]
//        public async Task<IActionResult> GlobalMarketData()
//        {
//            try
//            {
//                return Ok(await _dashBoardApplicationService.GlobalMarkerData());
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        //[Route("DashBoardCustomerBalance/{id}")]
//        [Route("DashBoardCustomerBalance")]
//        public async Task<IActionResult> DashBoardCustomerBalance()
//        {
//            try
//            {
//                List<DashBoardCustomerGraphModel> DashBoardCustomerGraphModel = new List<DashBoardCustomerGraphModel>()
//        {
//            new DashBoardCustomerGraphModel
//            {
//                Days = "1 Day",
//                Amount = 500.0m,
//                Color = "#00E0FF",
//                FillColor = "linear-gradient(180deg, #00E0FF 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCustomerGraphModel
//            {
//                Days = "7 Days",
//                Amount = 3500.0m,
//                Color = "#00E0FF",
//                FillColor = "linear-gradient(180deg, #00E0FF 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCustomerGraphModel
//            {
//                Days = "30 Days",
//                Amount = 15000.0m,
//                Color = "#00E0FF",
//                FillColor = "linear-gradient(180deg, #00E0FF 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCustomerGraphModel
//            {
//                Days = "90 Days",
//                Amount = 45000.0m,
//                Color = "#00E0FF",
//                FillColor = "linear-gradient(180deg, #00E0FF 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCustomerGraphModel
//            {
//                Days = "180 Days",
//                Amount = 90000.0m,
//                Color = "#00E0FF",
//                FillColor = "linear-gradient(180deg, #00E0FF 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            }
//        };

//                var result = await Task.FromResult(DashBoardCustomerGraphModel);
//                return Ok(result);
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("DashBoardCardsTransactionsGraph/{id}")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        [Permission(Feature_dashboard, Permission_view, Customer_App)]
//        public async Task<IActionResult> DashBoardCardsTransactionsGraph(Guid id)
//        {

//            try
//            {
//                var DashBoardCardsGraphModel = new List<DashBoardCardsGraphModel>
//        {
//            new DashBoardCardsGraphModel
//            {
//                Days = "January",
//                TopUpAmount = 1000.0m,
//                ConsumeAmount = 222.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "February",
//                TopUpAmount = 2000.0m,
//                ConsumeAmount = 222.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "March",
//                TopUpAmount = 2500.0m,
//                ConsumeAmount = 222.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "April",
//                TopUpAmount = 3000.0m,
//                ConsumeAmount = 222.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "May",
//                TopUpAmount = 3521300.0m,
//                ConsumeAmount = 221122.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "June",
//                TopUpAmount = 4000.0m,
//                ConsumeAmount = 22222.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "July",
//                TopUpAmount = 4500.0m,
//                ConsumeAmount = 2323.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "August",
//                TopUpAmount = 5000.0m,
//                ConsumeAmount = 2322.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "September",
//                TopUpAmount = 5500.0m,
//                ConsumeAmount = 1233.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "October",
//                TopUpAmount = 6000.0m,
//                ConsumeAmount = 12323123.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "November",
//                TopUpAmount = 6500.0m,
//                ConsumeAmount = 222.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            },
//            new DashBoardCardsGraphModel
//            {
//                Days = "December",
//                TopUpAmount = 7000.0m,
//                ConsumeAmount = 222.0m,
//                TopUpColor = "#E064FF",
//                ConsumeColor = "#03B52F",
//                FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
//            }
//        };

//                var result = await Task.FromResult(DashBoardCardsGraphModel);
//                return Ok(result);
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }


//        [HttpGet]
//        [Route("vaults/{actiontype?}")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        [Permission(Feature_dashboard, Permission_view, Customer_App)]
//        public async Task<IActionResult> DashboardVaults(string? actiontype = null)
//        {

//            try
//            {
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                var result = await _dashBoardApplicationService.DashboardVaults(customerId, actiontype);
//                return Ok(result);
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }
//        [HttpGet]
//        [Route("Exchange/Kpis")]
//        [Role("Affiliate,Business,Personal,Employee")]
//        [Permission(Feature_dashboard, Permission_view, Customer_App)]
//        public async Task<IActionResult> GetExchangeKpis()
//        {

//            try
//            {
//                _logger.Information(DashBoardLoggers.GetExchangeKpisExecutionStarted);
//                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//                return Ok(await _dashBoardApplicationService.GetExchangeKpis(customerId));
//            }
//            catch (DomainException ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new DomainException(ex.Message);
//            }
//            catch (Exception ex)
//            {
//                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
//                _logger.Error(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
//                throw new ExchangeSystemException(ex.Message);
//            }
//        }

    
//        //[HttpGet]
//        //[Route("customers/balances")]
//        //[Role("Affiliate,Business,Personal,Employee")]
//        //[Permission(Feature_Vaults, Permission_view, Customer_App)]
//        //public async Task<IActionResult> GetCustomerBalances()
//        //{

//        //    try
//        //    {
//        //        _logger.Information(DashBoardLoggers.GetCustomerBalancesExecutionStarted);
//        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
//        //        return Ok(await _dashBoardApplicationService.GetCustomerBalances(customerId));
//        //    }
//        //    catch (DomainException ex)
//        //    {
//        //        var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//        //        _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//        //        throw new DomainException(ex.Message);
//        //    }
//        //    catch (ExchangeSystemException ex)
//        //    {
//        //        var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
//        //        _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
//        //        throw new ExchangeSystemException(ex.Message);
//        //    }
//        //}




//    }
//}