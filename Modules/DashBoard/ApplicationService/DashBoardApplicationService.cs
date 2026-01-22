using Kendo.Mvc.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NeoBankContainers.Services.Core.API.Modules.Common.Context;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Context;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Infra;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using NeoBankContainers.Services.Core.API.WrapperModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System.Data;
using System.Globalization;
using Yellowblock.OtherParties;
using Yellowblock.OtherParties.Services;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using Yellowblock.Utils.ViewModel;
using static Yellowblock.Utils.CoinApiGeckoCache;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ApplicationService
{
    public class DashBoardApplicationService : IDashBoardApplicationService
    {
        private readonly ILogger _logger;
        private readonly DashBoardContext _dashBoardContext;
        private readonly CommonContext _commonContext;
        private readonly IMemoryCache _cache;
        private static string CoinGeckokey = DashBoardLoggerConstants.coins;
        private readonly IProviderService _providerService;

        public DashBoardApplicationService(ILogger logger, DashBoardContext dashBoardContext, IMemoryCache cache, CommonContext commonContext, IProviderService providerService)
        {
            _dashBoardContext = dashBoardContext;
            _commonContext = commonContext;
            _logger = logger;
            _cache = cache;
            _providerService = providerService;
        }

        private readonly CoinApiGeckoCache _getCoinGeckoCache = new();
        private readonly CurrencyConversion _currencyConversion = new();
        private readonly ExchangeRates _exchangeRates = new();

        #region DashBoard Wallets

        public async Task<List<DashBoardModel>> DashBoardCryptoWallets(Guid customerId, string appName, string currencyType)
        {
            try
            {
                _logger.Information(DashBoardLoggers.MemberCryptoExecutionInsideCheckingStarted, customerId);
                var customerwallets = _dashBoardContext.CustomerWallets.Where(a => a.CustomerId == customerId
                && a.CurrencyType != null && a.CurrencyType.ToLower() == currencyType.ToLower()
              && (a.AppName != null ? a.AppName.ToLower().Contains(appName.ToLower()) : true)).AsQueryable();

                var customerwalletmasterquery = _dashBoardContext.CustomerWalletMasterEntities
                    .Where(a => a.CustomerId == customerId
                        && a.Type != null && a.Type.ToLower() == currencyType.ToLower())
                    .AsQueryable();

                var customerwalletmaster = await customerwalletmasterquery.ToListAsync();
                List<CoinGecokCache> data = _getCoinGeckoCache.CoinGeckoCache(_cache, CoinGeckokey);
                List<CoinGecokCache> coins;
                KpiModel KpiModel;
                CoinGecko(out coins, out KpiModel);

                var customerWalletList = (from ccm in customerwalletmaster
                                          join cw in customerwallets on ccm.Id equals cw.WalletId
                                          join pro in _dashBoardContext.productsEntities.AsQueryable()
                                          on cw.ProductId equals pro.Id
                                          select new { ccm, cw, pro }).GroupBy(x => x.ccm.CurrencyCode).Select(group => group.FirstOrDefault()).ToList();
                List<DashBoardModel> dashBoardModel = (from mwallets in customerWalletList
                                                       select new DashBoardModel()
                                                       {
                                                           Id = mwallets.ccm.Id,
                                                           WalletCode = mwallets.ccm.CurrencyCode,
                                                           Avilable = mwallets.ccm.Type.ToLower() == DashBoardLoggerConstants.crypto ? SetCrypto(mwallets.ccm.Available ?? 0.0M) : SetFiat(mwallets.ccm.Available ?? 0.0M),
                                                           CustomerId = mwallets.ccm.CustomerId,
                                                           Logo = mwallets.cw.Logo,
                                                           Recorder = mwallets.cw.Recorder,
                                                           ConvertedValue = SetFiat(CoinAPICryptoInCurrency(coins, mwallets.ccm.CurrencyCode, mwallets.ccm.Available ?? 0)),
                                                           percent_change_1h = SetFiat(Convert.ToDecimal(data.FirstOrDefault(x => x.symbol == mwallets.ccm.CurrencyCode)?.price_change_percentage_24h ?? 0)),
                                                       }).OrderBy(a => a.WalletCode).ToList();

                _logger.Information(DashBoardLoggers.MemberCryptoExecutionAfterDone, customerId);
                return dashBoardModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, CustomerId = customerId };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, CustomerId = customerId };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<DashBoardModel>> DashBoardFiatWallets(Guid customerId, string appName, string currencyType)
        {
            try
            {
                _logger.Information(DashBoardLoggers.MemberCryptoExecutionInsideCheckingStarted, customerId);
                var customerwallets = _dashBoardContext.CustomerWallets
             .Where(a => a.CustomerId == customerId
                         && a.CurrencyType.ToLower() == currencyType.ToLower()
                         && (a.AppName != null ? a.AppName.ToLower().Contains(appName.ToLower()) : true))
             .AsQueryable();

                var customerwalletmasterquery = _dashBoardContext.CustomerWalletMasterEntities
                    .Where(a => a.CustomerId == customerId
                                && a.Type.ToLower() == currencyType.ToLower()).AsQueryable();

                var customerWalletList = await (from ccm in customerwalletmasterquery
                                                join cw in customerwallets
                                                on ccm.Id equals cw.WalletId into customerWalletGroup
                                                from cw in customerWalletGroup.DefaultIfEmpty()
                                                select new { ccm, cw })
                                .GroupBy(x => x.ccm.CurrencyCode)
                                .Select(group => group.FirstOrDefault())
                                .ToListAsync();

                List<DashBoardModel> dashBoardModel = (from mwallets in customerWalletList
                                                       select new DashBoardModel()
                                                       {
                                                           Id = mwallets.ccm.Id,
                                                           WalletCode = mwallets.ccm?.CurrencyCode,
                                                           Avilable = mwallets.ccm?.Type?.ToLower() == DashBoardLoggerConstants.crypto
                                               ? SetCrypto(mwallets.ccm.Available ?? 0.0M)
                                               : SetFiat(mwallets.ccm?.Available ?? 0.0M),
                                                           CustomerId = mwallets.ccm?.CustomerId ?? Guid.Empty,
                                                           Logo = mwallets.cw?.Logo, // Safe access with null checks
                                                           Recorder = mwallets.cw?.Recorder,
                                                       }).OrderBy(a => a.Recorder).ToList();

                _logger.Information(DashBoardLoggers.MemberCryptoExecutionAfterDone, customerId);
                return dashBoardModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, CustomerId = customerId };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, CustomerId = customerId };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<KpiModel> KPIWallet(Guid? customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.BuySellExchangeInsertingSellTracePointExecutedStarted);

                var appname = CommonConnection.Env == "WEB3DEV" ? "Web3Exchange" : "Exchange";
                List<CoinGecokCache> coins;
                KpiModel KpiModel;
                CoinGecko(out coins, out KpiModel);
                var companyWallets = await _dashBoardContext.CustomerWallets.Where(x => x.CustomerId == customerId && x.Type == appname).ToListAsync();
                CryptoandFiatData(coins, KpiModel, companyWallets);
                KpiModel.CryptoBalance = SetFiat(KpiModel.CryptoBalance ?? 0.0M);
                KpiModel.CryptoBTC = GetCurrencyInCrypto(DashBoardLoggerConstants.BTC, DashBoardLoggerConstants.USD, KpiModel.CryptoBalance ?? 0.0M);
                KpiModel.CryptoBTC = SetCrypto(KpiModel.CryptoBTC ?? 0.0M);
                KpiModel.FiatBalance = SetFiat(KpiModel.FiatBalance ?? 0.0M);
                KpiModel.FiatBTC = KpiModel.FiatBalance;
                return KpiModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.BuySell };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.BuySell };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private void CoinGecko(out List<CoinGecokCache> coins, out KpiModel KpiModel)
        {
            coins = _getCoinGeckoCache.CoinGeckoCache(_cache, CoinGeckokey);
            KpiModel = new();
        }

        private void CryptoandFiatData(List<CoinGecokCache> data, KpiModel KpiModel, List<CustomerWallet> companyWallets)
        {
            KpiModel.FiatBalance = 0.0M;
            KpiModel.CryptoBalance = 0.0M;
            foreach (var mwallet in companyWallets.Where(a => a.CurrencyType.ToLower() == WalletConstant.Fiat.ToLower()))
            {
                decimal? totalValueInEUR = _currencyConversion.CurrencyConverters(mwallet.Currency, CommonConnection.BaseCurrency, mwallet.Amount, _cache);
                KpiModel.FiatBalance += totalValueInEUR ?? 0.0M;
            }
            foreach (var item in companyWallets.Where(c => c.CurrencyType.ToLower() == WalletConstant.Crypto.ToLower()))
            {
                KpiModel.CryptoBalance += CoinAPICryptoInCurrency(data, item.Currency, item.Amount.Value);

                //for web3 Non-Custodial
                if (item.Currency == "YBT")
                {
                    KpiModel.CryptoBalance += 0.1m * item.Amount.Value;
                }
            }
        }

        public async Task<IQueryable<WalletTransaction>> Transactions(string txSource, Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.MemberDashBaordTransactioninServicesExecutionStarted, customerId);

                IQueryable<WalletTransaction> transactionsModels = (from transaction in _dashBoardContext.transactionEntities.AsQueryable()
                                                                    where transaction.CustomerId == customerId && transaction.TxSource.ToLower() == txSource.ToLower()
                                                                    && transaction.Status == 1
                                                                    select new WalletTransaction()
                                                                    {
                                                                        Id = transaction.Id,
                                                                        Date = transaction.CreatedDate,
                                                                        Code = transaction.TxType.ToLower() == DashBoardLoggerConstants.buy || transaction.TxType.ToLower() == DashBoardLoggerConstants.swap ? transaction.TxWallet + "/" + transaction.TxWith : transaction.TxType.ToLower() == DashBoardLoggerConstants.sell ? transaction.TxWith + "/" + transaction.TxWallet : transaction.TxWallet,
                                                                        State = transaction.State,
                                                                        //Amount = AmountTransactions(transaction.TxType, transaction.TxSubType, transaction.Amount ?? 0.0M, transaction.Volume ?? 0.0M),
                                                                        TxId = transaction.TxId,
                                                                    }).OrderByDescending(a => a.Date).AsQueryable();
                return await Task.FromResult(transactionsModels);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<WalletTransaction>> WalletDashBoardTransactions(string txSource, Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.WalletDashBaordTransactionExecutionStartedInService, customerId);
                var dashboardtransactions = await _dashBoardContext.transactionEntities.Where(x => x.TxSubType == WalletConstant.Crypto && (x.TxType == DashBoardLoggerConstants.Withdraw || x.TxType == DashBoardLoggerConstants.Deposit)).ToListAsync();
                IQueryable<WalletTransaction> transactionsModels = (from transaction in dashboardtransactions
                                                                    where transaction.CustomerId == customerId && transaction.TxSource == txSource
                                                                    && transaction.Status == 1
                                                                    select new WalletTransaction()
                                                                    {
                                                                        Id = transaction.Id,
                                                                        Date = transaction.CreatedDate,
                                                                        Code = transaction.TxWallet,
                                                                        State = transaction.State,
                                                                        //Amount = AmountTransactions(transaction.TxType, transaction.TxSubType, transaction.Amount ?? 0.0M, transaction.Volume ?? 0.0M),
                                                                        TxId = transaction.TxId,
                                                                    }).OrderByDescending(a => a.Date).AsQueryable();
                _logger.Information(DashBoardLoggers.WalletDashBaordTransactionExecutionCompleted);
                return transactionsModels;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private static string AmountTransactions(string type, string txsubtype, decimal? amount, decimal? volume)
        {
            string Amount = string.Empty;
            string typeLower = type.ToLower();
            string txsubtypeLower = txsubtype.ToLower();

            // Handle sell transaction
            if (typeLower == DashBoardLoggerConstants.sell)
            {
                return FormatSellTransaction(amount, volume);
            }

            // Handle buy transaction
            if (typeLower == DashBoardLoggerConstants.buy)
            {
                return FormatBuyTransaction(amount, volume);
            }

            // Handle swap transaction
            if (typeLower == DashBoardLoggerConstants.swap)
            {
                return FormatSwapTransaction(amount, volume);
            }

            // Handle deposit or withdraw transactions
            if (typeLower == DashBoardLoggerConstants.deposit || typeLower == DashBoardLoggerConstants.withdraw)
            {
                return FormatDepositWithdrawTransaction(typeLower, txsubtypeLower, amount, volume);
            }

            // Default case
            return FormatFiat(amount ?? 0.0M);
        }

        private static string FormatSellTransaction(decimal? amount, decimal? volume)
        {
            string cryptoAmount = SetCrypto(volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            string fiatAmount = SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            return $"{cryptoAmount}/{fiatAmount}";
        }

        private static string FormatBuyTransaction(decimal? amount, decimal? volume)
        {
            string fiatAmount = SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            string cryptoAmount = SetCrypto(volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            return $"{fiatAmount}/{cryptoAmount}";
        }

        private static string FormatSwapTransaction(decimal? amount, decimal? volume)
        {
            string cryptoAmount = SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            string volumeAmount = SetCrypto(volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            return $"{cryptoAmount}/{volumeAmount}";
        }

        private static string FormatDepositWithdrawTransaction(string type, string txsubtype, decimal? amount, decimal? volume)
        {
            if (type == DashBoardLoggerConstants.deposit)
            {
                return txsubtype == DashBoardLoggerConstants.fiat
                    ? SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')
                    : SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else // withdraw
            {
                return txsubtype == DashBoardLoggerConstants.fiat
                    ? SetFiat(volume ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')
                    : SetCrypto(volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
        }

        private static string FormatFiat(decimal amount)
        {
            return SetFiat(amount).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
        }

        #endregion DashBoard Wallets

        #region Mobile Calls

        public async Task<CustomerDashBoardWallets> DashboardCustomerWallets(Guid customerId)
        {
            try
            {
                CustomerDashBoardWallets customerDashBoardWallets = new CustomerDashBoardWallets();
                var customerExchangeWallets = await _dashBoardContext.CustomerWallets.Where(a => a.CustomerId == customerId).ToListAsync();
                customerDashBoardWallets.BaseCurrency = CommonConnection.BaseCurrency;

                customerDashBoardWallets.CryptoAmount = SetCrypto(customerExchangeWallets.Where(a => a.Type.ToLower() == DashBoardLoggerConstants.exchange.ToLower() && a.Provider.ToLower() == DashBoardLoggerConstants.fireblocks.ToLower()).Sum(a => a.Amount).Value);
                customerDashBoardWallets.CardsAmount = SetFiat(customerExchangeWallets.Where(a => a.Type.ToLower() == DashBoardLoggerConstants.cards.ToLower() && a.Provider.ToLower() == DashBoardLoggerConstants.hyperPay.ToLower()).Sum(a => a.Amount).Value);
                customerDashBoardWallets.BankAmount = SetFiat(customerExchangeWallets.Where(a => a.Type.ToLower() == DashBoardLoggerConstants.banks.ToLower() && a.Provider.ToLower() == DashBoardLoggerConstants.openpayd.ToLower()).Sum(a => a.Amount).Value);
                customerDashBoardWallets.CryptoCount = customerExchangeWallets.Count(a => a.Type.ToLower() == DashBoardLoggerConstants.exchange.ToLower() && a.Provider.ToLower() == DashBoardLoggerConstants.fireblocks.ToLower());
                customerDashBoardWallets.CardsCount = customerExchangeWallets.Count(a => a.Type.ToLower() == DashBoardLoggerConstants.cards.ToLower() && a.Provider.ToLower() == DashBoardLoggerConstants.hyperPay.ToLower());
                customerDashBoardWallets.AccountsCount = customerExchangeWallets.Count(a => a.Type.ToLower() == DashBoardLoggerConstants.banks.ToLower() && a.Provider.ToLower() == DashBoardLoggerConstants.openpayd.ToLower());
                customerDashBoardWallets.TotalAccounts = SetFiat((customerDashBoardWallets.CryptoAmount ?? 0.0M) + (customerDashBoardWallets.CardsAmount ?? 0.0M) + (customerDashBoardWallets.BankAmount ?? 0.0M));
                return customerDashBoardWallets;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public IQueryable<DashboardTransactions> CustomerDashboardTransactions(Guid customerId)
        {
            var transactions = new List<DashboardTransactions>   {
                new DashboardTransactions
                             {
                                 Title = DashBoardLoggerConstants.DepositCrypto,
                                 Amount = 100.50m,
                                 DateTime = DateTime.Parse("2024-03-15 10:30:00"),
                                 State = DashBoardLoggerConstants.Completed,
                                 WalletCode = DashBoardLoggerConstants.USDT,
                                 TransactionId = Guid.NewGuid()
                             },
                             new DashboardTransactions
                             {
                                 Title = DashBoardLoggerConstants.WithdrawalFiat,
                                 Amount = 50.75m,
                                 DateTime = DateTime.Parse("2024-03-14 15:45:00"),
                                 State = DashBoardLoggerConstants.Pending,
                                 WalletCode = DashBoardLoggerConstants.EUR,
                                  TransactionId = Guid.NewGuid()
                             },
                             new DashboardTransactions
                             {
                                 Title = DashBoardLoggerConstants.WithdrawalCrypto,
                                 Amount = 78.56m,
                                 DateTime = DateTime.Parse("2024-03-14 15:45:00"),
                                 State = DashBoardLoggerConstants.Approved,
                                 WalletCode = DashBoardLoggerConstants.BTC,
                                  TransactionId = Guid.NewGuid()
                             },
                             new DashboardTransactions
                             {
                                       Title = DashBoardLoggerConstants.DepositFiat,
                                       Amount = 78.56m,
                                       DateTime = DateTime.Parse("2024-03-14 15:45:00"),
                                       State = DashBoardLoggerConstants.Approved,
                                       WalletCode = DashBoardLoggerConstants.USD
                               },
                              };
            return transactions.AsQueryable();
        }

        #endregion Mobile Calls

        #region Private Methods

        private static decimal CoinAPICryptoInCurrency(List<CoinGecokCache> coins, string walletCode, decimal cryptovalue)
        {
            decimal coinvalue = coins.Where(x => x.symbol == walletCode).Select(v => v.current_price).FirstOrDefault();
            return Convert.ToDecimal(coinvalue) * cryptovalue;
        }

        public static decimal SetCrypto(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 8 ? v2.Remove(8).TrimEnd('0') : v2.TrimEnd('0');
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            return value;
        }

        private decimal GetCurrencyInCrypto(string coin, string currency, decimal currencyAmount)
        {
            string rate = null;
            try
            {
                PollySharpService _pollySharpService = new PollySharpService(_logger);
                rate = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "api/Ticker/Kraken.Public.GetFiatToCryptoTickerValue?price=" + currencyAmount + "&from=" + currency + "&to=" + coin + "").Result;
                if (!string.IsNullOrEmpty(rate))
                {
                    return Convert.ToDecimal(rate);
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                _logger.Information(ex.Message);
                throw;
            }
        }

        public static decimal SetFiat(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 2 ? v2.Remove(2) : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            return value;
        }

        public Task<CustomerCryptoWallets> CryptoDashBaordWallets(Guid customerId)
        {
            try
            {
                CustomerCryptoWallets customerCryptoWallets = new CustomerCryptoWallets();
                return Task.FromResult(customerCryptoWallets);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public IQueryable<CryptoTransactions> CustomerCryptoTransactions(Guid customerId, string TxSubType, string type, string search)
        {
            try
            {
                _logger.Information(DashBoardLoggers.MemberDashBaordTransactioninServicesExecutionStarted, customerId);

                var transactions = (from transaction in _dashBoardContext.transactionEntities
                                    where transaction.CustomerId == customerId && transaction.TxSubType == TxSubType && (type.ToLower() != "all" ? transaction.TxType.ToLower() == type : true) && transaction.Status == (int)RecordStatus.Active
                                    && (search != null && search != "null" ? transaction.TxId.ToLower().Contains(search.ToLower()) : true)
                                    select new CryptoTransactions()
                                    {
                                        Id = transaction.Id,
                                        CustomerId = transaction.CustomerId,
                                        TxType = transaction.TxType,
                                        Date = transaction.CreatedDate,

                                        WalletCode = transaction.TxType.ToLower() == "buy" ? transaction.TxWith : transaction.TxWallet,
                                        State = transaction.State,
                                        Amount = transaction.Volume,
                                        Type = transaction.TxSubType,
                                        TxId = transaction.TxId,
                                    }).OrderByDescending(x => x.Date).AsQueryable();
                return transactions;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<UserAccountSummery> BankDashboardSummary(Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.BankDashBaordTransactionExecutionStarted, customerId);
                var summery = await _dashBoardContext.CustomerWallets.Where(x => x.CustomerId == customerId && x.Type == "Bank").FirstOrDefaultAsync();
                var banTransactions = await _dashBoardContext.transactionEntities.Where(x => x.CustomerId == customerId && x.TxSource == "Bank").ToListAsync();
                if (summery != null)
                {
                    var useAccountSummery = new UserAccountSummery()
                    {
                        Id = summery.Id,
                        Currency = summery.Currency,
                        SavingAmount = banTransactions.Where(x => x.State == "Approved").Sum(x => x.Amount),
                        DepositAmount = banTransactions.Where(x => x.State != "Approved" && x.TxType == "Deposit").Sum(x => x.Amount),
                    };
                    _logger.Information(DashBoardLoggers.BankDashboardSummaryExecutionCompleted);
                    return useAccountSummery;
                }
                else
                {
                    throw new DomainException("customer doesn't existed!");
                }
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<BankTransactions>> BankDashBoardTransactions(Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.BankDashBaordTransactioninServicesExecutionStarted, customerId);
                IQueryable<BankTransactions> transactionsModels = (from transaction in _dashBoardContext.transactionEntities.AsQueryable()
                                                                   where transaction.CustomerId == customerId && transaction.TxSource == DashBoardLoggerConstants.Bank
                                                                   select new BankTransactions()
                                                                   {
                                                                       Id = transaction.Id,
                                                                       TxId = transaction.TxId,
                                                                       CustomerId = transaction.CustomerId,
                                                                       Date = transaction.CreatedDate,
                                                                       WalletCode = transaction.TxWallet,
                                                                       Value = transaction.Volume,
                                                                       Type = transaction.TxType,
                                                                       Status = transaction.State,
                                                                   }).OrderByDescending(a => a.Date).AsQueryable();
                _logger.Information(DashBoardLoggers.BankDashBaordTransactioninExecutionCompleted);
                return await Task.FromResult(transactionsModels);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        #endregion Private Methods

        public async Task<IDictionary<string, List<JsonDto>>> DaysLu(string name)
        {
            try
            {
                _logger.Information(DashBoardLoggers.DaysLuExecutionStarted, name);
                var configurationList = await _commonContext.configurationsListEntities.FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower());
                var daysLUData = JsonConvert.DeserializeObject<IDictionary<string, List<JsonDto>>>(configurationList.JsonData);
                _logger.Information(DashBoardLoggers.DaysLuExecutionCompleted);
                return daysLUData;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, Name = name };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInDaysLu, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, Name = name };
                _logger.Error(DashBoardLoggers.ErrorOccurredInDaysLu, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<Graph>> DashBoardGraph(Guid customerId, string type, string days)
        {
            try
            {
                _logger.Information(DashBoardLoggers.DashBoardGraphExecutionStarted, customerId, type, days);

                DateTime startDate = days.ToLower() switch
                {
                    DashBoardLoggerConstants.SevenDays => DateTime.UtcNow.AddDays(-7),
                    DashBoardLoggerConstants.ThirtyDays => DateTime.UtcNow.AddDays(-30),
                    DashBoardLoggerConstants.NintyDays => DateTime.UtcNow.AddDays(-90),
                    _ => throw new ArgumentException(DashBoardLoggerConstants.InvalidTypeExpectedValuesAre7Days30Days90Days)
                };
                var query = from livegraph in _dashBoardContext.LiveBaseGraphEntities
                            where livegraph.CustomerId == customerId && (type.ToLower() == "payments" ?
                            livegraph.Type.ToLower() == "payin" || livegraph.Type.ToLower() == "payout" :
                            livegraph.Type.ToLower() == type.ToLower()) && livegraph.CreatedDate >= startDate
                            orderby livegraph.CreatedDate
                            select new
                            {
                                livegraph.CreatedDate,
                                livegraph.AmountInUSD,
                                livegraph.AmountInBTC
                            };

                var result = await query.ToListAsync();

                var graph = new Graph
                {
                    labels = result.OrderBy(x => x.CreatedDate).Select(x => x.CreatedDate.ToString("MM/dd")).ToList(),
                    values1 = result.OrderBy(x => x.CreatedDate).Select(x => x.AmountInUSD).ToList(),
                    values2 = result.OrderBy(x => x.CreatedDate).Select(x => (decimal)x.AmountInBTC).ToList()
                };
                _logger.Information(DashBoardLoggers.DashBoardGraphExecutionCompleted);
                return new List<Graph> { graph };
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, CustomerId = customerId };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashBoardGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, CustomerId = customerId };
                _logger.Error(DashBoardLoggers.ErrorOccurredInDashBoardGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<KpiModel> WalletsKPI(Guid? customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.BuySellExchangeInsertingSellTracePointExecutedStarted);
                List<CoinGecokCache> coins;
                KpiModel KpiModel;
                CoinGecko(out coins, out KpiModel);
                var companyWallets = await _dashBoardContext.CustomerWallets.Where(x => x.CustomerId == customerId && x.Type == DashBoardLoggerConstants.Wallets && x.CurrencyType == "Crypto").ToListAsync();
                CryptoandFiatData(coins, KpiModel, companyWallets);
                KpiModel.CryptoBalance = SetFiat(KpiModel.CryptoBalance ?? 0.0M);
                KpiModel.CryptoBTC = GetCurrencyInCrypto(DashBoardLoggerConstants.BTC, DashBoardLoggerConstants.USD, KpiModel.CryptoBalance ?? 0.0M);
                KpiModel.CryptoBTC = SetCrypto(KpiModel.CryptoBTC ?? 0.0M);
                return KpiModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.BuySell };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.BuySell };
                _logger.Error(DashBoardLoggerConstants.LogError, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<TransactionsGraphModel> TransactionsLineGraph(string type, string year)
        {
            _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStartedInService, year);
            try
            {
                var transactionsGraphModel = new TransactionsGraphModel
                {
                    TransactionsModels = new List<TransactionTypeModel>()
                };

                if (type == "Exchange")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetMonthlyTransactionSummaryWithUSDConversion]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@TxSource", type);
                            command.Parameters.AddWithValue("@Year", int.Parse(year));

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var results = new List<dynamic>();

                                while (await reader.ReadAsync())
                                {
                                    results.Add(new
                                    {
                                        Month = reader.GetInt32(reader.GetOrdinal("Month")),
                                        TxType = reader.GetString(reader.GetOrdinal("TxType")),
                                        TotalAmountInUSD = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD"))
                                    });
                                }

                                var groupedResultss = new List<TransactionTypeModel>{
    new TransactionTypeModel
    {
        Name = "Deposit",
        ColorByPoint = false,
        Color = "#71D875",
        Data = new List<MonthlyTransactionsModel>
        {
            new MonthlyTransactionsModel { Name = "July", YAxis = 3500.00, Color = "#28A745" },
            new MonthlyTransactionsModel { Name = "August", YAxis = 4200.00, Color = "#71D875" },
            new MonthlyTransactionsModel { Name = "September", YAxis = 3800.00, Color = "#007BFF" },
            new MonthlyTransactionsModel { Name = "October", YAxis = 4100.00, Color = "#8B4513" },
            new MonthlyTransactionsModel { Name = "November", YAxis = 3900.00, Color = "#8A2BE2" },
            new MonthlyTransactionsModel { Name = "December", YAxis = 4500.00, Color = "#FF0000" }
        }
    },    new TransactionTypeModel
    {
        Name = "Withdraw",
        ColorByPoint = false,
        Color = "#E6BEFF",
        Data = new List<MonthlyTransactionsModel>
        {
            new MonthlyTransactionsModel { Name = "July", YAxis = 8000.00, Color = "#28A745" },
            new MonthlyTransactionsModel { Name = "August", YAxis = 9200.00, Color = "#FF5733" },
            new MonthlyTransactionsModel { Name = "September", YAxis = 8700.00, Color = "#71D875" },
            new MonthlyTransactionsModel { Name = "October", YAxis = 9100.00, Color = "#E6BEFF" },
            new MonthlyTransactionsModel { Name = "November", YAxis = 8900.00, Color = "#8B4513" },
            new MonthlyTransactionsModel { Name = "December", YAxis = 9400.00, Color = "#FF0000" }
        }
    }
};

                                transactionsGraphModel.TransactionsModels = groupedResultss.Select(g => new TransactionTypeModel
                                {
                                    Name = g.Name,
                                    ColorByPoint = g.ColorByPoint,
                                    Data = g.Data.Select(d => new MonthlyTransactionsModel
                                    {
                                        Name = d.Name,
                                        YAxis = d.YAxis,
                                        Color = d.Color
                                    }).ToList(),
                                    Color = g.Color
                                }).ToList();
                            }
                        }
                    }
                }

                if (type == "Bank")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetMonthlyTransactionSummaryWithUSDConversion]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@TxSource", type);
                            command.Parameters.AddWithValue("@Year", int.Parse(year));

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var results = new List<dynamic>();

                                while (await reader.ReadAsync())
                                {
                                    results.Add(new
                                    {
                                        Month = reader.GetInt32(reader.GetOrdinal("Month")),
                                        TxType = reader.GetString(reader.GetOrdinal("TxType")),
                                        TotalAmountInUSD = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD"))
                                    });
                                }

                                var transactionTypes = new Dictionary<string, string>
                {
                    { "Deposit", "#71D875" },
                    { "Withdraw", "#E6BEFF" },
                    { "Exchange Wallet Transfer", "#D1FFFC" }
                };

                                var groupedResults = results
                                    .GroupBy(r => r.TxType)
                                    .Select(g => new
                                    {
                                        Name = g.Key,
                                        ColorByPoint = false,
                                        Data = g.Select(x => new
                                        {
                                            Name = GetMonthName(x.Month),
                                            YAxis = (double)x.TotalAmountInUSD,
                                            Color = transactionTypes.ContainsKey(g.Key) ? transactionTypes[g.Key] : "#000000"
                                        }).ToList(),
                                        Color = transactionTypes.ContainsKey(g.Key) ? transactionTypes[g.Key] : "#000000"
                                    })
                                    .ToList();

                                transactionsGraphModel.TransactionsModels = groupedResults
                                    .Select(g => new TransactionTypeModel
                                    {
                                        Name = g.Name,
                                        ColorByPoint = g.ColorByPoint,
                                        Data = g.Data.Select(d => new MonthlyTransactionsModel
                                        {
                                            Name = d.Name,
                                            YAxis = d.YAxis,
                                            Color = d.Color
                                        }).ToList(),
                                        Color = g.Color
                                    }).ToList();
                            }
                        }
                    }
                }

                if (type == "Wallets")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetMonthlyTransactionSummaryWithUSDConversion]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@TxSource", type);
                            command.Parameters.AddWithValue("@Year", int.Parse(year));

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var results = new List<dynamic>();

                                while (await reader.ReadAsync())
                                {
                                    results.Add(new
                                    {
                                        Month = reader.GetInt32(reader.GetOrdinal("Month")),
                                        TxType = reader.GetString(reader.GetOrdinal("TxType")),
                                        TotalAmountInUSD = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD"))
                                    });
                                }

                                var transactionTypes = new Dictionary<string, string>
                {
                    { "Deposit", "#71D875" },
                    { "Withdraw", "#E6BEFF" }
                };

                                var groupedResults = results
                                    .GroupBy(r => r.TxType)
                                    .Select(g => new
                                    {
                                        Name = g.Key,
                                        ColorByPoint = false,
                                        Data = g.Select(x => new
                                        {
                                            Name = GetMonthName(x.Month),
                                            YAxis = (double)x.TotalAmountInUSD,
                                            Color = transactionTypes.ContainsKey(g.Key) ? transactionTypes[g.Key] : "#000000"
                                        }).ToList(),
                                        Color = transactionTypes.ContainsKey(g.Key) ? transactionTypes[g.Key] : "#000000"
                                    })
                                    .ToList();

                                transactionsGraphModel.TransactionsModels = groupedResults
                                    .Select(g => new TransactionTypeModel
                                    {
                                        Name = g.Name,
                                        ColorByPoint = g.ColorByPoint,
                                        Data = g.Data.Select(d => new MonthlyTransactionsModel
                                        {
                                            Name = d.Name,
                                            YAxis = d.YAxis,
                                            Color = d.Color
                                        }).ToList(),
                                        Color = g.Color
                                    }).ToList();
                            }
                        }
                    }
                }

                if (type == "Cards")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetMonthlyTransactionSummaryWithUSDConversion]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@TxSource", type);
                            command.Parameters.AddWithValue("@Year", int.Parse(year));

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var results = new List<dynamic>();

                                while (await reader.ReadAsync())
                                {
                                    results.Add(new
                                    {
                                        Month = reader.GetInt32(reader.GetOrdinal("Month")),
                                        TxType = reader.GetString(reader.GetOrdinal("TxType")),
                                        TotalAmountInUSD = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD")),
                                        Action = reader["Action"].ToString()
                                    });
                                }

                                // Define color mappings
                                var transactionTypeColors = new Dictionary<string, string>
                {
                    { "send", "#71D875" },
                    { "receive", "#E064FF" },
                    { "Topup", "#28A745" },
                    { "Consume", "#2d68ff" },
                    { "First Recharge", "#FF0000" },
                    { "Refund", "#FFD700" }
                };

                                var groupedResults = new List<TransactionTypeModel>
{
    new TransactionTypeModel
    {
        Name = "Topup",
        ColorByPoint = false,
        Color = transactionTypeColors["Topup"],
        Data = new List<MonthlyTransactionsModel>
        {
            new MonthlyTransactionsModel { Name = "July", YAxis = 50000, Color = transactionTypeColors["Topup"] },
            new MonthlyTransactionsModel { Name = "August", YAxis = 60000, Color = transactionTypeColors["Topup"] },
            new MonthlyTransactionsModel { Name = "September", YAxis = 70000, Color = transactionTypeColors["Topup"] },
            new MonthlyTransactionsModel { Name = "October", YAxis = 45000, Color = transactionTypeColors["Topup"] },
            new MonthlyTransactionsModel { Name = "November", YAxis = 55000, Color = transactionTypeColors["Topup"] },
            new MonthlyTransactionsModel { Name = "December", YAxis = 55000, Color = transactionTypeColors["Topup"] }
        }
    },
    new TransactionTypeModel
    {
        Name = "Consume",
        ColorByPoint = false,
        Color = transactionTypeColors["Consume"],
        Data = new List<MonthlyTransactionsModel>
        {
            new MonthlyTransactionsModel { Name = "July", YAxis = 40000, Color = transactionTypeColors["Consume"] },
            new MonthlyTransactionsModel { Name = "August", YAxis = 70000, Color = transactionTypeColors["Consume"] },
            new MonthlyTransactionsModel { Name = "September", YAxis = 50000, Color = transactionTypeColors["Consume"] },
                 new MonthlyTransactionsModel { Name = "October", YAxis = 45000, Color = transactionTypeColors["Consume"] },
            new MonthlyTransactionsModel { Name = "November", YAxis = 55000, Color = transactionTypeColors["Consume"] },
            new MonthlyTransactionsModel { Name = "December", YAxis = 55000, Color = transactionTypeColors["Consume"] }
        }
    },
    new TransactionTypeModel
    {
        Name = "Refund",
        ColorByPoint = false,
        Color = transactionTypeColors["Refund"],
        Data = new List<MonthlyTransactionsModel>
        {
            new MonthlyTransactionsModel { Name = "July", YAxis = 1500, Color = transactionTypeColors["Refund"] },
            new MonthlyTransactionsModel { Name = "August", YAxis = 1900, Color = transactionTypeColors["Refund"] },
            new MonthlyTransactionsModel { Name = "September", YAxis = 2500, Color = transactionTypeColors["Refund"] },
            new MonthlyTransactionsModel { Name = "October", YAxis = 2500, Color = transactionTypeColors["Refund"] },
            new MonthlyTransactionsModel { Name = "November", YAxis = 3500, Color = transactionTypeColors["Refund"] },
            new MonthlyTransactionsModel { Name = "December", YAxis = 4500, Color = transactionTypeColors["Refund"] }
        }
    },
    new TransactionTypeModel
    {
        Name = "First Recharge",
        ColorByPoint = false,
        Color = transactionTypeColors["First Recharge"],
        Data = new List<MonthlyTransactionsModel>
        {
            new MonthlyTransactionsModel { Name = "July", YAxis = 2000, Color = transactionTypeColors["First Recharge"] },
            new MonthlyTransactionsModel { Name = "August", YAxis = 2500, Color = transactionTypeColors["First Recharge"] },
            new MonthlyTransactionsModel { Name = "September", YAxis = 500, Color = transactionTypeColors["First Recharge"] },
            new MonthlyTransactionsModel { Name = "October", YAxis = 700, Color = transactionTypeColors["First Recharge"] },
            new MonthlyTransactionsModel { Name = "November", YAxis = 300, Color = transactionTypeColors["First Recharge"] },
            new MonthlyTransactionsModel { Name = "December", YAxis = 300, Color = transactionTypeColors["First Recharge"] },
        }
    }
};

                                // Assign to the model
                                transactionsGraphModel.TransactionsModels = groupedResults;
                            }
                        }
                    }
                }
                if (type == "Payments")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetMonthlyTransactionSummaryWithUSDConversion]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@TxSource", type);
                            command.Parameters.AddWithValue("@Year", int.Parse(year));

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var results = new List<dynamic>();

                                while (await reader.ReadAsync())
                                {
                                    results.Add(new
                                    {
                                        Month = reader.GetInt32(reader.GetOrdinal("Month")),
                                        TxType = reader.GetString(reader.GetOrdinal("TxType")),
                                        TotalAmountInUSD = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD"))
                                    });
                                }

                                var groupedResults = new List<TransactionTypeModel>
{
    new TransactionTypeModel
    {
        Name = "PayIn",  // This corresponds to "Deposit"
        ColorByPoint = false,
        Color = "#71D875",  // Color for PayIn
        Data = new List<MonthlyTransactionsModel>
        {
            new MonthlyTransactionsModel { Name = "June", YAxis = 65000, Color = "#71D875" },
            new MonthlyTransactionsModel { Name = "July", YAxis = 60000, Color = "#E064FF" },
            new MonthlyTransactionsModel { Name = "August", YAxis = 70000, Color = "#28A745" },
            new MonthlyTransactionsModel { Name = "September", YAxis = 55000, Color = "#2d68ff" },
            new MonthlyTransactionsModel { Name = "October", YAxis = 65000, Color = "#FF0000" },
            new MonthlyTransactionsModel { Name = "November", YAxis = 60000, Color = "#71D875" },
            new MonthlyTransactionsModel { Name = "December", YAxis = 70000, Color = "#FFD700" }
        }
    },
    new TransactionTypeModel
    {
        Name = "PayOut",  // This corresponds to "Withdraw"
        ColorByPoint = false,
        Color = "#E6BEFF",  // Color for PayOut
        Data = new List<MonthlyTransactionsModel>
        {
          new MonthlyTransactionsModel { Name = "June", YAxis = 65000, Color = "#71D875" },
            new MonthlyTransactionsModel { Name = "July", YAxis = 60000, Color = "#E064FF" },
            new MonthlyTransactionsModel { Name = "August", YAxis = 70000, Color = "#28A745" },
            new MonthlyTransactionsModel { Name = "September", YAxis = 55000, Color = "#2d68ff" },
            new MonthlyTransactionsModel { Name = "October", YAxis = 65000, Color = "#FF0000" },
            new MonthlyTransactionsModel { Name = "November", YAxis = 60000, Color = "#71D875" },
            new MonthlyTransactionsModel { Name = "December", YAxis = 70000, Color = "#FFD700" }
        }
    }
};

                                transactionsGraphModel.TransactionsModels = groupedResults
                                    .Select(g => new TransactionTypeModel
                                    {
                                        Name = g.Name,
                                        ColorByPoint = g.ColorByPoint,
                                        Data = g.Data.Select(d => new MonthlyTransactionsModel
                                        {
                                            Name = d.Name,
                                            YAxis = d.YAxis,
                                            Color = d.Color
                                        }).ToList(),
                                        Color = g.Color
                                    }).ToList();
                            }
                        }
                    }
                    return transactionsGraphModel;
                }
                return transactionsGraphModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<PieChartBalancesModel> CryptoBalancesPieChart(string app, string currency)
        {
            try
            {
                _logger.Information(DashBoardLoggers.CryptoBalancesPieChartMethodExecutionStartedInService, app, currency);
                var pieChartBalancesModel = new PieChartBalancesModel
                {
                    CurrenciesModels = new List<CurrenciesModel>()
                };
                if (app == "exchange")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetBalancesByTypeAndYear]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@type", app);
                            command.Parameters.AddWithValue("@network", currency);

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var dataModels = new List<DataModel>();
                                var currencyColors = new Dictionary<string, string>
                                {
                                    { "ADA", "#CCF855" },
                                    { "ALGO", "#5FBC8A" },
                                    { "BCH", "#49B021" },
                                    { "BTC", "#7B8706" },
                                    { "DOGE", "#4515CD" },
                                    { "ETH", "#FA9978" },
                                    { "LTC", "#30B9B4" },
                                    { "MATIC", "#7C2FA1" },
                                    { "SOL", "#97F725" },
                                    { "USDC", "#9A14B8" },
                                    { "USDT", "#712BB1" },
                                    { "XLM", "#75D5D8" },
                                    { "XRP", "#F42169" }
                                };
                                while (await reader.ReadAsync())
                                {
                                    var currencyName = reader["currency"].ToString();
                                    var totalBalanceInUSD = Convert.ToDecimal(reader["TotalBalanceInUSD"]);
                                    // Retrieve the color from the dictionary, or use a default color if not found
                                    var color = currencyColors.ContainsKey(currencyName) ? currencyColors[currencyName] : "#000000"; // default to black
                                    dataModels.Add(new DataModel
                                    {
                                        Name = currencyName,
                                        Color = color,
                                        Y = totalBalanceInUSD
                                    });
                                }

                                pieChartBalancesModel.CurrenciesModels.Add(new CurrenciesModel
                                {
                                    Name = "Crypto Currencies",
                                    ColorByPoint = false,
                                    Data = dataModels
                                });
                            }
                        }

                        _logger.Information(DashBoardLoggers.CryptoBalancesPieChartMethodExecutionCompleted);
                    }
                }

                if (app == "payments")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetBalancesByTypeAndYear]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@type", app);
                            command.Parameters.AddWithValue("@network", currency);

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var lstdatamodel = new List<DataModel>();
                                var currencyColors = new Dictionary<string, string>
                                {
                                    //{ "ADA", "#CCF855" },
                                    //{ "ALGO", "#5FBC8A" },
                                    { "BCH", "#49B021" },
                                    { "BTC", "#7B8706" },
                                   // { "DOGE", "#4515CD" },
                                    { "ETH", "#FA9978" },
                                    //{ "LTC", "#30B9B4" },
                                    //{ "MATIC", "#7C2FA1" },
                                    //{ "SOL", "#97F725" },
                                    { "USDC", "#9A14B8" },
                                    { "USDT", "#712BB1" },
                                    //{ "XLM", "#75D5D8" },
                                    { "XRP", "#F42169" }
                                };
                                while (await reader.ReadAsync())
                                {
                                    var currencyName = reader["currency"].ToString();
                                }
                                DataModel dataModel = new();
                                dataModel.Name = "USDT";
                                dataModel.Color = "#712BB1";
                                dataModel.Y = 1200;

                                DataModel dataModel1 = new();
                                dataModel1.Name = "USDC";
                                dataModel1.Color = "#9A14B8";
                                dataModel1.Y = 1500;

                                DataModel dataModel2 = new();
                                dataModel2.Name = "BTC";
                                dataModel2.Color = "#7B8706";
                                dataModel2.Y = 2;

                                lstdatamodel.Add(dataModel);
                                lstdatamodel.Add(dataModel1);
                                lstdatamodel.Add(dataModel2);
                                pieChartBalancesModel.CurrenciesModels.Add(new CurrenciesModel
                                {
                                    Name = "Crypto Currencies",
                                    ColorByPoint = false,
                                    Data = lstdatamodel
                                });
                            }
                        }

                        _logger.Information(DashBoardLoggers.CryptoBalancesPieChartMethodExecutionCompleted);
                    }
                }
                return pieChartBalancesModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalancesPieChart, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInCryptoBalancesPieChart, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<PieChartBalancesModel> CardsDashboardPieChart(string appName)
        {
            try
            {
                _logger.Information(DashBoardLoggers.CardsPieChartExecutionStartedInService, appName);
                var pieChartBalancesModel = new PieChartBalancesModel
                {
                    CurrenciesModels = new List<CurrenciesModel>()
                };

                using (var connection = new SqlConnection(CommonConnection.DBConnection))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("[dbo].[GetTotalAmountAndCustomerCount]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Type", appName);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            var dataModels = new List<DataModel>();

                            if (await reader.ReadAsync())
                            {
                                var physicalCardCount = reader["PhysicalCardCount"] != DBNull.Value ? Convert.ToDecimal(reader["PhysicalCardCount"]) : 0;
                                var virtualCardCount = reader["VirtualCardCount"] != DBNull.Value ? Convert.ToDecimal(reader["VirtualCardCount"]) : 0;
                                dataModels.Add(new DataModel
                                {
                                    Name = "Physical Cards",
                                    Color = "#E064FF",
                                    Y = physicalCardCount
                                });

                                dataModels.Add(new DataModel
                                {
                                    Name = "Virtual Cards",
                                    Color = "#6E008A",
                                    Y = virtualCardCount
                                });
                            }
                            pieChartBalancesModel.CurrenciesModels.Add(new CurrenciesModel
                            {
                                Name = "Cards",
                                ColorByPoint = false,
                                Data = dataModels
                            });
                        }
                    }
                    _logger.Information(DashBoardLoggers.CardsPieChartExecutionCompleted);
                    return pieChartBalancesModel;
                }
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsPieChart, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsPieChart, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<FiatBarGraphBalanceModel> FiatBalancesBarGraph(string app, string currency)
        {
            try
            {
                _logger.Information(DashBoardLoggers.FiatBalancesBarGraphMethodExecutionStartedInService);
                var fiatBarGraphBalanceModel = new FiatBarGraphBalanceModel
                {
                    CurrenciesModels = new List<CurrenciesModel>()
                };
                if (app == "exchange")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetBalancesByTypeAndYear]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@type", app);
                            command.Parameters.AddWithValue("@network", currency);

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var dataModels = new List<DataModel>();

                                var currencyColors = new Dictionary<string, string>
                                {
                                    { "EUR", "#504E63" },
                                    { "USD", "#D6F0FF" },
                                    { "CHF", "#FFD8A9" },
                                    { "GBP", "#E6BEFF" }
                                    // Add more currencies and their colors as needed
                                 };

                                while (await reader.ReadAsync())
                                {
                                    var currencyName = reader["currency"].ToString();
                                    var totalBalanceInUSD = Convert.ToDecimal(reader["TotalBalanceInUSD"]);

                                    // Retrieve the color from the dictionary, or use a default color if not found
                                    var color = currencyColors.ContainsKey(currencyName) ? currencyColors[currencyName] : "#000000"; // default to black

                                    dataModels.Add(new DataModel
                                    {
                                        Name = currencyName,
                                        Color = color,
                                        Y = totalBalanceInUSD
                                    });
                                }

                                DataModel dataModel = new();
                                dataModel.Name = "USD";
                                dataModel.Color = "#000000";
                                dataModel.Y = 12500.0M;

                                DataModel dataModel1 = new();
                                dataModel1.Name = "EUR";
                                dataModel1.Color = "#E6BEFF";
                                dataModel1.Y = 10500.0M;
                                List<DataModel> lstModel = new();
                                lstModel.Add(dataModel1);
                                lstModel.Add(dataModel);
                                if (lstModel.Any())
                                {
                                    fiatBarGraphBalanceModel.CurrenciesModels.Add(new CurrenciesModel
                                    {
                                        Name = "Fiat Currencies",
                                        ColorByPoint = false,
                                        Data = lstModel
                                    });
                                }
                            }
                        }
                    }
                }
                if (app == "bank")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetBalancesByTypeAndYear]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@type", app);
                            command.Parameters.AddWithValue("@network", currency);

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var dataModels = new List<DataModel>();

                                var currencyColors = new Dictionary<string, string>
                                {
                                    { "EUR", "#504E63" },
                                    { "USD", "#D6F0FF" }
                                    // Add more currencies and their colors as needed
                                 };

                                while (await reader.ReadAsync())
                                {
                                    var currencyName = reader["currency"].ToString();
                                    var totalBalanceInUSD = Convert.ToDecimal(reader["TotalBalanceInUSD"]);

                                    // Retrieve the color from the dictionary, or use a default color if not found
                                    var color = currencyColors.ContainsKey(currencyName) ? currencyColors[currencyName] : "#000000"; // default to black
                                    dataModels.Add(new DataModel
                                    {
                                        Name = currencyName,
                                        Color = color,
                                        Y = totalBalanceInUSD
                                    });
                                }

                                if (dataModels.Any())
                                {
                                    fiatBarGraphBalanceModel.CurrenciesModels.Add(new CurrenciesModel
                                    {
                                        Name = "Fiat Currencies",
                                        ColorByPoint = false,
                                        Data = dataModels
                                    });
                                }
                            }
                        }
                    }
                }
                if (app == "cards")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        await connection.OpenAsync();

                        using (var command = new SqlCommand("[dbo].[GetBalancesByTypeAndYear]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@type", app);
                            command.Parameters.AddWithValue("@network", currency);

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                var dataModels = new List<DataModel>();

                                // Define a static color mapping
                                var colorMapping = "#28A745,#FF69B4,#007BFF,#FFC107,#8A2BE2,#FF5733".Split(",").ToList();

                                int i = 0;

                                while (await reader.ReadAsync())
                                {
                                    var cardName = reader["ProductName"].ToString();
                                    var totalBalanceInUSD = Convert.ToDecimal(reader["TotalBalanceInUSD"]);

                                    // Get the color from the mapping, or use a default color if not found

                                    i = i > 5 ? 0 : i;

                                    dataModels.Add(new DataModel
                                    {
                                        Name = cardName,
                                        Color = colorMapping[i],
                                        Y = totalBalanceInUSD
                                    });
                                    i++;
                                }
                                if (dataModels.Any())
                                {
                                    fiatBarGraphBalanceModel.CurrenciesModels.Add(new CurrenciesModel
                                    {
                                        Name = "Fiat Currencies",
                                        ColorByPoint = false,
                                        Data = dataModels
                                    });
                                }
                            }
                        }
                    }
                }
                _logger.Information(DashBoardLoggers.FiatBalancesBarGraphMethodExecutionCompleted);
                return fiatBarGraphBalanceModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInFiatBalancesBarGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInFiatBalancesBarGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private static string GetMonthName(int monthNumber)
        {
            var monthNames = new[]
            {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

            return monthNumber >= 1 && monthNumber <= 12 ? monthNames[monthNumber - 1] : "Unknown";
        }

        public async Task<List<DashboardKPIVM>> Dashboardkpi(string appName)
        {
            try
            {
                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionStarted);

                List<DashboardKPIVM> lstdashboardKPIVMs = new List<DashboardKPIVM>();

                if (appName.ToLower() == DashBoardLoggerConstants.Exchange.ToLower())
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        using (var command = new SqlCommand("[dbo].[GetTotalAmountAndCustomerCount]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            // Add the parameter to the command
                            command.Parameters.Add(new SqlParameter("@Type", SqlDbType.VarChar) { Value = appName });

                            connection.Open();

                            using (var reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    lstdashboardKPIVMs = new List<DashboardKPIVM>()
                                    {
                                        new DashboardKPIVM()
                                        {
                                            Name = "Total Crypto Balance",
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/cryptobal_icon.svg",
                                            Type = "Common",
                                            Balance = reader["CryptoBalanceInUSD"] != DBNull.Value ? Convert.ToDecimal(reader["CryptoBalanceInUSD"]) : 0,
                                            Color = "darkpurple",
                                            Info = "",
                                            IsCount = false
                                        },
                                        new DashboardKPIVM()
                                        {
                                            Name = "Total Fiat Balance",
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/fiatbal_icon.svg",
                                            Type = "Common",

                                            Balance = 150000,
                                            Color = "grayishpurple",
                                            Info = "",
                                            IsCount = false
                                        },
                                        new DashboardKPIVM()
                                        {
                                            Name = "Custodian", //Kraken
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/kpi-custodian.svg",
                                            Type = "Common",
                                            Balance = 200000,
                                            Color = "darkgreen",
                                            Info = "",
                                            IsCount = false
                                        }
                                    };
                                }
                            }
                        }
                    }
                }

                if (appName == "Wallets")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        using (var command = new SqlCommand("[dbo].[GetTotalAmountAndCustomerCount]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            // Add the parameter to the command
                            command.Parameters.Add(new SqlParameter("@Type", SqlDbType.VarChar) { Value = DashBoardLoggerConstants.Exchange });

                            connection.Open();

                            using (var reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    var krakenBalance = ExchangeBalance("kraken");
                                    lstdashboardKPIVMs = new List<DashboardKPIVM>()
                                    {
                                        new DashboardKPIVM()
                                        {
                                            Name = "Total Crypto Balance",
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/cryptobal_icon.svg",
                                            Type = "Common",
                                            Balance = reader["CryptoBalanceInUSD"] != DBNull.Value ? Convert.ToDecimal(reader["CryptoBalanceInUSD"]) : 0,
                                            Color = "darkpurple",
                                            Info = "",
                                            IsCount = false
                                        },
                                        new DashboardKPIVM()
                                        {
                                            Name = "Custodian", //Kraken
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/kpi-custodian.svg",
                                            Type = "Common",
                                            Balance = krakenBalance.Amount,
                                            Color = "darkgreen",
                                            Info = "",
                                            IsCount = false
                                        }
                                    };
                                }
                            }
                        }
                    }
                }

                if (appName == "Payments")
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        using (var command = new SqlCommand("[dbo].[GetPayInAndPayOutCounts]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            // Add the parameter to the command
                            command.Parameters.Add(new SqlParameter("@TxSource", SqlDbType.VarChar) { Value = DashBoardLoggerConstants.Payments });

                            connection.Open();

                            using (var reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    lstdashboardKPIVMs = new List<DashboardKPIVM>()
                                    {
                                        new DashboardKPIVM()
                                        {
                                            Name = "Total PayIn Count",
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/cryptobal_icon.svg",
                                            Type = "Common",
                                            Balance = 15000,
                                            Color = "darkpurple",
                                            Info = "",
                                            IsCount = true
                                        },
                                        new DashboardKPIVM()
                                        {
                                            Name = "Total PayOut Count", //Kraken
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/kpi-custodian.svg",
                                            Type = "Common",
                                            Balance = 20000,
                                            Color = "darkgreen",
                                            Info = "",
                                            IsCount = true
                                        }
                                    };
                                }
                            }
                        }
                    }
                }

                if (appName.ToLower() == DashBoardLoggerConstants.cards.ToLower())
                {
                    using (var connection = new SqlConnection(CommonConnection.DBConnection))
                    {
                        using (var command = new SqlCommand("[dbo].[GetTotalAmountAndCustomerCount]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            // Add the parameter to the command
                            command.Parameters.Add(new SqlParameter("@Type", SqlDbType.VarChar) { Value = appName });

                            connection.Open();

                            using (var reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    var fireblocksAmount = await GetPortfolioBalancesAsync();

                                    lstdashboardKPIVMs = new List<DashboardKPIVM>()
                                    {
                                        new DashboardKPIVM()
                                        {
                                            Name = "Physical Cards",
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/physicalcard_icon.svg",
                                            Type = "Common",
                                            Balance = reader["PhysicalCardCount"] != DBNull.Value ? Convert.ToDecimal(reader["PhysicalCardCount"]) : 0,
                                            Color = "darkpurple",
                                            Info = "",
                                            IsCount = true
                                        },

                                        new DashboardKPIVM()
                                        {
                                            Name = "Active Card Holders",
                                            Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/kpi-user.svg",
                                            Type = "Common",
                                            Balance = reader["CustomersCount"] != DBNull.Value ? Convert.ToDecimal(reader["CustomersCount"]) : 0,
                                            Color = "darkblue",
                                            Info = "",
                                            IsCount = true
                                        },
                                         new DashboardKPIVM()
                                        {
                                         Name = "Provider Balance",//"FireBlocks",
                                         Icon = "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/kpi-lpbalance.svg",
                                         Type = "Common",
                                         Balance = fireblocksAmount,
                                         Color = "darkblue",
                                         Info = "",
                                         IsCount = false
                                        }
                                    };
                                }
                            }
                        }
                    }
                }
                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionCompleted);
                return lstdashboardKPIVMs;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<DashboardKPIVM>> BankDashboardkpi()
        {
            List<DashboardKPIVM> lstdashboardKPIVMs = new List<DashboardKPIVM>();
            try
            {
                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionStarted);

                using (var connection = new SqlConnection(CommonConnection.DBConnection))
                {
                    using (var command = new SqlCommand("[dbo].[GetBankCustomersCount]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (reader.Read())
                            {
                                lstdashboardKPIVMs.AddRange(new List<DashboardKPIVM>
                {
                    CreateDashboardKPI(reader, "Total Customers", "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/cryptobal_icon.svg", "darkpurple", "bankCustomerCount"),
                    CreateDashboardKPI(reader, "Total EUR Accounts", "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/fiatbal_icon.svg", "grayishpurple", "eurCustomerCount"),
                    CreateDashboardKPI(reader, "Total USD Accounts", "https://devdottstoragespace.blob.core.windows.net/digitalbankimages/fiatbal_icon.svg", "lightblue", "usdCustomerCount")
                });
                            }
                        }
                    }
                }
                _logger.Information(DashBoardLoggers.DashboardkpiMethodExecutionCompleted);

                return lstdashboardKPIVMs;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
                throw new DomainException("Error in Dashboard KPI method: " + ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
                throw new ExchangeSystemException("Unexpected error occurred in Dashboard KPI method: " + ex.Message);
            }
        }

        private static DashboardKPIVM CreateDashboardKPI(SqlDataReader reader, string name, string icon, string color, string balanceColumn)
        {
            return new DashboardKPIVM
            {
                Name = name,
                Icon = icon,
                Type = "Common",
                Balance = reader[balanceColumn] != DBNull.Value ? Convert.ToDecimal(reader[balanceColumn]) : 0,
                Color = color,
                Info = "",
                IsCount = true
            };
        }

        private static async Task<decimal> GetPortfolioBalancesAsync()
        {
            var client = new RestClient("https://tstcardsmanage.artha.work");
            var request = new RestRequest("/api/CardsActivityService/PortfolioBalances", Method.Get);

            request.AddHeader("Authorization", "Bearer your_token_here");
            request.AddHeader("Cookie", ".AspNetCore.Culture=c%3Den%7Cuic%3Den");

            try
            {
                var response = await client.ExecuteAsync(request);

                if (response.IsSuccessful && !string.IsNullOrEmpty(response.Content))
                {
                    var portfolioBalance = JsonConvert.DeserializeObject<PortfolioBalanceResponse>(response.Content);
                    return portfolioBalance?.TotalBalance ?? 1000.00M;
                }
                else
                {
                    return 1680.00M;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                throw;
            }
        }

        public KrakenModel ExchangeBalance(string provider)
        {
            try
            {
                _logger.Information(DashBoardLoggers.BuySellExchangeRequestMessageForExchangeBalance);
                KrakenModel krakenModel = new KrakenModel();
                PollySharpService _pollySharpService = new PollySharpService(_logger);
                var data = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "AccountBalance?Provider=" + provider).Result;

                if (!string.IsNullOrEmpty(data))
                {
                    if (krakenModel?.Result != null)
                    {
                        krakenModel = JsonConvert.DeserializeObject<KrakenModel>(data);
                        var input = krakenModel.Result.ToString();
                        input = input.Replace(":", "=").Replace("{", "").Replace("}", "");
                        Dictionary<string, string> keyValuePairs = input.Split(',').Select(value => value.Split('=')).ToDictionary(pair => pair[0], pair => pair[1]);

                        foreach (var coinpair in keyValuePairs)
                        {
                            var key = coinpair.Key.Replace(@"\", "").Trim().TrimStart('\"').TrimEnd('\"');
                            var value = coinpair.Value.Replace(@"\", "").Trim().TrimStart('\"').TrimEnd('\"');
                            krakenModel.Amount += GetCryptoInCurrency(key, "USD", Convert.ToDecimal(value));
                        }
                        krakenModel.Amount = SetCrypto(krakenModel.Amount);
                    }
                    return krakenModel;
                }
                return new KrakenModel { Amount = 0 };
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private decimal GetCryptoInCurrency(string coin, string currency, decimal cryptoAmount)
        {
            PollySharpService _pollySharpService = new PollySharpService(_logger);
            string rate = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "api/Ticker/Kraken.Public.GetCryptoToFiatTickerValue?price=" + cryptoAmount + "&from=" + coin + "&to=" + currency + "").Result;

            return Convert.ToDecimal(rate);
        }

        public async Task<IQueryable<RecentTransactionsVM>> RecentTransactions(string type)
        {
            try
            {
                _logger.Information(DashBoardLoggers.RecentTransactionsMethodExecutionStarted);
                IQueryable<RecentTransactionsVM> recentTransactionsVMs = (from transactions in _dashBoardContext.transactionEntities.AsQueryable()
                                                                          where type == "Cards" ? transactions.TxSource == "Cards" || transactions.TxSource == "Exchange" && transactions.TxSubType == "Crypto" && (transactions.TxType == "Deposit" || transactions.TxType == "Withdraw")
                                                                          : transactions.TxSource == type
                                                                          select new RecentTransactionsVM()
                                                                          {
                                                                              TransactionId = transactions.TxId,
                                                                              Date = transactions.CreatedDate,
                                                                              TransactionType = transactions.TxType,
                                                                              Type = transactions.TxSubType,
                                                                              Wallet = transactions.TxWallet,
                                                                              Value = transactions.Volume,
                                                                              Status = transactions.State,
                                                                          }).OrderByDescending(x => x.Date).AsQueryable();
                _logger.Information(DashBoardLoggers.RecentTransactionsMethodExecutionCompleted);
                return await Task.FromResult(recentTransactionsVMs);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInRecentTransactions, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInRecentTransactions, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<FireblocksGasStation>> FireblocksGasStation()
        {
            try
            {
                _logger.Information(DashBoardLoggers.GasStationMethodExecutionStarted);
                List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                List<FireblocksGasStation> lstGastation = new List<FireblocksGasStation>();
                foreach (var config in adminSweepAddresses.Where(a => a.AddressType == "GasStation"))
                {
                    FireblocksGasStation gasStation = new FireblocksGasStation();
                    gasStation.Token = config.NetWork;
                    var token = "Bearer ";
                    var client = new RestClient(CommonConnection.IntegrationURL + $"Fireblocks/GetAccountBalance?vaultAccountId={Convert.ToInt64(config.VaultId)}&wallet={config.NetworkId}");
                    var request = new RestRequest();
                    request.Method = Method.Get;
                    request.AddHeader("authorization", token);
                    RestResponse response = await client.ExecuteAsync(request);
                    var afterslachremove = response.Content.Replace(@"\", "");
                    afterslachremove = afterslachremove.Substring(1, afterslachremove.Length - 2);
                    JObject jsonObject = JObject.Parse(afterslachremove);
                    var fbEstimatedFee = JsonConvert.DeserializeObject<FireblocksGasStationResponse>(jsonObject.ToString());
                    gasStation.GasBalance = SetCrypto(Convert.ToDecimal(fbEstimatedFee.Balance));
                    gasStation.Currency = config.Coin;
                    lstGastation.Add(gasStation);
                }
                return lstGastation;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInGasStation, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInGasStation, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<CustomerConverstionBalance>> CardsBalances()
        {
            try
            {
                var customerlstConverstionBalance = new List<CustomerConverstionBalance>();

                var productListData = await _dashBoardContext.productsEntities
                    .Where(a => a.Type.ToLower() == "cards")
                    .ToListAsync();

                var productIds = productListData.Select(p => p.Id).ToList();

                var customerWalletCards = await _dashBoardContext.CustomerWallets
                    .Where(a => a.Type.ToLower() == "cards" && productIds.Contains((Guid)a.ProductId))
                    .ToListAsync();

                if (productListData.Count > 0)
                {
                    var groupedCurrencies = productListData.GroupBy(p => p.Code.ToUpper());
                    foreach (var currencyGroup in groupedCurrencies)
                    {
                        var currencyCode = currencyGroup.Key;
                        var productsForCurrency = currencyGroup.ToList();

                        var cardCustomerswallets = customerWalletCards.Where(c => c.Currency.ToUpper() == currencyCode && c.Type.ToLower() == "cards").ToList();
                        decimal? cardCustomersBalance = cardCustomerswallets.Sum(a => a.Amount);
                        var cardBalaceData = cardCustomerswallets.GroupBy(custWallet => new
                        {
                            custWallet.ProductId,
                            ProductName = productsForCurrency.FirstOrDefault(p => p.Id == custWallet.ProductId)?.Name,
                            ProductCode = custWallet.Currency
                        }).Select(g => new CustomerCardsBalances
                        {
                            CardId = (Guid)g.Key.ProductId,
                            CardName = g.Key.ProductName,
                            Currency = g.Key.ProductCode,
                            Balance = SetFiat(g.Sum(x => x.Amount) ?? 0)
                        }).ToList();

                        var customerConverstionBalance = new CustomerConverstionBalance
                        {
                            Coin = currencyCode,
                            Balance = SetFiat(cardCustomersBalance ?? 0.0M),
                            CoinBalances = cardBalaceData,
                            Symbol = currencyCode == "EUR" ? "€" : "$"
                        };
                        customerlstConverstionBalance.Add(customerConverstionBalance);
                    }
                    return customerlstConverstionBalance;
                }
                return customerlstConverstionBalance;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<CustomerCryptoBalance>> CryptoBalances()
        {
            try
            {
                var customerCryptoBalances = new List<CustomerCryptoBalance>();
                var productListData = await _dashBoardContext.productsEntities.Where(a => a.Type.ToLower() == "exchange").ToListAsync();

                var customerWalletCards = await _dashBoardContext.CustomerWallets.Where(a => a.Type.ToLower() == "exchange").ToListAsync();
                if (productListData.Count > 0)
                {
                    decimal? fbCryptoBalance = 0.0M;
                    decimal? userCryptoBalance = 0.0M;
                    var groupedCoins = productListData.GroupBy(p => p.Code.ToLower());
                    foreach (var coinGroup in groupedCoins)
                    {
                        var coin = coinGroup.Key;
                        userCryptoBalance = customerWalletCards == null ? 0.0M : SetCrypto(customerWalletCards.Where(a => a.Currency.ToLower() == coin).Sum(a => a.Amount) ?? 0.0M);
                        CustomerCryptoBalance customerCryptoBalance = new()
                        {
                            Coin = coin,
                            Type = "User Balances",
                            Balance = userCryptoBalance,
                            CoinBalances = customerWalletCards.Where(c => c.Currency.ToLower() == coin).GroupBy(c => c.Network.ToUpper()).Select(g => new CryptoBalances
                            {
                                CoinName = coin,
                                Network = g.Key,
                                Balance = SetCrypto(g.Sum(x => x.Amount) ?? 0),
                            }).ToList()
                        };
                        customerCryptoBalances.Add(customerCryptoBalance);
                    }

                    List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                    var groupedAdminSweepAddresses = adminSweepAddresses.Where(a => a.AddressType == "CardCollectionVault").GroupBy(a => a.Coin);
                    foreach (var group in groupedAdminSweepAddresses)
                    {
                        string coin = group.Key;
                        List<FireblocksGasStation> lstGastation = new();
                        foreach (var config in group)
                        {
                            FireblocksGasStation gasStation = new FireblocksGasStation
                            {
                                Token = config.NetWork
                            };
                            string apiUrl = $"{CommonConnection.IntegrationURL}Fireblocks/GetAccountBalance?vaultAccountId={config.VaultId}&wallet={config.NetworkId}";
                            var client = new RestClient(apiUrl);
                            var request = new RestRequest();
                            request.Method = Method.Get;
                            request.AddHeader("authorization", "Bearer ");
                            RestResponse response = client.Execute(request);
                            if (!string.IsNullOrEmpty(response.Content))
                            {
                                try
                                {
                                    string cleanedContent = response.Content.Replace(@"\", "").Trim('"');
                                    JObject jsonObject = JObject.Parse(cleanedContent);
                                    var fbEstimatedFee = JsonConvert.DeserializeObject<FireblocksGasStationResponse>(jsonObject.ToString());
                                    gasStation.GasBalance = SetCrypto(Convert.ToDecimal(fbEstimatedFee.Balance));
                                    gasStation.Currency = config.Coin;

                                    lstGastation.Add(gasStation);
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Error parsing response for VaultId {config.VaultId}: {ex.Message}");
                                    continue;
                                }
                            }
                        }
                        fbCryptoBalance = lstGastation.Where(c => c.Currency.ToLower() == coin.ToLower()).Sum(g => (decimal?)g.GasBalance);
                        CustomerCryptoBalance customerCryptoBalance = new()
                        {
                            Coin = coin,
                            Type = "Common Collection",
                            Balance = fbCryptoBalance,
                            CoinBalances = lstGastation.Where(c => c.Currency.ToLower() == coin.ToLower()).Select(g => new CryptoBalances
                            {
                                CoinName = coin,
                                Network = g.Token,
                                Balance = g.GasBalance
                            }).ToList()
                        };
                        customerCryptoBalances.Add(customerCryptoBalance);
                    }

                    List<AdminSweepAddress> adminprofitAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                    var groupedAdminprofitAddresses = adminprofitAddresses.Where(a => a.AddressType == "ProfitWallet").GroupBy(a => a.Coin);
                    foreach (var group in groupedAdminprofitAddresses)
                    {
                        string coin = group.Key;
                        List<FireblocksGasStation> lstGastation = new();
                        foreach (var config in group)
                        {
                            FireblocksGasStation gasStation = new FireblocksGasStation
                            {
                                Token = config.NetWork
                            };
                            string apiUrl = $"{CommonConnection.IntegrationURL}Fireblocks/GetAccountBalance?vaultAccountId={config.VaultId}&wallet={config.NetworkId}";
                            var client = new RestClient(apiUrl);
                            var request = new RestRequest();
                            request.Method = Method.Get;
                            request.AddHeader("authorization", "Bearer ");
                            RestResponse response = client.Execute(request);
                            if (!string.IsNullOrEmpty(response.Content))
                            {
                                try
                                {
                                    string cleanedContent = response.Content.Replace(@"\", "").Trim('"');
                                    JObject jsonObject = JObject.Parse(cleanedContent);
                                    var fbEstimatedFee = JsonConvert.DeserializeObject<FireblocksGasStationResponse>(jsonObject.ToString());
                                    gasStation.GasBalance = SetCrypto(Convert.ToDecimal(fbEstimatedFee.Balance));
                                    gasStation.Currency = config.Coin;

                                    lstGastation.Add(gasStation);
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Error parsing response for VaultId {config.VaultId}: {ex.Message}");
                                    continue;
                                }
                            }
                        }
                        decimal? Balance = lstGastation.Where(c => c.Currency.ToLower() == coin.ToLower()).Sum(g => (decimal?)g.GasBalance);
                        CustomerCryptoBalance customerCryptoBalance = new()
                        {
                            Coin = coin,
                            Type = "Profit Wallet",
                            Balance = Balance,
                            CoinBalances = lstGastation.Where(c => c.Currency.ToLower() == coin.ToLower()).Select(g => new CryptoBalances
                            {
                                CoinName = coin,
                                Network = g.Token,
                                Balance = g.GasBalance
                            }).ToList()
                        };
                        customerCryptoBalances.Add(customerCryptoBalance);
                    }
                    decimal? totalProviderBalance = 0M;
                    if (productListData.Count > 0)
                    {
                        var productData = _dashBoardContext.productsEntities.Where(a => a.Type.ToLower() == "cards").AsEnumerable().DistinctBy(a => a.Provider).ToList();
                        var providerbalancesdata = await _providerService.MerchantBalance();
                        if (providerbalancesdata.Count > 0)
                        {
                            List<ProviderBalances> providerBalances = new();
                            foreach (var product in productData)
                            {
                                if (providerbalancesdata != null && providerbalancesdata.Count > 0)
                                {
                                    var providerData = providerbalancesdata.FirstOrDefault(a => a.type == product.Provider && (a.currency.ToUpper() == "USDT" || a.currency.ToUpper() == "USD"));
                                    if (providerData != null)
                                    {
                                        ProviderBalances providerBalance = new()
                                        {
                                            Balance = Convert.ToDecimal(providerData.amount),
                                            Name = providerData.type.ToLower() == "uppfo" ? "Huitong" : providerData.type,
                                            Currency = providerData.currency,
                                            Symbol = providerData.currency.ToUpper() == "USDT" ? "₮" : "$"
                                        };
                                        providerBalances.Add(providerBalance);
                                    }
                                }
                                totalProviderBalance = providerBalances.Sum(pb => pb.Balance);
                            }
                            CustomerCryptoBalance customerCryptoBalance = new()
                            {
                                Coin = "USDT",
                                Type = "Profit",
                                Balance = SetCrypto(totalProviderBalance + fbCryptoBalance - userCryptoBalance ?? 0.0M),
                            };
                            customerCryptoBalances.Add(customerCryptoBalance);
                        }
                        return customerCryptoBalances;
                    }
                }
                return customerCryptoBalances;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<TransactionsGraphViewModel> CryptoTransactionsGraph(string year = null)
        {
            try
            {
                var transactionsGraphViewModel = new TransactionsGraphViewModel
                {
                    transactionsModels = new List<TransactionsGrpahModel>()
                };

                var yearMap = new Dictionary<string, int?>();
                var yearList = new List<int?>();

                using (var connection = new SqlConnection(CommonConnection.DBConnection))
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("[dbo].[CryptoTransaction_KPI's]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Year", int.Parse(year));
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var cryptoTransactions = new cryptoTransactions
                                {
                                    Amount = reader["Amount"] != DBNull.Value ? Convert.ToDecimal(reader["Amount"]) : 0,
                                    PlatFromFee = reader["PlatformFee"] != DBNull.Value ? Convert.ToDecimal(reader["PlatformFee"]) : 0,
                                    ProviderFee = reader["ProviderFee"] != DBNull.Value ? Convert.ToDecimal(reader["ProviderFee"]) : 0,
                                    FreightFee = reader["FreightFee"] != DBNull.Value ? Convert.ToDecimal(reader["FreightFee"]) : 0,
                                    FirstRechargeFee = reader["FirstRechargeFee"] != DBNull.Value ? Convert.ToDecimal(reader["FirstRechargeFee"]) : 0,
                                    AffiliateFee = reader["AffiliateFee"] != DBNull.Value ? Convert.ToDecimal(reader["AffiliateFee"]) : 0,
                                    Profit = reader["Profit"] != DBNull.Value ? Convert.ToDecimal(reader["Profit"]) : 0,
                                    GasFee = reader["GasFee"] != DBNull.Value ? Convert.ToDecimal(reader["GasFee"]) : 0,
                                    NetProfit = reader["NetProfit"] != DBNull.Value ? Convert.ToDecimal(reader["NetProfit"]) : 0
                                };
                                transactionsGraphViewModel.CryptoTransactions = cryptoTransactions;
                            }
                        }
                    }

                    // Execute the second command to get Crypto_YearFilter
                    using (var yearCommand = new SqlCommand("[dbo].[Crypto_YearFilter]", connection))
                    {
                        yearCommand.CommandType = CommandType.StoredProcedure;
                        using (var yearReader = await yearCommand.ExecuteReaderAsync())
                        {
                            while (await yearReader.ReadAsync())
                            {
                                int? years = yearReader["Year"] != DBNull.Value ? Convert.ToInt32(yearReader["Year"]) : null;
                                if (years.HasValue && !yearList.Contains(years))
                                {
                                    yearList.Add(years);
                                }
                            }
                        }
                    }
                    using (var summaryCommand = new SqlCommand("[dbo].[CryptoTransactionSummary]", connection))
                    {
                        summaryCommand.CommandType = CommandType.StoredProcedure;
                        summaryCommand.Parameters.AddWithValue("@Year", int.Parse(year));
                        using (var reader = await summaryCommand.ExecuteReaderAsync())
                        {
                            var tempData = new Dictionary<string, List<TranscationGraphYear>>();

                            while (await reader.ReadAsync())
                            {
                                string action = reader["Action"] != DBNull.Value ? Convert.ToString(reader["Action"]) : "";

                                if (!tempData.ContainsKey(action))
                                {
                                    tempData[action] = new List<TranscationGraphYear>();
                                }

                                tempData["Apply Card"] = new List<TranscationGraphYear>
{
    new TranscationGraphYear { name = "2024", yAxis = 1500.0M, color = "#712BB1" }
};

                                tempData["DEPOSIT CRYPTO"] = new List<TranscationGraphYear>
{
    new TranscationGraphYear { name = "2024", yAxis = 25000.0M, color = "#FFD700" }
};

                                tempData["Top up Card"] = new List<TranscationGraphYear>
{
    new TranscationGraphYear { name = "2024", yAxis = 6000.0M, color = "#FF6347" }
};

                                tempData["Withdraw"] = new List<TranscationGraphYear>
{
    new TranscationGraphYear { name = "2024", yAxis = 12000.0M, color = "#5F9EA0" }
};

                                // Year mapping for actions
                                yearMap = new Dictionary<string, int?>
{
    { "Apply Card", 2024 },
    { "DEPOSIT CRYPTO", 2024 },
    { "Top up Card", 2024 },
    { "Withdraw", 2024 }
};
                            }

                            foreach (var entry in tempData)
                            {
                                string color;

                                if (entry.Key == "Apply Card")
                                {
                                    color = "#712BB1";
                                }
                                else if (entry.Key == "DEPOSIT CRYPTO")
                                {
                                    color = "#FFD700";
                                }
                                else if (entry.Key == "Top up Card")
                                {
                                    color = "#FF6347";
                                }
                                else if (entry.Key == "Withdraw")
                                {
                                    color = "#5F9EA0";
                                }
                                else
                                {
                                    color = "#5C4E8E"; // Default color
                                }

                                transactionsGraphViewModel.transactionsModels.Add(new TransactionsGrpahModel
                                {
                                    name = entry.Key,
                                    colorByPoint = false,
                                    color = color, // Use the extracted color variable
                                    data = entry.Value,
                                    year = yearMap.ContainsKey(entry.Key) ? yearMap[entry.Key] : null
                                });
                            }
                        }
                    }
                }

                return transactionsGraphViewModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<ExperienceBlade> CustomerExperience(string year)
        {
            try
            {
                year = string.IsNullOrEmpty(year) ? DateTime.Now.Year.ToString() : year;
                ExperienceBlade custExp = new ExperienceBlade();
                custExp.Heading = "Customer Experience";
                string connectionString = CommonConnection.DBConnection;
                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand("[dbo].[Customer_GridBlade]", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", year);
                await con.OpenAsync();
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                custExp.Kpis = GetCustomerExperienceKPIData(dr);
                custExp.ExperienceChart = GetExperienceChart(dr, "Customer");
                return custExp;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private static List<KPI> GetCustomerExperienceKPIData(SqlDataReader dr)
        {
            List<KPI> kpiLst = new List<KPI>();
            DataTable dt = new DataTable();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
            {
                kpiLst = new List<KPI>()
                 {
                      new KPI
                      {
                          Name = "Customers",
                          Value = dt.AsEnumerable().Where(a => a[0] != DBNull.Value).Select(a => a[0].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Approved",
                          Value = dt.AsEnumerable().Where(a => a[2] != DBNull.Value).Select(a => a[2].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Registered",
                          Value = dt.AsEnumerable().Where(a => a[4] != DBNull.Value).Select(a => a[4].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Pending",
                          Value = dt.AsEnumerable().Where(a => a[3] != DBNull.Value).Select(a => a[3].ToString()).FirstOrDefault() ?? "0"
                      }
                  };
            }
            return kpiLst;
        }

        private static List<DrillDownMainData> GetExperienceChart(SqlDataReader dr, string type)
        {
            List<DrillDownMainData> mainDataList = new List<DrillDownMainData>();

            DataTable dt = new DataTable();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
            {
                DrillDownMainData maindata = new DrillDownMainData();
                List<DualAxisSeriesData> seriesDataLst = new List<DualAxisSeriesData>();
                DualAxisSeriesData seriesData = new DualAxisSeriesData();
                maindata.name = type == "Customer" ? "Customer Count" : "Cards Count";
                maindata.color = "#52aadb";
                var columnDrillDownList = (from b in dt.AsEnumerable()
                                           group b by b.Field<string>(1) into g
                                           select new
                                           {
                                               Experience = g.Key,
                                               Count = g.Select(r => r.Field<int>(0)).FirstOrDefault()
                                           }).ToList();

                foreach (var columnData in columnDrillDownList)
                {
                    seriesData = new DualAxisSeriesData() { name = columnData.Experience, y = columnData.Count, color = "#52aadb" };
                    seriesDataLst.Add(seriesData);
                }
                maindata.data = seriesDataLst;
                mainDataList.Add(maindata);
            }
            return mainDataList;
        }

        public async Task<MovementBlade> CustomerMovement(string year)
        {
            try
            {
                MovementBlade mvmtBlade = new MovementBlade();
                mvmtBlade.Heading = "Customer Movement";
                string connectionString = CommonConnection.DBConnection;
                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand("[dbo].[Customer_Movement]", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", year);
                await con.OpenAsync();
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                List<DrillDownMainData> maindataList = GetLineChartData(dr);
                mvmtBlade.MovementChart = maindataList;
                return mvmtBlade;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private static List<DrillDownMainData> GetLineChartData(SqlDataReader dr)
        {
            List<DrillDownMainData> maindataList = new List<DrillDownMainData>();
            DrillDownMainData maindata;
            DataTable dt = new DataTable();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
            {
                var grpaccountList = (from b in dt.AsEnumerable()
                                      group b by new { state = b.Field<string>(1), Month = b.Field<string>(0) } into g
                                      select new
                                      {
                                          State = g.Key.state,
                                      }).Distinct().ToList();

                foreach (var grpaccount in grpaccountList)
                {
                    maindata = new DrillDownMainData();
                    List<DualAxisSeriesData> seriesDataList = new List<DualAxisSeriesData>();
                    maindata.name = grpaccount.State;
                    var lstaccountname = (from b in dt.AsEnumerable()
                                          where b.Field<string>(1) == maindata.name
                                          group b by new { State = b.Field<string>(1), Month = b.Field<string>(0) } into g
                                          select new
                                          {
                                              g.Key.State,
                                              g.Key.Month,
                                              Value = Math.Round(g.Sum(r => Convert.ToDouble(r[2] == DBNull.Value ? 0 : r[2])), 2),
                                          }).Distinct().ToList();

                    DualAxisSeriesData seriesData = null;
                    foreach (var account in lstaccountname)
                    {
                        if (maindata.name == account.State)
                        {
                            seriesData = new DualAxisSeriesData()
                            {
                                name = account.Month,
                                y = account.Value
                            };

                            seriesDataList.Add(seriesData);
                        }
                    }
                    maindata.data = seriesDataList;
                    maindataList.Add(maindata);
                }
            }

            return maindataList;
        }

        public async Task<ExperienceBlade> CardsExperience(string year)
        {
            try
            {
                ExperienceBlade custExp = new ExperienceBlade();
                custExp.Heading = "Cards Experience";
                string connectionString = CommonConnection.DBConnection;
                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand("[dbo].[Cards_GridBlade]", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", year);
                await con.OpenAsync();
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                custExp.Kpis = GetCardsExperienceKPIData(dr);
                custExp.ExperienceChart = GetExperienceChart(dr, "Cards");
                return custExp;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private static List<KPI> GetCardsExperienceKPIData(SqlDataReader dr)
        {
            List<KPI> kpiLst = new List<KPI>();
            DataTable dt = new DataTable();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
            {
                kpiLst = new List<KPI>()
                 {
                      new KPI
                      {
                          Name = "Cards",
                          Value = dt.AsEnumerable().Where(a => a[0] != DBNull.Value).Select(a => a[0].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Active",
                          Value = dt.AsEnumerable().Where(a => a[1] != DBNull.Value).Select(a => a[1].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Registered",
                          Value = dt.AsEnumerable().Where(a => a[2] != DBNull.Value).Select(a => a[2].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Left for the year",
                          Value = dt.AsEnumerable().Where(a => a[3] != DBNull.Value).Select(a => a[3].ToString()).FirstOrDefault() ?? "0"
                      }
                  };
            }
            return kpiLst;
        }

        public async Task<MovementBlade> CardsMovement(string year)
        {
            try
            {
                MovementBlade mvmtBlade = new MovementBlade();
                mvmtBlade.Heading = "Cards Movement";
                string connectionString = CommonConnection.DBConnection;
                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand("[dbo].[Card_Movement]", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", year);
                await con.OpenAsync();
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                List<DrillDownMainData> maindataList = GetLineChartData(dr);
                mvmtBlade.MovementChart = maindataList;
                return mvmtBlade;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public List<YearsLookup> CustomerYearsLu()
        {
            try
            {
                string connectionString = CommonConnection.DBConnection;
                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand("[dbo].[Customer_Year_Filter]", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);

                var listofDropDownValues = (from row in dt.AsEnumerable()
                                            group row by row.Field<int>(0) into g
                                            select new
                                            {
                                                Name = g.Key
                                            }).Distinct().ToList();
                List<YearsLookup> dropDownList = listofDropDownValues.Select(x =>
                   new YearsLookup()
                   {
                       Name = x.Name.ToString()
                   }
                 ).ToList();
                return dropDownList;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public List<YearsLookup> CardsYearsLu()
        {
            try
            {
                string connectionString = CommonConnection.DBConnection;
                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand("[dbo].[Card_Year_Filter]", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);

                var listofDropDownValues = (from row in dt.AsEnumerable()
                                            group row by row.Field<int>(0) into g
                                            select new
                                            {
                                                Name = g.Key
                                            }).Distinct().ToList();
                List<YearsLookup> dropDownList = listofDropDownValues.Select(x =>
                   new YearsLookup()
                   {
                       Name = x.Name.ToString()
                   }
                 ).ToList();
                return dropDownList;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Blades };
                _logger.Error(DashBoardLoggers.ErrorOccuredInCustomerExperienceBlades, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<ProviderBalances>> ProviderBalance()
        {
            try
            {
                List<ProviderBalances> providerBalances = new();
                var productData = _dashBoardContext.productsEntities.Where(a => a.Type.ToLower() == "cards").AsEnumerable().DistinctBy(a => a.Provider).ToList();
                var providerbalancesdata = await _providerService.MerchantBalance();
                if (providerbalancesdata.Count > 0)
                {
                    foreach (var product in productData)
                    {
                        if (providerbalancesdata != null && providerbalancesdata.Count > 0)
                        {
                            var providerData = providerbalancesdata.FirstOrDefault(a => a.type == product.Provider && (a.currency.ToUpper() == "USDT" || a.currency.ToUpper() == "USD"));
                            ProviderBalances providerBalance = new();
                            providerBalance.Balance = Convert.ToDecimal(providerData?.amount);
                            providerBalance.Name = providerData?.type.ToLower() == "uppfo" ? "Huitong" : providerData?.type;
                            providerBalance.Currency = providerData?.currency;
                            providerBalance.Symbol = providerData?.currency.ToUpper() == "USDT" ? "₮" : "$";
                            providerBalances.Add(providerBalance);
                        }
                    }
                }
                return providerBalances;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInCardsBalances, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<DashBoardKpisVm>> GetPaymentKpis(Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetPaymentKpisExecutionStartedInService, customerId);
                var date = DateTime.UtcNow;
                var month = date.Month;
                var year = date.Year;
                var invoiceData = _dashBoardContext.InvoiceEntities.Where(x => x.CustomerId == customerId).AsQueryable();
                var transactionsData = _dashBoardContext.transactionEntities.Where(x => x.CustomerId == customerId && x.CreatedDate.Value.Month == month && x.CreatedDate.Value.Year == year && x.TxSource == DashBoardLoggerConstants.Payments && x.State.ToLower() == DashBoardLoggerConstants.Approved).AsQueryable(); //need to check with year also
                var cryptoCoins = transactionsData.Select(p => p.TxWallet).ToList();
                //var exchangeAPiRates = await _dashBoardContext.ExchangeApiRatesEntities.Where(x => x.ToCoin == DashBoardLoggerConstants.USD && x.Date.Value.Date == DateTime.UtcNow.Date && cryptoCoins.Contains(x.FromCoin)).OrderByDescending(x => x.Date).Take(cryptoCoins.Count).ToListAsync();
                var exchangeRatesDict = await _exchangeRates.GeCryproRates(cryptoCoins);
                decimal? depositValue = 0.0M;
                decimal? withdrawValue = 0.0M;
                decimal? oneCoinValue = 0.0M;
                foreach (var item in transactionsData)
                {
                    if (item.TxType == "Deposit")
                    {
                        //oneCoinValue = exchangeRatesDict.Where(x => x.FromCoin == item.TxWallet && x.ToCoin == DashBoardLoggerConstants.USD).Select(x => x.Rate).FirstOrDefault();
                        oneCoinValue = exchangeRatesDict.TryGetValue(item.TxWallet, out var rate) ? rate : 0;
                        depositValue += item.Amount * oneCoinValue;
                    }
                    if (item.TxType == "PayOut")
                    {
                        //oneCoinValue = exchangeAPiRates.Where(x => x.FromCoin == item.TxWallet && x.ToCoin == DashBoardLoggerConstants.USD).Select(x => x.Rate).FirstOrDefault();
                        oneCoinValue = exchangeRatesDict.TryGetValue(item.TxWallet, out var rate) ? rate : 0;
                        withdrawValue += item.Amount * oneCoinValue;
                    }
                }
                List<DashBoardKpisVm> lstdashBoardKpisVms = new List<DashBoardKpisVm>()
                {
                    new DashBoardKpisVm()
                    {
                        Name ="Pay-In Balance",
                        Value = SetFiat(depositValue??0.0M),
                        IsCount = false
                    },
                    new DashBoardKpisVm()
                    {
                       Name = "Invoice",
                       Value = invoiceData.Count(),
                       IsCount = true
                    },
                    new DashBoardKpisVm()
                    {
                        Name ="Pay-Out Balance",
                        Value = SetFiat(withdrawValue??0.0M),
                        IsCount = false
                    },
                    new DashBoardKpisVm()
                    {
                        Name ="Awaiting Payment",
                        Value = invoiceData.Count(x => x.InvoiceState == DashBoardLoggerConstants.NotPaid),
                        IsCount = true
                    }
                };
                _logger.Information(DashBoardLoggers.GetPaymentKpisExecutionCompleted);
                return await Task.FromResult(lstdashBoardKpisVms.AsQueryable());
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetPaymentKpis };
                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetPaymentKpis, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetPaymentKpis };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetPaymentKpis, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<FiatWalletsVm>> GetFiatWallets(Guid customerId, string actiontype)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetFiatWalletsExecutionCompletedInService, customerId);
                IQueryable<FiatWalletsVm> lstfiatWalletsVms = await Task.Run(() =>
                {
                    return (from products in _dashBoardContext.productsEntities
                            join customerWallet in _dashBoardContext.CustomerWallets
                            on products.Id equals customerWallet.ProductId
                            where customerWallet.CustomerId == customerId
                            && products.Status == RecordStatus.Active
                            && customerWallet.Status == (int)RecordStatus.Active
                            && products.Type.ToLower() == actiontype.ToLower()
                            group customerWallet by customerWallet.Currency into grouped
                            select new FiatWalletsVm
                            {
                                Coin = grouped.Key,
                                TotalAmount = SetFiat(grouped.Sum(cw => cw.Amount ?? 0)),
                                CreatedDate = grouped.FirstOrDefault().CreatedDate,
                                CardDetails = (from custWallet in grouped
                                               select new CardDetails
                                               {
                                                   Name = custWallet.ProductName,
                                                   Number = custWallet.AccNoOrCryptoAddress,
                                                   Logo = custWallet.Logo,
                                                   Balance = SetFiat(custWallet.Amount ?? 0)
                                               }).ToList()
                            }).OrderByDescending(x => x.CreatedDate).AsQueryable();
                });
                _logger.Information(DashBoardLoggers.ErrorOccuredInGetFiatWallets);
                return lstfiatWalletsVms;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetFiatWallets };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetFiatWallets, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetFiatWallets };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetFiatWallets, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<RecentTransactionsVm>> GetRecentTransactions(Guid customerId)
        {
            try
            {
                _logger.Error(DashBoardLoggers.GetRecentTransactionsExecutionStartedInService);
                IQueryable<RecentTransactionsVm> lstrecentTransactionsVms = await Task.Run(() =>
                {
                    return (from transactions in _dashBoardContext.transactionEntities
                            join customers in _dashBoardContext.CustomerEntities
                            on transactions.CustomerId equals customers.Id
                            where transactions.CustomerId == customerId
                            select new RecentTransactionsVm()
                            {
                                Name = customers.UserName,
                                Action = transactions.Action != null ? transactions.Action : transactions.TxType + " " + transactions.TxSubType,
                                Date = transactions.CreatedDate,
                                Status = transactions.State
                            }).OrderByDescending(x => x.Date).Take(7).AsQueryable();
                });
                _logger.Error(DashBoardLoggers.GetRecentTransactionsExecutionCompletedInService);
                return lstrecentTransactionsVms;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetRecentTransactions };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetRecentTransactions, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetRecentTransactions };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetRecentTransactions, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<DashBoardCardsKpisVm>> GetCardKpis(Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetCardKpisExecutionStartedInService);
                var cardsData = await (from products in _dashBoardContext.productsEntities
                                       join custWallets in _dashBoardContext.CustomerWallets
                                       on products.Id equals custWallets.ProductId
                                       join customers in _dashBoardContext.CustomerEntities
                                       on custWallets.CustomerId equals customers.Id
                                       where custWallets.CustomerId == customerId && custWallets.Type.ToLower() == DashBoardLoggerConstants.cards.ToLower()
                                       select new { custWallets }).ToListAsync();
                List<DashBoardCardsKpisVm> lstdashBoardKpisVms = new List<DashBoardCardsKpisVm>()
                {
                   new DashBoardCardsKpisVm()
                        {
                            Name = "Total",
                            Value = cardsData.Count().ToString(),  // Count of all cards
                            IsCount = true
                        },
                        new DashBoardCardsKpisVm()
                        {
                            Name = "Physical/Virtual",
                            Value = $"{cardsData.Count(x => x.custWallets.CardType == "Physical")} / {cardsData.Count(x => x.custWallets.CardType == "Virtual")}",  // Count of Physical and Virtual cards
                            IsCount = true
                        }

                    //new DashBoardCardsKpisVm()
                    //{
                    //    Name = "Virtual",
                    //    Value = cardsData.Count(x => x.custWallets.CardType == "Virtual"),
                    //    IsCount = true
                    //}
                };
                _logger.Information(DashBoardLoggers.GetCardKpisExecutionCompletedInService);
                return lstdashBoardKpisVms.AsQueryable();
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetCardKpis };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetCardKpis, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetCardKpis };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetCardKpis, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<DashBoardKpisVm>> GetEmployeeKpis(Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetAllEmployeesExecutionStartedInService, customerId);
                var lstEmployees = _dashBoardContext.CustomerEntities.Where(x => x.ReferralCustomerId == customerId).AsQueryable();
                List<DashBoardKpisVm> lstdashBoardKpisVms = new List<DashBoardKpisVm>()
                {
                    new DashBoardKpisVm()
                    {
                        Name = "Total Employees",
                        Value = lstEmployees.Count(),
                        IsCount = true
                    },
                    new DashBoardKpisVm()
                    {
                        Name = "Active Employees",
                        Value = lstEmployees.Count(x => x.Status == RecordStatus.Active),
                        IsCount = true
                    },
                    new DashBoardKpisVm()
                    {
                        Name = "Inactive Employees",
                        Value = lstEmployees.Count(x => x.Status == RecordStatus.Inactive),
                        IsCount = true
                    }
                };
                _logger.Information(DashBoardLoggers.ErrorOccuredInGetAllEmployees);
                return await Task.FromResult(lstdashBoardKpisVms.AsQueryable());
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInRecentTransactions, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInRecentTransactions, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<DashBoardKpisVm>> GetReferralKpis(Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetReferralsExecutionStartedInService, customerId);
                var referenceData = _dashBoardContext.CustomerEntities.Where(x => x.Id == customerId).Select(x => x.Reference).FirstOrDefault();
                var referrals = _dashBoardContext.CustomerEntities.Where(c => c.ReferralCode == referenceData).ToList();

                List<DashBoardKpisVm> lstdashBoardKpisVms = new List<DashBoardKpisVm>()
                {
                    new DashBoardKpisVm()
                    {
                        Name = DashBoardLoggerConstants.Total_Referrals,
                       Value = referrals.Count,
                        IsCount = true
                    },
                    new DashBoardKpisVm()
                    {
                        Name = DashBoardLoggerConstants.Personal_Accounts,
                        Value = referrals.Count(x=>x.AccountType==DashBoardLoggerConstants.Personal),
                        IsCount = true
                    },
                    new DashBoardKpisVm()
                    {
                        Name = DashBoardLoggerConstants.Business_Accounts,
                   Value = referrals.Count(x => x.AccountType==DashBoardLoggerConstants.Business),
                        IsCount = true
                    }
                };
                _logger.Information(DashBoardLoggers.ErrorOccuredInGetReferrals);
                return await Task.FromResult(lstdashBoardKpisVms.AsQueryable());
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Warning(DashBoardLoggers.ErrorOccurredInRecentTransactions, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInRecentTransactions, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<TransactionsGraphModel> TransactionGraph(Guid customerId, string year)
        {
            try
            {
                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStartedInService, year);
                var transactionsGraphModel = new TransactionsGraphModel
                {
                    TransactionsModels = new List<TransactionTypeModel>()
                };
                using (var connection = new SqlConnection(CommonConnection.DBConnection))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("[dbo].[CardsAndCryptoTransactionsDashboardNew]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@CustomerId", customerId);
                        command.Parameters.AddWithValue("@Year", int.Parse(year));

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            var results = new List<dynamic>();

                            while (await reader.ReadAsync())
                            {
                                results.Add(new
                                {
                                    Month = reader.GetInt32(reader.GetOrdinal("Month")),
                                    TxType = reader.GetString(reader.GetOrdinal("TxType")),
                                    Action = reader.GetString(reader.GetOrdinal("Action")),
                                    TotalAmountInUSD = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD")),
                                    Source = reader.GetString(reader.GetOrdinal("Source"))
                                });
                            }

                            var transactionTypes = new Dictionary<string, string>
         {
             { "PayIn", "#71D875" },
             { "PayOut", "#E6BEFF" },
             { "Top up (Fiat)", "#D1FFFC" },
             { "DEPOSIT CRYPTO", "#E064FF" },
             { "Withdraw", "#00A2FF" },
             { "Apply Card", "#c9a22a" },
             { "Top up (Crypto)", "#c9522a" },
             { "Consume", "#2d68ff" }
         };

                            var groupedResults = results
                                .GroupBy(r => r.Action)
                                .Select(g => new
                                {
                                    Name = g.Key,
                                    ColorByPoint = false,
                                    Data = g.Select(x => new
                                    {
                                        Name = GetMonthName(x.Month),
                                        YAxis = (double)x.TotalAmountInUSD,
                                        Color = transactionTypes.ContainsKey(g.Key) ? transactionTypes[g.Key] : "#000000"
                                    }).ToList(),
                                    Color = transactionTypes.ContainsKey(g.Key) ? transactionTypes[g.Key] : "#5DC0EB"
                                })
                                .ToList();

                            transactionsGraphModel.TransactionsModels = groupedResults
                                .Select(g => new TransactionTypeModel
                                {
                                    Name = g.Name,
                                    ColorByPoint = g.ColorByPoint,
                                    Data = g.Data.Select(d => new MonthlyTransactionsModel
                                    {
                                        Name = d.Name,
                                        YAxis = d.YAxis,
                                        Color = d.Color
                                    }).ToList(),
                                    Color = g.Color
                                }).ToList();
                        }
                    }
                }
                return transactionsGraphModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<TotalCardsVm>> GetAllCards(Guid customerId, string search)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetAllCardsExecutionStartedInService, customerId);
                string searchLower = search?.ToLower().Trim() ?? string.Empty;
                var cardsData = (from products in _dashBoardContext.productsEntities
                                 join custWallets in _dashBoardContext.CustomerWallets
                                 on products.Id equals custWallets.ProductId
                                 join customers in _dashBoardContext.CustomerEntities
                                 on custWallets.CustomerId equals customers.Id
                                 where customers.Id == customerId && custWallets.AssignedTo != null
                                        && custWallets.Type.ToLower() == DashBoardLoggerConstants.cards.ToLower()
                                        && (searchLower != null && searchLower.ToLower() != "null"
                                            ? custWallets.ProductName != null && custWallets.ProductName.ToLower().Contains(searchLower)
                                               || custWallets.CardType != null && custWallets.CardType.ToLower().Contains(searchLower)
                                               || customers.FullName != null && customers.FullName.ToLower().Contains(searchLower)
                                               || custWallets.State != null && custWallets.State.ToLower().Contains(searchLower) : true)
                                 select new TotalCardsVm()
                                 {
                                     Name = custWallets.ProductName,
                                     Number = custWallets.AccNoOrCryptoAddress,
                                     CardType = custWallets.CardType,
                                     AssignedTo = customers.FullName,
                                     Available = custWallets.Amount,
                                     Status = custWallets.State,
                                     Logo = custWallets.Logo,
                                 }).AsQueryable();
                _logger.Information(DashBoardLoggers.GetCardKpisExecutionCompletedInService);
                return await Task.FromResult(cardsData);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<IQueryable<AdvertisementVM>> GetAdvertisements(string screenName)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetAdvertisementsExecutionStartedInService);
                IQueryable<AdvertisementVM> lstAdvertisementVM = await Task.Run(() =>
                {
                    return (from templates in _dashBoardContext.templateEntities
                            where templates.ScreenName.Contains(screenName)
                            select new AdvertisementVM()
                            {
                                Title = templates.Subject,
                                TemplateContent = templates.TemplateContent
                            }).AsQueryable();
                });
                _logger.Information(DashBoardLoggers.GetAdvertisementsExecutionCompletedInService);
                return lstAdvertisementVM;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<VaultsVm>> GetCustomerBalances(Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetCustomerBalancesExecutionStartedInService);

                var customerWallet = await _dashBoardContext.CustomerWallets.Where(x => x.CustomerId == customerId).ToListAsync();

                var cryptoCoins = customerWallet.Select(p => p.Currency).ToList();

                var transactionsData = await _dashBoardContext.transactionEntities.Where(x => x.CustomerId == customerId).ToListAsync();

                //var exchangeAPiRates = await _dashBoardContext.ExchangeApiRatesEntities.Where(x => x.ToCoin == DashBoardLoggerConstants.USD && x.Date.Value.Date == DateTime.UtcNow.Date &&
                // cryptoCoins.Contains(x.FromCoin)).OrderByDescending(x => x.Date).Take(cryptoCoins.Count).ToListAsync();
                var exchangeRatesDict = await _exchangeRates.GeCryproRates(cryptoCoins);

                decimal? oneCoinValue = 0;
                var coins = customerWallet.Where(x => x.CustomerId == customerId && (x.CurrencyType?.ToLower() ?? "") == DashBoardLoggerConstants.crypto)
                    .GroupBy(x => x.Currency).Select(x => new CustomerAssestVM
                    {
                        Amount = x.Sum(x => x.Amount ?? 0),
                        Currency = x.Key
                    }).OrderByDescending(x => x.Currency).ToList();
                decimal? totalCryptoBalance = 0;
                foreach (var item in coins)
                {
                    //oneCoinValue = exchangeRatesDict.Where(x => x.FromCoin == item.Currency && x.ToCoin == DashBoardLoggerConstants.USD).Select(x => x.Rate).FirstOrDefault();
                    oneCoinValue = exchangeRatesDict.TryGetValue(item.Currency, out var rate) ? rate : 0;
                    totalCryptoBalance += item.Amount * oneCoinValue;
                }
                var cryptoVm = new VaultsVm
                {
                    Name = "Crypto balance",
                    Value = SetFiat(totalCryptoBalance ?? 0.0m),
                    IsCount = false
                };
                var cards = customerWallet.Where(x => x.CustomerId == customerId && (x.CurrencyType?.ToLower() ?? "") == DashBoardLoggerConstants.fiat).GroupBy(x => x.Currency)
                    .Select(x => new CustomerAssestVM
                    {
                        Amount = x.Sum(y => y.Amount ?? 0),
                        Currency = x.Key
                    }).OrderByDescending(x => x.Currency).ToList();
                decimal? totalFiatBalance = 0;
                foreach (var item in cards)
                {
                    //oneCoinValue = exchangeAPiRates.Where(x => x.FromCoin == item.Currency && x.ToCoin == DashBoardLoggerConstants.USD).Select(x => x.Rate).FirstOrDefault();
                    oneCoinValue = exchangeRatesDict.TryGetValue(item.Currency, out var rate) ? rate : 0;
                    totalFiatBalance += _currencyConversion.CurrencyConverters(item.Currency, CommonConnection.BaseCurrency, item.Amount, _cache);
                }
                var fiatVm = new VaultsVm
                {
                    Name = "Fiat balance",
                    Value = SetFiat(totalFiatBalance ?? 0),
                    IsCount = false
                };
                var portfolio = new VaultsVm
                {
                    Name = "Portfolio Balance",
                    Value = SetFiat(cryptoVm.Value + fiatVm.Value ?? 0),
                    IsCount = false
                };
                var profit = new VaultsVm
                {
                    Name = "Profit",
                    Value = SetFiat(transactionsData.Sum(x => (x.Profit ?? 0.0M) < 0 ? 0.0M : (x.Profit ?? 0.0M))),
                    IsCount = false
                };
                return new List<VaultsVm> { portfolio, profit, cryptoVm, fiatVm };
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<TransactionsGraphModel> PaymentsDashboardGraph()
        {
            try
            {
                var staticData = new List<PaymentsTransactionGraph>
        {
            new PaymentsTransactionGraph { Date = "12/10", Amount = 1200.50 },
            new PaymentsTransactionGraph { Date = "12/11", Amount = 875.75 },
            new PaymentsTransactionGraph { Date = "12/12", Amount = 950.00 },
            new PaymentsTransactionGraph { Date = "12/13", Amount = 1125.25 },
            new PaymentsTransactionGraph { Date = "12/14", Amount = 1020.10 },
            new PaymentsTransactionGraph { Date = "12/15", Amount = 910.10 },
            new PaymentsTransactionGraph { Date = "12/16", Amount = 510.25 },
            new PaymentsTransactionGraph { Date = "12/17", Amount = 780.60 }
        };

                // Transform data into MonthlyTransactionsModel
                var monthlyTransactions = staticData.Select(data => new MonthlyTransactionsModel
                {
                    Name = data.Date, // Use Date as Name
                    YAxis = data.Amount, // Map Amount to YAxis
                    Color = "#00FF00" // Example static color
                }).ToList();

                // Create TransactionTypeModel for the dashboard
                var transactionType = new TransactionTypeModel
                {
                    Name = "Payments",
                    ColorByPoint = false,
                    Data = monthlyTransactions,
                    Color = "#0000FF" // Example static color
                };

                // Wrap in TransactionsGraphModel
                var result = new TransactionsGraphModel
                {
                    TransactionsModels = new List<TransactionTypeModel> { transactionType }
                };

                return await Task.FromResult(result);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetAllCards };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetAllCards, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<TransactionsGraphModel> PaymentsDashboardGraph(Guid customerId, string days)
        {
            try
            {
                var name = "[dbo].[NewPaymentsDashboardHTMLChart]";
                return await TransactionGraph(customerId, days, name);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<TransactionsGraphModel> CardsDashboardGraph()
        {
            try
            {
                var topUpData = new TransactionTypeModel
                {
                    Name = "Top Up",
                    ColorByPoint = false,
                    Color = "#4CAF50", // Example color for Top Up
                    Data = new List<MonthlyTransactionsModel>
            {
                new MonthlyTransactionsModel { Name = "12/14", YAxis = 500.00, Color = "#4CAF50" },
                new MonthlyTransactionsModel { Name = "12/15", YAxis = 650.00, Color = "#4CAF50" },
                new MonthlyTransactionsModel { Name = "12/16", YAxis = 700.00, Color = "#4CAF50" },
                new MonthlyTransactionsModel { Name = "12/17", YAxis = 550.00, Color = "#4CAF50" }
            }
                };

                var consumeData = new TransactionTypeModel
                {
                    Name = "Consume",
                    ColorByPoint = false,
                    Color = "#F44336", // Example color for Consume
                    Data = new List<MonthlyTransactionsModel>
            {
                new MonthlyTransactionsModel { Name = "12/08", YAxis = 300.00, Color = "#F44336" },
                new MonthlyTransactionsModel { Name = "12/09", YAxis = 100.00, Color = "#F44336" },
                new MonthlyTransactionsModel { Name = "12/10", YAxis = 150.00, Color = "#F44336" },
                new MonthlyTransactionsModel { Name = "12/11", YAxis = 250.00, Color = "#F44336" }
            }
                };

                var transactionsGraph = new TransactionsGraphModel
                {
                    TransactionsModels = new List<TransactionTypeModel> { topUpData, consumeData }
                };

                return await Task.FromResult(transactionsGraph);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<TransactionsGraphModel> CardsDashboardGraph(Guid customerId, string days)
        {
            try
            {
                var name = "[dbo].[NewCardsDashboardHTMLChart]";
                return await TransactionGraph(customerId, days, name);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<ClientLogo> ClientLogo()
        {
            try
            {
                var arthaPayConfigurations = JsonConvert.DeserializeObject<List<ArthaPayConfigurationclass>>(CommonConnection.ArthaPayConfiguration);
                var clientLogo = new ClientLogo
                {
                    DarkThemeLogo = arthaPayConfigurations.FirstOrDefault(c => c.Name == "DarkThemeLogo")?.Url,
                    LightThemeLogo = arthaPayConfigurations.FirstOrDefault(c => c.Name == "LightThemeLogo")?.Url,
                    DocumentFavicon = arthaPayConfigurations.FirstOrDefault(c => c.Name == "DocumentFavicon")?.Url
                };
                _logger.Information("ClientLogo method execution completed.");
                return await Task.FromResult(clientLogo);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<TransactionsGraphModel> MainDashboardGraph(Guid customerId, string days)
        {
            try
            {
                _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStartedInService, days);
                var transactionsGraphModel = new TransactionsGraphModel
                {
                    TransactionsModels = new List<TransactionTypeModel>()
                };
                using (var connection = new SqlConnection(CommonConnection.DBConnection))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("[dbo].[NewMainDashboardHTMLChart]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@CustomerId", customerId);
                        command.Parameters.AddWithValue("@Days", int.Parse(days));

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            var results = new List<dynamic>();

                            while (await reader.ReadAsync())
                            {
                                results.Add(new
                                {
                                    MonthName = reader.GetString(reader.GetOrdinal("MonthDay")),

                                    Action = reader.IsDBNull(reader.GetOrdinal("Action")) ? null : reader.GetString(reader.GetOrdinal("Action")),
                                    TotalAmountInUSD = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD")),

                                    Source = reader.IsDBNull(reader.GetOrdinal("Source")) ? null : reader.GetString(reader.GetOrdinal("Source"))
                                });
                            }

                            var transactionTypes = new Dictionary<string, string>
         {
             { "PayIn", "#71D875" },
             { "PayOut", "#E6BEFF" },
             { "Top up (Fiat)", "#D1FFFC" },
             { "Deposit Crypto", "#E064FF" },
             { "Withdraw Crypto", "#00A2FF" },
             { "Apply Card", "#c9a22a" },
             { "Top up (Crypto)", "#c9522a" },
             { "Consume", "#2d68ff" }
         };

                            var groupedResults = results
        .GroupBy(r => r.Action).Select(g => new
        {
            Name = g.Key,
            ColorByPoint = false,
            Data = g.Select(x => new
            {
                Name = x.MonthName,
                YAxis = (double)x.TotalAmountInUSD,
                Color = g.Key != null && transactionTypes.ContainsKey(g.Key)
                    ? transactionTypes[g.Key]
                    : "#000000"
            }).ToList(),
            Color = g.Key != null && transactionTypes.ContainsKey(g.Key)
                ? transactionTypes[g.Key]
                : "#5DC0EB"
        })
        .ToList();

                            transactionsGraphModel.TransactionsModels = groupedResults
                                .Select(g => new TransactionTypeModel
                                {
                                    Name = g.Name,
                                    ColorByPoint = g.ColorByPoint,
                                    Data = g.Data.Select(d => new MonthlyTransactionsModel
                                    {
                                        Name = d.Name,
                                        YAxis = d.YAxis,
                                        Color = d.Color
                                    }).ToList(),
                                    Color = g.Color
                                }).ToList();
                        }
                    }
                }
                return transactionsGraphModel;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<TransactionsGraphModel> VaultsDashboardGraph(Guid customerId, string days)
        {
            try
            {
                var name = "[dbo].[NewVaultsDashboardHTMLChart]";
                return await TransactionGraph(customerId, days, name);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private async Task<TransactionsGraphModel> TransactionGraph(Guid customerId, string days, string name)
        {
            _logger.Information(DashBoardLoggers.TransactionsLineGraphMethodExecutionStartedInService, days);
            var transactionsGraphModel = new TransactionsGraphModel
            {
                TransactionsModels = new List<TransactionTypeModel>()
            };

            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand(name, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    command.Parameters.AddWithValue("@Days", int.Parse(days));

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var results = new List<dynamic>();

                        while (await reader.ReadAsync())
                        {
                            try
                            {
                                results.Add(new
                                {
                                    MonthName = reader.GetString(reader.GetOrdinal("MonthDay")),
                                    Action = reader.IsDBNull(reader.GetOrdinal("Action")) ? null : reader.GetString(reader.GetOrdinal("Action")),
                                    TotalAmountInUSD = reader.IsDBNull(reader.GetOrdinal("TotalAmountInUSD")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD")),
                                });
                            }
                            catch (Exception)
                            {
                                throw;
                            }
                        }

                        var transactionTypes = new Dictionary<string, string>
                {
                    { "PayIn", "#71D875" },
                    { "PayOut", "#E6BEFF" },
                    { "Top up (Fiat)", "#D1FFFC" },
                    { "Deposit Crypto", "#E064FF" },
                    { "Withdraw Crypto", "#00A2FF" },
                    { "Apply Card", "#c9a22a" },
                    { "Top up (Crypto)", "#c9522a" },
                    { "Consume", "#2d68ff" }
                };

                        var groupedResults = results
                            .GroupBy(r => r.Action)
                            .Select(g => new
                            {
                                Name = g.Key,
                                ColorByPoint = false,
                                Data = g.Select(x => new
                                {
                                    Name = x.MonthName,
                                    YAxis = (double)(x.TotalAmountInUSD ?? 0),
                                    Color = g.Key != null && transactionTypes.ContainsKey(g.Key)
                                        ? transactionTypes[g.Key]
                                        : "#000000"
                                }).ToList(),
                                Color = g.Key != null && transactionTypes.ContainsKey(g.Key)
                                    ? transactionTypes[g.Key]
                                    : "#5DC0EB"
                            })
                            .ToList();

                        transactionsGraphModel.TransactionsModels = groupedResults
                            .Select(g => new TransactionTypeModel
                            {
                                Name = g.Name,
                                ColorByPoint = g.ColorByPoint,
                                Data = g.Data.Select(d => new MonthlyTransactionsModel
                                {
                                    Name = d.Name,
                                    YAxis = d.YAxis,
                                    Color = d.Color
                                }).ToList(),
                                Color = g.Color
                            }).ToList();
                    }
                }
            }

            return transactionsGraphModel;
        }

        public async Task<List<TrendingCoinsModel>> TrendingCoins()
        {
            try
            {
                var client = new RestClient(CommonConnection.CoinGeckoBaseUrl);
                var request = new RestRequest("/api/v3/search/trending", Method.Get);

                RestResponse response = await client.ExecuteAsync(request);

                if (!response.IsSuccessful)
                {
                    Console.WriteLine("Error: " + response.ErrorMessage);
                    return null;
                }
                var trendingCoins = JsonConvert.DeserializeObject<TrendingCoinsApiResponse>(response.Content);

                var coinList = new List<TrendingCoinsModel>();

                foreach (var coinItem in trendingCoins.Coins)
                {
                    coinList.Add(new TrendingCoinsModel
                    {
                        CoinName = coinItem.Item.name,
                        CoinId = coinItem.Item.coin_id,
                        CoinSymbol = coinItem.Item.Symbol,
                        Price = coinItem.Item.Data.Price,
                        MarketCap = coinItem.Item.Data.market_cap
                    });
                }
                return coinList.Take(5).ToList();
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<TopGainersModel>> TopGainers()
        {
            try
            {
                var marketData = await _dashBoardContext.marketDataEntities
                    .Where(x => x.Date.Value.Date == DateTime.Today.Date)
                    .ToListAsync();

                var topGainers = marketData.Select(x => new TopGainersModel
                {
                    Id = x.Id,
                    Name = x.WalletName,
                    Symbol = x.WalletCode,
                    Image = x.Logo,
                    current_price = x.L_24h,
                    market_cap = x.MarketCap,
                    high_24h = x.H_24h,
                    low_24h = x.L_24h,
                    sparkline_in_7d = new SparklineIn7d
                    {
                        price = JsonConvert.DeserializeObject<List<decimal>>(x.SparkLine),
                    }
                }).ToList();

                return topGainers;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<dynamic> TopGainersDetails(string coin)
        {
            try
            {
                var client = new RestClient("https://api.coingecko.com");
                string coinSymbol = coin.ToLower() == "xrp" ? "ripple" : coin;
                var request = new RestRequest($"/api/v3/coins/{coinSymbol.ToLower()}", Method.Get);
                RestResponse response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    dynamic result = JsonConvert.DeserializeObject(response.Content);
                    return result;
                }
                else
                {
                    var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, StatusCode = response.StatusCode };
                    _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, new Exception(response.Content), additionalProperties);
                    throw new Exception($"API request failed with status code: {response.StatusCode}");
                }
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<GlobalMarketDataModel> GlobalMarkerData()
        {
            try
            {
                var client = new RestClient(CommonConnection.CoinGeckoBaseUrl);
                var request = new RestRequest("/api/v3/global", Method.Get);
                RestResponse response = await client.ExecuteAsync(request);

                if (response.IsSuccessful)
                {
                    var globalData = JsonConvert.DeserializeObject<GlobalMarketDataModel>(response.Content);
                    return globalData;
                }
                else
                {
                    Console.WriteLine("Error: " + response.ErrorMessage);
                    return null;
                }
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<List<DashBoardCardsGraphModel>> DashBoardCardsTransactionsGraph(Guid id)
        {
            try
            {
                var dashBoardCardsGraph = await (from transaction in _dashBoardContext.transactionEntities
                                                 where
                                                 transaction.CustomerId == id && transaction.TxSource.ToLower() == DashBoardLoggerConstants.cards &&
                                                 transaction.Action == "Top up Card" || transaction.Action == "Withdraw"
                                                 select new DashBoardCardsGraphModel()
                                                 {
                                                     Days = transaction.TxDate.HasValue ?
                                                     transaction.TxDate.Value.ToString("MMMM") : "",
                                                     TopUpAmount = transaction.Action == "Top up Card" ? transaction.Volume : 0.0M,
                                                     ConsumeAmount = transaction.Action == "Withdraw" ? transaction.Volume : 0.0M,
                                                     TopUpColor = "#E064FF",
                                                     ConsumeColor = "#03B52F",
                                                     FillColor = "linear-gradient(180deg, #03B52F 38.92%, rgba(255, 255, 255, 0.00) 73.89%)"
                                                 }).ToListAsync();
                return dashBoardCardsGraph;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard };
                _logger.Error(DashBoardLoggers.ErrorOccurredInTransactionsLineGraph, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }
        public async Task<IQueryable<DashBoardKpisVm>> GetExchangeKpis(Guid customerId)
        {
            try
            {
                _logger.Information(DashBoardLoggers.GetExchangeKpisExecutionStartedInService, customerId);
                var customerWalletsData = _dashBoardContext.CustomerWallets.Where(x => x.CustomerId == customerId).AsQueryable();

               // Guid merchantId = await _dashBoardContext.MerchantEntities.Where(a => a.CustomerId == customerId && a.IsDefault == true).Select(a => a.Id).FirstOrDefaultAsync();

                var coins = customerWalletsData.Select(p => p.Currency).ToList();

                //               var exchangeAPiRates = await _dashBoardContext.ExchangeApiRatesEntities.Where(x => x.ToCoin == DashBoardLoggerConstants.USD && x.Date.Value.Date == DateTime.UtcNow.Date &&
                //coins.Contains(x.FromCoin)).OrderByDescending(x => x.Date).Take(coins.Count).ToListAsync();

                var exchangeRatesDict = await _exchangeRates.GeCryproRates(coins);

                decimal? oneCoinValue = 0;

                var cryptoCoins = customerWalletsData
     .Where(x => x.CustomerId == customerId &&
                 (x.CurrencyType.ToLower() ?? "") == DashBoardLoggerConstants.crypto )
     .GroupBy(x => new { x.Currency })
     .AsEnumerable()
     .Select(x => new CustomerAssestVM
     {
         Amount = x.Sum(y => y.Amount ?? 0),
         Currency = x.Key.Currency,
         Logo = string.Join(", ", x.Select(y => y.Logo).Distinct())
     })
     .OrderByDescending(x => x.Currency)
     .ToList();
                decimal? totalCryptoBalance = 0;

                foreach (var item in cryptoCoins)
                {
                    //oneCoinValue = exchangeAPiRates.Where(x => x.FromCoin == item.Currency && x.ToCoin == DashBoardLoggerConstants.USD).Select(x => x.Rate).FirstOrDefault();
                    oneCoinValue = exchangeRatesDict.TryGetValue(item.Currency, out var rate) ? rate : 0;
                    totalCryptoBalance += item.Amount * oneCoinValue;
                }

                var fiatCoins = customerWalletsData.Where(x => x.CustomerId == customerId && (x.CurrencyType.ToLower() ?? "") == DashBoardLoggerConstants.fiat && x.Type == "Exchange").GroupBy(x => new { x.Currency }).AsEnumerable()
                    .Select(x => new CustomerAssestVM
                    {
                        Amount = x.Sum(y => y.Amount ?? 0),
                        Currency = x.Key.Currency,
                        Logo = string.Join(", ", x.Select(y => y.Logo).Distinct())
                    }).OrderByDescending(x => x.Currency).ToList();
                decimal? totalFiatBalance = 0;
                foreach (var item in fiatCoins)
                {
                    //oneCoinValue = exchangeAPiRates.Where(x => x.FromCoin == item.Currency && x.ToCoin == DashBoardLoggerConstants.USD).Select(x => x.Rate).FirstOrDefault();
                    oneCoinValue = exchangeRatesDict.TryGetValue(item.Currency, out var rate) ? rate : 0;
                    totalFiatBalance += _currencyConversion.CurrencyConverters(item.Currency, CommonConnection.BaseCurrency, item.Amount, _cache);
                }

                string cryptoLogos = string.Join(", ", cryptoCoins.Select(x => x.Logo).Distinct());
                string fiatLogos = string.Join(", ", fiatCoins.Select(x => x.Logo).Distinct());
                List<DashBoardKpisVm> lstdashBoardKpisVms = new List<DashBoardKpisVm>()
               {
                   new DashBoardKpisVm()
                   {
                       Name = $"Crypto Balance ({cryptoLogos})",
                       //Value = customerWalletsData.Where(x=>x.CurrencyType.ToLower()=="Crypto" && x.MerchantId==merchantId).Sum(x=>x.Amount),
                       Value = SetFiat(totalCryptoBalance ?? 0.0m),
                       IsCount = false
                   },
                   new DashBoardKpisVm()
                   {
                       Name = $"Fiat Balance ({fiatLogos})",
                       //Value = customerWalletsData.Where(x=>x.CurrencyType=="Fiat" && x.Type=="Exchange").Sum(x=>x.Amount),
                       Value = SetFiat(totalFiatBalance ?? 0),
                       IsCount = false
                   }
               };
                return await Task.FromResult(lstdashBoardKpisVms.AsQueryable());
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
                _logger.Warning(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.GetExchangeKpis };
                _logger.Error(DashBoardLoggers.ErrorOccuredInGetExchangeKpis, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        //Task<IQueryable<CustomerTransactions>> IDashBoardApplicationService.Transactions(string txSource, Guid customerId)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<IQueryable<CustomerTransactions>> IDashBoardApplicationService.WalletDashBoardTransactions(string txSource, Guid customerId)
        //{
        //    throw new NotImplementedException();
        //}

        public Task<Accounts> CustomerBankAccounts(Guid customerId, string type, string appName)
        {
            throw new NotImplementedException();
        }


    }
}