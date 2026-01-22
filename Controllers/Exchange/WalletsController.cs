using Core.API.Modules.Wallet.ViewModel;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Wallet.AppicationService;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using NeoBankContainers.Services.Core.API.Modules.Wallet.ViewModel;
using Yellowblock.OtherParties;
using Yellowblock.Utils;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class WalletsController : Controller
    {
        private readonly IWalletApplicationService _walletAppService;
        private readonly ILogger _logger;

        public WalletsController(IWalletApplicationService walletAppService, ILogger logger)
        {
            _walletAppService = walletAppService;
            _logger = logger;
        }

        #region Using Wallets

        #region Crypto

        [HttpGet("v1/vaults/crypto")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
      //  [ValidateRedisCache(Key = "customerid:v1/vaults/crypto", TtlSeconds = 86400)]
        public async Task<IActionResult> DepositWallets()
        {
            _logger.Verbose(WalletLoggers.VaultsCryptoExectionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.Wallets(customerId, "depositcrypto");
            return Ok(result);
        }

        [HttpGet("v1/vaults/wallets/{assetCode}/crypto/deposit")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetDepositCrypto( string assetCode)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Verbose(WalletLoggers.CryptoWalletsByAssetCodeExecutionStarted, assetCode, customerId);
            return Ok(await _walletAppService.CryproDetails(assetCode, customerId, null, "depositcrypto"));
        }

        [HttpGet("v1/deposit/crypto/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> DepositCryptoTransactions([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(WalletLoggers.DepositCryptoTransactionsExecting);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetTransactions(customerId, "deposit", "crypto", null);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/m/deposit/crypto/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> DepositCryptoTransaction([DataSourceRequest] DataSourceRequest request, string currency)
        {
            _logger.Verbose(WalletLoggers.DepositCryptoTransactionsExecting);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetTransactions(customerId, "deposit", "crypto", currency);
            return Ok(result.ToDataSourceResult(request));
        }

        //[HttpPost("v1/vault")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //public async Task<ActionResult<string>> SaveVault(Vault saveMerchant)
        //{
        //    _logger.Verbose(WalletLoggers.SaveVaultsExecutionStarted, saveMerchant);
        //    if (!ModelState.IsValid)
        //    {
        //        _logger.Warning(WalletLoggers.SaveVaultModelValidations);
        //        return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        //    }
        //    var appName = CommonConnection.Env == "WEB3" ? "Web3Payments" : "Payments";
        //    var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //    var result = await _walletAppService.SaveMerchant(saveMerchant, appName, customerId);
        //    return Ok(result);
        //}

        [HttpGet("v1/vaults/wallets/{assetCode}/crypto/withdraw")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetCryptoNetworks( string assetCode)
        {
            _logger.Verbose(WalletLoggers.GetCryptoNetworksByassetCodeExecutionStarted, assetCode);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _walletAppService.CryproDetails(assetCode, customerId, null,"withdrawcrypto"));
        }

        [HttpPost("v1/withdraw/crypto/fee")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult> CryptoConfirm([FromBody] Crypto cryptoConfirm)
        {
            _logger.Verbose(WalletLoggers.WithdrawCryptoConfirmexecutionstarted, cryptoConfirm);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _walletAppService.cryptoConfirm(cryptoConfirm, customerId));
        }

        [HttpPost("v1/withdraw/crypto")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //[RedisCacheEvict("customerid:v1/payouts/crypto/merchant")]
        public async Task<ActionResult> CryptoWithdraw([FromBody] Crypto cryptoViewModel)
        {
            _logger.Verbose(WalletLoggers.CryptoWithdrawExecutionstarted, cryptoViewModel);
            if (!ModelState.IsValid)
            {
                _logger.Warning(WalletLoggers.CryptoWithdrawModelErrors, string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
                return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
            }
            string ipAddress = null;
            // 1.Check X - Forwarded - For(if behind proxy)
            var forwardedHeader = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedHeader))
            {
                // X-Forwarded-For can contain multiple IPs, take the first one
                ipAddress = forwardedHeader.Split(',').First().Trim();
            }
            else if (HttpContext.Connection?.RemoteIpAddress != null)
            {
                // 2. Use RemoteIpAddress
                var remoteIp = HttpContext.Connection.RemoteIpAddress;

                if (remoteIp.IsIPv4MappedToIPv6)
                {
                    remoteIp = remoteIp.MapToIPv4();
                }
            }
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _walletAppService.CryptoWithdraw(cryptoViewModel, "Exchange", customerId, ipAddress));
        }

        [HttpGet("v1/withdraw/crypto/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WithdrawCryptoTransactions([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(WalletLoggers.WithdrawCryptoTransactionsExectionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetTransactions(customerId, "withdraw", "crypto", null);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/m/withdraw/crypto/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WithdrawCryptoTransaction([DataSourceRequest] DataSourceRequest request, string currency)
        {
            _logger.Verbose(WalletLoggers.WithdrawCryptoTransactionsExectionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetTransactions(customerId, "withdraw", "crypto", currency);
            return Ok(result.ToDataSourceResult(request));
        }




        //mlm tranactions

        [HttpGet("v1/wallets/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WalletTransactions([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(WalletLoggers.WithdrawCryptoTransactionsExectionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetWalletTransactions(customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        #endregion Crypto

        #region Fiat

        [HttpGet("v1/wallets/fiat")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> DepositFiatVaults()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Verbose(WalletLoggers.DepositFiatVaultsExectionstarted);
            var result = await _walletAppService.GetDepositFiatVaults(customerId, "DEPOSITFIAT");
            return Ok(result);
        }

        [HttpGet("v1/wallets/withdraw/fiat")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WithdrawFiatVaults()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Verbose(WalletLoggers.DepositFiatVaultsExectionstarted);
            var result = await _walletAppService.GetDepositFiatVaults(customerId, "WITHDRAWFIAT");
            return Ok(result);
        }

        [HttpGet("v1/wallets/{currency}/fiat/deposit")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> DepositCurrencyBanks(string currency)
        {
            _logger.Verbose(WalletLoggers.GetMerchantDepositandWithdrawDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.DepositCurrencyBanks(customerId, currency, "depositfiat");
            return Ok(result);
        }

        [HttpGet("v1/deposit/fiat/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> DepositFiatTransactions([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(WalletLoggers.DepositFiatTransactionsExectionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetTransactions(customerId, "deposit", "fiat", null);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/m/deposit/fiat/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> DepositFiatTransaction([DataSourceRequest] DataSourceRequest request, string currency)
        {
            _logger.Verbose(WalletLoggers.DepositFiatTransactionsExectionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetTransactions(customerId, "deposit", "fiat", currency);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/withdraw/wallets/{id}/fiat")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WithdrawDetails(Guid id)
        {
            _logger.Verbose(WalletLoggers.GetMerchantDepositandWithdrawDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.WithdrawCurrency(customerId, id, "withdrawfiat");
            return Ok(result);
        }

        [HttpPost("v1/withdraw/fiat/fee")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> FiatSummary(Fiat withdrawalModel)
        {
            _logger.Verbose(WalletLoggers.WithdrawFiatSummaryExecutionStarted, withdrawalModel);

            return Ok(await _walletAppService.FiatSummary(withdrawalModel, PermissionAuthrization.fetchCustomerData().CustomerId));
        }

        [HttpPost("v1/withdraw/fiat")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //[RedisCacheEvict("customerid:v1/payouts/fiat/merchant")]
        public async Task<IActionResult> WithdrawFiat(Fiat model)
        {
            _logger.Verbose(WalletConstant.WithdrawalFiatObject, model);
            if (ModelState.IsValid)
            {
                string ipAddress = null;
                // 1.Check X - Forwarded - For(if behind proxy)
                var forwardedHeader = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
                if (!string.IsNullOrEmpty(forwardedHeader))
                {
                    // X-Forwarded-For can contain multiple IPs, take the first one
                    ipAddress = forwardedHeader.Split(',').First().Trim();
                }
                else if (HttpContext.Connection?.RemoteIpAddress != null)
                {
                    // 2. Use RemoteIpAddress
                    var remoteIp = HttpContext.Connection.RemoteIpAddress;

                    if (remoteIp.IsIPv4MappedToIPv6)
                    {
                        remoteIp = remoteIp.MapToIPv4();
                    }
                }
                _logger.Warning(WalletLoggers.WithdrawalFiatExecutionStarted, model);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _walletAppService.WithdrawFiatData(model, customerId, ipAddress));
            }
            _logger.Error("WihdrwalFiat validation filed", model);
            return BadRequest(string.Join("; ", ModelState.Values
               .SelectMany(x => x.Errors)
               .Select(x => x.ErrorMessage)));
        }

        [HttpGet("v1/withdraw/fiat/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WithdrawFiatTransactions([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(WalletLoggers.WithdrawFiatTransactionsExectionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetTransactions(customerId, "withdraw", "fiat", null);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/m/withdraw/fiat/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WithdrawFiatTransaction([DataSourceRequest] DataSourceRequest request, string currency)
        {
            _logger.Verbose(WalletLoggers.WithdrawFiatTransactionsExectionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.GetTransactions(customerId, "withdraw", "fiat", currency);
            return Ok(result.ToDataSourceResult(request));
        }
        [HttpGet("v1/customers/{customerId}/wallets")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CustomerWallets([DataSourceRequest] DataSourceRequest request, Guid customerId)
        {
            var result = await _walletAppService.CustomerWallets(customerId);
            return Ok(result.ToDataSourceResult(request));
        }
        [HttpGet("v1/admin/customers/{customerId}/wallets")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminCustomerWallets([DataSourceRequest] DataSourceRequest request, Guid customerId)
        {
            var result = await _walletAppService.CustomerWallets(customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/vaults/kpi")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //[ValidateRedisCache(Key = "{customerid}:vaults:kpi", TtlSeconds = 1800)]
        public async Task<IActionResult> GetCustomerBalances()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _walletAppService.GetCustomerBalances(customerId));
        }

        [HttpGet("v2/vaults/kpi")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //[ValidateRedisCache(Key = "{customerid}:vaults:kpi", TtlSeconds = 1800)]
        public async Task<IActionResult> GetCustomerWalletBalances()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _walletAppService.GetCustomerWalletBalances(customerId));
        }

        #endregion Fiat

        #region DeposiFiat

        [HttpGet("v1/admin/fiat/deposit")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult CustomerDetailsByRefrence(string reference)
        {
            _logger.Verbose(WalletConstant.Deposit_Fiat_AccountByRefrence, reference);
            return Ok(_walletAppService.GetCustomerDetailsByRefrence(reference));
        }

        [HttpPost("v1/admin/fiat/deposit")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminDepositfiat(DepositFiat adminDepositFiat)
        {
            _logger.Verbose(WalletLoggers.AdminDepositfiatExecutionStarted, adminDepositFiat);
            string ipAddress = null;
            // 1.Check X - Forwarded - For(if behind proxy)
            var forwardedHeader = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedHeader))
            {
                // X-Forwarded-For can contain multiple IPs, take the first one
                ipAddress = forwardedHeader.Split(',').First().Trim();
            }
            else if (HttpContext.Connection?.RemoteIpAddress != null)
            {
                // 2. Use RemoteIpAddress
                var remoteIp = HttpContext.Connection.RemoteIpAddress;

                if (remoteIp.IsIPv4MappedToIPv6)
                {
                    remoteIp = remoteIp.MapToIPv4();
                }
            }
            return Ok(await _walletAppService.SaveDepositFiat(adminDepositFiat, ipAddress));
        }

        [HttpPut("v1/admin/fiat/deposit")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateDepositFiat([FromBody] DepositFiat adminDepositFiat)
        {
            _logger.Verbose(WalletLoggers.UpdateDepositFiatExecutionStarted, adminDepositFiat);
            return Ok(await _walletAppService.UpdateDepositFiat(adminDepositFiat));
        }

        [HttpPut("v1/admin/fiat/deposit/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> DepositFiatStateChnage(DepositFiatState depositFiatStateChnage, string action)  //need to change viewmodel
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            DepositFiatState result = null;
            _logger.Verbose(WalletLoggers.FiatDepositStatechangeExecutionStarted);
            if (action != null && action.ToLower() == "deposit fiat")
                result = await _walletAppService.DepositFiat(depositFiatStateChnage, action);
            else if (action != null && action.ToLower() == "withdraw fiat")
                result = await _walletAppService.WithdrawFiat(depositFiatStateChnage, action ?? "");

            else if (action != null && (action.ToLower() == "payout fiat" || action.ToLower() == "payout crypto"))
                result = await _walletAppService.PayOutFiat(depositFiatStateChnage, action ?? "");

            else if (action != null && (action.ToLower() == "deposit crypto"))
                result = await _walletAppService.DepositCryptoStateChange(depositFiatStateChnage);

            else if (action != null && (action.ToLower() == "withdraw crypto"))
                result = await _walletAppService.WithdrawCryptoStateChange(depositFiatStateChnage, customerId);

            return Ok(result);
        }

        [HttpPut("v1/admin/Crypto/deposit/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> DepositcryptoStateChnage(DepositFiatState depositCryptoStateChnage)  //need to change viewmodel
        {
            _logger.Verbose(WalletLoggers.CryptoDepositStatechangeExecutionStarted, depositCryptoStateChnage);
            return Ok(await _walletAppService.DepositCrypto(depositCryptoStateChnage));

        }

        [HttpGet("v1/admin/customers/{id}/deposit/banks")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult AdminDepositBanksByCurrency(string bankName, Guid id)
        {
            _logger.Verbose(WalletLoggers.AdminDepositBanksByCurrencyExecutionStarted, id, bankName);
            return Ok(_walletAppService.GetBanksByCurrency(bankName, id));
        }

        [HttpGet("v1/admin/fiat/deposits/fee/estimate")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CalculateCommission(Guid bankId, decimal grossAmount, Guid customerId)
        {
            _logger.Verbose(WalletLoggers.AdminDepositFiatCommissionCalculationStated, bankId, grossAmount);
            return Ok(await _walletAppService.CalculateCommission(customerId, bankId, grossAmount));
        }

        [HttpGet("v1/Fiat/Deposit/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFiatDepositById(Guid id)
        {
            _logger.Verbose(WalletLoggers.GetFiatDepositByIdExecutionStarted, id);
            return Ok(await _walletAppService.GetDepositssById(id));
        }

        [HttpGet("v1/admin/Fiat/Deposit/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetAdminFiatDepositById(Guid id)
        {
            _logger.Verbose(WalletLoggers.GetFiatDepositByIdExecutionStarted, id);
            return Ok(await _walletAppService.GetDepositssById(id));
        }

        [HttpGet("v1/admin/wallets/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetAdminWallets(Guid id)
        {
            _logger.Verbose(WalletLoggers.GetFiatDepositByIdExecutionStarted, id);
            return Ok(await _walletAppService.GetAdminWallets(id));
        }

        [HttpGet("v1/admin/wallets/{id}/transactions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetAdminWalletTransactions(Guid id)
        {
            _logger.Verbose(WalletLoggers.GetFiatDepositByIdExecutionStarted, id);
            return Ok(await _walletAppService.GetAdminWalletTransactions(id));
        }

        #endregion DeposiFiat

        [HttpGet("v1/summary/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //[ValidateRedisCache(Key = "{customerid}:vaults:summary", TtlSeconds = 1800)]
        public async Task<IActionResult> GetTransactionsLineGraph(int? days)
        {
            _logger.Verbose(WalletLoggers.TransactionsLineGraphMethodExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var transactionsGraph = await _walletAppService.TransactionsLineGraph(customerId, days);
            return Ok(transactionsGraph);
        }

        [HttpPost("v1/wallets/rewards")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<ActionResult<string>> SaveLoyaltyRewardWallet(RewardWallet rewardWallet)
        {
            _logger.Verbose(WalletLoggers.SaveRewardExecutionStarted, rewardWallet);
            _logger.Debug(WalletLoggers.SaveRewardExecutionStarted, rewardWallet);
            if (!ModelState.IsValid)
            {
                _logger.Warning(WalletLoggers.SaveRewardConversionModelValidationFailed, ModelState);
                return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
            }
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.SaveLoyaltyRewardWallet(customerId, rewardWallet);
            _logger.Information(WalletLoggers.SaveRewardExecutionStarted, rewardWallet);
            return Ok(result);
        }
        [HttpPut("v1/admin/depositfiat/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> DepositFiatStateChange(DepositFiatState depositFiatState)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Verbose(WalletLoggers.FiatDepositStatechangeExecutionStarted);
            return Ok(await _walletAppService.ChangeDepositFiatState(depositFiatState));
        }
        #endregion Using Wallets

        #region Commented Contoller

        //[AllowAnonymous]
        //[HttpPost("v1/Arcana/Withdraw/Crypto")]
        //public async Task<ActionResult> ArcanaWithdrawCrypto([FromBody] SendCryptoDto transactionViewModel)
        //{
        //    _logger.Verbose(WalletConstant.WithdrawCrypto_Execution_Started, transactionViewModel);
        //    _logger.Debug(WalletConstant.Validating_WithdrawCrypto, transactionViewModel);

        //    if (!ModelState.IsValid)
        //    {
        //        _logger.Error(WalletConstant.Invalid_WithdrawCrypto_Received, transactionViewModel);
        //        return BadRequest(ModelState);

        //    }

        //    _logger.Information(WalletConstant.WithdrawCrypto_Execution_Started, transactionViewModel);
        //    return Ok(await _walletAppService.ArcanaCryptoWithdraw(transactionViewModel));
        //}

        //[HttpGet("v1/{walletCode}/balance")]
        //public async Task<ActionResult> AvailableBalance(string walletCode)
        //{
        //    try
        //    {
        //        _logger.Information(WalletLoggers.AvailableBalanceExecutionStarted, walletCode);
        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        var appName = CommonConnection.Env == "WEB3" ? "Web3Payments" : "Payments";
        //        return Ok(await _walletAppService.AvailableBalance(walletCode, customerId, appName));
        //    }
        //    catch (DomainException ex)
        //    {
        //        var additionalProperties = new { ErrorCode = ErrorCode.AvailableBalance };
        //        _logger.Error(WalletLoggers.Error_Occured_In_Get_Available_Balance, ex, additionalProperties);
        //        throw new DomainException(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        var additionalProperties = new { ErrorCode = ErrorCode.AvailableBalance };
        //        _logger.Error(WalletLoggers.Error_Occured_In_Get_Available_Balance, ex, additionalProperties);
        //        throw new ExchangeSystemException(ex.Message);
        //    }
        //}

        //        [HttpGet("v1/DashBoard/WalletInfo")]
        //        public async Task<ActionResult> DashBoardWalletInfo()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDashBoardWallets);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DashBoardWalletInfo(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/DashBoard/M/WalletInfo")]
        //        public async Task<ActionResult> MDashBoardWalletsInfo()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDashBoardWallets);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.MDashBoardWalletsInfo(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/WalletInfo")]
        //        public async Task<ActionResult> DashBoardWallets()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.DashBoardWallets_Method_Request_Came_In_Controller);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DashBoardWallets(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/MetafWalletInfo")]
        //        public async Task<ActionResult> MetafDashBoardWallets()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.MetafDashBoardWallets_Method_Request_Came_In_Controller);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.MetafDashBoardWallets(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/CryptoWallets")]
        //        public async Task<ActionResult> CryptoWalletDetails()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CryptoWalletDetails_Method_Request_Came_In_Controller);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.CryptoWalletDetails(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //            catch (CustomerStateDomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new CustomerStateDomainException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Deposit/CryptoWallets")]
        //        public async Task<ActionResult> DepositCryptoWallets()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.DepositCryptoWallets_Method_Request_Came_In_Controller);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCryptoWallets(customerId, WalletConstant.exchange));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //            catch (CustomerStateDomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new CustomerStateDomainException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Withdraw/CryptoWallets")]
        //        public async Task<ActionResult> WithdrawCryptoWallet()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerWithdrawCryptoWallets);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.WithdrawCryptoWallet(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //            catch (CustomerStateDomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new CustomerStateDomainException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/DepositCrypto/{coinCode}/{netWork}")]
        //        public async Task<ActionResult> DepositCrypto(string coinCode, string netWork)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.CustomerDepositCrypto(customerId, coinCode, netWork));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/WithdrawCrypto/{walletCode}/{netWork}/{merchantId?}")]
        //        public async Task<ActionResult> WithdrawCrypto(string walletCode, string netWork, Guid? merchantId = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerWithdrawCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.WithdrawCrypto(customerId, walletCode, netWork, merchantId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Customerstatus")]
        //        public async Task<ActionResult> customerstatus()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.Customerstatusloggingtime);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.Customerstatus(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }
        //        /// <summary>
        //        /// Getting All Crypto Coins Based On CustomerId
        //        /// </summary>
        //        /// <param name="type"></param>
        //        /// <returns>commonWalletModels</returns>
        //        /// <exception cref="ExchangeDomainException"></exception>
        //        /// <exception cref="ExchangeSystemException"></exception>
        //        //[HttpGet]
        //        //[Route("Coins/{appName}")]
        //        [HttpGet("v1/Coins/{appName}")]
        //        public IActionResult Coins(string appName = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CoinsTracePointExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(_walletAppService.Coins(customerId, "Crypto", appName));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/FiatCoins/{appName}")]
        //        public IActionResult FiatCoins(string appName)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CoinsTracePointExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(_walletAppService.Coins(customerId, "Fiat", appName));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        #region Digital Bank

        //        [HttpGet("v1/Deposit/ExchangeFiat")]
        //        public async Task<ActionResult> DepositExchangeFiat()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositExchangeFiatWallets);
        //                return Ok(await _walletAppService.DepositExchangeFiat());
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Deposit };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Deposit };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Deposit/ExchangeFiat/CustomerBanks/{Currency}")]
        //        public async Task<ActionResult> DepositExchangeFiatCustomerBanks(string Currency)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositExchangeFiatWallets);
        //                return Ok(await _walletAppService.DepositExchangeFiatCustomerBanks(Currency));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Deposit };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Deposit };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Deposit/ExchangeFiat/Bank/{bankid}")]
        //        public async Task<ActionResult> DepositBankData(Guid bankid)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositExchangeFiatBanks);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositBankData(bankid, customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Deposit };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Deposit };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Deposit/ExchangeCryptoWallets/{appName}")]
        //        public async Task<ActionResult> ExchangeCryptoWallets(string appName = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWallets);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCryptoWallets(customerId, appName));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/DepositCrypto/Exchange/{coinCode}/{netWork}")]
        //        public async Task<ActionResult> DepositCryptoExchange(string coinCode, string netWork)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCrypto(customerId, coinCode, netWork));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //#nullable enable

        //        [HttpGet("v1/Vaults/DepositCrypto/Exchange/{coinCode}/{netWork}/{merchantId?}/{actiontype?}")]
        //        public async Task<ActionResult> VaultsDepositCryptoExchange(string coinCode, string netWork, Guid? merchantId = null, string? actiontype = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCrypto(customerId, coinCode, netWork, merchantId, actiontype));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        #endregion

        //        #region Digitalbank Withdraw

        //        [HttpGet("v1/Exchange/FiatWallets/{appName?}")]
        //        public async Task<ActionResult> ExchangeFiatWallets(string? appName = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletLoggers.ExchangeFiatWalletsExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.ExchangeFiatWallets(customerId, appName, WalletConstant.fiat));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInExchangeFiatWallets, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInExchangeFiatWallets, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/PayoutFiat/{walletcode}/{network}/{actiontype}")]
        //        public async Task<ActionResult> PayoutFiatWallets(string walletcode, string network, string actiontype)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletLoggers.ExchangeFiatWalletsExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.GetPayoutFiatWallets(customerId, walletcode, network, actiontype));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInGetPayoutFiatWallets, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInGetPayoutFiatWallets, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Exchange/WithdrawCryptoWallets/{appName?}")]
        //        public async Task<ActionResult> CryptoExchangeWallets(string? appName = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletLoggers.ExchangeFiatWalletsExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.CryptoExchangeWallets(customerId, appName, WalletConstant.Crypto));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInExchangeFiatWallets, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInExchangeFiatWallets, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Wallets/WithdrawCryptoWallets/{appName?}")]
        //        public async Task<ActionResult> CryptoWalletsWallets(string? appName = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletLoggers.ExchangeFiatWalletsExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.CryptoExchangeWallets(customerId, appName, WalletConstant.Crypto));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInExchangeFiatWallets, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInExchangeFiatWallets, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Payments/FiatWallets")]
        //        public async Task<ActionResult> PaymentsFiatWallets()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletLoggers.ExchangeFiatWalletsExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.ExchangeFiatWallets(customerId, WalletConstant.exchange, WalletConstant.fiat));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInExchangeFiatWallets, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.ExchangeFiatWallets };
        //                _logger.Error(WalletLoggers.ErrorOccuredInExchangeFiatWallets, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/M/Bank/FiatWallets")]
        //        public async Task<ActionResult> BankFiatWallets()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.MemberFiatExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.ExchangeFiatWallets(customerId, "bank", WalletConstant.fiat));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Exchange/WithdrawFiat/CustomerBanks/{Currency}")]
        //        public async Task<ActionResult> WithdrawFiatCustomerBanks(string Currency)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletLoggers.WithdrawFiatCustomerBanksExecutionStarted);
        //                return Ok(await _walletAppService.DepositExchangeFiatCustomerBanks(Currency));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.WithdrawFiatCustomerBanks };
        //                _logger.Error(WalletLoggers.ErrorOccuredInWithdrawFiatCustomerBanks, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.WithdrawFiatCustomerBanks };
        //                _logger.Error(WalletLoggers.ErrorOccuredInWithdrawFiatCustomerBanks, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Exchange/PayeeLu/{currency}")]
        //        public async Task<IActionResult> GetPayeeLu(string currency)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletLoggers.GetPayeeLuExecutionStarted, currency);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.GetPayeeLu(customerId, currency));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.GetPayeeLu };
        //                _logger.Error(WalletLoggers.ErrorOccuredInGetPayeeLuExecution, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.GetPayeeLu };
        //                _logger.Error(WalletLoggers.ErrorOccuredInGetPayeeLuExecution, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Payments/Payees/{type}/{currency}/{network}/{search}/{appName}")]
        //        public async Task<IActionResult> PayOutPayeeLu(string type, string currency, string search, string appName, string network = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletLoggers.GetPayeeLuExecutionStarted, currency);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.PayOutPayeeLu(customerId, type, currency, search, appName, network));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.GetPayeeLu };
        //                _logger.Error(WalletLoggers.ErrorOccuredInGetPayeeLuExecution, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.GetPayeeLu };
        //                _logger.Error(WalletLoggers.ErrorOccuredInGetPayeeLuExecution, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Exchange/CryptoWallets/{appName?}")]
        //        public async Task<ActionResult> WithdrawCryptoWallets(string? appName = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.MemberCryptoWithdrawalCryptowalletsExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.WithdrawCryptoWallets(customerId, appName));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (Exception ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Exchange/Crypto/WalletDetails/{WalletId}")]
        //        public async Task<ActionResult> WithdrawCryptoWalletDetails(Guid WalletId)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.MemberCryptoWithdrawalCryptoBasedOnwalletCodeExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.WithdrawCryptoWalletDetails(customerId, WalletId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (Exception ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpPost("v1/PayOutFiat/Summary")]
        //        public async Task<ActionResult> PayOutFiat(CryptoToFiatConfirmDto cryptoToFiatConfirmDto)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.WithdrawCryptoConfirmSave, cryptoToFiatConfirmDto);
        //                cryptoToFiatConfirmDto.CustomerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.PayOutFiat(cryptoToFiatConfirmDto, "PayOutFiat"));
        //            }
        //            catch (DomainException ex)
        //            {
        //                _logger.Error(ex.Message);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.Error("400 status code " + ex.Message);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpPost("v1/PayOutCrypto/Summary")]
        //        public async Task<ActionResult> PayOutCrypto(CryptoToFiatConfirmDto cryptoToFiatConfirmDto)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.WithdrawCryptoConfirmSave, cryptoToFiatConfirmDto);
        //                cryptoToFiatConfirmDto.CustomerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.PayOutFiat(cryptoToFiatConfirmDto, "PayOutCrypto"));
        //            }
        //            catch (DomainException ex)
        //            {
        //                _logger.Error(ex.Message);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.Error("400 status code " + ex.Message);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/M/TotalWalletAmount")]
        //        public async Task<ActionResult> TotalWalletAmount()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.TotalWalletAmountExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.WalletAmount(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (Exception ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        #endregion

        //        #region Walltes

        //        //[HttpPost("v1/Wallets/Crypto/Confirm")]
        //        //public async Task<ActionResult> WalletsCryptoConfirm([FromBody] CryptoConfirm cryptoConfirm)
        //        //{
        //        //    try
        //        //    {
        //        //        _logger.Information(WalletConstant.WithdrawCryptoConfirmSave, cryptoConfirm);
        //        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        //        return Ok(await _walletAppService.cryptoConfirm(cryptoConfirm, customerId));//need to check appname
        //        //    }
        //        //    catch (DomainException ex)
        //        //    {
        //        //        _logger.Error(ex.Message);
        //        //        throw new DomainException(ex.Message);
        //        //    }
        //        //    catch (Exception ex)
        //        //    {
        //        //        _logger.Error("400 status code " + ex.Message);
        //        //        throw new ExchangeSystemException(ex.Message);
        //        //    }
        //        //}

        //        [HttpGet("v1/Walltes/CryptoWallets/{appName?}")]
        //        public async Task<ActionResult> CryptoWithdrawWallets(string? appName = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.MemberCryptoWithdrawalCryptowalletsExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.WithdrawCryptoWallets(customerId, appName));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (Exception ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Wallet/CryptoWallet/{appName?}")]
        //        public async Task<ActionResult> CryptoWithdrawWallet(string? appName = null)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.MemberCryptoWithdrawalCryptowalletsExecutionStarted);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.WithdrawCryptoWallet(customerId, appName));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (Exception ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Withdraw };
        //                _logger.Error(WalletConstant.LogError, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Wallets/Deposit/ExchangeCryptoWallets")]
        //        public async Task<ActionResult> WalletsExchangeCryptoWallets()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWallets);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCryptoWallets(customerId, WalletConstant.wallets));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Wallets/DepositCrypto/Exchange/{coinCode}/{netWork}")]
        //        public async Task<ActionResult> WalletsDepositCryptoExchange(string coinCode, string netWork)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCrypto(customerId, coinCode, netWork));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/AddWallets/DepositCrypto/{coinCode}/{netWork}")]
        //        public async Task<ActionResult> AddWalletsDepositCrypto(string coinCode, string netWork)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCrypto(customerId, coinCode, netWork));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpPost("v1/AddWallet/DepositCrypto")]
        //        public async Task<ActionResult> AddWalletDepositCrypto(AddWallets wallets)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork, wallets.CustomerId);
        //                Depositnetwork depositnetwork = new Depositnetwork();
        //                return Ok(await _walletAppService.AddWalletDepositCrypto(wallets, depositnetwork));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets, CustomerId = wallets.CustomerId };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets, CustomerId = wallets.CustomerId };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Wallets/DepositCrypto")]
        //        public async Task<ActionResult> DepositCryptoWalletsLU()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCryptoWalletsLU(customerId, WalletConstant.Wallets));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Wallets/DepositCrypto/{coin}")]
        //        public async Task<ActionResult> DepositCryptoWalletsNetworkLU(string coin)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCryptoWalletsNetworkLU(customerId, coin, WalletConstant.Wallets));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Wallets/DepositCrypto/{coinCode}/{netWork}")]
        //        public async Task<ActionResult> DepositCryptowallests(string coinCode, string netWork)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.DepositCrypto(customerId, coinCode, netWork));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        #endregion Walltes

        //        #region Arcana
        //        [HttpGet]
        //        [Route("Arcana/Wallets/Deposit/ExchangeCryptoWallets/{CustomerId}")]
        //        public async Task<ActionResult> ArcanaExchangeCryptoWallets(Guid CustomerId)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWallets, CustomerId);
        //                return Ok(await _walletAppService.DepositCryptoWallets(CustomerId, "Web3"));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets, CustomerId = CustomerId };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets, CustomerId = CustomerId };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet]
        //        [Route("Arcana/DepositCrypto/Exchange/{customerId}/{coinCode}/{netWork}")]
        //        public async Task<ActionResult> ArcanaDepositCrypto(Guid customerId, string coinCode, string netWork)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.CustomerDepositCryptoWalletsandNetwork, customerId);
        //                return Ok(await _walletAppService.DepositCrypto(customerId, coinCode, netWork));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets, CustomerId = customerId };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets, CustomerId = customerId };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        #endregion

        //        [HttpGet("v1/Customer/CardBalance")]
        //        public async Task<ActionResult> CustomerCardBalance()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.Customerstatusloggingtime);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.CustomerCardBalance(customerId));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Customer/EstimateWithdrawFee/{walletId}/{amount}")]
        //        public async Task<ActionResult> EstimateWithdrawFee(Guid walletId, decimal? amount)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.Customerstatusloggingtime);
        //                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //                return Ok(await _walletAppService.EstimateWithdrawFee(customerId, walletId, amount));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Admin/Exchange/{customerId}/{walletcode}")]
        //        public async Task<ActionResult> AdminExchange([DataSourceRequest] DataSourceRequest request, Guid customerId, string walletcode)
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.ExchangeWalletController, walletcode);
        //                var result = await _walletAppService.AdminExchange(customerId, walletcode);
        //                return Ok(result.ToDataSourceResult(request));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets, Wallet = walletcode };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.Wallets };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        [HttpGet("v1/Admin/WalletCode")]
        //        public async Task<ActionResult> GetWalletCodeLookUp()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.GetWalletCodeStartedinController);
        //                var data = await _walletAppService.WalletCodeLookup(null);
        //                return Ok(data);
        //            }
        //            catch (DomainException ex)
        //            {
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                throw new ExchangeSystemException(ex.Message);
        //            }

        //        }

        //        [HttpGet("v1/Admin/CryptoCodesLu")]
        //        public async Task<ActionResult> GetCryptoCodesLookUp()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.GetWalletCodeStartedinController);
        //                var data = await _walletAppService.CryptoCodesLookUp();
        //                return Ok(data);
        //            }
        //            catch (DomainException ex)
        //            {
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                throw new ExchangeSystemException(ex.Message);
        //            }

        //        }

        //        [HttpGet("v1/Admin/FiatCodesLu")]
        //        public async Task<ActionResult> GetFiatCodesLookUp()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.GetWalletCodeStartedinController);
        //                var data = await _walletAppService.FiatCodesLookUp(null);
        //                return Ok(data);
        //            }
        //            catch (DomainException ex)
        //            {
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                throw new ExchangeSystemException(ex.Message);
        //            }

        //        }

        //        [HttpGet("v1/BankAccounts/WalletCode")]
        //        public async Task<ActionResult> BankAccountsWalletCodeLookUp()
        //        {
        //            try
        //            {
        //                _logger.Information(WalletConstant.GetWalletCodeStartedinController);
        //                var data = await _walletAppService.WalletCodeLookup("Fiat");
        //                return Ok(data);
        //            }
        //            catch (DomainException ex)
        //            {
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                throw new ExchangeSystemException(ex.Message);
        //            }

        //        }

        //        [HttpGet("v1/BankAccounts/{customerId}/{walletCode}")]

        //        public async Task<IActionResult> BankAccounts([DataSourceRequest] DataSourceRequest request, Guid customerId, string walletCode)
        //        {
        //            PermissionAuthrization.CheckAuthrization(Feature_BankAccounts, Permission_view, Admin_App);
        //            try
        //            {
        //                _logger.Information(WalletConstant.BankAccountsGridExecutionStarted, customerId, walletCode);
        //                var result = await _walletAppService.BankAccounts(customerId, walletCode);
        //                return Ok(result.ToDataSourceResult(request));
        //            }
        //            catch (DomainException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.BankAccount };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new DomainException(ex.Message);
        //            }
        //            catch (ExchangeSystemException ex)
        //            {
        //                var additionalProperties = new { ErrorCode = ErrorCode.BankAccount };
        //                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
        //                throw new ExchangeSystemException(ex.Message);
        //            }
        //        }

        //        //[HttpGet]
        //        //[Route("vaults/wallets/{actiontype?}")]    // need to change as vaults/wallets/{actiontype?}
        //        //[Role("Affiliate,Business,Personal,Employee")]
        //        //[Permission(Feature_Vaults, Permission_view, Customer_App)]
        //        //public async Task<IActionResult> Wallets(string? actiontype = null) //wallets
        //        //{
        //        //    try
        //        //    {
        //        //        _logger.Information(WalletLoggers.GetMerchantDepositandWithdrawDetails_Execution_Started);
        //        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        //        var result = await _walletAppService.Wallets(customerId, actiontype); //wallets
        //        //        return Ok(result);
        //        //    }
        //        //    catch (DomainException ex)
        //        //    {
        //        //        var additionalProperties = new { ErrorCode = ErrorCode.GetMerchantDetails };
        //        //        _logger.Error(WalletLoggers.ErrorOccuredInGetMerchantDepositandWithdrawDetails, ex, additionalProperties);
        //        //        throw new DomainException(ex.Message);
        //        //    }
        //        //    catch (ExchangeSystemException ex)
        //        //    {
        //        //        var additionalProperties = new { ErrorCode = ErrorCode.GetMerchantDetails };
        //        //        _logger.Error(WalletLoggers.ErrorOccuredInGetMerchantDepositandWithdrawDetails, ex, additionalProperties);
        //        //        throw new ExchangeSystemException(ex.Message);
        //        //    }
        //        //}

        //        //[HttpGet("v1/customers/balances")]
        //        //[Role("Affiliate,Business,Personal,Employee")]

        //        //public async Task<IActionResult> GetCustomerBalances()
        //        //{
        //        //    try
        //        //    {
        //        //        _logger.Information(DashBoardLoggers.GetCustomerBalancesExecutionStarted);
        //        //        var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //        //        return Ok(await _walletAppService.GetCustomerBalances(customerId));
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

        #endregion Commented Contoller

        #region DashBoardGrphs

        [HttpGet("v1/admin/wallets/kpi")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> ExchangeDashboardkpi()
        {
            _logger.Verbose(WalletLoggers.DashboardkpiMethodExecutionStarted);
            return Ok(await _walletAppService.Dashboardkpi());
        }

        [HttpGet("v1/admin/wallets/summary/fiat")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetExchangeFiatBalancesBarGraph()
        {
            _logger.Verbose(WalletLoggers.FiatBalancesBarGraphMethodExecutionStarted);
            return Ok(await _walletAppService.FiatBalancesBarGraph());
        }

        [HttpGet("v1/admin/wallets/summary/crypto")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetExchangeCryptoBalancesPieChart()
        {
            _logger.Verbose(WalletLoggers.CryptoBalancesPieChartMethodExecutionStarted);
            return Ok(await _walletAppService.CryptoBalancesPieChart());
        }

        [HttpGet("v1/admin/wallets/summary/transactions")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetExchangeTransactionsLineGraph(string year)
        {
            _logger.Verbose(WalletLoggers.TransactionsLineGraphMethodExecutionStarted, year);
            var transactionsGraph = await _walletAppService.ValutsTransactionsLineGraph(year);
            return Ok(transactionsGraph);
        }

        #endregion

        [HttpPost("TwoFactorAuthenticationURL")]
        public async Task<ActionResult> TwoFactorAuthenticationURL(WithdrawTranscation transactionViewModel)
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _walletAppService.TwoFactorAuthenticationURL(customerId, transactionViewModel));
        }


        [AllowAnonymous]
        [HttpGet("TwoFactorAuthenticationCodeState")]
        public async Task<ActionResult> TwoFactorAuthenticationURL(string Code, string State)
        {
            return Ok(await _walletAppService.TwoFactorAuthenticationURLCode(Code, State));
        }

        [HttpGet("v1/admin/vaults/wallets/crypto")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CryptoWallets([DataSourceRequest] DataSourceRequest request, Guid customerId)
        {
            _logger.Information(WalletConstant.CryptoWalletsMethodStartedInWalletsController);
            var result = await _walletAppService.CryptoWallets(customerId, "crypto");
            _logger.Information(WalletConstant.CryptoWalletsMethodCompletedInWalletsController, customerId, result);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/vaults/wallets/fiat")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> FiatWallets([DataSourceRequest] DataSourceRequest request, Guid customerId)
        {
            _logger.Information(WalletConstant.FiatWalletsMethodStartedInWalletsController);
            var result = await _walletAppService.FiatWallets(customerId, "fiat");
            _logger.Information(WalletConstant.FiatWalletsMethodCompletedInWalletsController, customerId, result);
            return Ok(result.ToDataSourceResult(request));
        }

        #region fiatpaymentlinks
        [HttpGet("v1/wallets/{search}/fiat/paymentlinks")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> FiatPaymentLinks([DataSourceRequest] DataSourceRequest request, string search)
        {
            _logger.Information(WalletConstant.FetchingPayInsWithSearch);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.FiatPaymentLinks(customerId, search);
            _logger.Information(WalletConstant.FetchingPayInsWithSearch);
            return Ok(result);
        }

        [HttpGet("v1/wallets/{currency}/fiat/bank/deposit")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> BankDeposits(string currency)
        {
            _logger.Verbose(WalletLoggers.GetMerchantDepositandWithdrawDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.BankDeposits(customerId, currency, "banks");
            return Ok(result);
        }

        [HttpGet("v1/wallets/{productId}/details")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> WalletDetails(Guid productId)
        {
            _logger.Verbose(WalletLoggers.GetMerchantDepositandWithdrawDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _walletAppService.WalletDetails(customerId, productId);
            return Ok(result);
        }
        #endregion fiatpaymentlinks




        [HttpGet("v1/amin/dashboard/kpi")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> DashboardKPI()
        {
            var result = await _walletAppService.GetProviderBalances();

            return Ok(result);
        }


        [AllowAnonymous]
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("v1/admin/custodian/wallets")]
        public async Task<IActionResult> walletsBalances()
        {
            var result = await _walletAppService.WalletsProviderBalances();
            return Ok(result);
        }

        [HttpGet]
        [Route("v1/admin/wallets/crypto/{WalletId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerCryptoWalletData(Guid WalletId)
        {
            _logger.Verbose(WalletLoggers.CustomerCryptoWalletDataStarted, WalletId);
            return Ok(await _walletAppService.GetCustomerCryptWalletData(WalletId));
        }

    }
}