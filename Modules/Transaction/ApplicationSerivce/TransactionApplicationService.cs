using Core.API.Infra;
using Core.API.Modules.AML.Models;
using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Transaction.Entites;
using Core.API.Modules.Transaction.View_Model;
using Core.API.Utils;
using DinkToPdf;
using DinkToPdf.Contracts;
using Grpc.Core;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Azure.Amqp.Framing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using Mustache;
using NeoBankContainers.Services.Core.API.Controllers.Common;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Context;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Infra;
using NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Wallet.AppicationService;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Context;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using NeoBankContainers.Services.Core.API.WrapperModel;
using Nethereum.BlockchainProcessing.BlockStorage.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SelectPdf;
using Stripe;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Yellowblock.OtherParties;
using Yellowblock.OtherParties.Infra;
using Yellowblock.OtherParties.Services;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using Yellowblock.Utils.ViewModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Yellowblock.Utils.EmailClient;
using static Yellowblock.Utils.NewCommissionCalculation;
using CustomerEntity = NeoBankContainers.Services.Core.API.Modules.Transaction.Entites.CustomerEntity;
using HyperPayTxModel = Yellowblock.OtherParties.ViewModels.HyperPayTxModel;
using ILogger = Serilog.ILogger;
using ProductsEntity = NeoBankContainers.Services.Core.API.Modules.Transaction.Entites.ProductsEntity;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.ApplicationSerivce
{
    public class TransactionApplicationService : ITransactionApplicationService
    {
        private readonly TransactionContext _transactionContext;
        private readonly IProviderService _providerService;
        private readonly ICustodianService _custodianService;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;
        private readonly IMemoryCache _cache;
        private readonly IPaymentProviderService _mestaProviderService;
        private readonly IWalletApplicationService _walletApplicationService;
        private readonly ActivityLogs _activityLogs = new();

        private readonly EmailClient emailClient = new();

        private static readonly Lazy<IConverter> _pdfConverter =
new(() => new SynchronizedConverter(new PdfTools()));


        private static bool _nativeReady;
        private static readonly object _lock = new();
        public TransactionApplicationService(TransactionContext transactionContext, IProviderService providerService, ICustodianService custodianService, IConfiguration configuration, ILogger logger, IMemoryCache cache, IPaymentProviderService mestaProviderService, IWalletApplicationService walletApplicationService)
        {
            _transactionContext = transactionContext;
            _providerService = providerService;
            _custodianService = custodianService;
            _configuration = configuration;
            _logger = logger;
            _cache = cache;
            _mestaProviderService = mestaProviderService;
            _walletApplicationService = walletApplicationService;
        }

        private readonly AuditLogInsertion _auditLogInsertion = new();
        private readonly CurrencyConversion _currencyConversion = new();
        readonly TronEngeryInsertion _tronEngeryInsertion = new();
        private readonly NewCommissionCalculation _newCommissionCalculation = new();
        private readonly LoyaltyQueueMessageSender _loyaltyQueueMessageSender = new();
        private readonly ExchangeRates _exchangeRates = new();

        #region Used

        //public async Task<List<KpisLookup<string>>> GetTransactionKpis(Guid customerId)
        //{
        //    var groupedCounts = await _transactionContext.transactionEntities
        //        .Where(x => x.CustomerId == customerId)
        //        .GroupBy(x => new { x.TxSource, x.TxType, x.Status })
        //        .Select(g => new
        //        {
        //            g.Key.TxSource,
        //            g.Key.TxType,
        //            g.Key.Status,
        //            Count = g.Count()
        //        })
        //        .ToListAsync();

        //    int buyCount = groupedCounts
        //        .Where(x => x.TxSource == "Exchange" && x.TxType == "Buy" && x.Status == 1)
        //        .Sum(x => x.Count);

        //    int sellCount = groupedCounts
        //        .Where(x => x.TxSource == "Exchange" && x.TxType == "Sell" && x.Status == 1)
        //        .Sum(x => x.Count);

        //    int exchange = buyCount + sellCount;


        //    int vaults = groupedCounts.Where(x => x.TxSource == "Wallets").Sum(x => x.Count);
        //    int cards = groupedCounts.Where(x => x.TxSource == "Cards").Sum(x => x.Count);
        //    int bank = groupedCounts.Where(x => x.TxSource == "Banks").Sum(x => x.Count);
        //    int payments = groupedCounts.Where(x => x.TxSource == "Payments").Sum(x => x.Count);

        //    var lstTransactionKpisVms = new List<KpisLookup<string>>();
        //    if (CommonConnection.IsExchange == "false")
        //    {
        //        lstTransactionKpisVms.Add(new KpisLookup<string>
        //        {
        //            Name = "Exchange",
        //            Value = exchange,
        //            IsCount = true
        //        });
        //    }

        //    lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Wallets", Value = vaults, IsCount = true });
        //    lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Banks", Value = bank, IsCount = true });
        //    if (CommonConnection.IsExchangeEnable == "true")
        //    {
        //        lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Cards", Value = cards, IsCount = true });
        //        lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Payments", Value = payments, IsCount = true });
        //    }
        //    return lstTransactionKpisVms;
        //}

        public async Task<List<KpisLookup<string>>> GetTransactionKpis(Guid customerId)
        {
            var transactionConfig = JsonConvert.DeserializeObject<TransactionKpi>(CommonConnection.TransactionKpis);
            var groupedCounts = await _transactionContext.transactionEntities
                .Where(x => x.CustomerId == customerId)
                .GroupBy(x => new { x.TxSource, x.TxType, x.Status })
                .Select(g => new
                {
                    g.Key.TxSource,
                    g.Key.TxType,
                    g.Key.Status,
                    Count = g.Count()
                })
                .ToListAsync();

            var lstTransactionKpisVms = new List<KpisLookup<string>>();

            if (transactionConfig.IsWalletsEnabled == "true")
            {
                int vaults = groupedCounts.Where(x => x.TxSource == "Wallets").Sum(x => x.Count);
                lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Wallets", Value = vaults, IsCount = true });
            }
            if (transactionConfig.IsBanksEnabled == "true")
            {
                int bank = groupedCounts.Where(x => x.TxSource == "Banks").Sum(x => x.Count);
                lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Banks", Value = bank, IsCount = true });
            }
            if (transactionConfig.IsExchangeEnabled == "true")
            {
                int buyCount = groupedCounts
                    .Where(x => x.TxSource == "Exchange" && x.TxType == "Buy" && x.Status == 1)
                    .Sum(x => x.Count);
                int sellCount = groupedCounts
                    .Where(x => x.TxSource == "Exchange" && x.TxType == "Sell" && x.Status == 1)
                    .Sum(x => x.Count);
                int exchange = buyCount + sellCount;
                lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Exchange", Value = exchange, IsCount = true });
            }
            if (transactionConfig.IsCardsEnabled == "true")
            {
                int cards = groupedCounts.Where(x => x.TxSource == "Cards").Sum(x => x.Count);
                lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Cards", Value = cards, IsCount = true });
            }
            if (transactionConfig.IsPaymentsEnabled == "true")
            {
                int payments = groupedCounts.Where(x => x.TxSource == "Payments").Sum(x => x.Count);
                lstTransactionKpisVms.Add(new KpisLookup<string> { Name = "Payments", Value = payments, IsCount = true });
            }

            return lstTransactionKpisVms;
        }


        public async Task<DepositTransferModel> FillAdminDepositSweepComission(DepositTransferModel transactiondata)
        {
            if (!string.IsNullOrEmpty(transactiondata.data.externalTxId))
            {
                var transactionId = transactiondata.data.externalTxId.Split("__")[0];
                var transactionHash = await _transactionContext.transactionEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefaultAsync();
                if (transactionHash != null)
                {
                    var customerData = await _transactionContext.customerEntities.Where(a => a.Id == transactionHash.CustomerId).FirstOrDefaultAsync();
                    if (customerData != null)
                    {
                        var customerWallet = await _transactionContext.customerWallets.FirstOrDefaultAsync();
                        if (customerWallet == null)
                        {
                            throw new DomainException(TransactionConstants.Customer_wallet_not_found);

                        }
                        await AdminComissionToFB(customerData, customerWallet, transactionHash.Comission);
                        await _transactionContext.SaveChangesAsync();
                    }
                }
            }
            return transactiondata;
        }

        public async Task<DepositTransferModel> ComissionTransactionHashUpdate(DepositTransferModel transactiondata)
        {
            if (!string.IsNullOrEmpty(transactiondata.data.externalTxId))
            {
                var transactionId = transactiondata.data.externalTxId.Split("__")[0];

                var transactions = await _transactionContext.transactionEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefaultAsync();
                if (transactions != null)
                {
                    transactions.State = "Approved";
                    transactions.AdminState = "Approved";
                    transactions.IsCompleted = true;
                    transactions.TxRef = transactiondata.data.txHash;
                    _transactionContext.transactionEntities.Update(transactions);

                    await _transactionContext.SaveChangesAsync();
                }
            }

            return transactiondata;
        }

        public async Task<DepositTransferModel> CryptoSweepTransactionHashUpdate(DepositTransferModel transactiondata)
        {
            if (!string.IsNullOrEmpty(transactiondata.data.externalTxId))
            {
                CryptoSweepingEntity cryptoSweeping = new CryptoSweepingEntity();
                if (CommonConnection.Provider.ToLower() == "utila")
                {
                    cryptoSweeping = await _transactionContext.cryptoSweepingEntities.Where(a => a.TransactionHash == transactiondata.data.externalTxId).FirstOrDefaultAsync();
                }
                else
                {
                    var transactionId = transactiondata.data.externalTxId.Split("_")[0];

                    cryptoSweeping = await _transactionContext.cryptoSweepingEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefaultAsync();
                }

                if (cryptoSweeping != null && transactiondata.data.status.ToUpper() == "COMPLETED" && transactiondata.data.subStatus.ToUpper() == "CONFIRMED")
                {
                    cryptoSweeping.State = "Approved";
                    cryptoSweeping.TransactionHash = transactiondata.data.txHash;
                    _transactionContext.cryptoSweepingEntities.Update(cryptoSweeping);

                    var transactionCustomerData = await _transactionContext.transactionEntities.Where(a => a.Id == cryptoSweeping.TransactionId).FirstOrDefaultAsync();
                    var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == cryptoSweeping.TransactionId && a.Action == "Sweep").FirstOrDefaultAsync();
                    if (activity != null)
                    {
                        activity.Status = "Completed";
                        _transactionContext.ActivityEntities.Update(activity);

                    }
                    string gasCoinId = GasStationFeeCurrency.GetGasCoinId(transactiondata?.data?.feeCurrency ?? string.Empty);
                    var ourCost = transactiondata.data.networkFee == null ? 0.0M : _providerService.CryptoToFiatConverter(gasCoinId, CommonConnection.BaseCurrency, Convert.ToDecimal(transactiondata.data.networkFee));

                    //_transactionContext.transactionEntities.Update(transactionCustomerData);
                    await _transactionContext.SaveChangesAsync();
                    decimal? rateInBase = _providerService.CryptoToFiatConverter(transactionCustomerData.TxWallet, CommonConnection.BaseCurrency, 1);

                    ReCalculateProfit(transactionCustomerData.Id, ourCost, rateInBase);
                    await customerLevelBonusServiceBus(transactionCustomerData);

                }
                else if (cryptoSweeping != null && transactiondata.data.status.ToUpper() == "FAILED")
                {
                    cryptoSweeping.State = "Retry";
                    cryptoSweeping.RetryCount = cryptoSweeping.RetryCount ?? 0 + 1;
                    cryptoSweeping.TransactionHash = transactiondata.data.subStatus;
                    _transactionContext.cryptoSweepingEntities.Update(cryptoSweeping);

                }
            }

            return transactiondata;
        }
        public async Task<DepositTransferModel> CryptoGasUpdate(DepositTransferModel transactiondata)
        {
            if (!string.IsNullOrEmpty(transactiondata.data.externalTxId))
            {
                string transactionId = "";
                if (CommonConnection.Provider.ToLower() == "utila")
                {
                    var transaction = await _transactionContext.transactionEntities.Where(a => a.TransactionReferenceId == transactiondata.data.externalTxId).Select(a => a.Id).FirstOrDefaultAsync();
                    transactionId = transaction.ToString();

                }
                else
                {
                    transactionId = transactiondata.data.externalTxId.Split("_")[0];

                }

                var cryptoSweeping = await _transactionContext.cryptoSweepingEntities.Where(a => a.TransactionId == Guid.Parse(transactionId)).FirstOrDefaultAsync();
                if (cryptoSweeping != null)
                {
                    cryptoSweeping.IsGasFilled = true;
                    _transactionContext.cryptoSweepingEntities.Update(cryptoSweeping);

                    await _transactionContext.SaveChangesAsync();
                }
                var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == Guid.Parse(transactionId) && a.Action == "Fill gas" && a.Status != "Completed").FirstOrDefaultAsync();
                if (activity != null)
                {
                    activity.Status = "Completed";
                    _transactionContext.ActivityEntities.Update(activity);
                    if (activity.Feature == "WithdrawCrypto")
                    {
                        await WithdrawPendingTransactions(Guid.Parse(transactionId));
                    }
                }
                await _transactionContext.SaveChangesAsync();
            }

            return transactiondata;
        }

        public async Task<CallBackTransferModel> CryptoWithdrawTransactionHashUpdate(CallBackTransferModel transactiondata, bool ischangemessage = false)
        {
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Request_Came, transactiondata, ischangemessage);
            if (!string.IsNullOrEmpty(transactiondata.externalTxId))
            {
                await TransactionHashUpdate(transactiondata, ischangemessage);
            }
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Executed_Successfully);

            return transactiondata;
        }
        public async Task FailedTransactionCountUpdate(DepositTransferModel transactiondata)
        {

            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Request_Came, transactiondata);
            if (!string.IsNullOrEmpty(transactiondata.data.externalTxId))
            {
                var transactionHash = await _transactionContext.transactionEntities.Where(a => !string.IsNullOrEmpty(transactiondata.data.txHash) && a.TxRef == transactiondata.data.txHash && a.TxSource == "Wallets" && a.TxType == "Withdraw" && a.TxSubType == "Crypto").FirstOrDefaultAsync();
                if (transactionHash == null)
                {
                    var transactionId = transactiondata.data.externalTxId.Split("__")[0];
                    var transactionData = await _transactionContext.transactionEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefaultAsync();
                    if (transactionData != null)
                    {
                        transactionData.RetryCount = (transactionData.RetryCount ?? 0) + 1;
                        transactionData.Remarks = transactiondata.data.subStatus;
                        transactionData.TransactionStatus = "Failed";
                        _transactionContext.transactionEntities.Update(transactionData);

                        await _transactionContext.SaveChangesAsync();
                    }

                }
            }
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Executed_Successfully);

        }
        public async Task ReferralCalculation(TransactionEntity transactionData)
        {
            var remainingCommission = (transactionData.Comission ?? 0.0m - transactionData.OurCost ?? 0.0m);
            var refferalBonus = _transactionContext.customerEntities.Where(a => a.Id == transactionData.CustomerId).Select(a => a.ReferralPercentage).FirstOrDefault();
            var refferalAmount = (remainingCommission * refferalBonus) / 100;
            transactionData.Profit = remainingCommission - refferalAmount;
            await Task.CompletedTask;
        }

        public async Task<DepositTransferModel> MemberShipCryptoWithdrawTransactionHashUpdate(DepositTransferModel transactiondata, bool ischangemessage = false)
        {
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Request_Came, transactiondata, ischangemessage);
            if (!string.IsNullOrEmpty(transactiondata.data.externalTxId))
            {
                var transactionHash = _transactionContext.transactionEntities.Where(a => a.TxRef == transactiondata.data.txHash).FirstOrDefault();
                if (transactionHash == null)
                {
                    var transactionId = transactiondata.data.externalTxId.Split("__")[0];
                    var transactionData = await _transactionContext.transactionEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefaultAsync();
                    if (transactionData != null)
                    {
                        // transactionData.Remarks = ischangemessage ? "Manually Approved" : "Aggregator Approved";
                        transactionData.TxRef = transactiondata.data.txHash;
                        transactionData.IsCompleted = true;
                        transactionData.State = "Approved";
                        transactionData.AdminState = "Approved";

                        string gasCoinId = GasStationFeeCurrency.GetGasCoinId(transactiondata?.data?.feeCurrency ?? string.Empty);
                        transactionData.OurCost = transactiondata.data.networkFee == null ? 0.0M : _providerService.CryptoToFiatConverter(gasCoinId, "USD", Convert.ToDecimal(transactiondata.data.networkFee));

                        await ReferralCalculation(transactionData);
                        _transactionContext.transactionEntities.Update(transactionData);
                        await TransactionNotification(transactionData, transactionData.Volume.HasValue ? transactionData.Volume.Value : 0m, "Withdraw Crypto", "Wallets");
                        await _transactionContext.SaveChangesAsync();
                        var customer = _transactionContext.customerEntities.Where(a => a.Id == transactionData.CustomerId).FirstOrDefault();
                        if (customer != null)
                        {
                            await customermembership(transactionData, customer);
                        }
                        else
                        {
                            throw new DomainException(TransactionConstants.Invalid_Customer);
                        }
                    }
                }
            }
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Executed_Successfully);

            return transactiondata;
        }

        public async Task<DepositTransferModel> BankAccountCreationCryptoWithdrawTransactionHashUpdate(DepositTransferModel transactiondata, bool ischangemessage = false)
        {
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Request_Came, transactiondata, ischangemessage);
            if (!string.IsNullOrEmpty(transactiondata.data.externalTxId))
            {
                var transactionHash = _transactionContext.transactionEntities.Where(a => a.TxRef == transactiondata.data.txHash).FirstOrDefault();
                if (transactionHash == null)
                {
                    var transactionId = transactiondata.data.externalTxId.Split("__")[0];
                    var transactionData = await _transactionContext.transactionEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefaultAsync();
                    if (transactionData != null)
                    {
                        var customerWallets = _transactionContext.customerWallets.Where(a => a.Id == transactionData.CustomerWalletId).FirstOrDefault();
                        if (customerWallets != null)
                        {
                            //transactionData.Remarks = ischangemessage ? "Manually Approved" : "Aggregator Approved";
                            transactionData.TxRef = transactiondata.data.txHash;
                            transactionData.IsCompleted = true;
                            transactionData.State = "Approved";
                            transactionData.AdminState = "Approved";
                            string feeCurrency = transactiondata?.data?.feeCurrency ?? "defaultFeeCurrency";
                            string gasCoinId = GasStationFeeCurrency.GetGasCoinId(feeCurrency);
                            decimal ourCost = 0.0M;

                            if (transactiondata?.data?.networkFee != null && decimal.TryParse(transactiondata.data.networkFee.ToString(), out var feeAmount))
                            {
                                ourCost = _providerService.CryptoToFiatConverter(gasCoinId, "USD", feeAmount);
                            }

                            transactionData.OurCost = ourCost;


                            _transactionContext.transactionEntities.Update(transactionData);
                            await TransactionNotification(transactionData, transactionData.Volume ?? 0.0M, "Withdraw Crypto", "Banks");
                            //customerWallets.State = "Approved";
                            //_transactionContext.customerWallets.Update(customerWallets);
                            await _transactionContext.SaveChangesAsync();
                        }
                    }
                }
            }
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Executed_Successfully);

            return transactiondata ?? new DepositTransferModel();
        }

        public static TransactionEntity FillTransactionTopUpInsertion(TransactionViewModel transactionViewModel, CustomerWalletMaster customerWalletMaster, CustomerWallet customerWallet, TransactionEntity transactionEntity, TransactionsData transactionsData, decimal? beforeCustomerWalletBalance)
        {
            transactionEntity.AccNoOrCryptoAddress = transactionViewModel.WalletAddress;
            transactionEntity.CustomerId = transactionViewModel.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = transactionsData.TxId;
            transactionEntity.TxRef = transactionsData.txRefId;
            transactionEntity.TxSource = transactionsData.TxSource;
            transactionEntity.TxSubType = transactionsData.TxSubType;
            transactionEntity.TxType = transactionsData.TxType;
            transactionEntity.TxWallet = transactionsData.TxSubType?.ToLower() == TransactionConstants.crypto ? transactionViewModel.WalletCode : customerWallet.Currency;
            transactionEntity.Network = transactionViewModel.Network;
            transactionEntity.RateinBase = transactionsData.RateInBase;
            transactionEntity.Price = transactionsData.Price;
            transactionEntity.Volume = string.Equals(transactionsData.TxType, "deposit", StringComparison.OrdinalIgnoreCase)
            ? transactionsData.convertedusdamount : (transactionViewModel.Amount ?? 0.0M);
            transactionEntity.Before = beforeCustomerWalletBalance ?? 0.0M;
            transactionEntity.Comission = transactionsData.comissions;
            transactionEntity.Amount = string.Equals(transactionsData.TxType, "deposit", StringComparison.OrdinalIgnoreCase)
            ? transactionsData.convertedusdamount : ((transactionViewModel.Amount ?? 0.0M) - (transactionEntity.Comission ?? 0));
            transactionEntity.After = string.Equals(transactionsData.TxType, TransactionConstants.withdraw, StringComparison.OrdinalIgnoreCase) ? (customerWallet.Amount ?? 0.0M) - (transactionEntity.Volume ?? 0.0M)
                : (beforeCustomerWalletBalance ?? 0.0M) + (transactionEntity.Volume ?? 0.0M);
            transactionEntity.Fee = transactionsData.Fee;
            transactionEntity.Profit = transactionsData.Profit;
            transactionEntity.CompanyProfit = transactionsData.CompanyProfit;
            transactionEntity.AffilateFee = transactionsData.AffilateFee;
            transactionEntity.AffilateFeePercentage = transactionsData.AffilateFeePercentage;
            transactionEntity.State = CommonConnection.IsCardProvider == false ? "Approved" : transactionsData.status;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.CreatedBy = transactionViewModel.CreatedBy;
            transactionEntity.PayReceiveABId = transactionViewModel.AddressbookId;
            transactionEntity.Status = 1;

            return transactionEntity;
        }
        //need remove walletentity
        public static TransactionEntity FillTransactionInsertion(TransactionViewModel transactionViewModel, CustomerWalletMaster customerWalletMaster, CustomerWallet customerWallet, TransactionEntity transactionEntity, TransactionsData transactionsData, CommissionValues customerCommissionData, decimal? beforeCustomerWalletBalance, decimal? beforeCustomerWalletMasterBalance)
        {
            transactionEntity.AccNoOrCryptoAddress = transactionViewModel.WalletAddress;
            transactionEntity.CustomerId = transactionViewModel.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = transactionsData.TxId;
            transactionEntity.TxRef = transactionsData.txRefId;
            transactionEntity.TxSource = transactionsData.TxSource;
            transactionEntity.TxSubType = transactionsData.TxSubType;
            transactionEntity.TxType = transactionsData.TxType;
            transactionEntity.TxWallet = transactionsData.TxSubType?.ToLower() == TransactionConstants.crypto ? transactionViewModel.WalletCode : customerWallet.Currency;
            transactionEntity.Network = transactionViewModel.Network;

            transactionEntity.RateinBase = transactionsData.RateInBase;
            transactionEntity.Price = transactionsData.RateInBase;
            transactionEntity.Volume = customerCommissionData.RequestedAmount ?? 0.00m;
            transactionEntity.Before = beforeCustomerWalletMasterBalance ?? 0.0M;
            transactionEntity.Comission = customerCommissionData.CommissionValue;
            transactionEntity.Amount = customerCommissionData.ReceivedAmount ?? 0.0m;
            transactionEntity.After = string.Equals(transactionsData.TxType, "deposit", StringComparison.OrdinalIgnoreCase) ? ((beforeCustomerWalletMasterBalance ?? 0.00m) + customerCommissionData.ReceivedAmount) : (beforeCustomerWalletMasterBalance - customerCommissionData.RequestedAmount);
            transactionEntity.Profit = customerCommissionData.Profit;
            transactionEntity.Fee = customerCommissionData.Fee;
            transactionEntity.FlatFee = SetCrypto(customerCommissionData.FlatFee ?? 0.0M);
            transactionEntity.AffilateFee = customerCommissionData.AffilateFee;
            transactionEntity.AffilateFeePercentage = customerCommissionData.AffilateFeePercentage;
            transactionEntity.OurCost = customerCommissionData.OurCost;
            transactionEntity.TotalComission = customerCommissionData.TotalComission;
            transactionEntity.CommissionJson = customerCommissionData.CommissionJson;
            transactionEntity.NetProfit = customerCommissionData.NetProfit;
            transactionEntity.CompanyProfit = customerCommissionData.CompanyProfit;

            transactionEntity.State = CommonConnection.IsCardProvider == false ? "Approved" : transactionsData.status;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.CreatedBy = transactionViewModel.CreatedBy;
            transactionEntity.PayReceiveABId = transactionViewModel.AddressbookId;
            transactionEntity.Status = 1;
            transactionEntity.TXActionType = "Deposit Crypto";
            transactionEntity.NetProfitInBase = customerCommissionData.NetProfitInBase;
            transactionEntity.CompanyProfitInBase = customerCommissionData.CompanyProfitInBase;
            transactionEntity.TotalReferelAmount = customerCommissionData.TotalreferelAmount;
            transactionEntity.ReferenceLevels = customerCommissionData.RefLevels;
            transactionEntity.ReferenceType = customerCommissionData.RefType;
            return transactionEntity;
        }

        public async Task<bool> CryptoDeposit(DepositTransferModel transactiondata)
        {
            string obj = JsonConvert.SerializeObject(transactiondata);
            var providerConfig = TransactionConfiguration();
            var KYTProvider = providerConfig.GetValueOrDefault("KYT");
            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_Method_Request_Came, obj);
            if (!string.IsNullOrEmpty(transactiondata.data.destination.id))
            {
                if (transactiondata?.data?.assetId?.ToUpper() == "USDT_BSC" || transactiondata?.data?.assetId?.ToUpper() == "USDC" || transactiondata?.data?.assetId?.ToUpper() == "USDT_ERC20" || transactiondata?.data?.assetId?.ToUpper() == "TRX_USDT_S2UZ" || transactiondata?.data?.assetId?.ToUpper() == "USDC_BSC" || transactiondata?.data?.assetId?.ToUpper() == "TRX_USDC_6NU3" || transactiondata?.data?.assetId?.ToUpper() == "USDC_POLYGON" || transactiondata?.data?.assetId?.ToUpper() == "USDT_POLYGON")
                {
                    decimal? depositcryptoamount = Convert.ToDecimal(transactiondata.data.amount);
                    if (depositcryptoamount <= 1)
                    {
                        return true;
                    }
                }
                if (transactiondata?.data?.sourceAddress?.ToUpper() == "TPDNBVERNUTUREZQNQBDJ9EJKU8UYQAY3S" || transactiondata?.data?.sourceAddress?.ToUpper() == "0X91471F1F0F262B333931FE1D3569E88A0F118633")
                {
                    return true;
                }

                CustomerEntity? customer = new CustomerEntity();
                //MerchantEntity? merchantEntity = new MerchantEntity();
                //Guid? merchantId = null;
                customer = await _transactionContext.customerEntities.Where(c => c.VaultAccountId == transactiondata.data.destination.id).FirstOrDefaultAsync();

                //if (customer == null)
                //{
                //    merchantEntity = await _transactionContext.merchantEntities.Where(c => c.VaultAccountId == transactiondata.data.destination.id).FirstOrDefaultAsync();
                //    if (merchantEntity == null)
                //    {
                //        throw new DomainException(TransactionConstants.Merchant_not_found);
                //    }
                //    customer = await _transactionContext.customerEntities.Where(c => c.Id == merchantEntity.CustomerId).FirstOrDefaultAsync();
                //    merchantId = merchantEntity.Id;
                //}
                //else
                //{
                //    merchantEntity = await _transactionContext.merchantEntities.Where(c => c.VaultAccountId == transactiondata.data.destination.id).FirstOrDefaultAsync();
                //    merchantId = (merchantEntity != null && merchantEntity.Id != Guid.Empty) ? merchantEntity.Id : null;
                //}

                if (customer != null)
                {
                    var transactionHash = _transactionContext.transactionEntities.Where(a => a.TxRef == transactiondata.data.txHash && a.CustomerId == customer.Id).FirstOrDefault();
                    _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_TransactionHash, transactionHash);

                    if (transactionHash == null)
                    {
                        CustomerWallet? customerWallet = new();
                        //if (merchantEntity != null && merchantEntity.Id != Guid.Empty)
                        //{
                        //    customerWallet = await _transactionContext.customerWallets.Where(c => c.CustomerId == customer.Id && c.CoinNetworkId == transactiondata.data.assetId && c.MerchantId == merchantEntity.Id && c.AccNoOrCryptoAddress == transactiondata.data.destinationAddress).FirstOrDefaultAsync();
                        //}
                        //else
                        //{
                        customerWallet = await _transactionContext.customerWallets.Where(c => c.CustomerId == customer.Id && c.CoinNetworkId == transactiondata.data.assetId && c.AccNoOrCryptoAddress == transactiondata.data.destinationAddress).FirstOrDefaultAsync();

                        //}
                        if (customerWallet == null)
                        {
                            _logger.Information(TransactionConstants.Customer_wallet_not_found, obj);
                            throw new DomainException(TransactionConstants.Customer_wallet_not_found);
                        }
                        var customerWalletMaster = await _transactionContext.customerWalletMasters.Where(c => customerWallet.WalletId == c.Id).FirstOrDefaultAsync();

                        TransactionEntity transactionEntity = new();
                        string trxId = GenerateTransactionCode("D");
                        string txId = transactiondata.data.txHash ?? string.Empty;

                        TransactionViewModel transactionViewModel = new TransactionViewModel();
                        decimal rateInBase = 0m;
                        decimal price = 0m;
                        string txSource = string.Empty;
                        string TxSubType = string.Empty;
                        string TxType = string.Empty;
                        decimal? depositCoomission = 0m;

                        var transactionMinimumFee = JsonConvert.DeserializeObject<List<MinimumTransactionFee>>(CommonConnection.TransactionMinimumFee);
                        var depositCryptoMinimum = transactionMinimumFee?.FirstOrDefault(a => a.TransactionType == "DepositCryptoMinFee");
                        decimal? AfterDiscountCommission = 0.0M;
                        decimal? beforeCustomerWalletBalance = 0.0M;
                        decimal? beforeCustomerWalletMasterBalance = 0.0M;
                        CommissionValues customerCommissionData = new();
                        int? transactionStatus = 3;
                        ProductsEntity? productsEntity = await _transactionContext.productsEntities.Where(p => p.Id == customerWallet.ProductId).FirstOrDefaultAsync();
                        if (productsEntity == null)
                        {
                            throw new DomainException(TransactionConstants.Products_not_found);
                        }
                        var minLimit = await _transactionContext.CommissionEntities.Where(a => a.Currency == customerWallet.Currency && a.ProductId == productsEntity.Id && a.Action.ToUpper() == "DEPOSITCRYPTO").Select(a => a.MinLimit ?? 0).FirstOrDefaultAsync();
                        if (Convert.ToDecimal(depositCryptoMinimum?.Value) <= Convert.ToDecimal(transactiondata.data.amount))
                        {
                            transactionStatus = 1;
                            rateInBase = _providerService.CryptoToFiatConverter(customerWallet.Currency, CommonConnection.BaseCurrency, 1);
                            customerCommissionData = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType ?? string.Empty, customer.ReferralValue ?? string.Empty, customer.Id, productsEntity.Id, customer.ReferralPercentage, Convert.ToDecimal(transactiondata.data.amount), customer.AccountType ?? string.Empty, customer.AffiliateReferralCode ?? string.Empty, customer.ReferralCode ?? string.Empty, TransactionConstants.DEPOSITCRYPTO, 0, null, null, false, rateInBase);

                            AfterDiscountCommission = (customerCommissionData.TotalComission ?? 0);
                            beforeCustomerWalletBalance = customerWallet.Amount;
                            beforeCustomerWalletMasterBalance = customerWalletMaster.Available;
                            if (Convert.ToDecimal(transactiondata.data.amount) < minLimit)
                            {
                                transactionStatus = 3;
                            }
                            if (KYTProvider == null && Convert.ToDecimal(transactiondata.data.amount) > minLimit)
                            {
                                DepositCryptoAmountUpdate((decimal)transactiondata.data.amount, customerWalletMaster, customerWallet, AfterDiscountCommission);
                            }
                        }

                        DepositCrytoComissionCalcuation(productsEntity, customerWallet, out transactionViewModel, out rateInBase, out price, out txSource, out TxSubType, out TxType, out depositCoomission);

                        if (transactiondata.data.amount == null)
                        {
                            _logger.Information(TransactionConstants.Transaction_data_not_found, obj);
                            throw new DomainException(TransactionConstants.Transaction_data_not_found);
                        }
                        else if (customerWalletMaster == null)
                        {
                            _logger.Information(TransactionConstants.Customer_wallet_not_found, obj);
                            throw new DomainException(TransactionConstants.Customer_wallet_not_found);
                        }
                        else if (string.IsNullOrWhiteSpace(transactiondata.data.sourceAddress))
                        {
                            _logger.Information(TransactionConstants.Transaction_data_not_found, obj);
                            throw new DomainException(TransactionConstants.Transaction_data_not_found);
                        }
                        FillTransactionViewModel(transactiondata.data.sourceAddress, (decimal)transactiondata.data.amount, customerWalletMaster, customerWallet, transactionViewModel);
                        transactionEntity.Id = Guid.NewGuid();

                        string status = "Approved";
                        TransactionsData transactionsData = new TransactionsData();
                        transactionsData.TxId = trxId;
                        transactionsData.RateInBase = rateInBase;
                        transactionsData.Price = price;
                        transactionsData.TxSource = txSource;
                        transactionsData.TxSubType = TxSubType;
                        transactionsData.TxType = TxType;
                        transactionsData.comissions = AfterDiscountCommission;
                        transactionsData.convertedusdamount = Convert.ToDecimal(transactiondata.data.amount);
                        transactionsData.status = status;
                        transactionsData.txRefId = txId;
                        transactionEntity = FillTransactionInsertion(transactionViewModel, customerWalletMaster, customerWallet, transactionEntity, transactionsData, customerCommissionData, beforeCustomerWalletBalance, beforeCustomerWalletMasterBalance);
                        transactionEntity.TxActionFrom = "Deposit";
                        transactionEntity.Remarks = "Deposit Completed";
                        transactionEntity.AdminState = "Approved";
                        transactionEntity.Action = "Deposit";
                        transactionEntity.SourceWallet = "Crypto Wallet";
                        transactionEntity.IsCompleted = true;
                        // transactionEntity.TypeId = merchantId;
                        transactionEntity.Status = transactionStatus;
                        transactionEntity.CreatedBy = customer.UserName;
                        transactionEntity.TotalComission = AfterDiscountCommission;
                        transactionEntity.ProductType = "DepositCrypto";
                        transactionEntity.TXActionType = "Deposit Crypto";
                        transactionEntity.ProductId = productsEntity.Id;
                        // transactionEntity.MerchantId = merchantId;
                        transactionEntity.AffilateFee = customerCommissionData.AffilateFee;
                        transactionEntity.AffilateCustomerId = customer.ReferralCustomerId;
                        transactionEntity.CustomerWalletMasterId = customerWalletMaster.Id;

                        if (KYTProvider != null && (KYTProvider.ToLower() == "sumsub" || KYTProvider.ToLower() == "aml"))
                        {
                            transactionEntity.AdminState = "Pending";
                            transactionEntity.State = "Pending";
                            transactionEntity.AMLStatus = "Pending";
                            transactionEntity.Remarks = null;

                            Nofitications.SendNofitications(transactionEntity.CustomerId ?? Guid.Empty, TransactionConstants.DepositCrypto, $"Your {transactionEntity.TxType.ToLower()} of {SetCrypto(transactionEntity.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transactionEntity.TxWallet} {TransactionConstants.IsPending}", TransactionConstants.Exchange, CommonConstants.Customer);

                            EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "Transaction", "DepositCrypto", transactionEntity.State, _configuration, _logger);
                        }

                        transactionEntity.PayReceiveABId = string.IsNullOrWhiteSpace(transactiondata.data.sourceAddress) ? null : await _transactionContext.payeeAccounts.Where(c => c.AccNoorWalletAddress.ToLower() == transactiondata.data.sourceAddress.ToLower() && c.CustomerId == transactionEntity.CustomerId && c.WhiteListState == "Approved").Select(c => (Guid?)c.Id).FirstOrDefaultAsync();


                        _transactionContext.transactionEntities.Add(transactionEntity);
                        _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_TransactionData, transactionsData);

                        CryptoSweepingEntity cryptoSweepingEntity = new();
                        var IsNativeCoin = await _transactionContext.WalletConfigurationsEntities.Where(a => a.WalletCode == customerWallet.Currency && a.Network == customerWallet.Network).Select(a => a.IsNativeCoin).FirstOrDefaultAsync();

                        if (KYTProvider == null && Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(transactiondata.data.amount) && Convert.ToDecimal(transactiondata.data.amount) > minLimit)
                        {
                            List<AdminSweepAddress> adminSweepAddresses =
       JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSweepAddress>();
                            var sweepAddress = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "CardCollectionVault" && a.Coin.ToUpper() == transactionEntity.TxWallet.ToUpper() && a.NetWork == transactionEntity.Network);
                            if (sweepAddress == null)
                                throw new DomainException(TransactionConstants.SweepAddress_not_found);

                            cryptoSweepingEntity.DestinationAddress = sweepAddress.Address;
                            cryptoSweepingEntity.Id = Guid.NewGuid();
                            cryptoSweepingEntity.CustomerId = transactionEntity.CustomerId;
                            cryptoSweepingEntity.TransactionId = transactionEntity.Id;
                            cryptoSweepingEntity.Amount = IsNativeCoin != null && IsNativeCoin == true ? Convert.ToDecimal(transactiondata.data.amount - Convert.ToDouble(sweepAddress.NativeGasAmount)) : Convert.ToDecimal(transactiondata.data.amount);
                            cryptoSweepingEntity.SourceVaultAccountId =/* merchantEntity?.VaultAccountId*/customer.VaultAccountId;
                            cryptoSweepingEntity.SourceAddress = transactiondata.data.destinationAddress;
                            cryptoSweepingEntity.DestinationAddress = sweepAddress.Address;
                            cryptoSweepingEntity.DestinationVaultId = sweepAddress.VaultId;
                            cryptoSweepingEntity.WalletCode = transactionEntity.TxWallet;
                            cryptoSweepingEntity.Network = transactionEntity.Network;
                            cryptoSweepingEntity.CoinNetworkId = sweepAddress.NetworkId;
                            cryptoSweepingEntity.State = "Submitted";
                            cryptoSweepingEntity.CreatedDate = DateTime.UtcNow;
                            cryptoSweepingEntity.CreatedBy = transactionEntity.CreatedBy;
                            cryptoSweepingEntity.Remarks = "Sweeping from " + cryptoSweepingEntity.SourceVaultAccountId + " to " + cryptoSweepingEntity.DestinationAddress;
                            cryptoSweepingEntity.IsGasFilled = IsNativeCoin != null && IsNativeCoin == true ? true : false;
                            _transactionContext.cryptoSweepingEntities.Add(cryptoSweepingEntity);
                            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_CryptoSweepData, cryptoSweepingEntity);
                        }
                        var sweepConfig = JsonConvert.DeserializeObject<AutoSweep>(CommonConnection.AutoSweep);
                        WithdrawalGas withdrawalGas = new WithdrawalGas
                        {
                            ValutId = /*merchantEntity?.VaultAccountId*/customer.VaultAccountId,
                            WalletAddress = transactiondata.data.destinationAddress,
                            NetWork = transactionViewModel.Network,
                            TransactionId = transactionEntity.Id
                        };
                        ActivityInsertion(JsonConvert.SerializeObject(transactiondata), customer, transactionEntity, transactionViewModel, sweepConfig, withdrawalGas, KYTProvider);

                        await _transactionContext.SaveChangesAsync();
                        LoyaltyDepositTransactionMessage(customer.Id, transactionEntity);

                        if (KYTProvider == null && Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(transactiondata.data.amount))
                        {
                            await Nofitications.SendNofitications(transactionEntity.CustomerId ?? Guid.Empty, transactionEntity.TXActionType, $"Your {transactionEntity.TxType.ToLower()} of {SetCrypto(transactionEntity.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transactionEntity.TxWallet} {TransactionConstants.IsApproved}", TransactionConstants.Exchange, CommonConstants.Customer);
                            await TransactionNotification(transactionEntity, transactionEntity.Amount ?? 0.0M, TransactionConstants.DepositCrypto, productsEntity.AppName);
                            if (Convert.ToDecimal(transactiondata.data.amount) > minLimit && IsNativeCoin != true)
                            {
                                await FillFisrtTimeDepositGas(withdrawalGas);
                            }
                            EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "transaction", "DepositCrypto", transactionEntity.State, _configuration, _logger);
                        }


                        if (KYTProvider != null && (KYTProvider.ToLower() == "sumsub" || KYTProvider.ToLower() == "aml"))
                        {
                            AmlServiceBusModelDto aMLServiceBusModelDto = new();
                            try
                            {
                                aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
                                aMLServiceBusModelDto.Address = transactiondata.data.destinationAddress;
                                aMLServiceBusModelDto.TxHash = transactiondata.data.txHash;
                                aMLServiceBusModelDto.Asset = transactionEntity.Network;
                                aMLServiceBusModelDto.Direction = "deposit";
                                aMLServiceBusModelDto.CustomerId = transactionEntity.CustomerId;
                                aMLServiceBusModelDto.Provider = KYTProvider;

                                SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusTopic").Value);
                                await senders.SendMessage(aMLServiceBusModelDto);
                            }
                            catch
                            {
                                _logger.Error("AML ServiceBus Model Object:", aMLServiceBusModelDto);
                            }
                        }



                        #region OldCode
                        //if (CommonConnection.IsAMLEnabled && Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(transactiondata.data.amount))
                        //{
                        //    AmlServiceBusModelDto aMLServiceBusModelDto = new();
                        //    try
                        //    {
                        //        aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
                        //        aMLServiceBusModelDto.Address = transactiondata.data.destinationAddress;
                        //        aMLServiceBusModelDto.TxHash = transactiondata.data.txHash;
                        //        aMLServiceBusModelDto.Direction = "deposit";

                        //        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("aMLRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("aMLRiskScoreExchangaPay:ServiceBusTopic").Value);
                        //        await senders.SendMessage(aMLServiceBusModelDto);
                        //    }
                        //    catch
                        //    {
                        //        _logger.Error("AML ServiceBus Model Object:", aMLServiceBusModelDto);
                        //    }
                        //}
                        //if (KYTProvider.ToLower()== "sumsub")
                        //{
                        //    AmlServiceBusModelDto aMLServiceBusModelDto = new();
                        //    try
                        //    {
                        //        aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
                        //        aMLServiceBusModelDto.Address = transactiondata.data.destinationAddress;
                        //        aMLServiceBusModelDto.TxHash = transactiondata.data.txHash;
                        //        aMLServiceBusModelDto.Direction = "deposit";
                        //        aMLServiceBusModelDto.CustomerId = transactionEntity.CustomerId;
                        //        aMLServiceBusModelDto.Provider = KYTProvider;

                        //        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("aMLRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("aMLRiskScoreExchangaPay:ServiceBusTopic").Value);
                        //        await senders.SendMessage(aMLServiceBusModelDto);
                        //    }
                        //    catch
                        //    {
                        //        _logger.Error(" Sumsub Model Object:", aMLServiceBusModelDto);
                        //    }
                        //}
                        #endregion OlCode



                        return true;
                    }
                }
            }
            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_Method_Executed_Successfully);
            return false;
        }
        private static Dictionary<string, string> TransactionConfiguration()
        {
            var transactionConfigJson = EnvConfiguration.GetENVConfiguration.config
        .FirstOrDefault(c => c.Name == "KYTandTravelRule")?.ValueorJson;

            if (string.IsNullOrEmpty(transactionConfigJson))
                return new Dictionary<string, string>();

            var transactionConfig = JsonConvert.DeserializeObject<KYTandTravelRuleConfig>(transactionConfigJson);

            return new Dictionary<string, string>
            {
                ["KYT"] = transactionConfig?.KYT?.IsEnable == 1 ? transactionConfig.KYT.Provider : null,
                ["TravelRule"] = transactionConfig?.TravelRule?.IsEnable == 1 ? transactionConfig.TravelRule.Provider : null
            };
        }
        private void LoyaltyDepositTransactionMessage(Guid customerId, TransactionEntity transactions)
        {
            var loyaltyData = JsonConvert.DeserializeObject<Loyalty>(CommonConnection.LoyaltyProgram);
            if (loyaltyData?.LoyaltyProgram.Enabled == true)
            {
                var loyaltyTopupTransaction = new LoyaltySummary
                {
                    EventType = "transaction.completed",
                    Data = new LoyaltyDetails
                    {
                        TransactionId = transactions.Id.ToString(),
                        CustomerId = customerId.ToString(),
                        TransactionType = "Deposit",
                        Amount = transactions?.Amount ?? 0M,
                        Currency = transactions?.TxWallet
                    }
                };
                _ = Task.Run(() => _loyaltyQueueMessageSender.AzureQueueSendMessage(loyaltyTopupTransaction, _logger));
            }
        }

        public async Task<decimal?> MetfaOneCoinValue(string Currency)
        {
            if (Currency.ToLower() == "metaf")
            {
                HttpClient client = new HttpClient();
                string url = $"{CommonConnection.MetfaBaseURL}v4/public/ticker/price?symbol=metaf_usdt";
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                MetfaOneCoinValues metfaOneCoinValues = JsonConvert.DeserializeObject<MetfaOneCoinValues>(responseBody);

                if (metfaOneCoinValues != null && metfaOneCoinValues.result.Length > 0)
                {
                    string priceString = metfaOneCoinValues.result.First().p;
                    if (decimal.TryParse(priceString, out decimal price))
                    {
                        return price;
                    }
                }
            }
            return 0.0M;
        }

        public async Task<(CustomerWallet, CustomerWalletMaster)> AddWalletDepositCrypto(AddWallets addWallets, string appName)
        {
            _logger.Information(WalletConstant.AddDepositCryptoWalletsandNetwork, addWallets, appName);

            var customerEntity = await _transactionContext.customerEntities.Where(a => a.Id == addWallets.CustomerId).FirstOrDefaultAsync();
            CustomerWalletMaster memberWalletMaster = new CustomerWalletMaster();
            CustomerWallet memberWalletEntity = new CustomerWallet();
            if (customerEntity != null && !string.IsNullOrEmpty(customerEntity.VaultAccountId))
            {
                ProductsEntity? productsEntity = await _transactionContext.productsEntities.Where(x => x.Code == addWallets.CoinCode && x.Network == addWallets.NetWork && x.Type.ToLower() == appName.ToLower() && x.CurrencyType == "Crypto").FirstOrDefaultAsync();
                if (productsEntity != null)
                {
                    var customerWalletMaster = _transactionContext.customerWalletMasters.Where(k => k.CustomerId == addWallets.CustomerId && k.CurrencyCode == addWallets.CoinCode && k.Type == "Crypto").FirstOrDefault();
                    if (customerWalletMaster == null)
                    {
                        memberWalletMaster.Id = Guid.NewGuid();
                        memberWalletMaster.CustomerId = addWallets.CustomerId;
                        memberWalletMaster.Currency = productsEntity.Name;
                        memberWalletMaster.CurrencyCode = productsEntity.Code;
                        memberWalletMaster.Type = productsEntity.CurrencyType;
                        memberWalletMaster.Available = 0M;
                        memberWalletMaster.Status = 1;
                        memberWalletMaster.CreatedDate = DateTime.UtcNow;
                        memberWalletMaster.AppName = productsEntity.Type;

                        _transactionContext.customerWalletMasters.Add(memberWalletMaster);
                        await _transactionContext.SaveChangesAsync();
                        CustomerWalletCreationByNetwork(customerEntity, productsEntity, memberWalletMaster, memberWalletEntity, addWallets);
                    }
                    else
                    {
                        CustomerWalletCreationByNetwork(customerEntity, productsEntity, customerWalletMaster, memberWalletEntity, addWallets);
                    }
                    await _transactionContext.SaveChangesAsync();
                    return (memberWalletEntity, customerWalletMaster);
                }
                else
                {
                    throw new DomainException(WalletConstant.Coin_Network_NotAvailable);
                }
            }
            return (memberWalletEntity, memberWalletMaster);
        }

        public async Task<bool> UpdateDeposit(string payload)
        {
            const int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    _logger.Information(CommonConstants.UpdateDeposit_Method_Request_Came, payload);
                    RechargeData? data = JsonConvert.DeserializeObject<RechargeData>(payload);
                    if (data != null)
                    {
                        CustomerWallet customerWallet1 = new();
                        ApprovalClass? approvaladminconguration = JsonConvert.DeserializeObject<ApprovalClass>(CommonConnection.AdminApprovals);
                        string status = approvaladminconguration != null && approvaladminconguration.IsFiatDepositAdminApprovalRequired ? "Submitted" : "Approved";
                        if (status.ToLower() == "approved")
                        {
                            var customerTransaction = await _transactionContext.transactionEntities.Where(a => a.TxTradeNo.ToLower() == (data.TaskId ?? string.Empty).ToLower() && (a.TxSubType ?? string.Empty).ToLower() == "fiat" && (a.TxSource ?? string.Empty).ToLower() == "cards").FirstOrDefaultAsync();

                            if (customerTransaction != null && (customerTransaction.State ?? string.Empty).ToLower() != "approved" && (data.Status ?? string.Empty).ToUpper() == "SUCCESS")
                            {
                                var customerTransData = (from wallet in _transactionContext.customerWallets.AsQueryable()
                                                         join custmaster in _transactionContext.customerWalletMasters.AsQueryable()
                                                         on wallet.WalletId equals custmaster.Id
                                                         where wallet.AccountId == data.CardId && wallet.CurrencyType.ToLower() == "fiat"
                                                         select new { wallet, custmaster }).FirstOrDefault();
                                if (data.TaskId != null)
                                {
                                    customerWallet1 = customerTransData.wallet;
                                    customerTransData.wallet.Amount = (customerTransData.wallet.Amount != null ? customerTransData.wallet.Amount : 0.0M) + customerTransaction.Amount;
                                    customerTransData.custmaster.Available += customerTransaction.Amount;
                                    customerTransaction.State = "Approved";

                                    var originalVersion = customerWallet1.ConcurrencyStamp;
                                    customerWallet1.ConcurrencyStamp = Guid.NewGuid().ToString();
                                    _transactionContext.Entry(customerWallet1).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;

                                    _transactionContext.customerWalletMasters.Update(customerTransData.custmaster);
                                    _transactionContext.customerWallets.Update(customerTransData.wallet);
                                    customerTransaction.Remarks = "Recharge Completed";
                                    customerTransaction.AdminState = "Approved";
                                    customerTransaction.TransactionStatus = "Completed";
                                    customerTransaction.IsCompleted = true;

                                    _transactionContext.transactionEntities.Update(customerTransaction);
                                    _auditLogInsertion.InsertAuditLog(customerTransaction.CustomerId.Value, "Exchange", customerTransaction.Action, customerTransaction.Remarks, "", customerTransaction.TxTradeNo, customerTransData.wallet.Amount.ToString(), customerTransData.custmaster.Available.ToString(), Guid.Empty);
                                    try
                                    {
                                        var (customerTransactionCryptoData, customerRefrralWallet, customerRefrralCryptoMatserWallet) = await ReferralCommission(customerTransaction);
                                        if (customerRefrralWallet != null)
                                        {
                                            var customerData = await _transactionContext.customerEntities.Where(a => a.Id == customerWallet1.CustomerId).FirstOrDefaultAsync();
                                            CustomerReferralTransactionInsertion(customerTransaction, customerTransactionCryptoData, customerRefrralWallet, customerRefrralCryptoMatserWallet, customerData);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        _auditLogInsertion.InsertAuditLog(customerTransaction.CustomerId.Value, "Exchange", "Deposit", "", "", "", ex.Message, ex.Message, Guid.Empty);
                                    }
                                }
                                else if (data.Status.ToUpper() == "FAILED")
                                {
                                    var customerWallet = await (from wallet in _transactionContext.customerWallets.AsQueryable()
                                                                join custmaster in _transactionContext.customerWalletMasters.AsQueryable()
                                                                on wallet.WalletId equals custmaster.Id
                                                                where wallet.CustomerId == customerTransData.wallet.CustomerId && wallet.CurrencyType.ToLower() == "crypto"
                                                                select new { wallet, custmaster }).FirstOrDefaultAsync();
                                    customerWallet1 = customerWallet.wallet;

                                    customerTransaction.State = "Rejected";
                                    customerTransaction.Remarks = data.Remarks;
                                    customerTransaction.TransactionStatus = "Rejected";
                                    _transactionContext.transactionEntities.Update(customerTransaction);

                                    var cryptotransaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == customerTransaction.DepositRefId);
                                    if (cryptotransaction != null)
                                    {
                                        var customerWalletmastercrypto = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(a => a.Id == cryptotransaction.CustomerWalletMasterId);
                                        if (customerWalletmastercrypto != null)
                                        {
                                            customerWalletmastercrypto.Available += cryptotransaction.Volume;
                                            var originalVersion = customerWalletmastercrypto.ConcurrencyStamp;
                                            customerWalletmastercrypto.ConcurrencyStamp = Guid.NewGuid().ToString();
                                            _transactionContext.Entry(customerWalletmastercrypto).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;
                                            _transactionContext.customerWalletMasters.Update(customerWalletmastercrypto);

                                            cryptotransaction.State = "Rejected";
                                            cryptotransaction.AdminState = "Rejected";
                                            cryptotransaction.TransactionStatus = "Rejected";
                                            cryptotransaction.Remarks = data.Remarks;
                                            _transactionContext.transactionEntities.Update(cryptotransaction);
                                        }
                                    }
                                }
                            }

                            _activityLogs.InsertActivityLog(new ActivityModel { CustomerId = customerTransaction.CustomerId.Value, Action = "Fiat transaction", TypeId = customerTransaction.Id, Feature = "Cards", RouteMethod = " ", Payload = payload, RetryCount = 0, Status = customerTransaction.State, Url = "api/v1/Crypto/cardscallbacks", Recorder = 6 });

                            await _transactionContext.SaveChangesAsync();

                            await TransactionNotification(customerTransaction, SetFiat(customerTransaction.Amount.Value), customerWallet1.ProductName + " " + "Recharge", "Cards");
                            await Nofitications.SendNofitications(customerTransaction.CustomerId.Value, customerWallet1.ProductName + " " + "Recharge", "Your " + customerTransaction.TxType + " of " + SetFiat(customerTransaction.Amount ?? 0.0M) + " " + customerTransaction.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Exchange, "");
                            if (customerTransaction != null)
                            {
                                EmailNotifications.NotificationServiceBus(customerTransaction.Id, customerTransaction.CustomerId.Value, "Top Up", "Card Top Up", TransactionConstants.Approved, _configuration, _logger);
                            }

                            if (data.Status?.ToLower() == "success" && customerTransaction != null)
                            {
                                var cryptotransaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == customerTransaction.DepositRefId);

                                if (cryptotransaction != null && cryptotransaction.State.ToLower() == "approved" && cryptotransaction.AdminState.ToLower() == "approved" && cryptotransaction.TotalReferelAmount > 0.0M && cryptotransaction.ReferenceLevels != null)
                                {
                                    var json = string.Empty;
                                    CustomerLevelBonusDto customerLevelBonus = new();
                                    try
                                    {
                                        customerLevelBonus.TransactionId = cryptotransaction.Id;
                                        customerLevelBonus.CustomerId = cryptotransaction.CustomerId.Value;

                                        json = JsonConvert.SerializeObject(customerLevelBonus);
                                        _logger.Information(TransactionConstants.CustomerLevelBonus_Request_Object, json);

                                        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);

                                        await senders.SendMessage(customerLevelBonus);
                                    }
                                    catch
                                    {
                                        _logger.Error(TransactionConstants.CustomerLevelBonusDto_Service_Bus_Failed, json);
                                    }
                                }
                            }
                        }
                    }
                    _logger.Information(CommonConstants.UpdateDeposit_Method_Executed_Successfully);
                    return true;
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.Error(ex, "Concurrency exception during DepositTopUp attempt {Attempt}", attempt + 1);
                    _transactionContext.ChangeTracker.Clear();
                    if (attempt == maxRetries - 1)
                        return false;

                    await Task.Delay(Random.Shared.Next(10, 50));
                }
            }
            return true;
        }
        public IQueryable<AdminTransaction> CustomerComplianceTransaction(string type, string txSource, Guid id)
        {
            var typeToCodeMap = new Dictionary<string, string>
                                {
                                    { "depositcrypto", "Deposit Crypto" },
                                    { "depositfiat", "Deposit Fiat" },
                                    { "withdrawcrypto", "Withdraw Crypto" },
                                    { "withdrawfiat", "Withdraw Fiat" },
                                    { "bankaccountcreation", "Account Creation" },
                                    { "bankdepositfiat", "Bank Deposit Fiat" },
                                    { "bankwithdrawfiat", "Bank Withdraw Fiat" },
                                    { "cards", "Cards" },
                                    { "payin", "Pay In" },
                                    { "payoutcrypto", "Payout Crypto" },
                                    { "payoutfiat", "Payout Fiat" },
                                    { "batchpayoutcrypto", "Batch Payout Crypto" }
                                };

            return (from transaction in _transactionContext.transactionEntities.AsQueryable()
                    join cum in _transactionContext.customerEntities
                    on transaction.CustomerId equals cum.Id
                    where ((txSource.ToLower() != "all" ? transaction.TxSource.ToLower() == txSource.ToLower() : true)
                    && (type.ToLower() != "all" ? transaction.ProductType.ToLower() == type.ToLower() : true)
                           && (transaction.CustomerId == id || id == Guid.Empty) && transaction.Status == 1 && transaction.TxSubType.ToLower() == "crypto")
                    select new AdminTransaction
                    {
                        Id = transaction.Id,
                        CustomerId = cum.Id,
                        CustomerName = cum.FullName,
                        TxId = transaction.TxId,
                        AccountNumberOrAddress = transaction.AccNoOrCryptoAddress,
                        Date = transaction.TxDate.Value,
                        Module = transaction.TxSource,
                        Type = transaction.ProductType != null
                            ? (typeToCodeMap.ContainsKey(transaction.ProductType) ? typeToCodeMap[transaction.ProductType] : transaction.TxType + " " + transaction.TxSubType)
                            : (transaction.TxType != null || transaction.TxSubType != null ? $"{transaction.TxType} {transaction.TxSubType}".Trim() : null),

                        Currency = transaction.TxWallet,

                        Network = transaction.Network.ToLower() == TransactionConstants.sepa ? TransactionConstants.SEPA : transaction.Network,
                        BeforeAmount = transaction.Before,

                        Amount = AmountTransactions(transaction.TxType, transaction.TxSubType, transaction.Amount ?? 0.0M, transaction.Volume ?? 0.0M),

                        AfterAmount = transaction.After,
                        Commission = transaction.Comission,
                        FlatFee = (transaction.FlatFee ?? 0.0M),
                        FreightFee = SetCrypto(transaction.FreightFee ?? 0.0M),
                        TotalComission = SetCrypto(transaction.TotalComission ?? 0.0M),
                        OurCost = SetCrypto(transaction.OurCost ?? 0.0M),
                        Profit = SetCrypto(transaction.Profit ?? 0.0M),
                        AffilateFee = SetCrypto(transaction.AffilateFee ?? 0.0M),
                        NetProfit = SetCrypto(transaction.NetProfit ?? 0.0M),
                        CompanyProfit = transaction.CompanyProfit,

                        AdminStatus = transaction.AdminState,
                        TransactionReference = transaction.TxRef,
                        SenderName = transaction.SenderName,
                        SenderBankName = transaction.SenderBankName,
                        SenderBankAccountNumber = transaction.SenderAccountNumber,
                        Remarks = transaction.Remarks,

                        CommissionInfo = transaction.CommissionJson,
                        AMLStatus = transaction.AMLStatus,
                        Riskscore = transaction.RiskScore,
                        RiskScoreProvider = transaction.AMLProvider,
                        Status = transaction.State
                    }).OrderByDescending(a => a.Date).AsQueryable();
        }

        public async Task<IQueryable<AdminTransaction>> CustomerTransaction(string type, string txSource, Guid id, bool isUser)
        {

            if (!await _transactionContext.transactionEntities.AnyAsync())
            {
                return Enumerable.Empty<AdminTransaction>().AsQueryable();
            }
            var typeToCodeMap = new Dictionary<string, string>
                                {
                                    { "depositcrypto", "Deposit Crypto" },
                                    { "depositfiat", "Deposit Fiat" },
                                    { "withdrawcrypto", "Withdraw Crypto" },
                                    { "withdrawfiat", "Withdraw Fiat" },
                                    { "bankaccountcreation", "Account Creation" },
                                    { "bankdepositfiat", "Bank Deposit Fiat" },
                                    { "bankwithdrawfiat", "Bank Withdraw Fiat" },
                                    { "cards", "Cards" },
                                    { "payinfiat", "Pay In Fiat" },
                                    { "payincrypto", "Pay In Crypto" },
                                    { "payoutcrypto", "Payout Crypto" },
                                    { "payoutfiat", "Payout Fiat" },
                                    { "batchpayoutcrypto", "Batch Payout Crypto" }
                                };

            var productData = _transactionContext.productsEntities
                                         .Where(a => a.Type == "Crypto");

            var query = from transaction in _transactionContext.transactionEntities.AsQueryable()
                        join cum in _transactionContext.customerEntities
                        on transaction.CustomerId equals cum.Id into custGrp
                        from cum in custGrp.DefaultIfEmpty()
                        join prod in productData
              on transaction.ProductId equals prod.Id into prodGrp
                        from prod in prodGrp.DefaultIfEmpty()
                        where ((txSource.ToLower() != "all" ? transaction.TxSource.ToLower() == txSource.ToLower() : true)
                        && (type.ToLower() != "all"
                        ? transaction.ProductType != null &&
                          transaction.ProductType.Replace(" ", "").ToLower() == type.Replace(" ", "").ToLower()
                        : true) && (isUser ? transaction.CustomerId == id : true)
                        && (transaction.Status == 1 || transaction.Status == 3) && transaction.State.ToLower() != "dismissed")
                        select new AdminTransaction
                        {
                            Id = transaction.Id,
                            CustomerId = cum.Id,
                            TxId = transaction.TxId,
                            CustomerName = cum.FullName,
                            Date = transaction.TxDate.Value,
                            AccountNumberOrAddress = transaction.AccNoOrCryptoAddress,
                            Module = transaction.TxSource,
                            Type = transaction.ProductType != null
                                ? (typeToCodeMap.ContainsKey(transaction.ProductType) ? typeToCodeMap[transaction.ProductType] : (transaction.TxType == "buy" || transaction.TxType == "sell") ? transaction.TxType : transaction.TxType + " " + transaction.TxSubType)
                                : (transaction.TxType != null || transaction.TxSubType != null ? $"{transaction.TxType} {transaction.TxSubType}".Trim() : null),

                            Currency = transaction.TxWallet,


                            Network = transaction.Network.ToLower() == TransactionConstants.sepa ? TransactionConstants.SEPA : transaction.Network,

                            BeforeAmount = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.Before ?? 0.0M) : transaction.TxType == "Buy" ? SetFiat(transaction.Before ?? 0.0M) : transaction.TxType == "Sell" ? SetCrypto(transaction.Before ?? 0.0M) : SetFiat(transaction.Before ?? 0.0M),

                            Amount = AmountTransactions(transaction.TxType, transaction.TxSubType, transaction.Amount ?? 0.0M, transaction.Volume ?? 0.0M),


                            AfterAmount = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.After ?? 0.0M) : transaction.TxType == "Buy" ? SetFiat(transaction.After ?? 0.0M) : transaction.TxType == "Sell" ? SetCrypto(transaction.After ?? 0.0M) : SetFiat(transaction.After ?? 0.0M),
                            TowalletCode = transaction.TxWith,
                            ToValue = transaction.TxType == "Buy" ? SetCrypto(transaction.ToValue ?? 0.0M) : transaction.TxType == "Sell" ? SetFiat(transaction.ToValue ?? 0.0M) : SetCrypto(transaction.ToValue ?? 0.0M),
                            ToValueBefore = transaction.TxType == "Buy" ? SetCrypto(transaction.ToValueBefore ?? 0.0M) : transaction.TxType == "Sell" ? SetFiat(transaction.ToValueBefore ?? 0.0M) : SetCrypto(transaction.ToValue ?? 0.0M),
                            TovalueAfter = transaction.TxType == "Buy" ? SetCrypto(transaction.ToValueAfter ?? 0.0M) : transaction.TxType == "Sell" ? SetFiat(transaction.ToValueAfter ?? 0.0M) : SetCrypto(transaction.ToValueAfter ?? 0.00m),


                            Commission = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.Comission ?? 0.0M) : SetFiat(transaction.Comission ?? 0.0M),
                            FlatFee = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.FlatFee ?? 0.0M) : SetFiat(transaction.FlatFee ?? 0.0M),
                            FreightFee = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.FreightFee ?? 0.0M) : SetFiat(transaction.FreightFee ?? 0.0M),
                            TotalComission = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.TotalComission ?? 0.0M) : SetFiat(transaction.TotalComission ?? 0.0M),
                            OurCost = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.OurCost ?? 0.0M) : SetFiat(transaction.OurCost ?? 0.0M),
                            Profit = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.Profit ?? 0.0M) : SetFiat(transaction.Profit ?? 0.0M),
                            AffilateFee = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.AffilateFee ?? 0.0M) : SetFiat(transaction.AffilateFee ?? 0.0M),
                            NetProfit = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.NetProfit ?? 0.0M) : SetFiat(transaction.NetProfit ?? 0.0M),
                            CompanyProfit = transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.CompanyProfit ?? 0.0M) : SetFiat(transaction.CompanyProfit ?? 0.0M),
                            Action = transaction.Action,
                            ActionType = transaction.TXActionType,

                            AdminStatus = transaction.AdminState,
                            TransactionReference = transaction.TxRef,
                            SenderName = transaction.SenderName,
                            SenderBankName = transaction.SenderBankName,
                            SenderBankAccountNumber = transaction.SenderAccountNumber,
                            Remarks = transaction.Remarks,

                            CommissionInfo = transaction.CommissionJson,
                            AMLStatus = transaction.AMLStatus,
                            Riskscore = transaction.RiskScore,
                            RiskScoreProvider = transaction.AMLProvider,
                            Status = transaction.State,
                            CreatedDate = transaction.CreatedDate,
                            IsFiatOrCrypto = transaction.TxSubType,
                            Explorer = prod.Explorer,
                            GrossAmount = transaction.TxType == "Sell" || transaction.TxType == "Buy" ? null : transaction.TxSubType.ToLower() == "crypto" ? SetCrypto(transaction.Volume ?? 0.0M) : SetFiat(transaction.Volume ?? 0.0M),
                            RetryCount = transaction.RetryCount,
                            PostSettlementAmount = (transaction.PreSettlementAmount != null) ? SetFiat(transaction.PreSettlementAmount.Value) : null,
                            PostSettlementDate = transaction.PreSettlementDate,
                            MerchantName = transaction.MerchantName,
                            CompanyProfitInBase = SetFiat(transaction.CompanyProfitInBase ?? 0.0m),
                            NetProfitInBase = SetFiat(transaction.NetProfitInBase ?? 0.0m),
                            TotalReferalAmount = transaction.TotalReferelAmount
                        };
            var result = query.Distinct().OrderByDescending(x => x.CreatedDate).AsQueryable();
            return await Task.FromResult(result);
        }


        public async Task<IQueryable<RecentTransaction>> GetRecentTransactions(Guid customerId, int pageSize, int pageNo)
        {
            var query = from ts in _transactionContext.transactionEntities
                        join customers in _transactionContext.customerEntities
                            on ts.CustomerId equals customers.Id
                        where customerId == Guid.Empty || ts.CustomerId == customerId
                              && ts.Status == 1
                        select new
                        {
                            ts.Id,
                            customers.UserName,
                            ts.TxType,
                            ts.TxSubType,
                            ts.Volume,
                            ts.Amount,
                            ts.TxWallet,
                            ts.TxWith,
                            ts.TxSource,
                            ts.CreatedDate,
                            ts.State,
                            ts.TXActionType,
                            ts.Network,
                            ts.PayReceiveABId,
                            ts.AccNoOrCryptoAddress,
                            ts.Action,
                            ts.ToValue,
                        };

            var results = await query
                .OrderByDescending(x => x.CreatedDate)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var recentts = results
                .Select(t =>
                {
                    string amountValue;

                    if (t.TxType == "Buy" || t.TxType == "Sell")
                    {
                        amountValue = $"{SetFiat(t.Volume ?? 0)}/{SetFiat(t.Amount ?? 0)}";
                    }
                    else if (string.Equals(t.TxType, "Withdraw", StringComparison.OrdinalIgnoreCase)
                             && string.Equals(t.TxSubType, "crypto", StringComparison.OrdinalIgnoreCase))
                    {
                        amountValue = SetCrypto(t.Volume ?? 0).ToString();
                    }
                    else
                    {
                        amountValue = SetCrypto(t.Amount ?? 0).ToString();
                    }
                    string currencyCode = (t.TxType.ToLower() == TransactionConstants.buy && t.TxSubType.ToLower() == TransactionConstants.fiat) ? t.TxWallet
          : (t.TxType.ToLower() == TransactionConstants.buy && t.TxSubType.ToLower() == TransactionConstants.crypto) ? t.TxWith
          : (t.TxType.ToLower() == TransactionConstants.sell && t.TxSubType.ToLower() == TransactionConstants.fiat) ? t.TxWallet
          : (t.TxType.ToLower() == TransactionConstants.sell && t.TxSubType.ToLower() == TransactionConstants.crypto) ? t.TxWith
          : t.TxWallet;
                    return new RecentTransaction
                    {
                        Id = t.Id,
                        Name = t.UserName,
                        Action = (t.TxType == "Buy" || t.TxType == "Sell") ? $"{t.TxType}" : (t.TxSource == "Referral Bonus") ? $"{t.Action}" : $"{t.TxType} {t.TxSubType}",
                        Amount = t.TxType == "Sell" ? SetCrypto(t.Volume ?? 0.0M).ToString() : t.TxType == "Buy" ? SetFiat(t.Volume ?? 0.0M).ToString()
                                : t.TxSubType == "Crypto" ? SetCrypto(t.Volume ?? 0.0M).ToString() : SetFiat(t.Volume ?? 0.0M).ToString(),
                        CurrecncyCode = currencyCode,
                        Date = t.CreatedDate,
                        Status = t.State,
                        TxSubType = t.TxSubType,
                        ActionType = t.TXActionType,
                        Network = t.Network,
                        isWhiteListed = t.TxType + " " + t.TxSubType == "Deposit Crypto" ? !CommonConnection.IsDepositTravelRuleEnabled || t.PayReceiveABId != null : true,
                        Address = t.AccNoOrCryptoAddress
                    };
                })
                .AsQueryable();

            return recentts;
        }




        public async Task<bool> Auth3dsTransactionsDetils(string payload)
        {
            _logger.Information(CommonConstants.Auth3dsTransactionsDetils_Method_Request_Came, payload);
            Auth3DsTransaction card3dsTransactions = JsonConvert.DeserializeObject<Auth3DsTransaction>(payload);
            if (card3dsTransactions != null)
            {
                TransactionEntity transactionEntity = new();
                var customerWallet = await _transactionContext.customerWallets.Where(a => a.AccountId == card3dsTransactions.card_id).FirstOrDefaultAsync();
                var customerWalletMaster = await _transactionContext.customerWalletMasters.Where(a => a.CustomerId == customerWallet.Id && a.CurrencyCode == customerWallet.Currency).FirstOrDefaultAsync();
                if (customerWallet != null)
                {
                    UpdateAmount3dsTransaction(card3dsTransactions, customerWallet, customerWalletMaster);
                    transactionEntity.Id = Guid.NewGuid();
                    FillTransactionInsertion(card3dsTransactions, transactionEntity, customerWallet);
                    _transactionContext.transactionEntities.Add(transactionEntity);
                }
                await _transactionContext.SaveChangesAsync();
            }
            _logger.Information(CommonConstants.Auth3dsTransactionsDetils_Method_Executed_Successfully);
            return true;
        }

        public async Task<bool> CardTransactionsSettlementDetils(string payload)
        {
            _logger.Information(CommonConstants.CardTransactionsRefundDetils_Method_Request_Came, payload);
            CardTransReq cardTransactions = JsonConvert.DeserializeObject<CardTransReq>(payload);
            if (cardTransactions != null)
            {
                var customerWalletData = await _transactionContext.customerWallets.Where(a => a.AccountId == cardTransactions.cardId).FirstOrDefaultAsync();
                var customerWalletMaster = await _transactionContext.customerWalletMasters.Where(a => a.Id == customerWalletData.WalletId).FirstOrDefaultAsync();
                var lstCustomerTransaction = await _transactionContext.transactionEntities.Where(a => a.CustomerWalletId == customerWalletData.Id && a.TxTradeNo == cardTransactions.taskId).FirstOrDefaultAsync();
                if (lstCustomerTransaction != null)
                {
                    decimal? customerSettlementDifferenceAmount = lstCustomerTransaction.Amount - Convert.ToDecimal(cardTransactions.amount);
                    if (customerWalletData != null && cardTransactions.status.ToUpper() == "SUCCESS")
                    {
                        customerWalletData.Amount += customerSettlementDifferenceAmount;
                        _transactionContext.customerWallets.Update(customerWalletData);
                        if (customerWalletMaster != null)
                        {
                            customerWalletMaster.Available += customerSettlementDifferenceAmount;
                            _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                        }
                    }

                    lstCustomerTransaction.Amount = Convert.ToDecimal(cardTransactions.amount);
                    lstCustomerTransaction.Volume = Convert.ToDecimal(cardTransactions.amount);
                    _transactionContext.transactionEntities.Update(lstCustomerTransaction);
                    await _transactionContext.SaveChangesAsync();
                }
            }
            _logger.Information(CommonConstants.CardTransactionsRefundDetils_Method_Executed_Successfully);
            return true;
        }

        public async Task<bool> CardTransactionsRefundDetils(string payload)
        {
            const int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    _logger.Information(CommonConstants.CardTransactionsRefundDetils_Method_Request_Came, payload);
                    CardTransReq? cardTransactions = JsonConvert.DeserializeObject<CardTransReq>(payload);
                    if (cardTransactions != null)
                    {
                        var customerWalletData = await _transactionContext.customerWallets.Where(a => a.AccountId == cardTransactions.cardId).FirstOrDefaultAsync() ?? throw new DomainException(TransactionConstants.Customer_wallet_not_found);
                        var customerWalletMaster = await _transactionContext.customerWalletMasters.Where(a => a.Id == customerWalletData.WalletId).FirstOrDefaultAsync();
                        var lstCustomerTransaction = await _transactionContext.transactionEntities.Where(a => a.CustomerWalletId == customerWalletData.Id && (a.Action ?? string.Empty).ToLower() == "refund" && a.TxTradeNo == cardTransactions.taskId).FirstOrDefaultAsync();

                        if (lstCustomerTransaction == null)
                        {
                            TransactionEntity transactionEntity = new();
                            CustomerRefundInsertion(cardTransactions, customerWalletData, transactionEntity, "R");

                            var originalVersion = customerWalletData.ConcurrencyStamp;
                            customerWalletData.ConcurrencyStamp = Guid.NewGuid().ToString();
                            _transactionContext.Entry(customerWalletData).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;
                            decimal refundFee = string.IsNullOrWhiteSpace(cardTransactions.fee) ? Convert.ToDecimal(cardTransactions.fee) : 0.0m;
                            if (customerWalletData != null && cardTransactions.status.ToUpper() == "SUCCESS")
                            {
                                customerWalletData.Amount += (Convert.ToDecimal(cardTransactions.amount) - refundFee);
                                _transactionContext.customerWallets.Update(customerWalletData);
                                if (customerWalletMaster != null)
                                {
                                    customerWalletMaster.Available += (Convert.ToDecimal(cardTransactions.amount) - refundFee);
                                    _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                                }
                            }

                            transactionEntity.TxType = "Deposit";
                            transactionEntity.SourceWallet = "Cards";
                            transactionEntity.Action = "Refund";
                            transactionEntity.TxActionFrom = "Refund";
                            transactionEntity.State = cardTransactions.status.ToUpper() == "SUCCESS" ? "Approved" : "Rejected";
                            transactionEntity.AdminState = cardTransactions.status.ToUpper() == "SUCCESS" ? "Approved" : "Rejected";
                            transactionEntity.IsCompleted = true;
                            transactionEntity.MerchantName = cardTransactions.remarks;
                            transactionEntity.TXActionType = cardTransactions.remarks + " " + "Refund";
                            transactionEntity.TxTradeNo = cardTransactions.taskId;

                            transactionEntity.MerchantName = customerWalletData.Provider.ToLower() == ProviderConstants.wasabi ? cardTransactions?.merchantName : cardTransactions?.remarks;
                            transactionEntity.MccCode = cardTransactions?.merchantCategoryCode;
                            transactionEntity.MarchantCountry = cardTransactions?.merchantCountry;
                            transactionEntity.Fee = refundFee;


                            transactionEntity.TransactionReferenceId = cardTransactions.originalTransactionId;
                            transactionEntity.ProductId = customerWalletData.ProductId;
                            transactionEntity.Status = (int)RecordStatus.Active;
                            transactionEntity.TxDate = !string.IsNullOrEmpty(cardTransactions.transactionDate) ? Convert.ToDateTime(cardTransactions.transactionDate) : DateTime.UtcNow;
                            _transactionContext.transactionEntities.Add(transactionEntity);



                            await _transactionContext.SaveChangesAsync();
                            _logger.Information(CommonConstants.CardTransactionsRefundDetils_Method_TransactionEntity_Data, transactionEntity);
                            if (cardTransactions.notifyType.ToLower() == "refund" && cardTransactions.status.ToUpper() == "SUCCESS")
                            {
                                Nofitications.SendNofitications(customerWalletData.CustomerId, customerWalletData.ProductName + " " + "Online Payment", "Your Refund of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                                await TransactionRefundNotification(transactionEntity, transactionEntity.Amount.Value, "Online Payment", "Cards");
                            }
                            else if (cardTransactions.notifyType.ToLower() == "refund" && cardTransactions.status.ToUpper() == "FAILED")
                            {
                                await TransactionRefundNotification(transactionEntity, transactionEntity.Amount.Value, "Your Online Payment Rejected", "Cards");
                            }
                        }
                    }
                    _logger.Information(CommonConstants.CardTransactionsRefundDetils_Method_Executed_Successfully);
                    return true;
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.Error(ex, "Concurrency exception during DepositTopUp attempt {Attempt}", attempt + 1);
                    _transactionContext.ChangeTracker.Clear();
                    if (attempt == maxRetries - 1)
                        return false;

                    await Task.Delay(Random.Shared.Next(10, 50));
                }
            }

            return true;
        }



        public async Task<bool> CardWasbaiTransactionsDetils(string payload)
        {
            _logger.Information(CommonConstants.CardTransactionsDetils_Method_Request_Came, payload);
            CardTransReq cardTransactions = JsonConvert.DeserializeObject<CardTransReq>(payload);
            if (cardTransactions != null)
            {
                var customerWalletData = await _transactionContext.customerWallets.Where(a => a.AccountId == cardTransactions.cardId).FirstOrDefaultAsync();
                var customerWalletMaster = await _transactionContext.customerWalletMasters.Where(a => a.Id == customerWalletData.WalletId).FirstOrDefaultAsync();
                var lstCustomerTransaction = await _transactionContext.transactionEntities.Where(a => a.CustomerWalletId == customerWalletData.Id && (a.Action.ToLower() == "consume" || a.Action.ToLower() == "fee" || a.Action.ToLower() == "withdraw") && a.TxTradeNo == cardTransactions.taskId && (a.Action.ToLower() != "consume"
                     || a.TransactionReferenceId == cardTransactions.originalTransactionId)).FirstOrDefaultAsync();
                if (lstCustomerTransaction == null)
                {
                    Guid? assignedCustomerId = customerWalletData.AssignedTo == null ? customerWalletData.CustomerId : customerWalletData.AssignedTo;
                    TransactionEntity transactionEntity = new();
                    string TXID = cardTransactions.notifyType.ToLower() == "consume" ? "C" : "F";
                    CustomerConsumeInsertion(cardTransactions, customerWalletData, transactionEntity, TXID);
                    decimal feevalue = (!string.IsNullOrWhiteSpace(cardTransactions.fee) ? Convert.ToDecimal(cardTransactions.fee) : 0.0m);
                    if (customerWalletData != null && cardTransactions.status.ToUpper() == "SUCCESS")
                    {

                        customerWalletData.Amount -= (Convert.ToDecimal(cardTransactions.amount) + (feevalue));
                        _transactionContext.customerWallets.Update(customerWalletData);
                        if (customerWalletMaster != null)
                        {
                            customerWalletMaster.Available -= (Convert.ToDecimal(cardTransactions.amount) + (feevalue));
                            _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                        }
                    }
                    transactionEntity.TxType = "Withdraw";
                    transactionEntity.SourceWallet = "Cards";
                    transactionEntity.Action = cardTransactions.notifyType.ToLower() == "consume" || cardTransactions.notifyType.ToLower() == "settlement" ? "Consume" : cardTransactions.notifyType.ToLower() == "withdraw" ? "Withdraw" : cardTransactions.notifyType.ToLower() == "settlement" ? "consume" : "Fee";
                    transactionEntity.State = cardTransactions.status.ToUpper() == "SUCCESS" ? "Pending" : "Rejected";
                    transactionEntity.AdminState = cardTransactions.status.ToUpper() == "SUCCESS" ? "Pending" : "Rejected";
                    transactionEntity.IsCompleted = true;
                    transactionEntity.MerchantName = cardTransactions.remarks;
                    transactionEntity.TransactionReferenceId = cardTransactions.originalTransactionId;
                    transactionEntity.TxTradeNo = cardTransactions.taskId;
                    transactionEntity.ProductId = customerWalletData.ProductId;
                    transactionEntity.Status = (int)RecordStatus.Active;
                    transactionEntity.TxDate = !string.IsNullOrEmpty(cardTransactions.transactionDate) ? Convert.ToDateTime(cardTransactions.transactionDate) : DateTime.UtcNow;
                    transactionEntity.CreatedDate = DateTime.UtcNow;
                    transactionEntity.CustomerId = assignedCustomerId;
                    transactionEntity.MerchantName = customerWalletData.Provider.ToLower() == ProviderConstants.wasabi ? cardTransactions?.merchantName : cardTransactions?.remarks;
                    transactionEntity.MccCode = cardTransactions?.merchantCategoryCode;
                    transactionEntity.MarchantCountry = cardTransactions?.merchantCountry;
                    transactionEntity.CustomerId = assignedCustomerId;
                    transactionEntity.Fee = feevalue;
                    transactionEntity.TXActionType = cardTransactions?.notifyType?.ToLower() == "fee" ? cardTransactions.remarks + " " + "Fee" : cardTransactions.remarks;
                    if (cardTransactions?.notifyType?.ToLower() == "fee" || cardTransactions?.notifyType?.ToLower() == "settlement" || cardTransactions?.notifyType?.ToLower() == "withdraw" || cardTransactions.notifyType.ToLower() == "maintenancefee")
                    {
                        var products = await _transactionContext.productsEntities.Where(x => x.Id == customerWalletData.ProductId && x.IsAutoSettlemet == true).FirstOrDefaultAsync();
                        if (products != null)
                        {
                            transactionEntity.State = "Approved";
                            transactionEntity.AdminState = "Approved";
                            transactionEntity.PreSettlementAmount = transactionEntity.Amount;
                            transactionEntity.PreSettlementDate = transactionEntity.TxDate;
                        }
                        else if (cardTransactions?.notifyType?.ToLower() == "withdraw")
                        {
                            transactionEntity.State = "Approved";
                            transactionEntity.AdminState = "Approved";
                        }
                    }
                    _transactionContext.transactionEntities.Add(transactionEntity);
                    _logger.Information(CommonConstants.CardTransactionsDetils_Method_TransactionEntity_Data, transactionEntity);
                    await _transactionContext.SaveChangesAsync();
                    LoyaltyCardSpendTransactionMessage(customerWalletData.CustomerId, transactionEntity);
                    if (cardTransactions.notifyType.ToLower() == "consume" && cardTransactions.status.ToUpper() == "SUCCESS")
                    {
                        await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Online Payment", "Cards");
                        await Nofitications.SendNofitications(assignedCustomerId.Value, customerWalletData.ProductName + " " + "Online Payment", "Your " + transactionEntity.TxType + " of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                        EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "Card Trasaction", "Consume", transactionEntity.State, _configuration, _logger);
                    }
                    else if (cardTransactions.notifyType.ToLower() == "consume" && cardTransactions.status.ToUpper() == "FAILED")
                    {
                        await Nofitications.SendNofitications(assignedCustomerId.Value, customerWalletData.ProductName + " " + "Online Payment Rejected", "Your " + transactionEntity.TxType + " of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                        await TransactionconsumeNotification(transactionEntity, transactionEntity.Amount.Value, "Your Online Payment Rejected", "Cards");
                        EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "Card Trasaction", "Consume", transactionEntity.State, _configuration, _logger);
                    }
                    else if (cardTransactions.notifyType.ToLower() == "fee" && cardTransactions.status.ToUpper() == "SUCCESS")
                    {
                        await Nofitications.SendNofitications(assignedCustomerId.Value, customerWalletData.ProductName + " " + "Online Payment Fee", "Your " + transactionEntity.TxType + " of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                        await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Online Payment Fee", "Cards");
                    }
                    else if (cardTransactions.notifyType.ToLower() == "withdraw" && cardTransactions.status.ToUpper() == "SUCCESS")
                    {
                        await Nofitications.SendNofitications(assignedCustomerId.Value, customerWalletData.ProductName + " " + "withdraw Transaction", "Your " + transactionEntity.TxType + " of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                        await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Your  Withdraw Transaction", "Cards");
                    }
                }
                else if (lstCustomerTransaction != null && lstCustomerTransaction.Action.ToLower() == "consume" && cardTransactions.notifyType.ToLower() == "settlement")
                {
                    decimal? customerSettlementDifferenceAmount = lstCustomerTransaction.Amount - Convert.ToDecimal(cardTransactions.amount);
                    if (lstCustomerTransaction.Amount != Convert.ToDecimal(cardTransactions.amount))
                    {
                        if (customerWalletData != null && cardTransactions.status.ToUpper() == "SUCCESS")
                        {
                            customerWalletData.Amount += customerSettlementDifferenceAmount;
                            _transactionContext.customerWallets.Update(customerWalletData);
                            if (customerWalletMaster != null)
                            {
                                customerWalletMaster.Available += customerSettlementDifferenceAmount;
                                _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                            }
                        }
                    }
                    else if (lstCustomerTransaction != null && cardTransactions?.status?.ToUpper() == "FAILED")
                    {
                        if (customerWalletData != null && cardTransactions?.status?.ToUpper() == "FAILED")
                        {
                            customerWalletData.Amount += Convert.ToDecimal(cardTransactions.amount);
                            _transactionContext.customerWallets.Update(customerWalletData);
                            if (customerWalletMaster != null)
                            {
                                customerWalletMaster.Available += Convert.ToDecimal(cardTransactions.amount);
                                _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                            }
                        }
                    }
                    lstCustomerTransaction.PreSettlementAmount = Convert.ToDecimal(cardTransactions.amount);
                    lstCustomerTransaction.PreSettlementDate = DateTime.UtcNow;
                    lstCustomerTransaction.State = "Approved";
                    lstCustomerTransaction.AdminState = "Approved";
                    _transactionContext.transactionEntities.Update(lstCustomerTransaction);
                    await _transactionContext.SaveChangesAsync();
                }

                if (lstCustomerTransaction != null && lstCustomerTransaction.State.ToLower() == "approved" && lstCustomerTransaction.AdminState.ToLower() == "approved" && lstCustomerTransaction.Action.ToLower() == "consume")
                {
                    var json = string.Empty;
                    CustomerLevelBonusDto customerLevelBonus = new();
                    try
                    {
                        customerLevelBonus.TransactionId = lstCustomerTransaction.Id;
                        customerLevelBonus.CustomerId = lstCustomerTransaction.CustomerId.Value;

                        json = JsonConvert.SerializeObject(customerLevelBonus);
                        _logger.Information(TransactionConstants.CustomerLevelBonus_Request_Object, json);

                        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);

                        await senders.SendMessage(customerLevelBonus);
                    }
                    catch
                    {
                        _logger.Error(TransactionConstants.CustomerLevelBonusDto_Service_Bus_Failed, json);
                    }
                }
            }

            _logger.Information(CommonConstants.CardTransactionsDetils_Method_Executed_Successfully);
            return true;
        }




        public async Task<bool> CardTransactionsDetils(string payload)
        {
            const int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    _logger.Information(CommonConstants.CardTransactionsDetils_Method_Request_Came, payload);
                    CardTransReq cardTransactions = JsonConvert.DeserializeObject<CardTransReq>(payload);
                    if (cardTransactions != null)
                    {
                        var customerWalletData = await _transactionContext.customerWallets.Where(a => a.AccountId == cardTransactions.cardId).FirstOrDefaultAsync();
                        var customerWalletMaster = await _transactionContext.customerWalletMasters.Where(a => a.Id == customerWalletData.WalletId).FirstOrDefaultAsync();
                        var lstCustomerTransaction = await _transactionContext.transactionEntities.Where(a => a.CustomerWalletId == customerWalletData.Id && (a.Action.ToLower() == "consume" || a.Action.ToLower() == "fee" || a.Action.ToLower() == "withdraw") && a.TxTradeNo == cardTransactions.taskId && (a.Action.ToLower() != "consume"
                             || a.TransactionReferenceId == cardTransactions.originalTransactionId)).FirstOrDefaultAsync();
                        if (lstCustomerTransaction == null)
                        {
                            Guid? assignedCustomerId = customerWalletData.AssignedTo == null ? customerWalletData.CustomerId : customerWalletData.AssignedTo;
                            TransactionEntity transactionEntity = new();
                            string TXID = cardTransactions.notifyType.ToLower() == "consume" ? "C" : "F";
                            CustomerConsumeInsertion(cardTransactions, customerWalletData, transactionEntity, TXID);

                            var originalVersion = customerWalletData.ConcurrencyStamp;
                            customerWalletData.ConcurrencyStamp = Guid.NewGuid().ToString();
                            _transactionContext.Entry(customerWalletData).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;

                            if (customerWalletData != null && cardTransactions.status.ToUpper() == "SUCCESS")
                            {
                                customerWalletData.Amount -= Convert.ToDecimal(cardTransactions.amount);
                                _transactionContext.customerWallets.Update(customerWalletData);
                                if (customerWalletMaster != null)
                                {
                                    customerWalletMaster.Available -= Convert.ToDecimal(cardTransactions.amount);
                                    _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                                }
                            }

                            transactionEntity.TxType = "Withdraw";
                            transactionEntity.SourceWallet = "Cards";
                            transactionEntity.Action = cardTransactions.notifyType.ToLower() == "consume" || cardTransactions.notifyType.ToLower() == "settlement" ? "Consume" : cardTransactions.notifyType.ToLower() == "withdraw" ? "Withdraw" : cardTransactions.notifyType.ToLower() == "settlement" ? "consume" : "Fee";
                            transactionEntity.State = cardTransactions.status.ToUpper() == "SUCCESS" ? "Pending" : "Rejected";
                            transactionEntity.AdminState = cardTransactions.status.ToUpper() == "SUCCESS" ? "Pending" : "Rejected";
                            transactionEntity.IsCompleted = true;
                            transactionEntity.MerchantName = cardTransactions.remarks;
                            transactionEntity.TransactionReferenceId = cardTransactions.originalTransactionId;
                            transactionEntity.TxTradeNo = cardTransactions.taskId;
                            transactionEntity.ProductId = customerWalletData.ProductId;
                            transactionEntity.Status = (int)RecordStatus.Active;
                            transactionEntity.TxDate = !string.IsNullOrEmpty(cardTransactions.transactionDate) ? Convert.ToDateTime(cardTransactions.transactionDate) : DateTime.UtcNow;
                            transactionEntity.CreatedDate = DateTime.UtcNow;
                            transactionEntity.CustomerId = assignedCustomerId;
                            transactionEntity.TXActionType = cardTransactions?.notifyType?.ToLower() == "fee" ? cardTransactions.remarks + " " + "Fee" : cardTransactions.remarks;
                            if (cardTransactions?.notifyType?.ToLower() == "fee" || cardTransactions?.notifyType?.ToLower() == "settlement" || cardTransactions?.notifyType?.ToLower() == "withdraw" || cardTransactions.notifyType.ToLower() == "maintenancefee")
                            {
                                var products = await _transactionContext.productsEntities.Where(x => x.Id == customerWalletData.ProductId && x.IsAutoSettlemet == true).FirstOrDefaultAsync();
                                if (products != null)
                                {
                                    transactionEntity.State = "Approved";
                                    transactionEntity.AdminState = "Approved";
                                    transactionEntity.PreSettlementAmount = transactionEntity.Amount;
                                    transactionEntity.PreSettlementDate = transactionEntity.TxDate;
                                }
                                else if (cardTransactions?.notifyType?.ToLower() == "withdraw")
                                {
                                    transactionEntity.State = "Approved";
                                    transactionEntity.AdminState = "Approved";
                                }
                            }
                            _transactionContext.transactionEntities.Add(transactionEntity);
                            _logger.Information(CommonConstants.CardTransactionsDetils_Method_TransactionEntity_Data, transactionEntity);
                            await _transactionContext.SaveChangesAsync();
                            LoyaltyCardSpendTransactionMessage(customerWalletData.CustomerId, transactionEntity);
                            if (cardTransactions.notifyType.ToLower() == "consume" && cardTransactions.status.ToUpper() == "SUCCESS")
                            {
                                await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Online Payment", "Cards");
                                await Nofitications.SendNofitications(assignedCustomerId.Value, customerWalletData.ProductName + " " + "Online Payment", "Your " + transactionEntity.TxType + " of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                                EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "Card Trasaction", "Consume", transactionEntity.State, _configuration, _logger);
                            }
                            else if (cardTransactions.notifyType.ToLower() == "consume" && cardTransactions.status.ToUpper() == "FAILED")
                            {
                                await Nofitications.SendNofitications(assignedCustomerId.Value, customerWalletData.ProductName + " " + "Online Payment Rejected", "Your " + transactionEntity.TxType + " of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                                await TransactionconsumeNotification(transactionEntity, transactionEntity.Amount.Value, "Your Online Payment Rejected", "Cards");
                                EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "Card Trasaction", "Consume", transactionEntity.State, _configuration, _logger);
                            }
                            else if (cardTransactions.notifyType.ToLower() == "fee" && cardTransactions.status.ToUpper() == "SUCCESS")
                            {
                                await Nofitications.SendNofitications(assignedCustomerId.Value, customerWalletData.ProductName + " " + "Online Payment Fee", "Your " + transactionEntity.TxType + " of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                                await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Online Payment Fee", "Cards");
                            }
                            else if (cardTransactions.notifyType.ToLower() == "withdraw" && cardTransactions.status.ToUpper() == "SUCCESS")
                            {
                                await Nofitications.SendNofitications(assignedCustomerId.Value, customerWalletData.ProductName + " " + "withdraw Transaction", "Your " + transactionEntity.TxType + " of " + SetFiat(transactionEntity.Amount ?? 0.0M) + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Cards, "");
                                await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Your  Withdraw Transaction", "Cards");
                            }
                        }
                        else if (lstCustomerTransaction != null && lstCustomerTransaction.Action.ToLower() == "consume" && cardTransactions.notifyType.ToLower() == "settlement")
                        {
                            decimal? customerSettlementDifferenceAmount = lstCustomerTransaction.Amount - Convert.ToDecimal(cardTransactions.amount);

                            var originalVersion = customerWalletData.ConcurrencyStamp;
                            customerWalletData.ConcurrencyStamp = Guid.NewGuid().ToString();
                            _transactionContext.Entry(customerWalletData).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;


                            if (lstCustomerTransaction.Amount != Convert.ToDecimal(cardTransactions.amount))
                            {
                                if (customerWalletData != null && cardTransactions.status.ToUpper() == "SUCCESS")
                                {
                                    customerWalletData.Amount += customerSettlementDifferenceAmount;
                                    _transactionContext.customerWallets.Update(customerWalletData);
                                    if (customerWalletMaster != null)
                                    {
                                        customerWalletMaster.Available += customerSettlementDifferenceAmount;
                                        _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                                    }
                                }
                            }
                            else if (lstCustomerTransaction != null && cardTransactions?.status?.ToUpper() == "FAILED")
                            {
                                if (customerWalletData != null && cardTransactions?.status?.ToUpper() == "FAILED")
                                {
                                    customerWalletData.Amount += Convert.ToDecimal(cardTransactions.amount);
                                    _transactionContext.customerWallets.Update(customerWalletData);
                                    if (customerWalletMaster != null)
                                    {
                                        customerWalletMaster.Available += Convert.ToDecimal(cardTransactions.amount);
                                        _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                                    }
                                }
                            }
                            lstCustomerTransaction.PreSettlementAmount = Convert.ToDecimal(cardTransactions.amount);
                            lstCustomerTransaction.PreSettlementDate = DateTime.UtcNow;
                            lstCustomerTransaction.State = "Approved";
                            lstCustomerTransaction.AdminState = "Approved";
                            _transactionContext.transactionEntities.Update(lstCustomerTransaction);
                            await _transactionContext.SaveChangesAsync();
                        }
                        return true;

                    }

                    _logger.Information(CommonConstants.CardTransactionsDetils_Method_Executed_Successfully);
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.Error(ex, "Concurrency exception during DepositTopUp attempt {Attempt}", attempt + 1);
                    _transactionContext.ChangeTracker.Clear();
                    if (attempt == maxRetries - 1)
                        return false;

                    await Task.Delay(Random.Shared.Next(10, 50));
                }
            }
            return true;
        }
        private void LoyaltyCardSpendTransactionMessage(Guid customerId, TransactionEntity transaction)
        {
            var loyaltyData = JsonConvert.DeserializeObject<Loyalty>(CommonConnection.LoyaltyProgram);

            if (loyaltyData?.LoyaltyProgram.Enabled == true)
            {
                var loyaltyTopupTransaction = new LoyaltySummary
                {
                    EventType = "transaction.completed",
                    Data = new LoyaltyDetails
                    {
                        TransactionId = transaction.Id.ToString(),
                        CustomerId = customerId.ToString(),
                        TransactionType = "Consume",
                        Amount = transaction.Amount ?? 0M,
                        Currency = transaction.TxWallet
                    }
                };

                _ = Task.Run(() => _loyaltyQueueMessageSender.AzureQueueSendMessage(loyaltyTopupTransaction, _logger));
            }
        }
        public static decimal SetFiat(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 2 ? v2.Remove(2) : v2;
                v2 = v2 == "" ? "00" : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }

            return value;
        }
        public static decimal SetFiatTopupRound(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 0 ? v2.Remove(0) : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }

            return value;
        }

        public static decimal SetCrypto(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 4 ? v2.Remove(4) : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            return value;
        }

        public async Task<TransactionDetails?> TransactionDetails(Guid transactionId)
        {
            _logger.Information(WalletConstant.TransactionsDetailExecutionStartedInService, transactionId);

            var baseTransaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(t => t.Id == transactionId);
            TransactionDetails TransactionDetails = new TransactionDetails();
            if (baseTransaction.TxType.ToLower() == "buy" || baseTransaction.TxType.ToLower() == "sell")
            {
                var transactions = await _transactionContext.transactionEntities.Where(t => t.TxId == baseTransaction.TxId).FirstOrDefaultAsync();

                //var fiatTx = relatedTransactions.FirstOrDefault(t => t.TxSubType.ToLower() == "fiat");
                //var cryptoTx = relatedTransactions.FirstOrDefault(t => t.TxSubType.ToLower() == "crypto");

                //var selectedTx = relatedTransactions.FirstOrDefault(t => t.Id == transactionId);

                var query = new TransactionDetails
                {
                    Id = transactions.Id,
                    Date = transactions.TxDate ?? transactions.CreatedDate,
                    TxId = transactions.TxId,
                    Type = transactions.TxType,

                    Wallet = transactions.TxSource.ToLower() == "referral bonus" ? transactions.TxWallet : transactions.TxType == "Buy" ? $"{transactions.TxWith}/{transactions.TxWallet}" : $"{transactions.TxWallet}/{transactions.TxWith}",
                    Network = transactions.Network,
                    Fee = SetFiat(transactions.TotalComission ?? 0),
                    Remarks = transactions.Remarks,
                    Status = transactions.State,
                    MerchantName = transactions.MerchantName,
                    TxSubtype = transactions.TxSubType,
                    Amount = transactions.TxSource.ToLower() == "referral bonus" ? $"{SetFiat(transactions?.Volume ?? 0.0M)}" : transactions.TxType == "Buy" ? $"{transactions.ToValue}/{transactions.Volume}" : $"{transactions.Volume}/{transactions.ToValue}",

                    PostSettlementDate = transactions.PreSettlementDate,
                    PostSettlementAmount = (transactions.PreSettlementAmount != null) ? SetFiat(transactions.PreSettlementAmount.Value) : null,
                    ActionType = transactions?.TXActionType,

                };

                return query;


            }
            else
            {
                var transaction = await Task.Run(() =>
                {
                    var query = (from t in _transactionContext.transactionEntities
                                 join p in _transactionContext.payeeAccounts
                                 on t.PayReceiveABId equals p.Id into payeeGroup
                                 from p in payeeGroup.DefaultIfEmpty()

                                 join c in _transactionContext.customerEntities
                                 on t.CustomerId equals c.Id into customerGroup
                                 from c in customerGroup.DefaultIfEmpty()

                                 join cus in _transactionContext.customerWallets
                               on t.CustomerWalletId equals cus.Id into customerWalletGroup
                                 from cus in customerWalletGroup.DefaultIfEmpty()

                                 join prod in _transactionContext.productsEntities
                                 on t.ProductId equals prod.Id into productGroup
                                 from prod in productGroup.DefaultIfEmpty()

                                 where t.Id == transactionId
                                 select new TransactionDetails
                                 {
                                     Id = t.Id,

                                     Date = t.CreatedDate != null ? (DateTime)t.CreatedDate : (DateTime)t.TxDate,
                                     TxId = t.TxId,

                                     Type = t.TxType + " " + t.TxSubType,
                                     Wallet = (t.TxType.ToLower() == TransactionConstants.buy || t.TxType.ToLower() == TransactionConstants.swap) ? (t.TxWallet + "/" + t.TxWith) : (t.TxType.ToLower() == TransactionConstants.sell) ? (t.TxWallet + "/" + t.TxWith) : t.TxWallet,

                                     Network = t.Network,
                                     Volume = (t.TxType.ToLower() == "buy" || t.TxType.ToLower() == "sell") ? SetFiat(t.Volume ?? 0.0M) :
             (t.TxType.ToLower() == "withdraw" || t.TxType.ToLower() == "deposit" || t.TxType.ToLower() == "purchase") ?
                 (t.TxSubType == "Fiat" ? SetFiat(t.Volume ?? 0.0M) : SetCrypto(t.Volume ?? 0.0M)) : (t.TxType.ToLower() == "swap" ?
                 (t.Fee ?? 0.0M) : (t.Volume ?? 0.0M)),
                                     Amount = BuySellAmountTransactions(t.TxType, t.TxSubType, t.Amount ?? 0.0M, t.Volume ?? 0.0M),
                                     AdminStatus = t.AdminState,
                                     Fee = (t.TxType.ToLower() == "buy" || t.TxType.ToLower() == "sell") ? SetFiat(t.TotalComission ?? 0.0M) :
             (t.TxType.ToLower() == "withdraw" || t.TxType.ToLower() == "deposit" || t.TxType.ToLower() == "purchase") ?
                 (t.TxSubType == "Fiat" ? SetFiat(t.TotalComission ?? 0.0M) : SetCrypto(t.TotalComission ?? 0.0M)) : (t.TxType.ToLower() == "swap" ?
                 (t.Fee ?? 0.0M) : (t.TotalComission ?? 0.0M)),
                                     Name = cus.ProductName,
                                     //Remarks = t.Remarks != null ? t.Remarks : null,
                                     Remarks = t.Remarks,
                                     HashId = (t.ProductType.ToLower() != "depositfiat" && t.ProductType.ToLower() != "withdrawfiat" && t.ProductType.ToLower() != "payinfiat" && t.TxSource.ToLower() != "referral bonus") ? (prod.Explorer) + (t.TxRef ?? "") : null,
                                     Status = t.State,
                                     MerchantName = t.MerchantName,
                                     TxSubtype = t.TxSubType,
                                     TransactionReference = (t.ProductType.ToLower() != "depositfiat" && t.ProductType.ToLower() != "withdrawfiat" && t.ProductType.ToLower() != "payinfiat" && t.TxSource.ToLower() != "referral bonus") ? t.TxRef : null,
                                     Explorer = _transactionContext.ProductPairsEntities
                                           .Where(p => p.ProductId == t.ProductId)
                                           .Select(p => p.Explorer)
                                           .FirstOrDefault(),
                                     PostSettlementDate = t.PreSettlementDate,
                                     PostSettlementAmount = (t.PreSettlementAmount != null) ? SetFiat(t.PreSettlementAmount.Value) : null,
                                     ActionType = t.TXActionType,
                                     Action = t.Action,

                                 }).FirstOrDefault();
                    return query;
                });
                _logger.Information(WalletConstant.TransactionDetailExecutionCompleted);
                return transaction;
            }
            return TransactionDetails;
        }

        public async Task<string> HypertransactionStatus()
        {
            HyperPayTxModel hyperPayTxs = await _providerService.CardsTransactions();
            var txList = hyperPayTxs.data.records.ToList();
            foreach (var transactions in txList)
            {
                long ticks;
            }
            return "ok";
        }

        public async Task<string> CustomerFillGas(Guid id)
        {
            var customerTransactionData = await _transactionContext.transactionEntities.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (customerTransactionData != null)
            {

                string txRefId = await CustomerFillGas(id);
                if (!string.IsNullOrEmpty(txRefId))
                {
                    return "Gas filled successfully";
                }
            }
            throw new DomainException("Fill Gas Failed, Please Verify Gas Station and Tray Gain");
        }

        public async Task<string> WithdrawPendingTransactions(Guid? transactionId)
        {
            ResponseModel responseModel = new();
            var customerTransaction = await _transactionContext.transactionEntities.Where(a => a.Id == transactionId && a.TxType != null && a.TxType.ToLower() == "withdraw" && a.State.ToLower() == "pending").FirstOrDefaultAsync();
            if (customerTransaction == null)
            {
                return "There is no record with this TransactionId.";
            }
            WithdrawlPending withdrawlPending = new();
            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand("dbo.WalletsAndTransactionsAmountDifference", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Wallet", customerTransaction.TxWallet.ToUpper());
                    command.Parameters.AddWithValue("@CustomerId", customerTransaction.CustomerId);
                    command.Parameters.AddWithValue("@Network", customerTransaction.Network);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            withdrawlPending = new WithdrawlPending
                            {
                                CustomerId = reader["CustomerId"] != DBNull.Value ? Guid.Parse(reader["CustomerId"].ToString()) : (Guid?)null,
                                CustomerName = reader["CustomerName"] != DBNull.Value ? reader["CustomerName"].ToString() : string.Empty,
                                WalletId = reader["WalletId"] != DBNull.Value ? Guid.Parse(reader["WalletId"].ToString()) : (Guid?)null,
                                Currency = reader["Currency"] != DBNull.Value ? reader["Currency"].ToString() : string.Empty,
                                Network = reader["Network"] != DBNull.Value ? reader["Network"].ToString() : string.Empty,
                                TransactionBalance = reader["TransactionBalance"] != DBNull.Value ? Convert.ToDecimal(reader["TransactionBalance"]) : (decimal?)null,
                                WalletAmount = reader["WalletAmount"] != DBNull.Value ? Convert.ToDecimal(reader["WalletAmount"]) : (decimal?)null,
                                BalanceDifference = reader["BalanceDifference"] != DBNull.Value ? Convert.ToDecimal(reader["BalanceDifference"]) : (decimal?)null,
                            };
                        }
                    }
                }
                // var customerWallet = await _transactionContext.customerWallets.Where(a => a.Id == customerTransaction.CustomerWalletId).FirstOrDefaultAsync();
                var customerWallet = await _transactionContext.customerWallets.Where(a => a.WalletId == customerTransaction.CustomerWalletMasterId && a.Currency == customerTransaction.TxWallet && a.Network == customerTransaction.Network).FirstOrDefaultAsync();
                decimal? customerBalanceChecking = (withdrawlPending.TransactionBalance ?? 0.0M) + (customerTransaction.Volume ?? 0.0M);
                if (customerBalanceChecking >= (customerTransaction.Volume ?? 0.0M))
                {
                    var adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                    string? note = null;
                    var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "WithdrawVault" && a.Coin.ToUpper() == customerTransaction.TxWallet.ToUpper() && a.NetWork.ToUpper() == customerTransaction.Network.ToUpper());

                    if (collectionVault != null && customerTransaction.Action.ToLower() == "withdraw" && customerTransaction.TxSubType.ToLower() == "crypto")
                    {
                        if (CommonConnection.Env.ToUpper() == "PRD")
                        {
                            if (collectionVault.NetWork == "TRC-20" && customerTransaction.Network == "TRC-20" && CommonConnection.IsTronEngerySweep == true)
                            {
                                try
                                {
                                    TronEngeryResponse tronEngeryResponse = new();
                                    TronEngery tronEngery = new();
                                    tronEngery.Address = collectionVault.Address;
                                    tronEngery.Count = 1;
                                    tronEngeryResponse = _providerService.TronEngeryWalletAddress(tronEngery);

                                    if (tronEngeryResponse.TaskId != null)
                                    {
                                        _tronEngeryInsertion.InsertTronEngery(customerTransaction.CustomerId, Guid.Parse(tronEngeryResponse?.TaskId), tronEngeryResponse?.Status);
                                    }

                                }
                                catch
                                {
                                }
                            }

                        }
                        note = customerTransaction.PaymentType == "Upgrade Membership" ? "UPGRADE MEMBERSHIP" : "WALLETS WITHDRAW FROM FBVAULT2EXTERNAL";
                        UpdateingtheTransactionStatutsInitiating(transactionId);
                        var payeeDetails = await _transactionContext.payeeAccountsDetailsEntities.Where(a => a.TypeId == customerTransaction.PayReceiveABId).FirstOrDefaultAsync();

                        //transfer
                        responseModel = _custodianService.Transfer(collectionVault.VaultId, customerWallet.CoinNetworkId, customerTransaction.AccNoOrCryptoAddress, Convert.ToString(customerTransaction.Amount), customerTransaction.Id.ToString(), note, "", customerWallet.DfnsCoinNetwork, customerWallet.ContractAddress, payeeDetails?.ProviderRefId);

                        if (!string.IsNullOrEmpty(responseModel.ResponseData))
                        {
                            customerTransaction.TxRef = responseModel.ResponseData;
                            customerTransaction.TransactionStatus = "Initiated";
                        }
                        else
                        {
                            customerTransaction.TransactionStatus = "Failed";
                            customerTransaction.RetryCount = (customerTransaction.RetryCount ?? 0) + 1;
                            customerTransaction.Remarks = JObject.Parse(responseModel.Payload)["message"]?.ToString();
                            UpdateFailedActivity(customerTransaction.Id, "Transfer", responseModel.Payload);

                        }
                        _transactionContext.transactionEntities.Update(customerTransaction);

                    }
                }
                else
                {
                    customerTransaction.State = "Rejected";
                    customerTransaction.AdminState = "Rejected";
                    //customerTransaction.Remarks = "Aggregator Rejected";
                    customerTransaction.Remarks = "Rejected";
                    _transactionContext.transactionEntities.Update(customerTransaction);
                }
                await _transactionContext.SaveChangesAsync();
                return responseModel.ResponseData;
            }
        }

        private static void UpdateingtheTransactionStatutsInitiating(Guid? transactionId)
        {
            string updateQuery = @"UPDATE Finance.[Transaction] SET TransactionStatus = @TransactionStatus  WHERE Id = @TransactionId";
            using (SqlConnection conn = new SqlConnection(CommonConnection.DBConnection))
            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
            {
                cmd.Parameters.Add("@TransactionStatus", SqlDbType.NVarChar).Value = "Initiating";
                cmd.Parameters.Add("@TransactionId", SqlDbType.UniqueIdentifier).Value = transactionId;

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
            }
        }

        public async Task<string> CustomerPendingTransactions(Guid? TranscationId)
        {
            var customerTransaction = await _transactionContext.transactionEntities.Where(a => a.Id == TranscationId).FirstOrDefaultAsync();
            if (customerTransaction != null)
            {
                var cusromerwallet = _transactionContext.customerWallets.Where(a => a.WalletId == customerTransaction.CustomerWalletId).FirstOrDefault();
                List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                string? note = null;
                //string txRefId = null;
                ResponseModel responseModel = new();
                var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "CardCollectionVault" && a.Coin.ToUpper() == customerTransaction.TxWallet.ToUpper() && a.NetWork.ToUpper() == customerTransaction.Network.ToUpper());
                if (collectionVault != null && customerTransaction.Action == "Top up Card" && customerTransaction.TxActionFrom.ToLower() == "topup")
                {
                    note = "CARD RECHARGE FROM FB TO MERCHANT ADDRESS";
                    responseModel = _custodianService.Transfer(collectionVault.VaultId, collectionVault.NetworkId, customerTransaction.AccNoOrCryptoAddress, Convert.ToString(customerTransaction.Amount), customerTransaction.Id.ToString(), note, "", cusromerwallet?.DfnsCoinNetwork);
                    customerTransaction.TxRef = responseModel.ResponseData;
                    _transactionContext.transactionEntities.Update(customerTransaction);
                }
                else if (collectionVault != null && customerTransaction.Action.ToLower() == "withdraw" && customerTransaction.TxActionFrom.ToLower() == "aggregator")
                {
                    var fireblocksamount = customerTransaction.Amount;
                    if (CommonConnection.Provider.ToLower() == "dfns")
                    {
                        int decimals = cusromerwallet.DfnsCoinNetwork.ToLower() switch
                        {
                            "usdt" => 6, // Assuming TRC-20 or USDT on Tron
                            "ethereum" or "sepolia" => 18,
                            "bitcoin" or "btc" => 8,
                            "polygon" or "matic" => 18,
                            "tron" or "trx" => 6,
                            "bnb" or "bep-20" => 18,
                            _ => throw new ArgumentException($"Unsupported coin type: {cusromerwallet.DfnsCoinNetwork}")
                        };

                        cusromerwallet.CoinNetworkId = cusromerwallet.CoinNetworkId == "TronNile" ? "Trc20" : cusromerwallet.CoinNetworkId;
                        fireblocksamount = customerTransaction.Amount * (decimal)Math.Pow(10, decimals);
                    }
                    note = "WALLETS WITHDRAW FROM FBVAULT2EXTERNAL";
                    responseModel = _custodianService.Transfer(collectionVault.VaultId, collectionVault.NetworkId, customerTransaction.AccNoOrCryptoAddress, Convert.ToString(fireblocksamount), customerTransaction.Id.ToString(), note, "", cusromerwallet?.DfnsCoinNetwork);
                    customerTransaction.TxRef = responseModel.ResponseData;
                    _transactionContext.transactionEntities.Update(customerTransaction);
                }
                await _transactionContext.SaveChangesAsync();
                WithdrawalGas withdrawalGas = new();
                if (collectionVault != null)
                {
                    withdrawalGas.ValutId = collectionVault.VaultId;
                    withdrawalGas.WalletAddress = collectionVault.Address;
                    withdrawalGas.NetWork = collectionVault.NetWork;
                }
                SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
                await senders.SendMessage(withdrawalGas);
                return responseModel.ResponseData;
            }
            return "There is no Records with This Transactionid";
        }

        public async Task<bool> FiatPayOut(DepositTransferModel transactiondata)
        {
            string obj = JsonConvert.SerializeObject(transactiondata);
            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_Method_Request_Came, obj);
            if (!string.IsNullOrEmpty(transactiondata?.type) && transactiondata.data.note == "PAYMENTS PAYOUT TRANSACTIONS" && !string.IsNullOrEmpty(transactiondata.data?.externalTxId))
            {
                string transactionIdStr = transactiondata.data.externalTxId.Split("__")[0];

                if (Guid.TryParse(transactionIdStr, out Guid transactionId))
                {
                    var transaction = _transactionContext.transactionEntities.FirstOrDefault(x => x.Id == transactionId);
                    CustomerWallet? customerWallet = await _transactionContext.customerWallets.Where(a => a.CustomerId == transaction.CustomerId && a.Id == transaction.CustomerWalletId && a.Type == transaction.TxSource).FirstOrDefaultAsync();
                    CustomerEntity customerEntity = await _transactionContext.customerEntities.Where(x => x.Id == transaction.CustomerId).FirstOrDefaultAsync();
                    if (customerWallet != null)
                    {
                        //var merchants = await _transactionContext.merchantEntities.FirstOrDefaultAsync(x => x.Id == customerWallet.MerchantId);
                        if (transaction != null)
                        {
                            var orderStatus = new OrderStatus
                            {
                                TxRef = transaction.TxRef,
                                OrderId = transaction.SellOrderId,
                                Amount = transaction.Amount,
                                //VaultAccountId = merchants.VaultAccountId,
                                VaultAccountId = customerEntity.VaultAccountId,
                            };

                            OrderStatusResponse response = await _mestaProviderService.ConfirmDeposit(orderStatus);


                            _logger.Information("Deposit confirmed: {@Response}", response);
                            return true;
                        }
                    }
                }
            }



            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_Method_Executed_Successfully);
            return false;
        }

        public async Task<bool> BatchPauoutTransactionHashUpdate(DepositTransferModel transactiondata)
        {
            string obj = JsonConvert.SerializeObject(transactiondata);
            _logger.Information("BatchPayOut WITHDRAW FROM FBVAULT2EXTERNAL", obj);
            var transactionHash = _transactionContext.transactionEntities.FirstOrDefault(a => a.TxRef == transactiondata.data.txHash);

            if (transactionHash == null)
            {
                var transactionId = transactiondata.data.externalTxId.Split("__")[0];
                var transactionData = await _transactionContext.transactionEntities.FirstOrDefaultAsync(a => a.Id == Guid.Parse(transactionId));
                if (transactionData != null)
                {
                    transactionData.State = "Approved";
                    _transactionContext.transactionEntities.Update(transactionData);

                    var batchTransactionsStatus = await _transactionContext.transactionEntities.Where(a => a.Id != transactionData.Id && a.TypeId == transactionData.TypeId && a.State == "Approved")
            .ToListAsync();

                    if (!batchTransactionsStatus.Any())
                    {
                        var batchPayments = await _transactionContext.BatchPayments.FirstOrDefaultAsync(a => a.Id == transactionData.TypeId);

                        batchPayments.Status = "Processed";
                        _transactionContext.BatchPayments.Update(batchPayments);
                    }
                }
                await _transactionContext.SaveChangesAsync();
                return true;
            }

            return false;
        }

        // Old Grid Dont write code here
        public async Task<IQueryable<Transactions>> GetTransactionsOLD(Guid customerId, string screenName, string Status, string search, DateTime? startDate, DateTime? endDate, string? bonusType, Guid? vaultId, string? action)
        {
            var applicationName = EnvConfiguration.GetENVConfiguration.config
                .Where(c => c.Name == "Application Name")
                .Select(c => c.ValueorJson)
                .FirstOrDefault();

            var parentAccountIds = _transactionContext.customerEntities
                .Where(c => c.ParentId == customerId)
                .Select(c => c.Id);

            var productdata = _transactionContext.productsEntities.Where(p => p.Type == "Crypto");

            var transactionData = (from transaction in _transactionContext.transactionEntities
                                   join cw in _transactionContext.customerWallets
                                   on transaction.CustomerWalletId equals cw.Id into cwGroup
                                   from customerWallet in cwGroup.DefaultIfEmpty()
                                       //join merchant in _transactionContext.merchantEntities
                                       //on customerWallet != null ? customerWallet.MerchantId : (Guid?)null equals merchant.Id into merchantGrp
                                       //from merchant in merchantGrp.DefaultIfEmpty()
                                   join cust in _transactionContext.customerEntities
                                   on transaction.CustomerId equals cust.Id
                                   where (transaction.CustomerId == customerId || (parentAccountIds.Count() > 0 && parentAccountIds.Contains(cust.Id)))
                                       && (startDate == null || transaction.TxDate.Value.Date >= startDate)
                                       && (endDate == null || transaction.TxDate.Value.Date <= endDate)
                                       && transaction.Status == 1
                                       && (screenName == TransactionConstants.Bonus ? transaction.TxType.ToLower() == TransactionConstants.Deposit.ToLower()
                                   && transaction.TxSource.ToLower() == TransactionConstants.MLM.ToLower() : (string.IsNullOrEmpty(screenName)
                                           || screenName.ToLower() == "all"
                                           || (transaction.TxSource != null && transaction.TxSource.ToLower() == screenName.ToLower())))
                                       && (string.IsNullOrEmpty(Status)
                                           || Status.ToLower() == "all"
                                           || (transaction.State != null && transaction.State.ToLower() == Status.ToLower()))
                                           && (string.IsNullOrEmpty(bonusType)
                                           || bonusType.ToLower() == "all"
                                           || (transaction.TxSubType != null && transaction.TxSubType.ToLower() == bonusType.ToLower()))
                                           && (string.IsNullOrEmpty(search)
                                           || search.ToLower() == "all"
                                           || search.ToLower() == "null"
                                           || (transaction.TxId != null && transaction.TxId.ToLower().Contains(search.ToLower()))
                                           || (customerWallet != null && customerWallet.ProductName != null && customerWallet.ProductName.ToLower().Contains(search.ToLower()))
                                           || (transaction.TxType != null && transaction.TxType.ToLower().Contains(search.ToLower()))
                                           || (transaction.State != null && transaction.State.ToLower().Contains(search.ToLower()))
                                           || (cust.FullName != null && cust.FullName.ToLower().Contains(search.ToLower()))
                                           || (transaction.TxType != null && transaction.TxSubType != null && ((transaction.TxType + " " + transaction.TxSubType).ToLower().Contains(search.ToLower()))))
                                           && (string.IsNullOrEmpty(action) || action.ToLower() == "all" || transaction.TxType.ToLower() == action.ToLower())

                                   select new
                                   {
                                       transaction.Id,
                                       CustomerFullName = cust.FullName,
                                       CustomerAccountName = cust.AccountName,
                                       ProductName = customerWallet != null ? customerWallet.ProductName : null,
                                       transaction.TxId,
                                       transaction.TxDate,
                                       transaction.TxType,
                                       transaction.TxSubType,
                                       transaction.PaymentType,
                                       transaction.TxWallet,
                                       transaction.TxWith,
                                       transaction.Network,
                                       transaction.AdminState,
                                       transaction.AccNoOrCryptoAddress,
                                       transaction.TotalComission,
                                       transaction.Amount,
                                       transaction.NetAmount,
                                       transaction.Volume,
                                       transaction.MerchantName,
                                       transaction.State,
                                       transaction.TxSource,
                                       transaction.Remarks,
                                       transaction.TxRef,
                                       transaction.Action,
                                       transaction.PreSettlementAmount,
                                       transaction.PreSettlementDate,
                                       //Explorer = _transactionContext.productsEntities
                                       //            .Where(p => p.Id == transaction.ProductId)
                                       //            .Select(p => p.Explorer)
                                       //            .FirstOrDefault()
                                       Explorer = productdata
                                                    .Where(p => p.Id == transaction.ProductId)
                                                    .Select(p => p.Explorer)
                                                    .FirstOrDefault()
                                   }).OrderByDescending(a => a.TxDate)
                         .ThenBy(a => a.CustomerAccountName);

            var rawData = await transactionData.ToListAsync();

            var lstTransactionVM = rawData.Select(transaction =>
            {
                var txTypeValue = (transaction.TxType == "Buy" || transaction.TxType == "Sell") ? transaction.TxType
                                : (transaction.PaymentType == "BatchPayOut") ? transaction.PaymentType
                                : transaction.TxType + " " + transaction.TxSubType;

                var isRedeemOrCash = transaction.TxWallet?.ToLower() == TransactionConstants.redeem || transaction.TxWallet?.ToLower() == TransactionConstants.cash;
                var isBuyOrSell = transaction.TxType?.ToLower() == TransactionConstants.buy || transaction.TxType?.ToLower() == TransactionConstants.sell;
                var formattedWallet = isBuyOrSell ? transaction.TxWallet + "/" + transaction.TxWith : transaction.TxWallet;
                var txDescription = isRedeemOrCash ? transaction.TxWallet : $"{formattedWallet}({transaction.Network})";

                var amountValueold = (transaction.TxType == "Buy" || transaction.TxType == "Sell")
                                ? $"{SetFiat(transaction.Volume ?? 0.0m)}/{SetFiat(transaction.Amount ?? 0.0m)}"
                                : (transaction.TxType == "Withdraw" || transaction.TxType == "Deposit" || transaction.TxType == "PayIn" || transaction.TxType == "PayOut")
                                ? SetCrypto(transaction.Volume ?? 0.0m).ToString()
                                : SetCrypto(transaction.Amount ?? 0.0m).ToString();

                var amountValue = (transaction.TxSource?.ToLower() == "payments" && transaction.TxType?.ToLower() == "payin" && transaction.TxSubType?.ToLower() == "fiat")
    ? SetFiat(transaction.Volume ?? 0.0m).ToString() : (transaction.TxSource?.ToLower() == "payments" && transaction.TxType?.ToLower() == "payin" && transaction.TxSubType?.ToLower() == "crypto") ? SetCrypto(transaction.Volume ?? 0.0m).ToString() : (transaction.TxSource?.ToLower() == "payments" && transaction.TxType?.ToLower() == "payout" && transaction.TxSubType?.ToLower() == "fiat")
    ? SetFiat(transaction.Volume ?? 0.0m).ToString() : (transaction.TxSource?.ToLower() == "payments" && transaction.TxType?.ToLower() == "payout" && transaction.TxSubType?.ToLower() == "crypto") ? SetCrypto(transaction.Volume ?? 0.0m).ToString() : ((transaction.TxType == "Buy" && transaction.TxSubType.ToLower() == "fiat") || (transaction.TxType == "Sell" && transaction.TxSubType.ToLower() == "fiat")) ? $"{SetFiat(transaction.Volume ?? 0.0m)}" : ((transaction.TxType == "Buy" && transaction.TxSubType.ToLower() == "crypto") || (transaction.TxType == "Sell" && transaction.TxSubType.ToLower() == "crypto")) ? $"{SetFiat(transaction.Volume ?? 0.0m)}" : (transaction.TxType == "Withdraw" || transaction.TxType == "Deposit") ? SetCrypto(transaction.Volume ?? 0.0m).ToString() : SetCrypto(transaction.Amount ?? 0.0m).ToString();

                decimal amountDecimal = 0;
                try
                {
                    if (transaction.TxType == "Buy" || transaction.TxType == "Sell")
                    {
                        amountDecimal = transaction.Amount ?? 0;
                    }
                    else if (transaction.TxType == "Withdraw" || transaction.TxType == "Deposit" || transaction.TxType == "PayIn" || transaction.TxType == "PayOut")
                    {
                        amountDecimal = transaction.Volume ?? 0;
                    }
                    else
                    {
                        amountDecimal = transaction.Amount ?? 0;
                    }
                }
                catch
                {
                    amountDecimal = 0;
                }

                return new Transactions()
                {
                    Id = transaction.Id,
                    AccountName = !string.IsNullOrEmpty(applicationName) && applicationName.ToLower() == CommonConstants.MLM.ToLower()
                                ? transaction.CustomerAccountName
                                : transaction.CustomerFullName,
                    Name = transaction.ProductName,
                    TxId = transaction.TxId,
                    Date = transaction.TxDate,
                    Type = txTypeValue,
                    Wallet = (transaction.TxType.ToLower() == TransactionConstants.buy && transaction.TxSubType.ToLower() == TransactionConstants.fiat) ? transaction.TxWallet : (transaction.TxType.ToLower() == TransactionConstants.buy && transaction.TxSubType.ToLower() == TransactionConstants.crypto) ? transaction.TxWith : (transaction.TxType.ToLower() == TransactionConstants.sell && transaction.TxSubType.ToLower() == TransactionConstants.fiat) ? transaction.TxWallet : (transaction.TxType.ToLower() == TransactionConstants.sell && transaction.TxSubType.ToLower() == TransactionConstants.crypto) ? transaction.TxWith : transaction.TxWallet,
                    Network = transaction.Network,
                    Description = txDescription,
                    AdminStatus = transaction.AdminState,
                    Address = transaction.AccNoOrCryptoAddress,
                    Fee = transaction.TotalComission == null ? 0.0M : transaction.TotalComission,
                    Amount = transaction.Volume.ToString(),
                    NetAmount = (transaction.TxType?.ToLower() == "buy" || transaction.TxType?.ToLower() == "sell") ? (decimal?)null : (transaction.TxType?.ToLower() == "payout" || transaction?.Action?.ToLower() == "apply card") ? SetFiat(transaction.Amount ?? 0.0m) : amountDecimal - (transaction.TotalComission ?? 0),
                    //NetAmount = amountDecimal - (transaction.TotalComission ?? 0.0M),
                    Remarks = transaction.Remarks,
                    Status = transaction.State,
                    MerchantName = transaction.MerchantName,
                    IsFiatOrCrypto = transaction.TxSubType,
                    TransactionReference = (transaction.TxType?.ToLower() == "buy" || transaction.TxType?.ToLower() == "sell" || transaction.Action?.ToLower() == "bankdepositfiat" || transaction.Action?.ToLower() == "bankwithdrawfiat") ? null : transaction.TxRef,
                    Explorer = transaction.Explorer,
                    TxWith = transaction.TxWith,
                    PostSettlementDate = transaction.PreSettlementDate,
                    PostSettlementAmount = transaction.PreSettlementAmount
                };
            }).AsQueryable();

            return lstTransactionVM;

        }


        public IQueryable<Transactions> GetTransactionsNew(Guid customerId, string screenName, string Status, string search, DateTime? startDate, DateTime? endDate, string? bonusType, Guid? vaultId, string? action)
        {
            var applicationName = EnvConfiguration.GetENVConfiguration.config
                .Where(c => c.Name == "Application Name")
                .Select(c => c.ValueorJson)
                .FirstOrDefault();

            var screenNames = (screenName ?? "").ToLower().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

            var transactionData = (from transaction in _transactionContext.transactionEntities
                                   join cw in _transactionContext.customerWallets
                                   on transaction.CustomerWalletId equals cw.Id into cwGroup
                                   from customerWallet in cwGroup.DefaultIfEmpty()
                                       //join merchant in _transactionContext.merchantEntities
                                       //on customerWallet != null ? customerWallet.MerchantId : (Guid?)null equals merchant.Id into merchantGrp
                                       //from merchant in merchantGrp.DefaultIfEmpty()
                                   join cust in _transactionContext.customerEntities
                                   on transaction.CustomerId equals cust.Id
                                   join prod in _transactionContext.productsEntities.Where(p => p.Type == "Crypto")
                                   on transaction.ProductId equals prod.Id into prodGroup
                                   from product in prodGroup.DefaultIfEmpty()
                                   where transaction.CustomerId == customerId
                                       && (startDate == null || transaction.TxDate.Value.Date >= startDate)
                                       && (endDate == null || transaction.TxDate.Value.Date <= endDate)
                                       && transaction.Status == 1
                                       && (screenName == TransactionConstants.Bonus ? transaction.TxType.ToLower() == TransactionConstants.Deposit.ToLower() && transaction.TxSource.ToLower() == TransactionConstants.MLM.ToLower() : (string.IsNullOrEmpty(screenName) || screenName.ToLower() == "all" || (transaction.TxSource != null && screenNames.Contains(transaction.TxSource.ToLower()))))
                                       && (string.IsNullOrEmpty(Status) || Status.ToLower() == "all" || (transaction.State != null && transaction.State.ToLower() == Status.ToLower()))
                                       && (string.IsNullOrEmpty(bonusType) || bonusType.ToLower() == "all" || (transaction.TxSubType != null && transaction.TxSubType.ToLower() == bonusType.ToLower()))
                                       && (string.IsNullOrEmpty(search) || search.ToLower() == "all" || search.ToLower() == "null"
                                           || (transaction.TxId != null && transaction.TxId.ToLower().Contains(search.ToLower()))
                                           || (customerWallet != null && customerWallet.ProductName != null && customerWallet.ProductName.ToLower().Contains(search.ToLower()))
                                           || (transaction.TxType != null && transaction.TxType.ToLower().Contains(search.ToLower()))
                                           || (transaction.State != null && transaction.State.ToLower().Contains(search.ToLower()))
                                           || (cust.FullName != null && cust.FullName.ToLower().Contains(search.ToLower()))
                                           || (transaction.TxType != null && transaction.TxSubType != null && ((transaction.TxType + " " + transaction.TxSubType).ToLower().Contains(search.ToLower()))
                                           || (transaction.MerchantName != null && transaction.MerchantName.ToLower().Contains(search.ToLower())
                                           || (customerWallet.AccNoOrCryptoAddress != null && customerWallet.AccNoOrCryptoAddress.Contains(search)))
                                       && (string.IsNullOrEmpty(action) || action.ToLower() == "all" || transaction.TxType.ToLower() == action.ToLower())))
                                   select new Transactions
                                   {
                                       Id = transaction.Id,
                                       AccountName = !string.IsNullOrEmpty(applicationName) && applicationName.ToLower() == CommonConstants.MLM.ToLower()
                                           ? cust.AccountName
                                           : cust.FullName,
                                       Name = transaction.TxType == "Buy" && transaction.TxSource != "Referral Bonus" ? $"{transaction.TxWith}/{transaction.TxWallet}" : transaction.TxType == "Sell" && transaction.TxSource != "Referral Bonus" ? $"{transaction.TxWallet}/{transaction.TxWith}" : customerWallet != null && customerWallet.CurrencyType == "Fiat" ? customerWallet.ProductName.Replace("Coin", "").Trim() : customerWallet.CurrencyType == "Crypto" ? customerWallet.ProductName : null,
                                       TxId = transaction.TxId,
                                       Date = transaction.TxDate,
                                       Type = (transaction.TxType == "Buy" || transaction.TxType == "Sell") ? transaction.TxType
                                            : (transaction.PaymentType == "BatchPayOut") ? transaction.PaymentType
                                            : transaction.TxType + " " + transaction.TxSubType,
                                       Wallet = transaction.TxType == "Buy" && transaction.TxSource != "Referral Bonus" ? $"{transaction.TxWith}/{transaction.TxWallet}" : transaction.TxType == "Sell" && transaction.TxSource != "Referral Bonus" ? $"{transaction.TxWallet}/{transaction.TxWith}" : transaction.TxWallet,
                                       Network = transaction.Network,
                                       AdminStatus = transaction.AdminState,
                                       Address = transaction.AccNoOrCryptoAddress,

                                       Amount = transaction.TxType.Equals("buy", StringComparison.OrdinalIgnoreCase) && transaction.TxSource != "Referral Bonus" ? $"{SetCrypto(transaction.ToValue ?? 0.0M)}/{SetFiat(transaction.Volume ?? 0.0M)}"
                                              : transaction.TxType.Equals("sell", StringComparison.OrdinalIgnoreCase) && transaction.TxSource != "Referral Bonus" ? $"{SetCrypto(transaction.Volume ?? 0.0M)}/{SetFiat(transaction.ToValue ?? 0.0M)}"
                                              : transaction.TxSubType.Equals("crypto", StringComparison.OrdinalIgnoreCase) ? SetCrypto(transaction.Volume ?? 0.0M).ToString()
                                              : SetFiat(transaction.Volume ?? 0.0M).ToString(),



                                       Fee = transaction.Action.ToLower() == CommonConstants.CreateBankAccount.ToLower() ? 0.0M : transaction.TxSubType == "Crypto" && transaction.Action.ToLower() == "apply card" ? 0.0M : transaction.TxSubType == "Crypto" ? SetCrypto(transaction.TotalComission ?? 0.0M) : SetFiat(transaction.TotalComission ?? 0.0M),

                                       NetAmount = transaction.TxSource == "Referral Bonus" ? SetFiat(transaction.Volume ?? 0.0m) : transaction.TxType == "Buy" ? SetCrypto(transaction.ToValue ?? 0.0M) : transaction.TxType == "Sell" ? SetFiat(transaction.ToValue ?? 0.0M) : transaction.TxType == "PayOut" && transaction.TxSubType == "Crypto" ? SetFiat(transaction.Amount ?? 0.0M)
                                       : transaction.TxSubType == "Fiat" && transaction.Action.ToLower() == CommonConstants.CreateBankAccount.ToLower() ?
                                       SetFiat((transaction.Volume ?? 0.0M)) : transaction.TxSubType == "Crypto" && (transaction.Action.ToLower() == "apply card"
                                       || transaction.Action.ToLower() == CommonConstants.CreateBankAccount.ToLower()) ? SetCrypto((transaction.Volume ?? 0.0M))
                                       : transaction.TxSubType == "Crypto" && transaction.Action.ToLower() != "apply card" ? SetCrypto((transaction.Volume ?? 0.0M) - (transaction.TotalComission ?? 0.0M))
                                       : (transaction.TxType == "PayOut" && transaction.TxSubType == "Crypto") ? SetFiat(transaction.Amount ?? 0.0M)
                                      : SetFiat(transaction.Volume ?? 0.0M) - (transaction.TotalComission ?? 0.0M),

                                       Remarks = transaction.Remarks,
                                       Status = transaction.State,
                                       MerchantName = transaction.MerchantName,
                                       IsFiatOrCrypto = transaction.TxSubType,
                                       Explorer = product != null ? product.Explorer : null,
                                       TransactionReference = ((transaction.TxType.ToLower() == "deposit" && transaction.TxSubType.ToLower() == "crypto") || (transaction.TxType.ToLower() == "withdraw" && transaction.TxSubType.ToLower() == "crypto")) ? transaction.TxRef : null,
                                       PostSettlementAmount = (transaction.PreSettlementAmount != null) ? SetFiat(transaction.PreSettlementAmount.Value) : null,
                                       PostSettlementDate = transaction.PreSettlementDate,

                                       IsWhiteListed = transaction.TxType + " " + transaction.TxSubType == "Deposit Crypto" ? !CommonConnection.IsDepositTravelRuleEnabled || transaction.PayReceiveABId != null : true,
                                       Action = transaction.Action,
                                       ActionType = transaction.TXActionType,
                                   }).OrderByDescending(a => a.Date).ThenBy(a => a.AccountName);

            return transactionData;
        }


        public async Task<IQueryable<Transactions>> GetWalletTransactions(Guid customerId, string? currency, string? type, string? search)
        {
            var searchNorm = search?
                .ToLower()
                .Replace(" ", "")
                .Replace("%20", "");

            var transactionData = (from transaction in _transactionContext.transactionEntities
                                   join cw in _transactionContext.customerWallets
                                   on transaction.CustomerWalletId equals cw.Id into cwGroup
                                   from customerWallet in cwGroup.DefaultIfEmpty()

                                   join cust in _transactionContext.customerEntities
                                   on transaction.CustomerId equals cust.Id
                                   where transaction.CustomerId == customerId
                                       && transaction.Status == 1
                                       && transaction.TxSource.ToLower() == type
                                       && (currency != null ? transaction.TxWallet.ToLower() == currency.ToLower() : true)
                                        && (string.IsNullOrEmpty(searchNorm)
                || searchNorm == "all"
                || searchNorm == "null"
                ||
                    transaction.ProductType != null &&
                    transaction.ProductType.ToLower().Replace(" ", "").Contains(searchNorm)
                  || (transaction.TXActionType != null && transaction.TXActionType.ToLower().Contains(searchNorm.ToLower())))




                                   select new
                                   {
                                       transaction.Id,
                                       CustomerFullName = cust.FullName,
                                       CustomerAccountName = cust.AccountName,
                                       ProductName = customerWallet != null ? customerWallet.ProductName : null,
                                       transaction.TxId,
                                       transaction.TxDate,
                                       transaction.TxType,
                                       transaction.TxSubType,
                                       transaction.PaymentType,
                                       transaction.TxWallet,
                                       transaction.TxWith,
                                       transaction.Network,
                                       transaction.AdminState,
                                       transaction.AccNoOrCryptoAddress,
                                       transaction.TotalComission,
                                       transaction.Amount,
                                       transaction.NetAmount,
                                       transaction.Volume,
                                       transaction.State,
                                       transaction.TxSource,
                                       transaction.Remarks,
                                       transaction.TXActionType
                                   }).OrderByDescending(a => a.TxDate).ThenBy(a => a.CustomerAccountName);



            var rawData = await transactionData.ToListAsync();

            var lstTransactionVM = rawData.Select(transaction =>
            {

                return new Transactions()
                {
                    Id = transaction.Id,
                    AccountName = transaction.CustomerFullName,
                    Name = transaction.ProductName,
                    TxId = transaction.TxId,
                    Date = transaction.TxDate,
                    Type = transaction.TxType + " " + transaction.TxSubType,
                    Wallet = transaction.TxWallet,
                    Network = transaction.Network,
                    AdminStatus = transaction.AdminState,
                    Address = transaction.AccNoOrCryptoAddress,
                    Fee = transaction.TotalComission == null ? 0.0M : transaction.TotalComission,
                    Amount = SetFiat(transaction.Volume ?? 0.0m).ToString(),
                    NetAmount = transaction.Volume ?? 0 - (transaction.TotalComission ?? 0),
                    Remarks = transaction.Remarks,
                    Status = transaction.State,
                    IsFiatOrCrypto = transaction.TxSubType,
                    ActionType = transaction.TXActionType
                };
            }).AsQueryable();

            return lstTransactionVM;

        }
        public List<Guid> GetAllCustomers(Guid parentId, List<Guid> result)
        {
            var directChildren = _transactionContext.customerEntities.Where(c => c.ParentId == parentId).ToList();

            foreach (var child in directChildren)
            {
                result.Add(child.Id);
                GetAllCustomers(child.Id, result);
            }

            return result;
        }
        public async Task<string?> TemplatesTranction(Guid id)
        {
            _logger.Information(WalletConstant.TemplatesTranctionExecutionStartedInService, id);

            var transaction = await _transactionContext.transactionEntities.Where(k => k.Id == id).FirstOrDefaultAsync();
            var customerwallets = await _transactionContext.customerWallets.Where(x => x.Id == transaction.CustomerWalletId).FirstOrDefaultAsync();
            RenderTemplate render = new RenderTemplate();
            string? url = null;
            if (transaction.TxType.ToLower() == TransactionConstants.exchangewallettransfer || transaction.TxType.ToLower() == TransactionConstants.cards || transaction.TxType.ToLower() == TransactionConstants.payoutcrypto)
            {
                transaction.TxSubType = null;
            }
            if (transaction.TxSource.ToLower() == "referral bonus")
                transaction.TxType = "referral bonus";

            var templateLogo = CommonConnection.CompanyLogo;
            var companyName = CommonConnection.CompanyName;

            string template = TransactionTemplate(transaction.TxSubType, transaction.TxType, transaction.TxSource, transaction.TXActionType);
            switch (transaction.TxType.ToLower())
            {
                case TransactionConstants.buy:
                    await BuyTemplate(render, transaction, templateLogo, companyName);
                    break;

                case TransactionConstants.exchangewallettransfer:
                    ExchangeWalletTransferTemplate(render, transaction, templateLogo, companyName);
                    break;

                case TransactionConstants.sell:
                    await SellTemplate(render, transaction, templateLogo, companyName);
                    break;

                case TransactionConstants.swap:
                    SwapTemplate(render, transaction, templateLogo, companyName);
                    break;

                case TransactionConstants.withdraw:
                    if (transaction.TxSource.ToLower() == "cards")
                    {
                        Cards(render, transaction, customerwallets, templateLogo, companyName);
                    }
                    else
                    {
                        SendFiatCryptoTemplate(render, transaction, /*products*/null, customerwallets, templateLogo, companyName);
                    }
                    break;

                case TransactionConstants.deposit:
                    if (transaction.TxSource.ToLower() == "cards")
                    {
                        Cards(render, transaction, customerwallets, templateLogo, companyName);
                    }
                    else
                    {
                        ReceiveFiatCryptoTemplate(render, transaction, customerwallets, templateLogo, companyName);
                    }
                    break;

                case TransactionConstants.cards:

                    Cards(render, transaction, customerwallets, templateLogo, companyName);
                    break;

                case TransactionConstants.payin:
                    ReceivePayinFiatCryptoTemplate(render, transaction, customerwallets, templateLogo, companyName);
                    break;
                case TransactionConstants.payout:
                    SendPayoutFiatCryptoTemplate(render, transaction, null, customerwallets, templateLogo, companyName);
                    break;

                case TransactionConstants.referralbonus:
                    await ReferralBonusTemplate(render, transaction, templateLogo, companyName);
                    break;
            }
            if (CommonConnection.OperatingSystem == TransactionConstants.WINDOWS)
            {
                if (!string.IsNullOrEmpty(template))
                {

                    template = templateRender(template, render);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        HtmlToPdf converter = new HtmlToPdf();
                        converter.Options.WebPageHeight = 950;
                        converter.Options.WebPageWidth = 850;
                        PdfDocument doc = converter.ConvertHtmlString(template);
                        doc.Save(ms);
                        doc.Close();
                        var pdfbytes = ms.ToArray();
                        CloudStorageAccount storageAccount = CloudStorageAccount.Parse(CommonConnection.StorageAccount);
                        CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
                        CloudBlobContainer container = blobClient.GetContainerReference(CommonConnection.ContainerName);
                        CloudBlockBlob blockBlobReference = container.GetBlockBlobReference(transaction.TxSource.ToLower() == "cards" ? transaction.TxSource + "_" + transaction.TxId + ".pdf" : transaction.TxType.ToLower() == TransactionConstants.deduction ? "Deduction_Templates.pdf" : (transaction.TxSource.ToLower() != "bank" ? (transaction.TxType + "_" + transaction.TxSubType + "_" + transaction.TxId + ".pdf") : transaction.TxType + "_" + transaction.TxId + ".pdf"));
                        using (MemoryStream memoryStream = new())
                        {
                            Stream stream = new MemoryStream(pdfbytes);
                            await blockBlobReference.UploadFromStreamAsync(stream);
                        }

                        url = blockBlobReference.Uri.AbsoluteUri;
                    }
                }
            }
            if (CommonConnection.OperatingSystem == TransactionConstants.LINUX)
            {
                if (!string.IsNullOrEmpty(template))
                {

                    EnsureNative();

                    // Render HTML
                    var html = templateRender(template, render);

                    // PDF settings
                    var global = new GlobalSettings
                    {
                        ColorMode = DinkToPdf.ColorMode.Color,
                        Orientation = Orientation.Portrait,
                        PaperSize = PaperKind.A4,
                        Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                        DocumentTitle = transaction.TxSource.ToLower() == "cards" ? transaction.TxSource + "_" + transaction.TxId + ".pdf" : transaction.TxType.ToLower() == TransactionConstants.deduction ? "Deduction_Templates.pdf" : (transaction.TxSource.ToLower() != "bank" ? (transaction.TxType + "_" + transaction.TxSubType + "_" + transaction.TxId + ".pdf") : transaction.TxType + "_" + transaction.TxId + ".pdf"),
                        DPI = 300
                    };

                    var obj = new ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = html,
                        WebSettings = new WebSettings
                        {
                            DefaultEncoding = "utf-8",
                            EnableIntelligentShrinking = true,
                            LoadImages = true,
                            PrintMediaType = true
                        }
                    };

                    var doc = new HtmlToPdfDocument { GlobalSettings = global, Objects = { obj } };

                    // Convert
                    var pdfBytes = _pdfConverter.Value.Convert(doc);

                    // Upload
                    var account = CloudStorageAccount.Parse(CommonConnection.StorageAccount);
                    var blobClient = account.CreateCloudBlobClient();
                    var container = blobClient.GetContainerReference(CommonConnection.ContainerName);
                    await container.CreateIfNotExistsAsync();

                    string txType = (string)transaction.TxType;
                    string txSource = Convert.ToString(transaction.TxSource) ?? "";
                    string txId = Convert.ToString(transaction.TxId) ?? "";
                    string txSub = Convert.ToString(transaction.TxSubType) ?? "";

                    string blobName = transaction.TxSource.ToLower() == "cards" ? transaction.TxSource + "_" + transaction.TxId + ".pdf" : txType.Equals(TransactionConstants.deduction, StringComparison.OrdinalIgnoreCase)
                        ? "Deduction_Templates.pdf"
                        : (txSource.Equals("bank", StringComparison.OrdinalIgnoreCase)
                           ? $"{txType}_{txId}.pdf"
                           : $"{txType}_{txSub}_{txId}.pdf");

                    var blob = container.GetBlockBlobReference(blobName);
                    blob.Properties.ContentType = "application/pdf";

                    using var ms = new MemoryStream(pdfBytes, writable: false);
                    await blob.UploadFromStreamAsync(ms);


                    url = blob.Uri.AbsoluteUri;
                }

            }
            return url;
        }

        private static void EnsureNative()
        {
            if (_nativeReady) return;
            lock (_lock)
            {
                if (_nativeReady) return;

                // Try default OS-resolve first — works if lib is next to the app or in runtimes/<rid>/native
                if (TryLoadByName())
                {
                    _nativeReady = true;
                    return;
                }

                // Fallback: explicit load from our bundled paths
                var baseDir = AppContext.BaseDirectory;

                string fileName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "libwkhtmltox.dll" :
                                  RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? "libwkhtmltox.so" :
                                  RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "libwkhtmltox.dylib" :
                                  "libwkhtmltox";

                // Common spots we’ll look in (we copy there via .csproj below)
                var candidates = new[]
                {
        Path.Combine(baseDir, fileName),
        Path.Combine(baseDir, "native", "win-x64", "libwkhtmltox.dll"),
        Path.Combine(baseDir, "native", "linux-x64", "libwkhtmltox.so"),
        Path.Combine(baseDir, "runtimes", "win-x64", "native", "libwkhtmltox.dll"),
        Path.Combine(baseDir, "runtimes", "linux-x64", "native", "libwkhtmltox.so")
    };

                foreach (var p in candidates)
                {
                    if (System.IO.File.Exists(p))
                    {
                        NativeLibrary.Load(p);
                        _nativeReady = true;
                        return;
                    }
                }

                // If we got here, loader couldn’t find it
                throw new FileNotFoundException(
                    "wkhtmltox native library not found. Ensure libwkhtmltox(.dll|.so) is copied by the .csproj items.");
            }

            static bool TryLoadByName()
            {
                try
                {
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) NativeLibrary.Load("libwkhtmltox.dll");
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) NativeLibrary.Load("libwkhtmltox.so");
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) NativeLibrary.Load("libwkhtmltox.dylib");
                    else return false;

                    return true;
                }
                catch { return false; }
            }
        }


        public async Task<bool> cardPin(string payload)
        {
            _logger.Information(CommonConstants.CardPin_Method_Request_Came, payload);
            CardPin cardPin = JsonConvert.DeserializeObject<CardPin>(payload);
            if (cardPin != null)
            {
                var customerWallet = await _transactionContext.customerWallets.Where(a => a.AccountId == cardPin.data.cardId).FirstOrDefaultAsync();
                if (customerWallet != null)
                {
                    await SendCardPinNotification(customerWallet.CustomerId, cardPin.data.cardPin, "One Time Pin", "Cards");
                }
                return true;
            }
            _logger.Information(CommonConstants.CardPin_Method_Executed_Successfully, payload);
            return false;
        }
        private static (string?, string?) EmailTemplate()
        {
            string query = "select Subject,Templatecontent from common.Template where code='OPT_CODE'";

            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
            SqlCommand sqlCommand = new(query, sqlConnection);
            sqlConnection.Open();
            sqlCommand.CommandType = CommandType.Text;
            SqlDataReader dr = sqlCommand.ExecuteReader();
            string? template = null;
            string? mailSubject = null;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    template = dr["Templatecontent"].ToString();
                    mailSubject = dr["Subject"].ToString();
                }
            }
            sqlConnection.Close();
            return (template, mailSubject);
        }
        public async Task<bool> SendOtp(string payload)
        {
            _logger.Information(CommonConstants.SendOtp_Method_Request_Came, payload);
            SendOtp? sendOtp = JsonConvert.DeserializeObject<SendOtp>(payload);
            if (sendOtp != null && !string.IsNullOrWhiteSpace(sendOtp.OPT_CODE))
            {
                var customerWallet = await _transactionContext.customerWallets.Where(a => a.AccountId == sendOtp.CardId).FirstOrDefaultAsync();
                if (customerWallet != null)
                {
                    var CustomerData = await _transactionContext.customerEntities.Where(a => a.Id == customerWallet.CustomerId).FirstOrDefaultAsync();
                    if (CustomerData != null)
                    {
                        string CardNumber = customerWallet.AccNoOrCryptoAddress.Length == 16 ? customerWallet.AccNoOrCryptoAddress.Substring(12, 4) : customerWallet.AccNoOrCryptoAddress.Substring(15, 4);
                        await SendOtpNotification(CustomerData, sendOtp.OPT_CODE, "One Time Password", "Cards");
                        Nofitications.SendNofitications(customerWallet.CustomerId, "One Time Password", "Your one-time password (OTP) is " + sendOtp.OPT_CODE + ". Please use this code to complete your transaction. Do not share this code with anyone.", TransactionConstants.Cards, "");
                        var (emailtemplate, mailSubject) = EmailTemplate();
                        string cardtemplate = null;
                        cardtemplate = emailtemplate.Replace("{{CARDHOLDER_NAME}}", CustomerData.UserName).Replace("{{OTP_CODE}}", sendOtp.OPT_CODE).Replace("{{CARD_LAST4}}", CardNumber);

                        Email emailClass = new Email();
                        emailClass.IsHtml = true;
                        emailClass.ToAddress = CustomerData.Email;
                        emailClass.Subject = mailSubject;
                        emailClass.Body = cardtemplate;
                        emailClient.SendMailgun(emailClass, "", CustomerData.Email, null);
                        return true;
                    }

                }
                else
                {
                    throw new DomainException(TransactionConstants.Customer_wallet_not_found);
                }
            }
            _logger.Information(CommonConstants.SendOtp_Method_Executed_Successfully);
            return false;
        }

        public async Task<string> transactionStatus()
        {
            HyperPayTxModel hyperPayTxs = await _providerService.CardsTransactions();

            var txList = hyperPayTxs.data.records.Where(c => c.status == 1).ToList();

            if (txList.Count > 0)
            {
                var querycardHyperTransactionsData = (from transactions in _transactionContext.transactionEntities.AsQueryable()
                                                      join customerWallet in _transactionContext.customerWallets.AsQueryable()
                                                      on transactions.CustomerId equals customerWallet.CustomerId
                                                      join customerWalletMaster in _transactionContext.customerWalletMasters.AsQueryable()
                                                      on customerWallet.WalletId equals customerWalletMaster.Id
                                                      select new { transactions, customerWallet, customerWalletMaster }).AsQueryable();

                var cardHyperTransactionsData = await querycardHyperTransactionsData.ToListAsync();
                var transactionData = cardHyperTransactionsData.Select(a => a.transactions).Distinct().ToList();
                var customerWalletData = cardHyperTransactionsData.Select(a => a.customerWallet).Distinct().ToList();
                var customerWalletMasterData = cardHyperTransactionsData.Select(a => a.customerWalletMaster).Distinct().ToList();

                CurrencyConversion currencyConversionInstance = new CurrencyConversion();

                var oneCoinValueinEur = currencyConversionInstance.CurrencyConverters(TransactionConstants.EUR, CommonConnection.BaseCurrency, 1, _cache);
                var oneCoinValueinUsd = currencyConversionInstance.CurrencyConverters(TransactionConstants.USD, CommonConnection.BaseCurrency, 1, _cache);

                foreach (var hyperparTransactions in txList)
                {
                    if (hyperparTransactions.type == 2)
                    {
                        var hyperTransactionsData = transactionData.FirstOrDefault(a => a.TxTradeNo == hyperparTransactions.mc_trade_no && a.State != "Approved" && string.Equals(a.TxWallet, hyperparTransactions.tx_currency, StringComparison.OrdinalIgnoreCase));
                        if (hyperTransactionsData != null)
                        {
                            var customerWalletNew = customerWalletData.FirstOrDefault(a => a.AccountId == hyperparTransactions.card_id && a.CustomerId == hyperTransactionsData.CustomerId);
                            var customerWalletMasterNew = customerWalletMasterData.FirstOrDefault(a => a.Id == customerWalletNew?.WalletId && a.CustomerId == hyperTransactionsData.CustomerId);
                            if (customerWalletMasterNew != null)
                            {
                                customerWalletMasterNew.Available += Convert.ToDecimal(hyperparTransactions.credit);
                                _transactionContext.customerWalletMasters.Update(customerWalletMasterNew);
                            }
                            if (customerWalletNew != null)
                            {
                                customerWalletNew.Amount += Convert.ToDecimal(hyperparTransactions.credit);
                                _transactionContext.customerWallets.Update(customerWalletNew);
                            }
                            hyperTransactionsData.State = TransactionConstants.Approved;
                            hyperTransactionsData.Remarks = TransactionConstants.RechargeCompleted;
                            _transactionContext.transactionEntities.Update(hyperTransactionsData);

                            await _transactionContext.SaveChangesAsync();

                            await TransactionNotification(hyperTransactionsData, hyperTransactionsData.Amount ?? 0, TransactionConstants.AccountDeposit, TransactionConstants.Cards);

                        }
                        else if (string.IsNullOrEmpty(hyperparTransactions.mc_trade_no))
                        {
                            var customerWalletNew1 = customerWalletData.FirstOrDefault(a => a.AccountId == hyperparTransactions.card_id);
                            if (customerWalletNew1 != null)
                            {
                                var existingTransaction = transactionData.FirstOrDefault(a => a.CustomerId == customerWalletNew1.CustomerId && a.CustomerWalletId == customerWalletNew1.Id && a.TxWallet.ToLower() == hyperparTransactions.tx_currency.ToLower() && a?.TxTradeNo?.ToUpper() == TransactionConstants.FIRSTDEPOSIT);
                                if (existingTransaction == null)
                                {
                                    customerWalletNew1.Amount += Convert.ToDecimal(hyperparTransactions.credit);
                                    _transactionContext.customerWallets.Update(customerWalletNew1);
                                    var customerWalletMasterNew1 = customerWalletMasterData.FirstOrDefault(a => a.Id == customerWalletNew1.WalletId && a.CustomerId == customerWalletNew1.CustomerId);
                                    if (customerWalletMasterNew1 != null)
                                    {
                                        customerWalletMasterNew1.Available += Convert.ToDecimal(hyperparTransactions.credit);
                                        _transactionContext.customerWalletMasters.Update(customerWalletMasterNew1);
                                    }
                                    TransactionEntity transactionEntity = new();
                                    FirstTimeRechangreandConsumeInsertion(hyperparTransactions, customerWalletNew1, transactionEntity, "D", oneCoinValueinEur, oneCoinValueinUsd);
                                    transactionEntity.State = TransactionConstants.Approved;
                                    transactionEntity.Remarks = TransactionConstants.FirstRechargeCompleted;
                                    transactionEntity.TxTradeNo = TransactionConstants.FIRSTDEPOSIT;
                                    _transactionContext.transactionEntities.Add(transactionEntity);

                                    await _transactionContext.SaveChangesAsync();

                                    await TransactionNotification(transactionEntity, transactionEntity.Amount ?? 0, TransactionConstants.AccountDeposit, TransactionConstants.Cards);

                                }
                            }
                        }
                    }
                    else if (hyperparTransactions.type == 1)
                    {
                        var customerWalletNew2 = customerWalletData.FirstOrDefault(a => a.AccountId == hyperparTransactions.card_id);
                        if (customerWalletNew2 != null)
                        {
                            var existingTransaction = transactionData.FirstOrDefault(a => a.CustomerId == customerWalletNew2.CustomerId && a.CustomerWalletId == customerWalletNew2.Id && a.TxWallet?.ToLower() == hyperparTransactions.tx_currency.ToLower() && a?.TxRef == hyperparTransactions.tx_id);
                            if (existingTransaction == null)
                            {
                                customerWalletNew2.Amount -= Convert.ToDecimal(hyperparTransactions.debit);
                                _transactionContext.customerWallets.Update(customerWalletNew2);
                                var customerWalletMasterNew2 = customerWalletMasterData.FirstOrDefault(a => a.Id == customerWalletNew2.WalletId && a.CustomerId == customerWalletNew2.CustomerId);
                                if (customerWalletMasterNew2 != null)
                                {
                                    customerWalletMasterNew2.Available -= Convert.ToDecimal(hyperparTransactions.debit);
                                    _transactionContext.customerWalletMasters.Update(customerWalletMasterNew2);
                                }
                                TransactionEntity transactionEntity = new();
                                FirstTimeRechangreandConsumeInsertion(hyperparTransactions, customerWalletNew2, transactionEntity, "C", oneCoinValueinEur, oneCoinValueinUsd);

                                transactionEntity.TxType = TransactionConstants.Withdraw;
                                transactionEntity.Action = TransactionConstants.Consume;
                                transactionEntity.State = TransactionConstants.Approved;
                                transactionEntity.Remarks = hyperparTransactions.description;
                                _transactionContext.transactionEntities.Add(transactionEntity);

                                await _transactionContext.SaveChangesAsync();

                                await TransactionNotification(transactionEntity, transactionEntity.Amount ?? 0, TransactionConstants.OnlinePayment, TransactionConstants.Cards);

                            }
                        }
                    }
                    else if (hyperparTransactions.type == 8)
                    {
                        var customerWalletNew3 = customerWalletData.FirstOrDefault(a => a.AccountId == hyperparTransactions.card_id);
                        if (customerWalletNew3 != null)
                        {
                            var existingTransaction = transactionData.FirstOrDefault(a => a.CustomerId == customerWalletNew3.CustomerId && a.CustomerWalletId == customerWalletNew3.Id && a.TxWallet?.ToLower() == hyperparTransactions.tx_currency.ToLower() && a?.TxRef == hyperparTransactions.tx_id);
                            if (existingTransaction == null)
                            {
                                hyperparTransactions.credit = (Convert.ToDecimal(hyperparTransactions.credit == null ? 0 : hyperparTransactions.credit) * -1).ToString();

                                customerWalletNew3.Amount += Convert.ToDecimal(hyperparTransactions.credit);
                                _transactionContext.customerWallets.Update(customerWalletNew3);
                                var customerWalletMasterNew3 = customerWalletMasterData.FirstOrDefault(a => a.Id == customerWalletNew3.WalletId && a.CustomerId == customerWalletNew3.CustomerId);
                                if (customerWalletMasterNew3 != null)
                                {
                                    customerWalletMasterNew3.Available += Convert.ToDecimal(hyperparTransactions.credit);
                                    _transactionContext.customerWalletMasters.Update(customerWalletMasterNew3);
                                }
                                TransactionEntity transactionEntity = new();
                                FirstTimeRechangreandConsumeInsertion(hyperparTransactions, customerWalletNew3, transactionEntity, "C", oneCoinValueinEur, oneCoinValueinUsd);

                                transactionEntity.Action = TransactionConstants.Refund;
                                transactionEntity.State = TransactionConstants.Approved;
                                transactionEntity.Remarks = transactionEntity.Action + " from : " + hyperparTransactions.description;
                                _transactionContext.transactionEntities.Add(transactionEntity);

                                await _transactionContext.SaveChangesAsync();

                                await TransactionNotification(transactionEntity, transactionEntity.Amount ?? 0, TransactionConstants.AccountDepositRefund, TransactionConstants.Cards);

                            }
                        }
                    }
                    else if (hyperparTransactions.type == 10)
                    {
                        var customerWalletNew3 = customerWalletData.FirstOrDefault(a => a.AccountId == hyperparTransactions.card_id);
                        if (customerWalletNew3 != null)
                        {
                            var existingTransaction = transactionData.FirstOrDefault(a => a?.TxRef == hyperparTransactions.tx_id);
                            if (existingTransaction == null)
                            {
                                customerWalletNew3.Amount -= Convert.ToDecimal(hyperparTransactions.debit);
                                _transactionContext.customerWallets.Update(customerWalletNew3);
                                var customerWalletMasterNew3 = customerWalletMasterData.FirstOrDefault(a => a.Id == customerWalletNew3.WalletId && a.CustomerId == customerWalletNew3.CustomerId);
                                if (customerWalletMasterNew3 != null)
                                {
                                    customerWalletMasterNew3.Available -= Convert.ToDecimal(hyperparTransactions.debit);
                                    _transactionContext.customerWalletMasters.Update(customerWalletMasterNew3);
                                }
                                TransactionEntity transactionEntity = new();
                                FirstTimeRechangreandConsumeInsertion(hyperparTransactions, customerWalletNew3, transactionEntity, "C", oneCoinValueinEur, oneCoinValueinUsd);

                                transactionEntity.Action = "Fee";
                                transactionEntity.TxActionFrom = "Fee";
                                transactionEntity.State = "Approved";
                                transactionEntity.AdminState = "Approved";
                                transactionEntity.IsCompleted = true;
                                transactionEntity.Remarks = "Fee for " + hyperparTransactions.description + " Transaction.";
                                _transactionContext.transactionEntities.Add(transactionEntity);

                                await _transactionContext.SaveChangesAsync();
                            }
                        }
                    }
                }

                return TransactionConstants.Completedwithrecords + txList.Count;

            }
            return TransactionConstants.NotExcuatedcozofrecords + txList.Count;
        }

        public async Task<List<CustomerWalletLu>> CustomerWalletLu(Guid customerid)
        {
            _logger.Verbose(WalletConstant.CustomerWalletLu_Execution_Started);
            _logger.Debug(WalletConstant.CustomerWalletLu_Execution_Started);

            var wallets = await _transactionContext.customerWallets
         .Where(x => x.CustomerId == customerid && x.Type == TransactionConstants.Payments)
         .ToListAsync();

            var distinctWallets = wallets
                .GroupBy(a => a.Currency)
                .Select(g => g.First())
                .Select(a => new CustomerWalletLu()
                {
                    Id = a.Id,
                    WalletCode = a.Currency,
                    WalletName = a.Currency,
                    CraetedDate = a.CreatedDate
                }).ToList();
            _logger.Information(WalletConstant.CustomerWalletLu_Execution_Comleted);
            return distinctWallets;
        }

        public async Task<bool> DfnsDeposit(DfnsDepositTransfer transactionData)
        {
            var payloadJson = JsonConvert.SerializeObject(transactionData);
            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_Method_Request_Came, payloadJson);

            var walletId = transactionData.data?.blockchainEvent?.walletId;
            if (string.IsNullOrWhiteSpace(walletId))
            {
                return false;
            }

            var customer = await _transactionContext.customerEntities.FirstOrDefaultAsync(c => c.VaultAccountId != null && c.VaultAccountId.Contains(walletId));
            if (customer == null)
            {
                return false;
            }

            var existingTransaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(t => t.TxRef == transactionData.data.blockchainEvent.txHash && t.CustomerId == customer.Id);
            if (existingTransaction != null)
            {
                return false;
            }
            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_TransactionHash, existingTransaction);
            var assetDecimals = transactionData.data?.blockchainEvent.metadata.asset.decimals ?? 0.0;
            decimal amount = transactionData.data.blockchainEvent.value / (decimal)Math.Pow(10, assetDecimals);

            var symbol = transactionData.data.blockchainEvent.metadata.asset.symbol.ToLower();
            var toAddress = transactionData.data.blockchainEvent.to;
            var network = transactionData.data.blockchainEvent.network;

            var customerWallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(c => c.CustomerId == customer.Id && c.CoinNetworkId == network && c.Currency != null && c.Currency.ToLower() == symbol && c.AccNoOrCryptoAddress == toAddress);

            if (customerWallet == null)
            {
                throw new DomainException(TransactionConstants.Customer_wallet_not_found);
            }

            var customerWalletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(c => c.Id == customerWallet.WalletId);
            decimal? cuustomerWalletMasterBeforeBalance = customerWalletMaster.Available;

            //var productsEntity = await _transactionContext.productsEntities.FirstOrDefaultAsync(p => p.CoinNetworkId == network && p.Code.ToLower() == symbol && p.Type.ToLower() == "depositcrypto");

            //ProductsEntity? productsEntity = await _transactionContext.productsEntities.Where(p => p.Id == customerWallet.ProductId).FirstOrDefaultAsync();

            ProductsEntity? productsEntity = await _transactionContext.productsEntities.Where(p => p.Id == customerWallet.ProductId).FirstOrDefaultAsync();


            var trxId = GenerateTransactionCode("D");
            var transactionId = Guid.NewGuid();

            var minimumFees = JsonConvert.DeserializeObject<List<MinimumTransactionFee>>(CommonConnection.TransactionMinimumFee);
            var depositMinFee = minimumFees?.FirstOrDefault(f => f.TransactionType == "DepositCryptoMinFee");

            bool isAboveMin = depositMinFee != null && amount >= Convert.ToDecimal(depositMinFee.Value);

            decimal? commissionAmount = 0.0M;
            decimal? walletBalanceBefore = customerWallet.Amount;
            CommissionValues commissionData = new();
            int? transactionStatus = isAboveMin ? 1 : 3;
            decimal? rateInBases = _providerService.CryptoToFiatConverter(customerWallet.Currency, CommonConnection.BaseCurrency, 1);

            if (isAboveMin)
            {
                commissionData = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType ?? string.Empty, customer.ReferralValue ?? string.Empty, customer.Id, productsEntity.Id, customer.ReferralPercentage, amount, customer.AccountType ?? string.Empty, customer.AffiliateReferralCode ?? string.Empty, customer.ReferralCode ?? string.Empty, TransactionConstants.DEPOSITCRYPTO, 0, null, null, false, rateInBases);

                commissionAmount = commissionData.TotalComission ?? 0;
                DepositCryptoAmountUpdate(amount, customerWalletMaster, customerWallet, commissionAmount);
            }

            TransactionViewModel transactionViewModel;
            decimal rateInBase, price;
            string txSource, txSubType, txType;
            decimal? depositCommission;

            DepositCrytoComissionCalcuation(productsEntity, customerWallet, out transactionViewModel, out rateInBase, out price, out txSource, out txSubType, out txType, out depositCommission);
            FillTransactionViewModel(transactionData.data.blockchainEvent.from, amount, customerWalletMaster, customerWallet, transactionViewModel);

            var transactionEntity = FillTransactionInsertion(transactionViewModel, customerWalletMaster, customerWallet, new TransactionEntity
            {
                Id = transactionId,
                TxActionFrom = "Deposit",
                Remarks = "Deposit Completed",
                AdminState = "Approved",
                Action = "DEPOSIT CRYPTO",
                SourceWallet = "Crypto Wallet",
                IsCompleted = true,
                TypeId = null,
                Status = transactionStatus,
                CreatedBy = customer.UserName,
                Fee = 0.0M,
                TotalComission = commissionAmount,
                ProductType = productsEntity.Type,
                ProductId = productsEntity.Id,
                MerchantId = null,
                AffilateCustomerId = customer.ReferralCustomerId,
                CustomerWalletMasterId = customerWalletMaster.Id,
                ReferenceLevels = commissionData.RefLevels,
                TotalReferelAmount = commissionData.TotalreferelAmount,
                ReferenceType = commissionData.RefType
            },
            new TransactionsData
            {
                TxId = trxId,
                RateInBase = rateInBase,
                Price = price,
                TxSource = txSource,
                TxSubType = txSubType,
                TxType = txType,
                comissions = commissionAmount,
                convertedusdamount = amount,
                status = "Approved",
                txRefId = transactionData.data.blockchainEvent.txHash
            },
            commissionData,
            walletBalanceBefore, cuustomerWalletMasterBeforeBalance);

            _transactionContext.transactionEntities.Add(transactionEntity);
            var sweepConfig = JsonConvert.DeserializeObject<AutoSweep>(CommonConnection.AutoSweep);
            WithdrawalGas withdrawalGas = new WithdrawalGas
            {
                ValutId = walletId,
                WalletAddress = toAddress,
                NetWork = transactionViewModel.Network,
                TransactionId = transactionEntity.Id
            };
            ActivityInsertion(JsonConvert.SerializeObject(transactionData), customer, transactionEntity, transactionViewModel, sweepConfig, withdrawalGas, "");

            if (isAboveMin && sweepConfig?.IsDepositSweep == true)
            {
                var sweepConfigList = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                var sweepAddress = sweepConfigList?.FirstOrDefault(a =>
                    a.AddressType == "CardCollectionVault" &&
                    a.Coin.Equals(transactionEntity.TxWallet, StringComparison.OrdinalIgnoreCase) &&
                    a.NetWork == transactionEntity.Network);

                if (sweepAddress != null)
                {
                    InsertCryptoSweep(walletId, amount, toAddress, customerWallet, transactionId, transactionEntity, sweepAddress);
                }
            }

            await _transactionContext.SaveChangesAsync();

            await ServicebusCalling(customer, productsEntity, isAboveMin, txType, transactionEntity, sweepConfig, withdrawalGas);

            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_Method_Executed_Successfully);
            return true;
        }

        private async Task ServicebusCalling(CustomerEntity? customer, ProductsEntity? productsEntity, bool isAboveMin, string txType, TransactionEntity transactionEntity, AutoSweep? sweepConfig, WithdrawalGas withdrawalGas)
        {
            if (isAboveMin && sweepConfig?.IsDepositSweep == true)
            {
                var sender = new SBPublisher(_configuration, _logger, _configuration.GetValue<string>("fillgasfee:ServiceBusPublisher"), _configuration.GetValue<string>("fillgasfee:ServiceBusTopic"));

                await sender.SendMessage(withdrawalGas);
            }

            if (isAboveMin)
            {
                Nofitications.SendNofitications(customer.Id, TransactionConstants.DepositCrypto,
                    $"Your {txType} of {SetCrypto(transactionEntity.Volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transactionEntity.TxWallet} {TransactionConstants.hasbeensuccessfullyprocessed}",
                    TransactionConstants.Exchange, "");

                await TransactionNotification(transactionEntity, transactionEntity.Amount ?? 0, TransactionConstants.DepositCrypto, productsEntity.AppName);
            }
        }

        private void InsertCryptoSweep(string? walletId, decimal amount, string toAddress, CustomerWallet? customerWallet, Guid transactionId, TransactionEntity transactionEntity, AdminSweepAddress? sweepAddress)
        {
            var cryptoSweep = new CryptoSweepingEntity
            {
                Id = Guid.NewGuid(),
                CustomerId = transactionEntity.CustomerId,
                TransactionId = transactionId,
                Amount = amount,
                SourceVaultAccountId = walletId,
                SourceAddress = toAddress,
                DestinationAddress = sweepAddress.Address,
                WalletCode = transactionEntity.TxWallet,
                Network = transactionEntity.Network,
                CoinNetworkId = customerWallet.DfnsCoinNetwork,
                State = "Submitted",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = transactionEntity.CreatedBy,
                Remarks = $"Sweeping from {walletId} to {sweepAddress.Address}",
                ContractAddress = customerWallet.ContractAddress,
                IsGasFilled = false
            };

            _transactionContext.cryptoSweepingEntities.Add(cryptoSweep);
            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_CryptoSweepData, cryptoSweep);
        }

        private void ActivityInsertion(string payload, CustomerEntity customer, TransactionEntity transaction, TransactionViewModel transactionViewModel, AutoSweep? sweepConfig, WithdrawalGas withdrawalGas, string KYTProvider)
        {

            var activities = new List<ActivityEntitiy>
            {
                new ActivityEntitiy
                {
                    Id = Guid.NewGuid(),
                    TypeId = transaction.Id,
                    Feature = "DepositCrypto",
                    Payload = payload,
                    Action = "Transaction insert",
                    RetryCount = 0,
                    Status = "Completed",
                    CreatedAt = DateTime.UtcNow,
                    Recorder = 1,
                    RouteMethod = " ",
                    CustomerId = customer.Id
                }
            };
            if (KYTProvider != null && KYTProvider?.ToLower() == "sumsub" || KYTProvider?.ToLower() == "aml")
            {
                activities.Add(new ActivityEntitiy
                {
                    Id = Guid.NewGuid(),
                    TypeId = transaction.Id,
                    Feature = "DepositCrypto",
                    Payload = JsonConvert.SerializeObject(withdrawalGas),
                    Action = "AML Approval",
                    RetryCount = 0,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    Recorder = 2,
                    RouteMethod = " ",
                    CustomerId = customer.Id
                });
            }
            if (sweepConfig?.IsDepositSweep == true)
            {
                activities.Add(new ActivityEntitiy
                {
                    Id = Guid.NewGuid(),
                    TypeId = transaction.Id,
                    Feature = "DepositCrypto",
                    Payload = JsonConvert.SerializeObject(withdrawalGas),
                    Action = "Fill gas",
                    RetryCount = 0,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    Recorder = 3,
                    RouteMethod = "activity/fillgas",
                    CustomerId = customer.Id
                });

                activities.Add(new ActivityEntitiy
                {
                    Id = Guid.NewGuid(),
                    TypeId = transaction.Id,
                    Feature = "DepositCrypto",
                    Payload = JsonConvert.SerializeObject(transaction.Id),
                    Action = "Sweep",
                    RetryCount = 0,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    Recorder = 4,
                    RouteMethod = " ",
                    CustomerId = customer.Id
                });
            }

            _transactionContext.ActivityEntities.AddRange(activities);
        }

        public async Task DfnsWithdrawTransactionHashUpdate(DfnsWithdrawTransfer transactiondata, bool ischangemessage = false)
        {
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Request_Came, transactiondata);
            if (!string.IsNullOrEmpty(transactiondata.data.transferRequest.txHash))
            {
                var transactionHash = await _transactionContext.transactionEntities.Where(a => a.TxRef == transactiondata.data.transferRequest.id).FirstOrDefaultAsync();
                if (transactionHash != null)
                {
                    var transactionData = await _transactionContext.transactionEntities.Where(a => a.TxRef == transactiondata.data.transferRequest.txHash && a.TxType.ToLower() == "withdraw").FirstOrDefaultAsync();
                    if (transactionData == null)
                    {
                        if (transactionHash.Comission >= 0 && transactionHash.TxType.ToLower() == "withdraw".ToLower() && transactionHash.TxSubType.ToLower() == "crypto" && (transactionHash.TxSource.ToLower() == "exchange" || transactionHash.TxSource.ToLower() == "wallets"))
                        {
                            transactionHash.Remarks = ischangemessage ? "Manually Approved" : CommonConnection.Provider + " Approved";
                            transactionHash.TxRef = transactiondata.data.transferRequest.txHash;
                            transactionHash.IsCompleted = true;
                            transactionHash.State = "Approved";
                            transactionHash.AdminState = "Approved";
                            transactionHash.TransactionStatus = "Completed";
                            await ReferralCalculation(transactionHash);

                            _transactionContext.transactionEntities.Update(transactionHash);
                            await TransactionNotification(transactionHash, transactionHash.Volume.Value, "Withdraw Crypto", "Wallets");
                            await _transactionContext.SaveChangesAsync();
                            await customerLevelBonusServiceBus(transactionHash);

                            List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                            var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "CardCollectionVault" && a.NetWork == transactionHash.Network && a.Coin.ToUpper() == transactionHash.TxWallet.ToUpper());
                            WithdrawalGas withdrawalGas = new WithdrawalGas();
                            withdrawalGas.ValutId = collectionVault.VaultId;
                            withdrawalGas.WalletAddress = collectionVault.Address;
                            withdrawalGas.NetWork = collectionVault.NetWork;
                            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
                            await sender.SendMessage(withdrawalGas);
                        }
                        else if (transactionHash.Action == "Apply Card" && (transactionHash.TxActionFrom == "Apply Card" || transactionHash.TxActionFrom == "CardPurchase") && transactionHash.TxSource.ToLower() == "cards" && transactionHash.TxType.ToLower() == "withdraw" && transactionHash.TxSubType.ToLower() == "crypto")
                        {
                            CallBackTransferModel callBackTransferModel = new();
                            callBackTransferModel.externalTxId = transactionHash.Id + "__" + Guid.NewGuid();
                            callBackTransferModel.TransactionHas = transactiondata.data.transferRequest.txHash;
                            callBackTransferModel.status = "COMPLETED";
                            callBackTransferModel.subStatus = "CONFIRMED";
                            callBackTransferModel.operation = "TRANSFER";
                            callBackTransferModel.networkFee = 0.0M;
                            await _walletApplicationService.CustomerApplyCard(callBackTransferModel);

                        }
                        else if (transactionHash.Action == "Top up Card" && transactionHash.TxActionFrom == "TopUp" && transactionHash.TxSource.ToLower() == "cards" && transactionHash.TxType.ToLower() == "withdraw" && transactionHash.TxSubType.ToLower() == "crypto")
                        {
                            CallBackTransferModel callBackTransferModel = new();
                            callBackTransferModel.externalTxId = transactionHash.Id + "__" + Guid.NewGuid();
                            callBackTransferModel.TransactionHas = transactiondata.data.transferRequest.txHash;
                            callBackTransferModel.status = "COMPLETED";
                            callBackTransferModel.subStatus = "CONFIRMED";
                            callBackTransferModel.operation = "TRANSFER";
                            callBackTransferModel.networkFee = 0.0M;
                            await CryptoWithdrawTransactionHashUpdate(callBackTransferModel);
                        }

                    }
                }

                var cryptoSweeping = await _transactionContext.cryptoSweepingEntities.Where(a => a.TransactionHash == transactiondata.data.transferRequest.id).FirstOrDefaultAsync();
                if (cryptoSweeping != null)
                {
                    cryptoSweeping.State = "Approved";
                    cryptoSweeping.TransactionHash = transactiondata.data.transferRequest.txHash;
                    _transactionContext.cryptoSweepingEntities.Update(cryptoSweeping);
                    var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == cryptoSweeping.TransactionId && a.Action == "Sweep").FirstOrDefaultAsync();
                    if (activity != null)
                    {
                        activity.Status = "Completed";
                        _transactionContext.ActivityEntities.Update(activity);

                    }
                    await _transactionContext.SaveChangesAsync();
                }
                var depositTransaction = await _transactionContext.transactionEntities.Where(a => a.TransactionReferenceId == transactiondata.data.transferRequest.id).FirstOrDefaultAsync();
                if (depositTransaction != null)
                {
                    var cryptoSweep = await _transactionContext.cryptoSweepingEntities.Where(a => a.TransactionId == depositTransaction.Id).FirstOrDefaultAsync();
                    if (cryptoSweep != null)
                    {
                        cryptoSweep.State = "Approved";
                        cryptoSweep.TransactionHash = transactiondata.data.transferRequest.txHash;
                        _transactionContext.cryptoSweepingEntities.Update(cryptoSweep);
                        var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == cryptoSweeping.TransactionId && a.Action == "Sweep").FirstOrDefaultAsync();
                        if (activity != null)
                        {
                            activity.Status = "Completed";
                            _transactionContext.ActivityEntities.Update(activity);

                        }
                    }
                    await _transactionContext.SaveChangesAsync();
                }
                var txHash = await _transactionContext.fundsReversalEntities.FirstOrDefaultAsync(a => a.Hash == transactiondata.data.transferRequest.txHash);
                if (txHash == null)
                {
                    if (transactiondata.data.transferRequest.id != null)
                    {
                        var fundsReversal = await _transactionContext.fundsReversalEntities.FirstOrDefaultAsync(a => a.Hash == transactiondata.data.transferRequest.id);
                        if (fundsReversal != null)
                        {
                            fundsReversal.Hash = transactiondata.data.transferRequest.txHash;
                            fundsReversal.ModifiedDate = DateTime.UtcNow;
                            _transactionContext.fundsReversalEntities.Update(fundsReversal);

                            var transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == fundsReversal.TransactionId);
                            if (transaction != null)
                            {
                                transaction.IsFundsReversal = true;
                                _transactionContext.transactionEntities.Update(transaction);
                            }
                            await _transactionContext.SaveChangesAsync();
                            _logger.Information(Wallet.Infra.WalletLoggers.RevertBackFunds_Method_Executed_Successfully, transactiondata);
                        }
                    }
                }


            }
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Executed_Successfully);
        }

        public async Task DfnsWithdrawTransactionReject(DfnsWithdrawTransfer transactiondata)
        {
            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Request_Came, transactiondata);


            var transactionData = await _transactionContext.transactionEntities.Where(a => a.TxRef == transactiondata.data.transferRequest.id).FirstOrDefaultAsync();
            if (transactionData != null)
            {
                List<AdminSweepAddress>? adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);

                if (transactionData.Comission >= 0 && transactionData.TxType.ToLower() == "withdraw".ToLower() && (transactionData.TxSource.ToLower() == "exchange" || transactionData.TxSource.ToLower() == "wallets"))
                {
                    transactionData.TxRef = transactiondata.data.transferRequest.txHash;
                    transactionData.Remarks = transactiondata.data.transferRequest.reason;
                    transactionData.State = "Rejected";
                    transactionData.AdminState = "Rejected";
                    transactionData.TransactionStatus = "Failed";

                    _transactionContext.transactionEntities.Update(transactionData);

                    CustomerWallet? customerWallet = await _transactionContext.customerWallets.Where(a => a.CustomerId == transactionData.CustomerId && a.Id == transactionData.CustomerWalletId).FirstOrDefaultAsync();
                    if (customerWallet == null)
                    {
                        throw new DomainException(TransactionConstants.Customer_wallet_not_found);
                    }
                    CustomerWalletMaster? customerWalletMaster = await _transactionContext.customerWalletMasters.Where(a => a.Id == customerWallet.WalletId).FirstOrDefaultAsync();
                    WithdrawaCryptoAmountUpdate(transactionData.Volume ?? 0.0m, customerWalletMaster, customerWallet);

                    await TransactionNotification(transactionData, transactionData.Volume ?? 0, "Withdraw Crypto", "Wallets");
                    await _transactionContext.SaveChangesAsync();
                }
                else if (transactionData.Action == "Apply Card" && transactionData.TxActionFrom == "Apply Card" && transactionData.TxSource.ToLower() == "cards" && transactionData.TxType.ToLower() == "withdraw" && transactionData.TxSubType.ToLower() == "crypto")
                {

                    transactionData.Remarks = transactiondata.data.transferRequest.reason;
                    transactionData.State = "Rejected";
                    transactionData.AdminState = "Rejected";
                    transactionData.TransactionStatus = "Failed";
                    _transactionContext.transactionEntities.Update(transactionData);

                    var customerWallet = await _transactionContext.customerWallets
                        .FirstOrDefaultAsync(a => a.CustomerId == transactionData.CustomerId && a.Id == transactionData.CustomerWalletId);

                    var customerWalletMaster = await _transactionContext.customerWalletMasters
                        .FirstOrDefaultAsync(a => a.Id == customerWallet.WalletId);

                    if (transactionData.Volume.HasValue)
                    {
                        WithdrawaCryptoAmountUpdate(transactionData.Volume.Value, customerWalletMaster, customerWallet);
                    }

                    await TransactionNotification(transactionData, transactionData.Volume.Value, "Apply Card Rejected", "Wallets");
                    await _transactionContext.SaveChangesAsync();



                }
                else if (transactionData.Action == "Top up Card" && transactionData.TxActionFrom == "TopUp" && transactionData.TxSource.ToLower() == "cards" && transactionData.TxType.ToLower() == "withdraw" && transactionData.TxSubType.ToLower() == "crypto")
                {

                    transactionData.Remarks = transactiondata.data.transferRequest.reason;
                    transactionData.State = "Rejected";
                    transactionData.AdminState = "Rejected";
                    transactionData.TransactionStatus = "Failed";
                    _transactionContext.transactionEntities.Update(transactionData);

                    var customerWallet = await _transactionContext.customerWallets
                        .FirstOrDefaultAsync(a => a.CustomerId == transactionData.CustomerId && a.Id == transactionData.CustomerWalletId);

                    var customerWalletMaster = await _transactionContext.customerWalletMasters
                        .FirstOrDefaultAsync(a => a.Id == customerWallet.WalletId);

                    if (transactionData.Volume.HasValue)
                    {
                        WithdrawaCryptoAmountUpdate(transactionData.Volume.Value, customerWalletMaster, customerWallet);
                    }

                    await TransactionNotification(transactionData, transactionData.Volume.Value, "Top Up Rejected", "Wallets");
                    await _transactionContext.SaveChangesAsync();

                }
            }

            var cryptoSweeping = await _transactionContext.cryptoSweepingEntities.Where(a => a.TransactionHash == transactiondata.data.transferRequest.id).FirstOrDefaultAsync();
            if (cryptoSweeping != null)
            {
                cryptoSweeping.State = "Rejected";
                _transactionContext.cryptoSweepingEntities.Update(cryptoSweeping);
                await _transactionContext.SaveChangesAsync();
                var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == cryptoSweeping.TransactionId && a.Action == "Sweep").FirstOrDefaultAsync();
                if (activity != null)
                {
                    activity.Status = "Failed";
                    activity.RetryCount = activity.RetryCount + 1;
                    _transactionContext.ActivityEntities.Update(activity);

                }

            }

            _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Executed_Successfully);
        }
        private void WithdrawaCryptoAmountUpdate(decimal Amount, CustomerWalletMaster customerWalletMaster, CustomerWallet customerWallet)
        {
            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available += Amount;
                _transactionContext.customerWalletMasters.Update(customerWalletMaster);
            }
            //if (customerWallet != null)
            //{
            //    customerWallet.Amount += Amount;
            //    _transactionContext.customerWallets.Update(customerWallet);
            //}
        }
        public async Task EasylinkTransfer(EasyLinkResponse easyLinkResponse)
        {
            _logger.Verbose(TransactionConstants.EasylinkTransferCalledInService);
            _logger.Debug(TransactionConstants.EasylinkTransferExecutionStartedInService);
            if (easyLinkResponse.state != null && easyLinkResponse.reference_id != null)
            {
                var transaction = await _transactionContext.transactionEntities.Where(a => a.SellOrderId == easyLinkResponse.reference_id).FirstOrDefaultAsync();
                if (transaction != null)
                {
                    if (easyLinkResponse.state == "7")
                    {
                        transaction.State = "Approved";
                        transaction.OurCost = Convert.ToDecimal(easyLinkResponse.fee);
                        _transactionContext.transactionEntities.Update(transaction);

                        await TransactionNotification(transaction, transaction.Volume.Value, "Payout Fiat", "Payments");
                        EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, TransactionConstants.payout, "PayoutFiat", transaction.State, _configuration, _logger);
                    }
                    if (easyLinkResponse.state == "9")
                    {
                        transaction.State = "Rejected";
                        transaction.Remarks = FiatRepublicRemaks.NormalizeEasyLinkReason(easyLinkResponse.reason);
                        _transactionContext.transactionEntities.Update(transaction);

                        CustomerWallet? customerWallet = await _transactionContext.customerWallets.Where(a => a.CustomerId == transaction.CustomerId && a.Id == transaction.CustomerWalletId).FirstOrDefaultAsync();
                        if (customerWallet == null)
                        {
                            throw new DomainException(TransactionConstants.Customer_wallet_not_found);
                        }
                        CustomerWalletMaster? customerWalletMaster = await _transactionContext.customerWalletMasters.Where(a => a.Id == customerWallet.WalletId).FirstOrDefaultAsync();
                        WithdrawaCryptoFiatAmountUpdate(transaction, customerWalletMaster, customerWallet);
                        await TransactionNotification(transaction, transaction.Volume.Value, "Payout Fiat", "Payments");
                        EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, TransactionConstants.payout, "PayoutFiat", transaction.State, _configuration, _logger);
                    }

                    await _transactionContext.SaveChangesAsync();

                    var cryptoRatesinusd = _exchangeRates.GeCryproRates(new List<string> { transaction.TxWallet }, CommonConnection.BaseCurrency).GetAwaiter().GetResult();
                    cryptoRatesinusd.TryGetValue(transaction.TxWallet, out var usdrate);


                    await customerLevelBonusServiceBus(transaction);
                }
            }
            _logger.Information(TransactionConstants.EasylinkTransferExecutedSuccessfully);
        }




        private void WithdrawaCryptoFiatAmountUpdate(TransactionEntity transaction, CustomerWalletMaster customerWalletMaster, CustomerWallet customerWallet)
        {
            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available += transaction.Volume;
                _transactionContext.customerWalletMasters.Update(customerWalletMaster);
            }
            if (customerWallet != null)
            {
                customerWallet.Amount += transaction.Volume;
                _transactionContext.customerWallets.Update(customerWallet);
            }
        }

        public async Task<bool> ExternalWallet(ExternalWalletModel externalWalletModel)
        {
            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_Method_Request_Came);
            var payeeDetails = await _transactionContext.payeeAccountsDetailsEntities.Where(a => a.ProviderRefId == externalWalletModel.data.walletId).FirstOrDefaultAsync();
            if (payeeDetails != null && payeeDetails.ProviderStatus != "Approved")
            {
                payeeDetails.ProviderStatus = "Approved";
                _transactionContext.payeeAccountsDetailsEntities.Update(payeeDetails);
                await _transactionContext.SaveChangesAsync();
                return true;
            }
            _logger.Information(CommonConstants.Fireblockspayload_CryptoDeposit_Method_Executed_Successfully);
            return false;
        }

        #endregion Used

        #region Private Methods

        private void FirstTimeRechangreandConsumeInsertion(Yellowblock.OtherParties.ViewModels.Record hyperTransactionsData, CustomerWallet customerWallet, TransactionEntity transactionEntity, string txFormat, decimal? oneCoinValueinEur, decimal? oneCoinValueinUsd)
        {
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = customerWallet.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = GenerateTransactionCode(txFormat);
            transactionEntity.TxSource = TransactionConstants.Cards;
            transactionEntity.TxSubType = TransactionConstants.Fiat;
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.TxRef = hyperTransactionsData.tx_id;
            transactionEntity.AccNoOrCryptoAddress = customerWallet.AccNoOrCryptoAddress;
            transactionEntity.Network = customerWallet.Network;
            decimal? rateInBase = customerWallet.Currency == CommonConnection.BaseCurrency ? oneCoinValueinEur : oneCoinValueinUsd;
            transactionEntity.RateinBase = rateInBase;
            transactionEntity.Price = 1;

            if (hyperTransactionsData.type == 1)
            {
                transactionEntity.TxType = "Withdraw";
                transactionEntity.Volume = Convert.ToDecimal(hyperTransactionsData.debit);
                transactionEntity.Before = customerWallet.Amount;
                transactionEntity.Amount = Convert.ToDecimal(hyperTransactionsData.debit);
                transactionEntity.After = customerWallet.Amount - transactionEntity.Amount;
            }
            else if (hyperTransactionsData.type == 10)
            {
                transactionEntity.TxType = "Withdraw";
                transactionEntity.Volume = Convert.ToDecimal(hyperTransactionsData.debit);
                transactionEntity.Before = customerWallet.Amount;
                transactionEntity.Amount = Convert.ToDecimal(hyperTransactionsData.debit);
                transactionEntity.After = customerWallet.Amount - transactionEntity.Amount;
            }
            else
            {
                transactionEntity.TxType = "Deposit";
                transactionEntity.Volume = Convert.ToDecimal(hyperTransactionsData.credit);
                transactionEntity.Before = customerWallet.Amount;
                transactionEntity.Amount = Convert.ToDecimal(hyperTransactionsData.credit);
                transactionEntity.After = customerWallet.Amount + transactionEntity.Amount;
            }

            transactionEntity.Comission = 0.0M;
            transactionEntity.Fee = 0.0M;
            transactionEntity.Profit = 0.0M;
            transactionEntity.CreatedBy = TransactionConstants.System;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.Action = TransactionConstants.TopupCard;
            transactionEntity.TxTradeNo = hyperTransactionsData.mc_trade_no;
        }

        private async Task SendCardPinNotification(Guid CustomerId, string Otp, string Title, string appName)
        {
            MobileNotification notification = new MobileNotification
            {
                CustomerId = CustomerId,
                Message = "Your pin number is " + Otp + ". Please use this pin to complete your transaction. Do not share this code with anyone.",
                Title = Title,
                AppName = appName
            };

            _logger.Information("Notification Service Bus Excuted Successfully", notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }

        private async Task SendOtpNotification(CustomerEntity customerEntity, string Otp, string Title, string appName)
        {
            MobileNotification notification = new MobileNotification
            {
                CustomerId = customerEntity.Id,
                Message = "Your one-time password (OTP) is " + Otp + ". Please use this code to complete your transaction. Do not share this code with anyone.",
                Title = Title,
                AppName = appName
            };

            _logger.Information("Notification Service Bus Excuted Successfully", notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }

        private static string? TransactionTemplate(string txSubType, string type, string txSource, string TXActionType)
        {
            string query;
            if (txSubType == null || type.ToLower() == TransactionConstants.buy || type.ToLower() == TransactionConstants.sell)
            {
                query = "select Subject,Templatecontent from common.Template where code='TransactionTemplates' and Type IS NULL and ScreenName='" + type + "'";
            }
            else if (txSource.ToLower() == "cards")
            {
                query = "select Subject,Templatecontent from common.Template where code='TransactionTemplates' and Type='Crypto'  and ScreenName='Cards Transaction' and AppName='Cards'";

            }

            else if (txSource.ToLower() == TransactionConstants.Wallets.ToLower() && TXActionType.ToLower() != TransactionConstants.CreateBankAccount.ToLower())
            {
                query = $"select Subject,Templatecontent from common.Template where code='TransactionTemplates' and Type='{txSubType}'  and ScreenName='{type}' and AppName='{txSource}'";
            }
            else if (TXActionType.ToLower() == TransactionConstants.CreateBankAccount.ToLower())
            {
                query = $"select Subject,Templatecontent from common.Template where code='TransactionTemplates' and Type='{txSubType}'  and ScreenName='{type}' and AppName='{TransactionConstants.Bank.ToLower()}'";
            }
            else if (txSource.ToLower() == "referral bonus")
            {
                query = "select Subject,Templatecontent from common.Template where code='TransactionTemplates' and ScreenName='Referral Bonus'";

            }
            else
            {
                query = "select Subject,Templatecontent from common.Template where code='TransactionTemplates' and Type='" + txSubType + "' and ScreenName='" + type + "'";
            }

            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
            SqlCommand sqlCommand = new(query, sqlConnection);
            sqlConnection.Open();
            sqlCommand.CommandType = CommandType.Text;
            SqlDataReader dr = sqlCommand.ExecuteReader();
            string? template = null;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    template = dr["Templatecontent"].ToString();
                }
            }
            sqlConnection.Close();
            return template;
        }

        private void ReceiveFiatCryptoTemplate(RenderTemplate render, TransactionEntity transaction, CustomerWallet customerwallets, string templateLogo, string companyName)
        {
            var product = _transactionContext.productsEntities.FirstOrDefault(p => p.Id == transaction.ProductId);
            if (transaction.TxSubType.ToLower() == TransactionConstants.fiat)
            {
                render.Amount = SetFiat(transaction.Amount ?? 0m).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.Type = transaction.TXActionType;
                render.TransactionId = transaction.TxId;
                render.DocType = transaction.TxType;
                render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
                render.Wallet = transaction.TxWallet;
                render.State = (transaction.State ?? string.Empty).ToLower() == TransactionConstants.swept || transaction.State.ToLower() == TransactionConstants.submitted ? TransactionConstants.pending : transaction.State;
                render.Address = transaction.AccNoOrCryptoAddress;
                render.Network = transaction.Network;
                render.SBFee = transaction.Comission.ToString();
                render.Volume = SetFiat((decimal)(transaction.Volume ?? 0)).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.CardNumber = customerwallets.AccNoOrCryptoAddress;
                render.CardType = customerwallets.CardType;
                render.HashId = transaction.TxRef != null ? transaction.TxRef : "--";
                render.Fees = transaction.Comission != null ? SetCrypto((transaction.TotalComission ?? 0)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
                render.CompanyLogo = templateLogo;
                render.CompanyName = companyName;

            }

            if (transaction.TxSubType.ToLower() == TransactionConstants.crypto)
            {
                render.Amount = SetCrypto(transaction.Amount.Value).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.Type = transaction.TXActionType;
                render.DocType = transaction.TxType;
                render.TransactionId = transaction.TxId;
                render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
                render.Wallet = transaction.TxWallet;
                render.State = transaction.State.ToLower() == TransactionConstants.swept || transaction.State.ToLower() == TransactionConstants.submitted ? TransactionConstants.pending : transaction.State;
                render.Address = transaction.AccNoOrCryptoAddress;
                render.Network = transaction.Network;
                render.SBFee = transaction.Comission.ToString();
                if (transaction.Volume.Value == Math.Floor(transaction.Volume.Value))
                {
                    render.Volume = SetFiat((decimal)(transaction.Volume)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
                else
                {
                    render.Volume = SetCrypto((decimal)(transaction.Volume)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
                //render.HashId = transaction.TxRef != null ? transaction.TxRef : "--";
                render.HashId = (product.Explorer ?? "") + (transaction.TxRef != null ? transaction.TxRef : "");
                render.Fees = transaction.Comission != null ? SetCrypto((decimal)(transaction.TotalComission)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
                render.CompanyLogo = templateLogo;
                render.CompanyName = companyName;

            }
        }
        private void ReceivePayinFiatCryptoTemplate(RenderTemplate render, TransactionEntity transaction, CustomerWallet customerwallets, string templateLogo, string companyName)
        {
            var product = _transactionContext.productsEntities.FirstOrDefault(p => p.Id == transaction.ProductId);
            if (transaction.TxSubType.ToLower() == TransactionConstants.fiat)
            {
                render.Amount = SetFiat(transaction.Amount ?? 0m).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.Type = (transaction.TxSource ?? string.Empty).ToLower() != "banks" ? transaction.TxType + " " + transaction.TxSubType : transaction.TXActionType;
                render.TransactionId = transaction.TxId;
                render.DocType = transaction.TxType;
                render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
                render.Wallet = transaction.TxWallet;
                render.State = (transaction.State ?? string.Empty).ToLower() == TransactionConstants.swept || transaction.State.ToLower() == TransactionConstants.submitted ? TransactionConstants.pending : transaction.State;
                render.Address = transaction.AccNoOrCryptoAddress;
                render.Network = transaction.Network;
                render.SBFee = transaction.Comission.ToString();
                render.Volume = SetFiat((decimal)(transaction.Volume ?? 0)).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.CardNumber = customerwallets.AccNoOrCryptoAddress;
                render.CardType = customerwallets.CardType;
                render.HashId = transaction.TxRef != null ? transaction.TxRef : "--";
                render.Fees = transaction.Comission != null ? SetCrypto((transaction.TotalComission ?? 0)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
                render.CompanyLogo = templateLogo;
                render.CompanyName = companyName;

            }

            if (transaction.TxSubType.ToLower() == TransactionConstants.crypto)
            {
                render.Amount = SetCrypto(transaction.Amount.Value).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.Type = transaction.TxType + " " + transaction.TxSubType;
                render.DocType = transaction.TxType;
                render.TransactionId = transaction.TxId;
                render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
                render.Wallet = transaction.TxWallet;
                render.State = transaction.State.ToLower() == TransactionConstants.swept || transaction.State.ToLower() == TransactionConstants.submitted ? TransactionConstants.pending : transaction.State;
                render.Address = transaction.AccNoOrCryptoAddress;
                render.Network = transaction.Network;
                render.SBFee = transaction.Comission.ToString();
                if (transaction.Volume.Value == Math.Floor(transaction.Volume.Value))
                {
                    render.Volume = SetFiat((decimal)(transaction.Volume)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
                else
                {
                    render.Volume = SetCrypto((decimal)(transaction.Volume)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
                //render.HashId = transaction.TxRef != null ? transaction.TxRef : "--";
                render.HashId = (product.Explorer ?? "") + (transaction.TxRef != null ? transaction.TxRef : "");
                render.Fees = transaction.Comission != null ? SetCrypto((decimal)(transaction.TotalComission)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
                render.CompanyLogo = templateLogo;
                render.CompanyName = companyName;

            }
        }

        private void SendFiatCryptoTemplate(RenderTemplate render, TransactionEntity transaction, ProductsEntity products, CustomerWallet customerwallets, string templateLogo, string companyName)
        {
            var customerData = _transactionContext.customerEntities.Where(a => a.Id == transaction.CustomerId).FirstOrDefault();

            var customerPayeeData = _transactionContext.payeeAccounts.Where(a => a.CustomerId == transaction.CustomerId && a.Id == transaction.PayReceiveABId).FirstOrDefault();

            var product = _transactionContext.productsEntities.FirstOrDefault(p => p.Id == transaction.ProductId);

            if (transaction.TxSubType.ToLower() == TransactionConstants.fiat)
            {
                render.Amount = SetFiat(transaction.Amount.Value).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.Type = transaction.TXActionType;
                render.DocType = transaction.TxType;
                render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
                render.TransactionId = transaction.TxId;
                render.Wallet = transaction.TxWallet;
                render.State = transaction.State.ToLower() == TransactionConstants.swept ? TransactionConstants.Pending : transaction.State;
                render.SenderName = customerData.FullName;

                render.BeneficiaryName = (customerPayeeData != null && customerPayeeData.BeneficiaryName == null) ? customerPayeeData?.FavouriteName : customerPayeeData?.BeneficiaryName;

                //render.BeneficiaryIBAN = (customerPayeeData.WalletCode.ToLower() == "eur" || (customerPayeeData.WalletCode.ToLower() == "gbp" && customerPayeeData.TransferType.ToLower() == "international")) ? customerPayeeData.IBAN : customerPayeeData.AccNoorWalletAddress;
                render.BeneficiaryIBAN = customerPayeeData != null ? ((customerPayeeData.WalletCode?.ToLower() == "eur") ||
                        (customerPayeeData.WalletCode?.ToLower() == "gbp" && customerPayeeData.TransferType?.ToLower() == "international"))
                        ? customerPayeeData.IBAN
                        : customerPayeeData.AccNoorWalletAddress : null;
                render.Fees = transaction.Comission != null ? SetFiat((decimal)(transaction.TotalComission)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
                render.Note = transaction.Remarks;
                render.Volume = SetFiat((decimal)(transaction.Volume)).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.CompanyLogo = templateLogo;
                render.CompanyName = companyName;

            }
            if (transaction.TxSubType.ToLower() == TransactionConstants.crypto)
            {
                render.Amount = SetCrypto(transaction.Amount.Value).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.Type = transaction.TXActionType;
                render.DocType = transaction.TxType;
                render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
                render.TransactionId = transaction.TxId;

                render.Wallet = transaction.TxWallet;
                render.State = transaction.State.ToLower() == TransactionConstants.swept ? TransactionConstants.Pending : transaction.State;
                render.SenderName = customerData.FullName;
                render.BeneficiaryName = (customerPayeeData?.BeneficiaryName != null) ? customerPayeeData?.BeneficiaryName : "--";
                //render.BeneficiaryIBAN = (customerPayeeData == null) ? "--" : (customerPayeeData.AccNoorWalletAddress);
                render.BeneficiaryIBAN = (customerPayeeData != null) ? customerPayeeData.AccNoorWalletAddress : "--";
                render.Fees = transaction.Comission != null ? SetCrypto((decimal)(transaction.TotalComission)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
                render.Note = transaction.Remarks;
                //render.HashId = transaction.TxRef != null ? transaction.TxRef : "--";
                render.HashId = (product?.Explorer ?? "") + (transaction?.TxRef ?? "");

                if (transaction?.Volume.HasValue == true)
                {
                    if (transaction.Volume.Value == Math.Floor(transaction.Volume.Value))
                    {
                        render.Volume = SetFiat(transaction.Volume.Value)
                                        .ToString("N8", new CultureInfo("en-US"))
                                        .TrimEnd('0').TrimEnd('.');
                    }
                    else
                    {
                        render.Volume = SetCrypto(transaction.Volume.Value)
                                        .ToString("N8", new CultureInfo("en-US"))
                                        .TrimEnd('0').TrimEnd('.');
                    }
                }
                else
                {
                    render.Volume = "0";
                }
                render.Network = transaction.Network;
                render.CompanyName = companyName;
                render.CompanyLogo = templateLogo;
                render.Address = customerwallets != null && customerwallets.AccNoOrCryptoAddress != null ? customerwallets.AccNoOrCryptoAddress : transaction?.AccNoOrCryptoAddress;
            }
        }

        private void SendPayoutFiatCryptoTemplate(RenderTemplate render, TransactionEntity transaction, ProductsEntity products, CustomerWallet customerwallets, string templateLogo, string companyName)
        {
            var customerData = _transactionContext.customerEntities.Where(a => a.Id == transaction.CustomerId).FirstOrDefault();

            var customerPayeeData = _transactionContext.payeeAccounts.Where(a => a.CustomerId == transaction.CustomerId && a.Id == transaction.PayReceiveABId).FirstOrDefault();

            var product = _transactionContext.productsEntities.FirstOrDefault(p => p.Id == transaction.ProductId);

            if (transaction.TxSubType.ToLower() == TransactionConstants.fiat)
            {
                render.Amount = SetFiat(transaction.Amount.Value).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.Type = (transaction.TxSource.ToLower() != "banks" ? transaction.TxType + " " + transaction.TxSubType : transaction.TXActionType);
                render.DocType = transaction.TxType;
                render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
                render.TransactionId = transaction.TxId;
                render.Wallet = transaction.TxWallet;
                render.State = transaction.State.ToLower() == TransactionConstants.swept ? TransactionConstants.Pending : transaction.State;
                render.SenderName = customerData.FullName;

                render.BeneficiaryName = (customerPayeeData != null && customerPayeeData.BeneficiaryName == null) ? customerPayeeData?.FavouriteName : customerPayeeData?.BeneficiaryName;

                //render.BeneficiaryIBAN = (customerPayeeData.WalletCode.ToLower() == "eur" || (customerPayeeData.WalletCode.ToLower() == "gbp" && customerPayeeData.TransferType.ToLower() == "international")) ? customerPayeeData.IBAN : customerPayeeData.AccNoorWalletAddress;
                render.BeneficiaryIBAN = customerPayeeData != null ? ((customerPayeeData.WalletCode?.ToLower() == "eur") ||
                        (customerPayeeData.WalletCode?.ToLower() == "gbp" && customerPayeeData.TransferType?.ToLower() == "international"))
                        ? customerPayeeData.IBAN
                        : customerPayeeData.AccNoorWalletAddress : null;
                render.Fees = transaction.Comission != null ? SetFiat((decimal)(transaction.TotalComission)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
                render.Note = transaction.Remarks;
                render.Volume = SetFiat((decimal)(transaction.Volume)).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.CompanyLogo = templateLogo;
                render.CompanyName = companyName;

            }
            if (transaction.TxSubType.ToLower() == TransactionConstants.crypto)
            {
                render.Amount = SetFiat(transaction.Amount.Value).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                render.Type = transaction.TxType + " " + transaction.TxSubType;
                render.DocType = transaction.TxType;
                render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
                render.TransactionId = transaction.TxId;

                render.Wallet = transaction.TxWallet;
                render.State = transaction.State.ToLower() == TransactionConstants.swept ? TransactionConstants.Pending : transaction.State;
                render.SenderName = customerData.FullName;
                render.BeneficiaryName = (customerPayeeData?.BeneficiaryName != null) ? customerPayeeData?.BeneficiaryName : "--";
                //render.BeneficiaryIBAN = (customerPayeeData == null) ? "--" : (customerPayeeData.AccNoorWalletAddress);
                render.BeneficiaryIBAN = (customerPayeeData != null) ? customerPayeeData.AccNoorWalletAddress : "--";
                render.Fees = transaction.Comission != null ? SetCrypto((decimal)(transaction.TotalComission)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
                render.Note = transaction.Remarks;
                //render.HashId = transaction.TxRef != null ? transaction.TxRef : "--";
                render.HashId = (product?.Explorer ?? "") + (transaction?.TxRef ?? "");

                if (transaction?.Volume.HasValue == true)
                {
                    if (transaction.Volume.Value == Math.Floor(transaction.Volume.Value))
                    {
                        render.Volume = SetFiat(transaction.Volume.Value)
                                        .ToString("N8", new CultureInfo("en-US"))
                                        .TrimEnd('0').TrimEnd('.');
                    }
                    else
                    {
                        render.Volume = SetCrypto(transaction.Volume.Value)
                                        .ToString("N8", new CultureInfo("en-US"))
                                        .TrimEnd('0').TrimEnd('.');
                    }
                }
                else
                {
                    render.Volume = "0";
                }
                render.Network = transaction.Network;
                render.CompanyName = companyName;
                render.CompanyLogo = templateLogo;
                render.Address = customerwallets != null && customerwallets.AccNoOrCryptoAddress != null ? customerwallets.AccNoOrCryptoAddress : transaction?.AccNoOrCryptoAddress;
            }
        }

        private static string templateRender(string template, RenderTemplate renderTemplate)
        {
            Generator oppGenerator = null;
            FormatCompiler compilar = new FormatCompiler();
            oppGenerator = compilar.Compile(template);
            if (oppGenerator != null)
            {
                template = "\n" + oppGenerator.Render(renderTemplate);
            }
            return template;
        }

        private static void Cards(RenderTemplate render, TransactionEntity transaction, CustomerWallet customerwallets, string templateLogo, string companyName)
        {
            render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
            render.TransactionId = transaction.TxId;
            render.Type = transaction.TXActionType;
            render.Wallet = transaction.TxWallet;
            render.Volume = (transaction.TxSubType.ToLower() == "crypto") ? SetCrypto((decimal)transaction.Volume).ToString() : SetFiat((decimal)transaction.Volume).ToString();
            render.CardNumber = customerwallets.AccNoOrCryptoAddress;
            render.CardType = customerwallets.CardType;
            render.State = transaction.State;
            render.Address = customerwallets.AccountId != null ? customerwallets.AccNoOrCryptoAddress : transaction.AccNoOrCryptoAddress;
            render.Currency = $"{customerwallets.Currency} ({customerwallets.Network})";
            render.CompanyLogo = templateLogo;
            render.CompanyName = companyName;
            render.HashId = transaction.TxTradeNo;
            render.Fees = (transaction.TxSubType.ToLower() == "crypto") ? SetCrypto(transaction.TotalComission ?? 0m).ToString() : SetFiat(transaction.TotalComission ?? 0m).ToString();
            render.Amount = (transaction.TxSubType.ToLower() == "crypto") ? SetCrypto((decimal)transaction.Volume).ToString() : SetFiat((decimal)transaction.Volume).ToString();
            render.MerchantName = transaction.MerchantName;
        }

        public async Task BuyTemplate(RenderTemplate render, TransactionEntity transaction, string templateLogo, string companyName)
        {


            var relatedTransactions = await _transactionContext.transactionEntities
         .Where(t => t.TxId == transaction.TxId)
         .FirstOrDefaultAsync();

            //var fiatTx = relatedTransactions.FirstOrDefault(t => t.TxSubType != "Crypto");
            //var cryptoTx = relatedTransactions.FirstOrDefault(t => t.TxSubType == "Crypto");

            render.Type = transaction.TxType;
            render.DocType = transaction.TxType;
            render.TransactionId = transaction.TxId;
            render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
            render.Wallet = transaction.TxWith + "/" + transaction.TxWallet;
            render.NewAssetBalance = transaction.Amount != null ? SetFiat(transaction.Amount ?? 0.00M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet : "0" + " " + transaction.TxWallet;

            //render.Amount = render.Amount = BuySellAmountTransactions(transaction.TxType, transaction.TxSubType, cryptoTx.Volume ?? 0.0M, fiatTx.Volume ?? 0.0M);
            render.Amount = SetCrypto(relatedTransactions?.ToValue ?? 0.0M) + "/" + SetFiat(relatedTransactions?.Volume ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            render.State = transaction.State;
            render.Fees = transaction.Comission != null ? SetFiat((decimal)relatedTransactions.TotalComission).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet : "0" + " " + transaction.TxWallet;
            render.Asset = SetCrypto((decimal)transaction.Amount).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet;
            render.Note = transaction.Note;
            render.CompanyLogo = templateLogo;
            render.CompanyName = companyName;
        }

        public async Task ReferralBonusTemplate(RenderTemplate render, TransactionEntity transaction, string templateLogo, string companyName)
        {
            render.Type = transaction.TXActionType;
            render.DocType = "Referral Bonus";
            render.TransactionId = transaction.TxId;
            render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
            render.Wallet = transaction.TxWallet;
            render.Amount = (transaction.TxSubType.ToLower() == "crypto") ? SetCrypto(transaction?.Amount ?? 0.0M).ToString() : SetFiat(transaction?.Amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            render.State = transaction.State;
            render.Fees = null;
            render.Note = transaction.Note;
            render.CompanyLogo = templateLogo;
            render.CompanyName = companyName;
            render.Remarks = transaction.Remarks;
            render.Network = transaction.Network;
        }

        private static void ExchangeWalletTransferTemplate(RenderTemplate render, TransactionEntity transaction, string templateLogo, string companyName)
        {
            render.Type = transaction.TxType;
            render.DocType = transaction.TxType;
            render.TransactionId = transaction.TxId;
            render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
            render.Wallet = transaction.TxWallet;
            render.NewAssetBalance = transaction.Amount != null ? SetFiat(transaction.Amount ?? 0.00M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet : "0" + " " + transaction.TxWallet;

            render.Amount = render.Amount = BuySellAmountTransactions(transaction.TxType, transaction.TxSubType, transaction.Amount ?? 0.0M, transaction.Volume ?? 0.0M);
            render.State = transaction.State;

            render.Fees = transaction.Comission != null ? SetFiat((decimal)transaction.TotalComission).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet : "0" + " " + transaction.TxWallet;
            render.Asset = SetCrypto((decimal)transaction.Amount).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet;
            render.Note = transaction.Note;
            render.Remarks = transaction.Remarks != null ? transaction.Remarks : "--";
            render.Volume = SetFiat((decimal)(transaction.Volume)).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            render.CompanyLogo = templateLogo;
            render.CompanyName = companyName;
        }

        public async Task SellTemplate(RenderTemplate render, TransactionEntity transaction, string templateLogo, string companyName)
        {
            var relatedTransactions = await _transactionContext.transactionEntities
         .Where(t => t.TxId == transaction.TxId)
         .FirstOrDefaultAsync();

            //var fiatTx = relatedTransactions.FirstOrDefault(t => t.TxSubType != "Crypto");
            //var cryptoTx = relatedTransactions.FirstOrDefault(t => t.TxSubType == "Crypto");


            render.Type = transaction.TxType;
            render.DocType = transaction.TxType;
            render.TransactionId = transaction.TxId;
            render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
            render.Wallet = transaction.TxWallet + "/" + transaction.TxWith;
            render.NewAssetBalance = transaction.Amount != null ? SetFiat(transaction.Amount ?? 0.00M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet : "0" + " " + transaction.TxWallet;

            //render.Amount = render.Amount = BuySellAmountTransactions(transaction.TxType, transaction.TxSubType, cryptoTx.Volume ?? 0.0M, fiatTx.Amount ?? 0.0M);
            render.Amount = SetCrypto(relatedTransactions?.Volume ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + "/" + SetFiat(relatedTransactions?.ToValue ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            render.State = transaction.State;

            render.Fees = transaction.Comission != null ? SetFiat((decimal)relatedTransactions.TotalComission).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : "0";
            render.Asset = SetCrypto((decimal)transaction.Amount).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet;
            render.Note = transaction.Note;
            render.CompanyLogo = templateLogo;
            render.CompanyName = companyName;
        }

        private static void SwapTemplate(RenderTemplate render, TransactionEntity transaction, string templateLogo, string companyName)
        {
            render.Type = transaction.TxType;
            render.DocType = transaction.TxType;
            render.TransactionId = transaction.TxId;
            render.Date = transaction.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm:ss tt");
            render.Wallet = transaction.TxWallet + "/" + transaction.TxWith;
            render.NewAssetBalance = transaction.Amount != null ? SetFiat(transaction.Amount ?? 0.00M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet : "0" + " " + transaction.TxWallet;

            render.Amount = render.Amount = BuySellAmountTransactions(transaction.TxType, transaction.TxSubType, transaction.Amount ?? 0.0M, transaction.Volume ?? 0.0M);
            render.State = transaction.State;

            render.Fees = transaction.Comission != null ? SetFiat((decimal)transaction.TotalComission).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet : "0" + " " + transaction.TxWallet;
            render.Asset = SetCrypto((decimal)transaction.Amount).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet;
            render.Note = transaction.Note;
            render.CompanyLogo = templateLogo;
            render.CompanyName = companyName;
        }

        private async Task TransactionHashUpdate(CallBackTransferModel callBackTransferModel, bool ischangemessage)
        {
            var transactionHash = _transactionContext.transactionEntities.Where(a => a.TxRef == callBackTransferModel.TransactionHas).FirstOrDefault();
            if (transactionHash == null)
            {
                TransactionEntity transactionData = new TransactionEntity();
                if (CommonConnection.Provider.ToLower() == "utila")
                {
                    transactionData = await _transactionContext.transactionEntities.Where(a => a.TxRef == callBackTransferModel.externalTxId).FirstOrDefaultAsync();

                }
                else
                {
                    var transactionId = callBackTransferModel.externalTxId.Split("__")[0];
                    transactionData = await _transactionContext.transactionEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefaultAsync();

                }

                if (transactionData != null)
                {
                    List<AdminSweepAddress>? adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                    var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "CardCollectionVault" && a.NetWork == transactionData.Network && a.Coin.ToUpper() == transactionData.TxWallet.ToUpper());
                    if (transactionData.Comission >= 0 && transactionData.TxType.ToLower() == "withdraw".ToLower() && (transactionData.TxSource.ToLower() == "exchange" || transactionData.TxSource.ToLower() == "wallets"))
                    {
                        transactionData.Remarks = "Withdraw Completed";
                        transactionData.TxRef = callBackTransferModel.TransactionHas;
                        transactionData.IsCompleted = true;
                        transactionData.State = "Approved";
                        transactionData.AdminState = "Approved";
                        string gasCoinId = GasStationFeeCurrency.GetGasCoinId(callBackTransferModel.feeCurrency);
                        transactionData.OurCost = callBackTransferModel.networkFee == null ? 0.0M : _providerService.CryptoToFiatConverter(gasCoinId, CommonConnection.BaseCurrency, Convert.ToDecimal(callBackTransferModel.networkFee));

                        //await ReferralCalculation(transactionData);


                        _transactionContext.transactionEntities.Update(transactionData);
                        await TransactionNotification(transactionData, transactionData.Volume.Value, "Withdraw Crypto", "Wallets");
                        EmailNotifications.NotificationServiceBus(transactionData.Id, transactionData.CustomerId.Value, "Transaction", "WithdrawCrypto", transactionData.State, _configuration, _logger);
                        await _transactionContext.SaveChangesAsync();
                        await customerLevelBonusServiceBus(transactionData);
                        decimal? rateInBase = _providerService.CryptoToFiatConverter(transactionData.TxWallet, CommonConnection.BaseCurrency, 1);

                        ReCalculateProfit(transactionData.Id, transactionData.OurCost ?? 0.0m, rateInBase);
                        if (CommonConnection.Provider.ToLower() == "utila")
                        {
                            var result = await (from c in _transactionContext.customerEntities
                                                join cw in _transactionContext.customerWallets
                                                    on c.Id equals cw.CustomerId
                                                where cw.Status == 1 && cw.AccNoOrCryptoAddress == callBackTransferModel.DestinationAddress
                                                select new
                                                {
                                                    c.VaultAccountId
                                                })
                                    .FirstOrDefaultAsync();
                            if (result != null)
                            {
                                DepositTransferModel depositTransferModel = new DepositTransferModel();
                                depositTransferModel.data = new();
                                depositTransferModel.data.destination = new();
                                depositTransferModel.data.destination.id = result.VaultAccountId;
                                depositTransferModel.data.destinationAddress = callBackTransferModel.DestinationAddress;
                                depositTransferModel.data.sourceAddress = transactionData.AccNoOrCryptoAddress;
                                depositTransferModel.data.txHash = callBackTransferModel.TransactionHas;
                                depositTransferModel.data.assetId = callBackTransferModel.Asset;
                                depositTransferModel.data.amount = Convert.ToDouble(transactionData.Amount);
                                await CryptoDeposit(depositTransferModel);
                            }
                        }
                        UpdateActivity(transactionData.Id, "Transfer");
                        if (transactionData != null)
                        {
                            await Nofitications.SendNofitications(transactionData.CustomerId.Value, transactionData.TXActionType, "Your " + transactionData.TxType.ToLower() + " of " + transactionData.Volume?.ToString("N8", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.') + " " + transactionData.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, transactionData?.TxSource, CommonConstants.Customer);
                            EmailNotifications.NotificationServiceBus(transactionData.Id, transactionData.CustomerId.Value, "Trasaction", "WithdrawCrypto", transactionData.State, _configuration, _logger);
                        }


                    }
                    else if (transactionData.TxType.ToLower() == "withdraw".ToLower() && transactionData.TxSource.ToLower() == "cards".ToLower())
                    {
                        transactionData.Remarks = ischangemessage ? "Manually Approved" : "Provider Approved";
                        transactionData.TxRef = callBackTransferModel.TransactionHas;
                        transactionData.IsCompleted = true;
                        transactionData.State = "Approved";
                        transactionData.AdminState = "Approved";
                        string gasCoinId = GasStationFeeCurrency.GetGasCoinId(callBackTransferModel.feeCurrency);
                        //transactionData.OurCost = callBackTransferModel.networkFee == null ? 0.0M : _providerService.CryptoToFiatConverter(gasCoinId, "USD", SetCrypto(Convert.ToDecimal(callBackTransferModel.networkFee)));

                        await ReferralCalculation(transactionData);

                        _transactionContext.transactionEntities.Update(transactionData);
                        CustomerWalletMaster customerWalletMaster = new();
                        var customerFiatdata = _transactionContext.customerWallets.Where(a => a.CustomerId == transactionData.CustomerId && a.ProductId == transactionData.ProductId && a.Id == transactionData.CardRechargeId).FirstOrDefault();

                        decimal? ourCommission = 0;
                        ourCommission = transactionData.Comission;
                        var (exchangeTicker, OneCoinMetaftoUSDT) = await MetafTopUpConvsertion(transactionData);
                        decimal? CustomerTopUpAmount;
                        if (transactionData.TxWallet?.ToLower() == exchangeTicker?.ExchangeCurrency.ToLower())
                        {
                            decimal? customerMetafAmount = (transactionData.Volume - transactionData.AffilateFee ?? 0.0M);
                            CustomerTopUpAmount = customerMetafAmount / OneCoinMetaftoUSDT;
                        }
                        else
                        {
                            CustomerTopUpAmount = (transactionData.Volume - transactionData.AffilateFee ?? 0.0M);
                        }
                        ourCommission = transactionData.TxWallet?.ToLower() == exchangeTicker.ExchangeCurrency.ToLower() ? transactionData.RateinBase * ourCommission : ourCommission;
                        var productData = await _transactionContext.productsEntities.Where(a => a.Id == customerFiatdata.ProductId).FirstOrDefaultAsync();

                        TransactionViewModel depositTransactionViewModel = new();
                        EstimateCurrency estimateRequestModel = new();
                        estimateRequestModel.amount = Convert.ToString(CustomerTopUpAmount);
                        estimateRequestModel.cardId = customerFiatdata.CardTradeNo;

                        EstimateCurrencyData estimateCurrencyData = new();
                        _logger.Information(CommonConstants.Fireblockspayload_CryptoWithdrawTransactionHashUpdate_EstimateAmount_Method_Request, estimateRequestModel);
                        if (CommonConnection.IsCardProvider == true)
                        {
                            switch (productData.Provider.ToLower())
                            {
                                case ProviderConstants.arthapay:
                                    IProviderService IArthaPayServices = new ProviderApplicationService(_logger, _configuration, _cache);
                                    estimateCurrencyData = await IArthaPayServices.EstimateAmount(estimateRequestModel);
                                    break;

                                case ProviderConstants.rain:
                                    IProviderService rainServices = new RainApplicationService(_logger, _configuration, _cache);
                                    estimateCurrencyData = await rainServices.EstimateAmount(estimateRequestModel);
                                    break;

                                default:
                                    break;
                            }
                        }
                        else
                        {
                            estimateCurrencyData.Amount = transactionData.Amount.ToString();
                            estimateCurrencyData.Fee = transactionData.Fee;
                            estimateCurrencyData.ReceiveAmount = transactionData.Amount;
                        }
                        decimal? providerCommission = (Convert.ToDecimal(estimateCurrencyData.Fee));

                        decimal? customerEURORUSDCurrencyCommission = SetCrypto((ourCommission * estimateCurrencyData.CurrencyExchangeRate ?? 0.0M));

                        decimal? providerfinalAmount = (Convert.ToDecimal(estimateCurrencyData.ReceiveAmount) - customerEURORUSDCurrencyCommission ?? 0.0M);

                        CardTopUpDto cardtopupReqDto = new();
                        var keys = await ProviderKeysInfo(productData.Provider);
                        if (keys != null)
                        {
                            cardtopupReqDto.PublicKey = keys.PublicKey;
                            cardtopupReqDto.PrivateKey = keys.PrivateKey;
                            cardtopupReqDto.ApiKey = keys.ApiKey;
                            cardtopupReqDto.Kid = keys.Kid;
                            cardtopupReqDto.cardId = customerFiatdata.CardTradeNo;
                            cardtopupReqDto.amount = transactionData.Amount.ToString();
                        }

                        decimal? rateInBase = _currencyConversion.CurrencyConverterSecondAPI(customerFiatdata.Currency, CommonConnection.BaseCurrency, 1, _cache);
                        string depositxId = GenerateTransactionCode("D");

                        TransactionsData depoittransactionsData = new TransactionsData();
                        TransactionEntity deposittransactionEntity = new();
                        depositTransactionViewModel = FillTransaciondepositViewModel(customerFiatdata, out depositTransactionViewModel, CustomerTopUpAmount, providerCommission);
                        decimal? beforeCustomerWalletBalance = customerFiatdata.Amount;
                        deposittransactionEntity = DepositFiatTransactionInseration(customerWalletMaster, deposittransactionEntity, customerFiatdata, "Cards", rateInBase ?? 0.0M, 1, "TopUp", depositxId, depoittransactionsData, transactionData, depositTransactionViewModel, beforeCustomerWalletBalance, ourCommission);
                        deposittransactionEntity.OurCost = 0.0M;
                        deposittransactionEntity.Fee = 0.0M;
                        deposittransactionEntity.Comission = 0.0M;
                        deposittransactionEntity.TotalComission = 0.0M;
                        deposittransactionEntity.Volume = deposittransactionEntity.Volume + deposittransactionEntity.Fee;
                        deposittransactionEntity.ProductType = "Deposit Fiat";
                        deposittransactionEntity.TXActionType = "Card Top Up";

                        deposittransactionEntity.TransactionStatus = "Initiating";

                        await ReferralCalculation(transactionData);

                        _transactionContext.transactionEntities.Add(deposittransactionEntity);

                        await TransactionNotification(transactionData, transactionData.Volume.Value, customerFiatdata.ProductName + " " + "TopUp", "Wallets");
                        EmailNotifications.NotificationServiceBus(deposittransactionEntity.Id, deposittransactionEntity.CustomerId.Value, "Top Up", "Card Top Up", TransactionConstants.Approved, _configuration, _logger);

                        UpdateActivity(transactionData.Id, "Crypto Transaction");
                        UpdateActivity(transactionData.Id, "Aggregator");
                        await _transactionContext.SaveChangesAsync();

                        var topupfiatTransactionData = await _transactionContext.transactionEntities.Where(a => a.Id == deposittransactionEntity.Id).FirstOrDefaultAsync();
                        if (topupfiatTransactionData != null)
                        {
                            cardtopupReqDto.cardId = customerFiatdata.AccountId;
                            CardTopUpResponse cardTopUp = await TopUpProviderCalling(transactionData, customerFiatdata, productData, cardtopupReqDto);
                            if (!string.IsNullOrEmpty(cardTopUp.taskId))
                            {
                                topupfiatTransactionData.TxTradeNo = cardTopUp.taskId;
                                topupfiatTransactionData.TxRef = cardTopUp.taskId;
                                topupfiatTransactionData.TransactionStatus = "Initiated";
                                _transactionContext.transactionEntities.Update(topupfiatTransactionData);
                                await _transactionContext.SaveChangesAsync();
                            }

                        }

                        if (CommonConnection.IsCardProvider == false)
                        {
                            string transactionAmount = deposittransactionEntity?.TxSubType?.ToLower() == TransactionConstants.fiat.ToLower() ? SetFiat(deposittransactionEntity.Amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")) : SetCrypto(deposittransactionEntity?.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                            await Nofitications.SendNofitications(deposittransactionEntity.CustomerId.Value, customerFiatdata.ProductName + " " + "Recharge", "Your " + deposittransactionEntity.TxType + " of " + transactionAmount + " " + deposittransactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed, TransactionConstants.Exchange, "");
                        }
                    }

                    WithdrawalGas withdrawalGas = new WithdrawalGas();
                    withdrawalGas.ValutId = collectionVault?.VaultId ?? string.Empty;
                    withdrawalGas.WalletAddress = collectionVault.Address;
                    withdrawalGas.NetWork = collectionVault.NetWork;
                    withdrawalGas.TransactionId = transactionData.Id;
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
                    await sender.SendMessage(withdrawalGas);
                }
            }
        }


        private async Task<CardTopUpResponse> TopUpProviderCalling(TransactionEntity transactionData, CustomerWallet customerFiatdata, ProductsEntity productData, CardTopUpDto cardtopupReqDto)
        {
            CardTopUpResponse cardTopUp = new();
            CustomerUpdateWalletAddress customerUpdateWalletAddress = new();
            if (productData.IsAutoSend == true)
            {
                if (CommonConnection.IsCardProvider == true)
                {
                    decimal? topUpAmount = PatchFee(transactionData, customerFiatdata);
                    switch (productData?.Provider?.ToLowerInvariant())
                    {
                        case "arthapay":
                            {
                                await ProviderLessBalanceEmail(productData, topUpAmount);
                                var update = _providerService.UpdateWalletAddress(topUpAmount, transactionData.TxWallet, transactionData.Network, customerFiatdata.ProviderProgramId);
                                if (update?.status?.Equals("success", StringComparison.OrdinalIgnoreCase) == true)
                                {
                                    IProviderService arthaPayServices = new ProviderApplicationService(_logger, _configuration, _cache);

                                    cardTopUp = arthaPayServices.SaveTopupCard(customerFiatdata.CardTradeNo, SetCrypto(topUpAmount ?? 0.0M));
                                }
                                break;
                            }

                        case "wasabi":
                            await MerchantBalanceEmailSending(productData, topUpAmount);
                            cardtopupReqDto.amount = topUpAmount.ToString();
                            IProviderService wasabiServices = new WasabiApplicationService(_configuration, _logger);
                            cardTopUp = await wasabiServices.CardTopUp(cardtopupReqDto, transactionData.Id.ToString());
                            break;
                        case ProviderConstants.rain:
                            {
                                var update = _providerService.UpdateWalletAddress(transactionData.Amount, transactionData.TxWallet, transactionData.Network, customerFiatdata.ProviderProgramId);
                                if (update?.status?.Equals("success", StringComparison.OrdinalIgnoreCase) == true)
                                {
                                    IProviderService arthaPayServices = new ProviderApplicationService(_logger, _configuration, _cache);
                                    decimal? providerfinalAmount = topUpAmount;
                                    cardTopUp = arthaPayServices.SaveTopupCard(customerFiatdata.CardTradeNo, SetCrypto(providerfinalAmount ?? 0.0M));
                                }
                                break;
                            }

                        default:
                            break;
                    }
                }
            }
            else
            {
                decimal? topUpAmount = PatchFee(transactionData, customerFiatdata);
                switch (productData.Provider.ToLower())
                {
                    case "arthapay":
                        await ProviderLessBalanceEmail(productData, topUpAmount);
                        IProviderService IArthaPayServices = new ProviderApplicationService(_logger, _configuration, _cache);
                        cardTopUp = IArthaPayServices.SaveTopupCard(customerFiatdata.CardTradeNo, SetCrypto(topUpAmount ?? 0.0M));
                        break;

                    case "wasabi":
                        await MerchantBalanceEmailSending(productData, topUpAmount);
                        cardtopupReqDto.amount = topUpAmount.ToString();
                        IProviderService wasabiServices = new WasabiApplicationService(_configuration, _logger);
                        cardTopUp = await wasabiServices.CardTopUp(cardtopupReqDto, transactionData.Id.ToString());
                        break;
                    case ProviderConstants.rain:
                        {
                            var update = _providerService.UpdateWalletAddress(transactionData.Amount, transactionData.TxWallet, transactionData.Network, customerFiatdata.ProviderProgramId);
                            if (update?.status?.Equals("success", StringComparison.OrdinalIgnoreCase) == true)
                            {
                                IProviderService arthaPayServices = new ProviderApplicationService(_logger, _configuration, _cache);
                                decimal? providerfinalAmount = topUpAmount;
                                cardTopUp = arthaPayServices.SaveTopupCard(customerFiatdata.CardTradeNo, SetCrypto(providerfinalAmount ?? 0.0M));
                            }
                            break;
                        }
                    default:
                        break;
                }
            }

            return cardTopUp;
        }

        private async Task ProviderLessBalanceEmail(ProductsEntity productData, decimal? topUpAmount)
        {
            var providerbalancesdata = await _providerService.MerchantBalance();
            if (providerbalancesdata != null && providerbalancesdata.Count > 0)
            {
                var providerData = providerbalancesdata.Where(a => a?.type?.ToLower() == productData?.DashBoardProvider?.ToLower()).FirstOrDefault();
                if (providerData != null)
                {
                    decimal? providerBalance = Convert.ToDecimal(providerData?.amount);
                    if (CommonConnection.Env == "TST" || CommonConnection.Env == "DEV")
                    {
                        var merchantBalance = JsonConvert.DeserializeObject<MerchantBalance>(CommonConnection.MerchantBalance);
                        if (!string.IsNullOrEmpty(merchantBalance?.Balance))
                        {
                            providerBalance = Convert.ToDecimal(merchantBalance?.Balance);
                        }
                    }
                    if (providerBalance < topUpAmount)
                    {
                        CardMechantBalnaceModel cardMechantBalnace = new();
                        cardMechantBalnace.Action = "ApplyCardTopUp";
                        cardMechantBalnace.Feature = "Insufficient merchant balance";
                        cardMechantBalnace.TransactionAmount = topUpAmount.ToString();
                        cardMechantBalnace.AvailableBalance = providerBalance.ToString() ?? "0";
                        cardMechantBalnace.ProviderName = "Wasabi";
                        cardMechantBalnace.State = "Approved";

                        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("MerchantBalance:ServiceBusPublisher").Value, _configuration.GetSection("MerchantBalance:ServiceBusTopic").Value);
                        await senders.SendMessage(cardMechantBalnace);
                    }
                }
            }
        }

        private async Task MerchantBalanceEmailSending(ProductsEntity productData, decimal? topUpAmount)
        {
            var keys = await ProviderKeysInfo(productData.Provider);
            if (keys != null)
            {
                var result = new List<ProviderBalance>();
                IProviderService wasabiService = new WasabiApplicationService(_configuration, _logger);
                var balances = await wasabiService.ProviderBalance(keys);
                if (balances != null && balances.Count > 0)
                    balances = balances.Where(a => a.type != null).ToList();
                result.AddRange(balances);

                if (result.Any())
                {
                    var wasabiBalance = result.FirstOrDefault(x => x.type.ToUpper() == "WASABI" && x.currency.ToUpper() == "USD");
                    if (wasabiBalance != null)
                    {
                        decimal providerBalance = Convert.ToDecimal(wasabiBalance.amount);
                        topUpAmount = SetFiat(topUpAmount ?? 0.0M);

                        if (CommonConnection.Env == "TST" || CommonConnection.Env == "DEV")
                        {
                            var merchantBalance = JsonConvert.DeserializeObject<MerchantBalance>(CommonConnection.MerchantBalance);
                            if (!string.IsNullOrEmpty(merchantBalance?.Balance))
                            {
                                providerBalance = Convert.ToDecimal(merchantBalance?.Balance);
                            }
                        }
                        if (providerBalance < topUpAmount)
                        {
                            CardMechantBalnaceModel cardMechantBalnace = new();
                            cardMechantBalnace.Action = "ApplyCardTopUp";
                            cardMechantBalnace.Feature = "Insufficient merchant balance";
                            cardMechantBalnace.TransactionAmount = topUpAmount.ToString();
                            cardMechantBalnace.AvailableBalance = wasabiBalance?.amount ?? "0";
                            cardMechantBalnace.ProviderName = "Wasabi";
                            cardMechantBalnace.State = "Approved";

                            SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("MerchantBalance:ServiceBusPublisher").Value, _configuration.GetSection("MerchantBalance:ServiceBusTopic").Value);
                            await senders.SendMessage(cardMechantBalnace);
                        }
                    }
                }
            }
        }

        private async Task<ProviderInformationDto> ProviderKeysInfo(string provider)
        {
            provider = provider?.ToLower() == "naramaxhuitong" ? "uppfo" : provider;

            var providerKeys = await _transactionContext.providerKeyEntities.FirstOrDefaultAsync(a => a.Provider.ToLower() == provider.ToLower());
            ProviderInformationDto providerInformation = new();
            if (providerKeys != null)
            {
                providerInformation.PrivateKey = providerKeys.PrivateKey;
                providerInformation.PublicKey = providerKeys.PublicKey;
                providerInformation.ApiKey = providerKeys.ApiKey;
                providerInformation.Kid = providerKeys.Kid;
            }
            else
            {
                return null;
            }
            return providerInformation;
        }


        private decimal? PatchFee(TransactionEntity transactionData, CustomerWallet customerFiatdata)
        {
            decimal? topUpAmount = transactionData.Amount;
            if (customerFiatdata.PatchFee > 0)
            {
                topUpAmount = transactionData.Amount - customerFiatdata.PatchFee;
                customerFiatdata.PatchFee = 0;
                _transactionContext.customerWallets.Update(customerFiatdata);
            }
            return topUpAmount;
        }

        private static void UpdateActivity(Guid id, string action)
        {
            string updateQuery = @"UPDATE [Common].[Activity] SET Status = @status WHERE TypeId = @typeId AND Action=@action";

            using (SqlConnection conn = new SqlConnection(CommonConnection.DBConnection))
            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
            {
                cmd.Parameters.AddWithValue("@status", "Completed");
                cmd.Parameters.AddWithValue("@typeId", id);
                cmd.Parameters.AddWithValue("@action", action);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        private static void UpdateFailedActivity(Guid id, string action, string remarks)
        {
            string updateQuery = @"UPDATE [Common].[Activity] SET Status = @status,Remarks=@remarks  WHERE TypeId = @typeId AND Action=@action";

            using (SqlConnection conn = new SqlConnection(CommonConnection.DBConnection))
            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
            {
                cmd.Parameters.AddWithValue("@status", "Failed");
                cmd.Parameters.AddWithValue("@typeId", id);
                cmd.Parameters.AddWithValue("@action", action);
                cmd.Parameters.AddWithValue("@remarks", remarks);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        private async Task customermembership(TransactionEntity transactionData, CustomerEntity customer)
        {
            if (customer != null)
            {
                var memberShip = _transactionContext.commissionMasterEntities.Where(a => a.Id == transactionData.TypeId).FirstOrDefault();
                if (memberShip != null)
                {
                    customer.MemberShipType = memberShip.Name;
                    // customer.ReferralPercentage = memberShip.ReferralBonus;

                    if ((customer.AccountType ?? string.Empty).ToLower() == "employee")
                    {
                        customer.CommissionMasterId = memberShip.Id;
                        customer.AccountType = "Personal";
                    }
                }
                customer.IsSubscribed = true;

                _transactionContext.customerEntities.Update(customer);
                await _transactionContext.SaveChangesAsync();

                if (memberShip != null)
                {
                    Nofitications.SendNofitications(transactionData.CustomerId.Value, TransactionConstants.MembershipUpgrade, $"Your Membership is upgraded to {memberShip.Name}", TransactionConstants.Exchange, "");
                }

                _logger.Error(WalletConstant.TransactionApplicationServiceCryptoWithdrawExecutionCompleted, transactionData);
            }
        }

        private static TransactionEntity DepositFiatTransactionInseration(CustomerWalletMaster customerWalletMaster, TransactionEntity deposittransactionEntity, CustomerWallet customerWallet, string txSource, decimal rateInBase, decimal price, string TxActionFrom, string depositxId, TransactionsData depoittransactionsData, TransactionEntity withdrawTrnasactionEntity, TransactionViewModel depositTransactionViewModel, decimal? beforeCustomerWalletBalance, decimal? ourCommission)
        {
            DepositTransactionInsertion(depositxId, txSource, "", rateInBase, price, depoittransactionsData, withdrawTrnasactionEntity.Amount, withdrawTrnasactionEntity.Amount);
            deposittransactionEntity = FillTransactionTopUpInsertion(depositTransactionViewModel, customerWalletMaster, customerWallet, deposittransactionEntity, depoittransactionsData, beforeCustomerWalletBalance);
            deposittransactionEntity.TxActionFrom = TxActionFrom;
            deposittransactionEntity.Action = "Top up Card";
            deposittransactionEntity.SourceWallet = "Cards";
            deposittransactionEntity.ProductId = customerWallet.ProductId;

            deposittransactionEntity.ProductId = customerWallet.ProductId;
            deposittransactionEntity.DepositRefId = withdrawTrnasactionEntity.Id;
            deposittransactionEntity.Remarks = CommonConnection.IsCardProvider == true ? "Waiting for Response" : "Recharge Completed";
            deposittransactionEntity.AdminState = CommonConnection.IsCardProvider == true ? "Pending" : "Approved";
            deposittransactionEntity.State = CommonConnection.IsCardProvider == true ? "Pending" : "Approved";
            deposittransactionEntity.CardRechargeId = customerWallet?.Id;
            deposittransactionEntity.Status = (int)RecordStatus.Active;

            return deposittransactionEntity;
        }

        private static TransactionViewModel FillTransaciondepositViewModel(CustomerWallet customerFiatdata, out TransactionViewModel transactionViewModel, decimal? finalAmount, decimal? deposittopupcomission)
        {
            transactionViewModel = new TransactionViewModel();
            transactionViewModel.Network = customerFiatdata.Network;
            transactionViewModel.CustomerId = customerFiatdata.CustomerId;
            transactionViewModel.WalletCode = customerFiatdata.Currency;
            transactionViewModel.WalletAddress = customerFiatdata.AccNoOrCryptoAddress;
            transactionViewModel.FeeComission = deposittopupcomission;
            transactionViewModel.Amount = finalAmount;
            return transactionViewModel;
        }

        private string GenerateTransactionCode(string txFormat)
        {
            var date = DateTime.UtcNow;
            bool i = true;
            string trxId = string.Empty;
            while (i)
            {
                trxId = GenerateTransactionId.GetTransactionId(txFormat, date);

                var transactionId = _transactionContext.transactionEntities.Where(b => b.TxRef == trxId).FirstOrDefault();
                if (transactionId != null)
                {
                    date = DateTime.UtcNow;
                    i = true;
                }
                else
                {
                    i = false;
                }
            }

            return trxId;
        }

        private async Task FillFisrtTimeDepositGas(WithdrawalGas withdrawalGas)
        {

            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
            await sender.SendMessage(withdrawalGas);
        }

        private async Task TransactionconsumeNotification(TransactionEntity transactionEntity, decimal Amount, string Title, string appName)
        {
            string transactionAmount = transactionEntity.TxSubType.ToLower() == TransactionConstants.fiat.ToLower() ? SetFiat(Amount).ToString("N2", new CultureInfo("en-US")) : SetCrypto(Amount).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            MobileNotification notification = new MobileNotification();
            notification.CustomerId = transactionEntity.CustomerId;
            notification.Message = "Your " + transactionEntity.TxType + " of " + transactionAmount + " " + transactionEntity.TxWallet + " " + TransactionConstants.TransactionHasbeenRejected;
            notification.Title = Title;
            notification.AppName = appName;

            _logger.Information(TransactionConstants.NotificationServiceBusExcutedSuccessfully, notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }

        private async Task TransactionRefundNotification(TransactionEntity transactionEntity, decimal Amount, string Title, string appName)
        {
            string transactionAmount = transactionEntity.TxSubType.ToLower() == TransactionConstants.fiat.ToLower() ? SetFiat(Amount).ToString("N2", new CultureInfo("en-US")) : SetCrypto(Amount).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            MobileNotification notification = new MobileNotification();

            if (appName == "Payments")
            {
                notification.CustomerId = transactionEntity.CustomerId;
                notification.Message = "Payment" + " of " + transactionAmount + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyreceived;
                notification.Title = Title;
                notification.AppName = appName;
            }
            else
            {
                notification.CustomerId = transactionEntity.CustomerId;
                notification.Message = "Your Refund of " + transactionAmount + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyprocessed;
                notification.Title = Title;
                notification.AppName = appName;
            }

            _logger.Information(TransactionConstants.NotificationServiceBusExcutedSuccessfully, notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }

        private async Task TransactionNotification(TransactionEntity transactionEntity, decimal Amount, string Title, string appName)
        {
            string transactionAmount = transactionEntity.TxSubType.ToLower() == TransactionConstants.fiat.ToLower() ? SetFiat(Amount).ToString("N2", new CultureInfo("en-US")) : SetCrypto(Amount).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            MobileNotification notification = new MobileNotification();

            if (appName == "Payments")
            {
                notification.CustomerId = transactionEntity.CustomerId;
                notification.Message = "Payment" + " of " + transactionAmount + " " + transactionEntity.TxWallet + " " + TransactionConstants.hasbeensuccessfullyreceived;
                notification.Title = Title;
                notification.AppName = appName;
            }
            else
            {
                notification.CustomerId = transactionEntity.CustomerId;
                notification.Message = "Your " + transactionEntity.TxType + " of " + transactionAmount + " " + transactionEntity.TxWallet + " " + TransactionConstants.IsApproved;
                notification.Title = Title;
                notification.AppName = appName;
            }

            _logger.Information(TransactionConstants.NotificationServiceBusExcutedSuccessfully, notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }

        private void DepositCrytoComissionCalcuation(ProductsEntity productsEntity, CustomerWallet customerWallet, out TransactionViewModel transactionViewModel, out decimal rateInBase, out decimal price, out string txSource, out string TxSubType, out string TxType, out decimal? depositCoomission)
        {
            transactionViewModel = new TransactionViewModel();
            decimal? oneCoinValueMetaf = 0.0M;
            if (CommonConnection.ExchangeTicker != null)
            {
                ExchangeTicker exchangeTicker = JsonConvert.DeserializeObject<ExchangeTicker>(CommonConnection.ExchangeTicker);
                if (customerWallet.Currency.ToLower() == exchangeTicker.ExchangeCurrency.ToLower())
                {
                    var configurationData = EnvConfiguration.GetValueFromConfiguration(CommonConnection.DBConnection).FirstOrDefault();
                    Common.ViewModel.ConfigurationVm metafConfigurationData = JsonConvert.DeserializeObject<Common.ViewModel.ConfigurationVm>(configurationData.ValueorJson);
                    if (metafConfigurationData.FetchFromExchange == true)
                    {
                        oneCoinValueMetaf = Task.Run(() => MetfaOneCoinValue(customerWallet.Currency)).Result.Value;
                    }
                    else
                    {
                        oneCoinValueMetaf = Convert.ToDecimal(metafConfigurationData.FixedValue);
                    }
                    rateInBase = _providerService.CryptoToFiatConverter("USDT", CommonConnection.BaseCurrency, oneCoinValueMetaf ?? 0.0M);
                }
                else
                {
                    rateInBase = _providerService.CryptoToFiatConverter(customerWallet.Currency, CommonConnection.BaseCurrency, 1);
                }
            }
            else
            {
                rateInBase = _providerService.CryptoToFiatConverter(customerWallet.Currency, CommonConnection.BaseCurrency, 1);
            }
            price = 1;
            //txSource = productsEntity.AppName ?? string.Empty;
            txSource = "Wallets";
            TxSubType = "Crypto";
            TxType = "Deposit";
            depositCoomission = 0;
        }

        private async Task AdminComissionToFB(CustomerEntity customer, CustomerWallet customerWallet, decimal? depositCoomission)
        {
            Guid commissionTransactionId = Guid.NewGuid();

            List<AdminSweepAddress>? sweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);

            _auditLogInsertion.InsertAuditLog(customer.Id, "Exchange", "Deposit", "", "", "", JsonConvert.SerializeObject(sweepAddresses), "we are Calling Admin Address", Guid.Empty);

            var adminSweepAddresses = await Task.Run(() => sweepAddresses.FirstOrDefault(a => a.NetworkId == customerWallet.CoinNetworkId && a.AddressType == "Commission Wallet"));
            if (adminSweepAddresses == null)
            {
                throw new DomainException(TransactionConstants.Admin_SweapAddress_not_found);
            }
            ResponseModel responceModel = _custodianService.Transfer(customer.VaultAccountId, customerWallet.CoinNetworkId, adminSweepAddresses.Address, Convert.ToString(depositCoomission), commissionTransactionId.ToString(), "DEPOSIT SWEEP COMMISSIONS", adminSweepAddresses.VaultId, customerWallet.DfnsCoinNetwork);
            _auditLogInsertion.InsertAuditLog(customer.Id, "Exchange", "Deposit", "", "", "", JsonConvert.SerializeObject(sweepAddresses), "we are Calling Admin Address", Guid.Parse(responceModel.ResponseData));

            TransactionEntity transactionEntity = new();
            transactionEntity.Id = commissionTransactionId;
            transactionEntity.CustomerId = customerWallet.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            string trxId = GenerateTransactionCode("D");
            transactionEntity.TxId = trxId;
            transactionEntity.TxSource = "Exchange";
            transactionEntity.TxType = "Deposit";
            transactionEntity.TxSubType = "Crypto";
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.AccNoOrCryptoAddress = adminSweepAddresses.Address;
            transactionEntity.Network = customerWallet.Network;
            transactionEntity.Price = 1;
            transactionEntity.Volume = depositCoomission;
            transactionEntity.Before = customerWallet.Amount;
            transactionEntity.Amount = depositCoomission;
            transactionEntity.After = customerWallet.Amount - depositCoomission;
            transactionEntity.Comission = depositCoomission;
            transactionEntity.Fee = depositCoomission;
            transactionEntity.Profit = depositCoomission;
            transactionEntity.Remarks = "DEPOSIT SWEEP COMMISSIONS";
            transactionEntity.State = "Comission";
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.CreatedBy = customer.UserName;
            _transactionContext.transactionEntities.Add(transactionEntity);

            _auditLogInsertion.InsertAuditLog(customer.Id, "Exchange", "Deposit", "", "", "", JsonConvert.SerializeObject(sweepAddresses), "After Transaction Comissions Insertion", Guid.Empty);
        }

        private static void FillTransactionViewModel(string sourceAddress, decimal amount, CustomerWalletMaster customerWalletMaster, CustomerWallet customerWallet, TransactionViewModel transactionViewModel)
        {
            transactionViewModel.WalletAddress = sourceAddress;
            transactionViewModel.WalletCode = customerWallet.Currency;
            transactionViewModel.Amount = Convert.ToDecimal(amount);
            transactionViewModel.Network = customerWallet.Network;
            transactionViewModel.CustomerId = customerWalletMaster.CustomerId;
        }

        private void DepositCryptoAmountUpdate(decimal? amount, CustomerWalletMaster customerWalletMaster, CustomerWallet customerWallet, decimal? AfterDiscountCommission)
        {
            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available = customerWalletMaster.Available ?? 0.0M;
                decimal? transactionAmount = Convert.ToDecimal(amount);
                customerWalletMaster.Available += (transactionAmount ?? 0.0M) - (AfterDiscountCommission ?? 0);
                _transactionContext.customerWalletMasters.Update(customerWalletMaster);
            }
            //if (customerWallet != null)
            //{
            //    customerWallet.Amount = customerWallet.Amount ?? 0.0M;
            //    decimal? transactionAmount = Convert.ToDecimal(amount);
            //    customerWallet.Amount += (transactionAmount ?? 0.0M) - (AfterDiscountCommission ?? 0);
            //    _transactionContext.customerWallets.Update(customerWallet);
            //}
        }

        private async Task<(ExchangeTicker?, decimal?)> MetafTopUpConvsertion(TransactionEntity transactionEntityData)
        {
            decimal? oneCoinValueMetaf = 0.0M;
            ExchangeTicker? exchangeTicker = null;
            if (CommonConnection.ExchangeTicker != null)
            {
                exchangeTicker = JsonConvert.DeserializeObject<ExchangeTicker>(CommonConnection.ExchangeTicker);
                if (transactionEntityData?.TxWallet?.ToLower() == exchangeTicker?.ExchangeCurrency?.ToLower())
                {
                    var configurationData = EnvConfiguration.GetValueFromConfiguration(CommonConnection.DBConnection).FirstOrDefault();
                    Common.ViewModel.ConfigurationVm? metafConfigurationData = JsonConvert.DeserializeObject<Common.ViewModel.ConfigurationVm>(configurationData.ValueorJson);
                    if (metafConfigurationData.FetchFromExchange == true)
                    {
                        oneCoinValueMetaf = await MetfaOneCoinValue(transactionEntityData.TxWallet);
                    }
                    else
                    {
                        oneCoinValueMetaf = Convert.ToDecimal(metafConfigurationData.FixedValue);
                    }
                    decimal? finalcardConverion = 1 / oneCoinValueMetaf;
                    return (exchangeTicker, finalcardConverion);
                }
            }
            return (exchangeTicker, oneCoinValueMetaf);
        }

        private async Task<(TransactionEntity, CustomerWallet, CustomerWalletMaster)> ReferralCommission(TransactionEntity customerTopUpTransactionEntity)
        {
            CustomerEntity custRefrralData = new();
            CustomerWallet customerRefrralCryptoWallet = new();
            CustomerWalletMaster customerRefrralCryptoMatserWallet = new();
            TransactionEntity? customerTransactionCryptoData = new();

            customerTransactionCryptoData = await _transactionContext.transactionEntities.Where(a => a.Id == customerTopUpTransactionEntity.DepositRefId).FirstOrDefaultAsync();
            if ((customerTransactionCryptoData.AffilateFee ?? 0.0M) > 0)
            {
                custRefrralData = await _transactionContext.customerEntities.Where(a => a.Id == customerTransactionCryptoData.AffilateCustomerId).FirstOrDefaultAsync();
                if (custRefrralData != null)
                {
                    var custReffralWallets = await (from custwallet in _transactionContext.customerWallets
                                                    join custmasterwallets in _transactionContext.customerWalletMasters
                                                    on custwallet.WalletId equals custmasterwallets.Id
                                                    where custwallet.CustomerId == custRefrralData.Id && custwallet.Currency.ToLower() == customerTransactionCryptoData.TxWallet.ToLower() && custwallet.Network.ToLower() == customerTransactionCryptoData.Network.ToLower()
                                                    select new { custwallet, custmasterwallets }).FirstOrDefaultAsync();
                    customerRefrralCryptoWallet = custReffralWallets?.custwallet;
                    customerRefrralCryptoMatserWallet = custReffralWallets?.custmasterwallets;

                    if (customerRefrralCryptoWallet == null)
                    {
                        AddWallets addWallets = new AddWallets();
                        addWallets.CustomerId = custRefrralData.Id;
                        addWallets.CoinCode = customerTransactionCryptoData.TxWallet;
                        addWallets.NetWork = customerTransactionCryptoData.Network;
                        (customerRefrralCryptoWallet, customerRefrralCryptoMatserWallet) = await AddWalletDepositCrypto(addWallets, "Exchange");
                    }
                    else if (string.IsNullOrEmpty(customerRefrralCryptoWallet?.AccNoOrCryptoAddress))
                    {
                        string? walletAddress = null;
                        await CreateWallet(customerTopUpTransactionEntity.CustomerId.Value, customerRefrralCryptoWallet.Currency, customerRefrralCryptoWallet.Network, customerRefrralCryptoWallet, walletAddress);
                    }
                }
                return (customerTransactionCryptoData, customerRefrralCryptoWallet, customerRefrralCryptoMatserWallet);
            }

            return (customerTransactionCryptoData, customerRefrralCryptoWallet, customerRefrralCryptoMatserWallet);
        }

        private void CustomerWalletCreationByNetwork(CustomerEntity customerEntity, ProductsEntity productsEntity, CustomerWalletMaster memberWalletMaster, CustomerWallet memberWalletEntity, AddWallets addWallets)
        {
            var customerWallet = _transactionContext.customerWallets.Where(k => k.CustomerId == customerEntity.Id && k.Currency == memberWalletMaster.CurrencyCode && k.CurrencyType == "Crypto" && k.Type.ToLower() == productsEntity.Type.ToLower() && k.Network == addWallets.NetWork).FirstOrDefault();
            var WalletAddress = "";

            if (customerWallet == null)
            {
                string responceModel = JsonConvert.DeserializeObject<string>(customerEntity.VaultAccountId);
                string addressandtag = _custodianService.CreateWallet(customerEntity.UserName, responceModel, productsEntity.CoinNetworkId, productsEntity.DfnsCoinNetwork);
                WalletAddress = addressandtag.Split(',').ToList()[0];
                if (string.IsNullOrEmpty(WalletAddress) || WalletAddress == "[]")
                {
                    WalletAddress = GetAssetAddress(customerEntity.VaultAccountId, productsEntity.CoinNetworkId);
                    var addressModel = JsonConvert.DeserializeObject<List<AssetAddressModel>>(WalletAddress);
                    if (addressModel.Count > 0 && addressModel != null)
                    {
                        var address = addressModel.FirstOrDefault();
                        if (address != null && !string.IsNullOrEmpty(address.Address))
                        {
                            WalletAddress = address.Address;
                        }
                    }
                }
                UpdateandInsertWalletAddressToCustonerWallet(productsEntity, memberWalletMaster, memberWalletEntity,/* productConfigurations1,*/ WalletAddress);
            }
            else
            {
                if (string.IsNullOrEmpty(customerWallet.AccNoOrCryptoAddress) || WalletAddress == "[]")
                {
                    WalletAddress = GetAssetAddress(customerEntity.VaultAccountId, productsEntity.CoinNetworkId);
                    var addressModel = JsonConvert.DeserializeObject<List<AssetAddressModel>>(WalletAddress);

                    if (addressModel.Count > 0)
                    {
                        var address = addressModel.FirstOrDefault();
                        if (address != null)
                        {
                            WalletAddress = address.Address;
                            customerWallet.AccNoOrCryptoAddress = WalletAddress;
                            _transactionContext.customerWallets.Add(customerWallet);
                        }
                    }
                }
            }
        }

        private void UpdateandInsertWalletAddressToCustonerWallet(ProductsEntity productsEntity, CustomerWalletMaster memberWalletMaster, CustomerWallet memberWalletEntity, string WalletAddress)
        {
            if (memberWalletMaster.CustomerId == null)
            {
                throw new DomainException(TransactionConstants.Customer_wallet_not_found);
            }
            memberWalletEntity.Id = Guid.NewGuid();
            memberWalletEntity.CustomerId = memberWalletMaster.CustomerId.Value;
            memberWalletEntity.WalletId = memberWalletMaster.Id;
            memberWalletEntity.Network = productsEntity.Network;
            memberWalletEntity.AccNoOrCryptoAddress = WalletAddress;
            memberWalletEntity.CoinNetworkId = productsEntity.CoinNetworkId;
            memberWalletEntity.Amount = 0.0m;
            memberWalletEntity.ProductId = productsEntity.Id;
            memberWalletEntity.Currency = productsEntity.Code;
            memberWalletEntity.Type = productsEntity.Type;
            memberWalletEntity.Provider = productsEntity.Provider;
            memberWalletEntity.Status = (int)RecordStatus.Active;
            memberWalletEntity.State = "Approved";
            memberWalletEntity.CreatedDate = DateTime.UtcNow;
            memberWalletEntity.CurrencyType = productsEntity.CurrencyType;
            memberWalletEntity.Logo = productsEntity.Logo;
            _transactionContext.customerWallets.Add(memberWalletEntity);
        }

        private async Task CreateWallet(Guid customerId, string coinCode, string netWork, CustomerWallet customerWalletsquery, string walletAddress)
        {
            if (string.IsNullOrEmpty(customerWalletsquery.AccNoOrCryptoAddress))
            {
                _logger.Information(WalletConstant.CustomerCreationwithcryptoWallets, walletAddress);
                var cryptoproducts = await _transactionContext.productsEntities.Where(a => a.Code == coinCode && a.Network == netWork).FirstOrDefaultAsync();
                if (cryptoproducts == null)
                {
                    throw new DomainException(TransactionConstants.Products_not_found);
                }
                var customerdetails = _transactionContext.customerEntities.FirstOrDefault(a => a.Id == customerId);
                if (customerdetails != null && !string.IsNullOrEmpty(customerdetails.VaultAccountId))
                {
                    var WalletAddress = string.Empty;

                    var addresss = GetAssetAddress(customerdetails.VaultAccountId, cryptoproducts.CoinNetworkId);
                    var addressModel = JsonConvert.DeserializeObject<List<AssetAddressModel>>(addresss);
                    var address = addressModel.FirstOrDefault();
                    WalletAddress = address?.Address;

                    if (WalletAddress == null)
                    {
                        string? vaultId = JsonConvert.DeserializeObject<string>(customerdetails.VaultAccountId);
                        _logger.Information(WalletConstant.CustomerCreationwithcryptoWalletswithVaultAccountId, vaultId);
                        string addressandtag = _custodianService.CreateWallet(customerdetails.UserName, vaultId, cryptoproducts.CoinNetworkId, cryptoproducts.DfnsCoinNetwork);
                        customerWalletsquery.AccNoOrCryptoAddress = addressandtag.Split(',').ToList()[0];
                        walletAddress = customerWalletsquery.AccNoOrCryptoAddress;
                        customerWalletsquery.AccNoOrCryptoAddress = walletAddress;

                        _logger.Information(WalletConstant.CustomerCreationwithcryptoWalletswithAccNoOrCryptoAddress, customerWalletsquery.AccNoOrCryptoAddress);
                        _transactionContext.customerWallets.Update(customerWalletsquery);
                        _transactionContext.SaveChanges();
                    }
                    else
                    {
                        customerWalletsquery.AccNoOrCryptoAddress = WalletAddress;
                        walletAddress = customerWalletsquery.AccNoOrCryptoAddress;
                        _transactionContext.customerWallets.Update(customerWalletsquery);
                        _transactionContext.SaveChanges();
                    }
                }
            }
        }

        private string GetAssetAddress(string vaultAccountId, string walletname)
        {
            PollySharpService _pollySharpService = new PollySharpService(_logger);
            return _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "Fireblocks/GetAddressofVaultAccount?vaultAccountId=" + vaultAccountId + "&wallet=" + walletname + "").Result;
        }

        private static void DepositTransactionInsertion(string trxId, string txSource, string txRefId, decimal rateInBase, decimal price, TransactionsData depoittransactionsData, decimal? depoitAmount, decimal? finalAmount)
        {
            depoittransactionsData.TxId = trxId;
            depoittransactionsData.RateInBase = rateInBase;
            depoittransactionsData.Price = price;
            depoittransactionsData.TxSource = txSource;
            depoittransactionsData.TxSubType = "Fiat";
            depoittransactionsData.SourceWallet = "Cards";
            depoittransactionsData.TxType = "Deposit";
            depoittransactionsData.comissions = 0.0M;
            depoittransactionsData.status = "Pending";
            depoittransactionsData.txRefId = txRefId;
            depoittransactionsData.Fee = 0.0M;
            depoittransactionsData.depoitAmount = depoitAmount;
            depoittransactionsData.convertedusdamount = finalAmount;
        }

        private void CustomerReferralTransactionInsertion(TransactionEntity customerTransaction, TransactionEntity customerTransactionCryptoData, CustomerWallet customerRefrralWallet, CustomerWalletMaster customerRefrralCryptoMatserWallet, CustomerEntity customerRefrreralData)
        {
            TransactionEntity transactionEntity = new();
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = customerRefrralWallet.CustomerId;
            transactionEntity.CustomerWalletId = customerRefrralWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = GenerateTransactionCode("R");
            transactionEntity.TxRef = Guid.NewGuid().ToString();
            transactionEntity.TxSource = customerRefrralWallet.Type;
            transactionEntity.TxType = "Deposit";
            transactionEntity.TxSubType = "Crypto";
            transactionEntity.TxWallet = customerRefrralWallet.Currency;
            transactionEntity.AccNoOrCryptoAddress = customerRefrralWallet.AccNoOrCryptoAddress;
            transactionEntity.Network = customerRefrralWallet.Network;
            decimal? rateInBase = _providerService.CryptoToFiatConverter(customerRefrralWallet.Currency, CommonConnection.BaseCurrency, 1);
            transactionEntity.RateinBase = rateInBase;
            transactionEntity.Price = 1;
            transactionEntity.Volume = customerTransactionCryptoData.AffilateFee;
            transactionEntity.Before = customerRefrralWallet.Amount;
            transactionEntity.Amount = customerTransactionCryptoData.AffilateFee;
            transactionEntity.After = customerRefrralWallet.Amount + customerTransactionCryptoData.AffilateFee;
            transactionEntity.Comission = 0;
            transactionEntity.Fee = 0;
            transactionEntity.Profit = 0;
            transactionEntity.Remarks = "Referral Commission From  " + customerRefrreralData.FullName;
            transactionEntity.State = "Approved";
            transactionEntity.AdminState = "Approved";
            transactionEntity.Status = 1;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.CreatedBy = "System";
            transactionEntity.TxActionFrom = "Referral";
            transactionEntity.Action = "Referral Commission";
            transactionEntity.IsCompleted = true;
            transactionEntity.SourceWallet = "Crypto Wallet";
            transactionEntity.ProductType = "depositcrypto";
            transactionEntity.TxSource = "Exchange";
            transactionEntity.DepositRefId = customerTransaction.Id;
            transactionEntity.TxTradeNo = customerTransactionCryptoData.Id.ToString();
            _transactionContext.transactionEntities.Add(transactionEntity);

            customerRefrralWallet.Amount += (customerTransactionCryptoData.AffilateFee ?? 0.0M);
            _transactionContext.customerWallets.Update(customerRefrralWallet);
            customerRefrralCryptoMatserWallet.Available += (customerTransactionCryptoData.AffilateFee ?? 0.0M);
            _transactionContext.customerWalletMasters.Update(customerRefrralCryptoMatserWallet);
        }

        private void FillTransactionInsertion(Auth3DsTransaction card3dsTransactions, TransactionEntity transactionEntity, CustomerWallet customerWallet)
        {
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.CustomerId = customerWallet.CustomerId;
            transactionEntity.CustomerId = customerWallet.CustomerId;
            transactionEntity.TxDate = DateTime.UtcNow;
            string trxId = GenerateTransactionCode("D");
            transactionEntity.TxId = trxId;
            transactionEntity.TxRef = card3dsTransactions.card_acceptor_merchant_name;
            transactionEntity.TxSource = customerWallet.Type;
            transactionEntity.TxType = TransactionConstants.ds3Transactions;
            transactionEntity.TxSubType = customerWallet.CurrencyType;
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.AccNoOrCryptoAddress = card3dsTransactions.card_no;
            transactionEntity.Network = customerWallet.Network;
            transactionEntity.RateinBase = 1;
            transactionEntity.Price = 1;
            transactionEntity.Volume = Convert.ToDecimal(card3dsTransactions.txn_amount);
            transactionEntity.Before = customerWallet.Amount;
            transactionEntity.Amount = Convert.ToDecimal(card3dsTransactions.txn_amount);
            transactionEntity.After = customerWallet.Amount + Convert.ToDecimal(card3dsTransactions.txn_amount);
            transactionEntity.Comission = 0;
            transactionEntity.Fee = 0;
            transactionEntity.Profit = 0;
            transactionEntity.Remarks = TransactionConstants.ds3Transactions;
            transactionEntity.State = TransactionConstants.Finished;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.CreatedBy = TransactionConstants.System;
            transactionEntity.TxTradeNo = card3dsTransactions.card_no;
        }

        private void UpdateAmount3dsTransaction(Auth3DsTransaction card3dsTransactions, CustomerWallet customerWallet, CustomerWalletMaster customerWalletMaster)
        {
            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available -= Convert.ToDecimal(card3dsTransactions.txn_amount);
                _transactionContext.customerWalletMasters.Update(customerWalletMaster);
            }
            if (customerWallet != null)
            {
                customerWallet.Amount -= Convert.ToDecimal(card3dsTransactions.txn_amount);
                _transactionContext.customerWallets.Update(customerWallet);
            }
        }

        private void CustomerRefundInsertion(CardTransReq hyperTransactionsData, CustomerWallet customerWallet, TransactionEntity transactionEntity, string txFormat)
        {
            var oneCoinValueinEur = _currencyConversion.CurrencyConverterSecondAPI("EUR", CommonConnection.BaseCurrency, 1, _cache);
            var oneCoinValueinUsd = _currencyConversion.CurrencyConverterSecondAPI("USD", CommonConnection.BaseCurrency, 1, _cache);

            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = customerWallet.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = GenerateTransactionCode(txFormat);
            transactionEntity.TxSource = "Cards";
            transactionEntity.SourceWallet = "Cards";
            transactionEntity.TxType = "Deposit";
            transactionEntity.TxSubType = "Fiat";
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.TxRef = hyperTransactionsData.taskId;
            transactionEntity.AccNoOrCryptoAddress = customerWallet.AccNoOrCryptoAddress;
            transactionEntity.Network = customerWallet.Network;
            decimal? rateInBase = customerWallet.Currency == CommonConnection.BaseCurrency ? oneCoinValueinEur : oneCoinValueinUsd;
            transactionEntity.RateinBase = rateInBase;
            transactionEntity.Price = 1;
            transactionEntity.Volume = Convert.ToDecimal(hyperTransactionsData.amount);
            transactionEntity.Before = customerWallet.Amount;
            transactionEntity.Amount = Convert.ToDecimal(hyperTransactionsData.amount);
            transactionEntity.After = customerWallet.Amount + transactionEntity.Volume;
            transactionEntity.Comission = 0.0M;
            transactionEntity.Fee = 0.0M;
            transactionEntity.Profit = 0.0M;
            transactionEntity.CreatedBy = "System";
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.Action = "consume";
            transactionEntity.TxTradeNo = hyperTransactionsData.taskId;
        }

        private void CustomerConsumeInsertion(CardTransReq hyperTransactionsData, CustomerWallet customerWallet, TransactionEntity transactionEntity, string txFormat)
        {
            CurrencyConversion _currencyConversion = new CurrencyConversion();
            var oneCoinValueinEur = _currencyConversion.CurrencyConverterSecondAPI("EUR", CommonConnection.BaseCurrency, 1, _cache);
            var oneCoinValueinUsd = _currencyConversion.CurrencyConverterSecondAPI("USD", CommonConnection.BaseCurrency, 1, _cache);

            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = customerWallet.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = GenerateTransactionCode(txFormat);
            transactionEntity.TxSource = "Cards";
            transactionEntity.SourceWallet = "Cards";
            transactionEntity.TxType = "Deposit";
            transactionEntity.TxSubType = "Fiat";
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.TxRef = hyperTransactionsData.taskId;
            transactionEntity.AccNoOrCryptoAddress = customerWallet.AccNoOrCryptoAddress;
            transactionEntity.Network = customerWallet.Network;
            decimal? rateInBase = customerWallet.Currency == CommonConnection.BaseCurrency ? oneCoinValueinEur : oneCoinValueinUsd;
            transactionEntity.RateinBase = rateInBase;
            transactionEntity.Price = 1;
            transactionEntity.Volume = Convert.ToDecimal(hyperTransactionsData.amount);
            transactionEntity.Before = customerWallet.Amount;
            transactionEntity.Amount = Convert.ToDecimal(hyperTransactionsData.amount);
            transactionEntity.After = customerWallet.Amount - transactionEntity.Volume;
            transactionEntity.Comission = 0.0M;
            transactionEntity.Fee = 0.0M;
            transactionEntity.Profit = 0.0M;
            transactionEntity.CreatedBy = "System";
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.Action = "consume";
            transactionEntity.TxTradeNo = hyperTransactionsData.taskId;
        }

        private static string BuySellAmountTransactions(string type, string txsubtype, decimal? amount, decimal? volume)
        {
            string Amount = "";
            if (type.ToLower() == TransactionConstants.sell)
            {
                Amount = SetCrypto(volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + "/" + SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else if (type.ToLower() == TransactionConstants.buy)
            {
                Amount = SetCrypto(volume ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + "/" +
                          SetFiat(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else
            {
                Amount = txsubtype == "Fiat" ? SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            return Amount;
        }

        private static string AmountTransactions(string type, string txsubtype, decimal? amount, decimal? volume)
        {
            string Amount = "";
            if (type.ToLower() == TransactionConstants.sell)
            {
                Amount = SetCrypto(volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else if (type.ToLower() == TransactionConstants.buy)
            {
                Amount = SetFiat(volume ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else if (type.ToLower() == TransactionConstants.swap)
            {
                Amount = SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + "/" +
                          SetCrypto(volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else if (type.ToLower() == TransactionConstants.deposit || type.ToLower() == TransactionConstants.withdraw)
            {
                if (type.ToLower() == TransactionConstants.deposit && txsubtype.ToLower() == TransactionConstants.fiat)
                {
                    Amount = SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
                if (type.ToLower() == TransactionConstants.deposit && txsubtype.ToLower() == TransactionConstants.crypto)
                {
                    Amount = SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
                if (type.ToLower() == TransactionConstants.deposit &&
                    txsubtype.ToLower() != TransactionConstants.crypto &&
                    txsubtype.ToLower() != TransactionConstants.fiat)
                {
                    Amount = SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
                else if (type.ToLower() == TransactionConstants.withdraw && txsubtype.ToLower() == TransactionConstants.fiat)
                {
                    Amount = SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
                else if (type.ToLower() == TransactionConstants.withdraw && txsubtype.ToLower() == TransactionConstants.crypto)
                {
                    Amount = SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
                }
            }
            else
            {
                Amount = SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            return Amount;
        }



        #endregion Private Methods


        public async Task<string> AMLRiskScoreUpdate(AmlServiceBusModelDto aMLServiceBusModelDto)
        {

            try
            {
                _logger.Information("AMLRiskScoreUpdate Excution Stareted");
                RiskscoreResponseDto riskscoreResponseDto = new();
                CryptoSweepingEntity cryptoSweeping = null;
                bool noficationSend = false;

                var client = new RestClient(CommonConnection.IntegrationURL + "api/v1/Common/AMLRiskScoreUpdate");
                _logger.Information("AMLRiskScoreUpdate Interration  Api Method");


                //var request = new RestRequest();
                var request = new RestRequest();
                request.Method = Method.Post;
                request.AddHeader("content-type", "application/json");
                var body = JsonConvert.SerializeObject(new
                {
                    transactionId = aMLServiceBusModelDto.TransactionId,
                    asset = aMLServiceBusModelDto.Asset,
                    address = aMLServiceBusModelDto.Address,
                    direction = aMLServiceBusModelDto.Direction,
                    type = aMLServiceBusModelDto.Direction,
                    txHash = aMLServiceBusModelDto.TxHash
                });
                _logger.Information("AMLRiskScoreUpdate Request Sending", body);
                request.AddParameter("application/json", body, ParameterType.RequestBody);

                var response = await client.ExecuteAsync<RiskscoreResponseDto>(request);
                _logger.Information("AMLRiskScoreUpdate Rquest Compldted", response);
                if (response.IsSuccessful && response.Data != null)
                {
                    riskscoreResponseDto = response.Data;

                    await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "AMLRiskScoreUpdate Method Request Came", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step1- AMLRiskScore", Guid.Empty, _logger, _configuration);

                    if (aMLServiceBusModelDto.Direction.Equals("payee", StringComparison.OrdinalIgnoreCase))
                    {
                        _logger.Information(TransactionConstants.AMLRiskScoreUpdate_Method_Direction_Is_Payee);
                        riskscoreResponseDto.Riskscore = (riskscoreResponseDto.Riskscore ?? 0) * 100;

                        await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Payee AML Response", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step2- AMLRiskScore", Guid.Empty, _logger, _configuration);
                        var payeeEntity = await _transactionContext.payeeAccounts.Where(x => x.Id == aMLServiceBusModelDto.TransactionId).FirstOrDefaultAsync();
                        if (riskscoreResponseDto.Status.ToLower() == "success" && riskscoreResponseDto.Riskscore <= CommonConnection.RiskScore)
                        {
                            _logger.Information(TransactionConstants.AMLRiskScoreUpdate_Method_Direction_Is_Payee_AML_Success);

                            await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Payee AML Success", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step3- AMLRiskScore", Guid.Empty, _logger, _configuration);
                            PayeeAccountsDetailsEntity payeeAccountsDetails = new();
                            if (payeeEntity != null)
                            {
                                //if (payeeEntity.CurrencyType?.ToLower() == "crypto")
                                //{
                                //    payeeEntity.WhiteListState = (payeeEntity.PaymentType != null) && (payeeEntity.PaymentType.ToLower() == "Self".ToLower() || payeeEntity.PaymentType.ToLower() == "Sathoshi Test".ToLower()) ? "Unverified" : "Approved";
                                //}
                                payeeEntity.WhiteListState = "Approved";
                                payeeEntity.Status = RecordStatus.Active;
                                payeeEntity.AMLStatus = "Approved";
                                payeeEntity.RiskScore = riskscoreResponseDto.Riskscore;
                                payeeEntity.AMLProvider = riskscoreResponseDto.Provider;
                                await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML Payee Entity", "AML Payee Update", "", "", "", JsonConvert.SerializeObject(payeeEntity), "Step4- PayeeUpdate", Guid.Empty, _logger, _configuration);

                                _transactionContext.payeeAccounts.Update(payeeEntity);
                                //if (CommonConnection.IsOnlyWhitelistAddresses == "true")
                                //{
                                //    ExternalWalletResponseDto externalWallet = new();

                                //    externalWallet = await ExternalWalletRegistration(payeeEntity);
                                //    if (externalWallet != null)
                                //    {
                                //        await ExternalWallets(payeeEntity, externalWallet, payeeAccountsDetails);
                                //    }
                                //    payeeAccountsDetails.ProviderRefId = externalWallet.Id;
                                //    _transactionContext.payeeAccountsDetailsEntities.Add(payeeAccountsDetails);

                                //}
                                InsertRegMetadata(payeeEntity.AccNoorWalletAddress, payeeEntity.Id, "Payee", riskscoreResponseDto, riskscoreResponseDto.Status);
                            }
                        }
                        else if ((riskscoreResponseDto.Riskscore > CommonConnection.RiskScore &&
                           (riskscoreResponseDto.Status.Equals("success", StringComparison.OrdinalIgnoreCase) ||
                           riskscoreResponseDto.Status.Equals("pending", StringComparison.OrdinalIgnoreCase))) ||
                           riskscoreResponseDto.Status.Equals("failed", StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.Information(TransactionConstants.AMLRiskScoreUpdate_Method_Direction_Is_Payee_AML_Rejected);

                            await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Payee AML Failed Due to heavy risk Score", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step4- AMLRiskScore", Guid.Empty, _logger, _configuration);

                            if (payeeEntity != null)
                            {
                                payeeEntity.WhiteListState = "Rejected";
                                payeeEntity.RejectReason = "AML Rejected";
                                payeeEntity.AMLStatus = "Rejected";
                                payeeEntity.RiskScore = riskscoreResponseDto.Riskscore;
                                payeeEntity.AMLProvider = riskscoreResponseDto.Provider;
                                _transactionContext.payeeAccounts.Update(payeeEntity);
                                InsertRegMetadata(payeeEntity.AccNoorWalletAddress, payeeEntity.Id, "Payee", riskscoreResponseDto, riskscoreResponseDto.Status);
                            }
                        }
                        else if (riskscoreResponseDto.Status.ToLower() == "pending" && riskscoreResponseDto.Riskscore <= CommonConnection.RiskScore)
                        {
                            _logger.Information(TransactionConstants.AMLRiskScoreUpdate_Method_Direction_Is_Payee_AML_Pending);

                            await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Payee AML Is Pending", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step5- AMLRiskScore", Guid.Empty, _logger, _configuration);

                            if (payeeEntity != null)
                            {
                                payeeEntity.WhiteListState = "Pending";
                                payeeEntity.AMLStatus = "Pending";
                                payeeEntity.RiskScore = riskscoreResponseDto.Riskscore;
                                payeeEntity.AMLProvider = riskscoreResponseDto.Provider;
                                _transactionContext.payeeAccounts.Update(payeeEntity);
                                InsertRegMetadata(payeeEntity.AccNoorWalletAddress, payeeEntity.Id, "Payee", riskscoreResponseDto, riskscoreResponseDto.Status);
                            }
                        }
                        await _transactionContext.SaveChangesAsync();

                        string notificationMessage = string.Empty;
                        string notificationTitle = string.Empty;
                        string currencyType = string.Empty;
                        string emailTemplateType = string.Empty;
                        string tableTemplateTitle = $"Payee {currencyType}";
                        if (payeeEntity.WhiteListState != null)
                        {
                            var state = payeeEntity.WhiteListState.Trim();
                            currencyType = payeeEntity.CurrencyType?.Trim().ToLower() == "fiat" ? "Fiat" : "Crypto";

                            switch (state.ToLower())
                            {
                                case "pending":
                                    notificationTitle = "Payee Pending";
                                    notificationMessage = $"Your {payeeEntity.CurrencyType} payee status has been set to {state}.";
                                    emailTemplateType = "Pending";
                                    break;

                                case "approved":
                                    notificationTitle = "Payee Approved";
                                    notificationMessage = $"Your {payeeEntity.CurrencyType} payee has been {state} successfully.";
                                    emailTemplateType = "Approved";
                                    break;

                                case "rejected":
                                    notificationTitle = "Payee Rejected";
                                    notificationMessage = $"The {payeeEntity.CurrencyType} payee request has been {state}.";
                                    emailTemplateType = "Rejected";
                                    break;
                            }
                        }

                        if (!string.IsNullOrEmpty(notificationMessage))
                        {
                            Nofitications.SendNofitications(payeeEntity.CustomerId, notificationTitle, notificationMessage, CommonConstants.Exchange, "Customer");
                        }

                        EmailNotifications.NotificationServiceBus(payeeEntity.Id, payeeEntity.CustomerId, $"Payee {currencyType}", tableTemplateTitle, emailTemplateType, _configuration, _logger);
                        return "Success";
                    }

                    var transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == aMLServiceBusModelDto.TransactionId);
                    if (transaction != null)
                    {
                        var customer = await _transactionContext.customerEntities.FirstOrDefaultAsync(x => x.Id == transaction.CustomerId);
                        //  var wallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletId);
                        var wallet = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletMasterId);
                        if (wallet != null)
                        {
                            if (aMLServiceBusModelDto.Direction.Equals("deposit", StringComparison.OrdinalIgnoreCase))
                            {
                                riskscoreResponseDto.Riskscore = (riskscoreResponseDto.Riskscore ?? 0) * 100;
                                await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Deposit AML Response", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step2- AMLRiskScore", Guid.Empty, _logger, _configuration);
                                if (riskscoreResponseDto.Status.ToLower() == "success" && riskscoreResponseDto.Riskscore <= CommonConnection.RiskScore)
                                {
                                    await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Deposit AML Success", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step3- AMLRiskScore", Guid.Empty, _logger, _configuration);

                                    await WalletAmountAdded(transaction);
                                    transaction.AdminState = "Approved";
                                    transaction.State = "Approved";
                                    transaction.Remarks = "Deposit Completed";
                                    TransactionFillData(riskscoreResponseDto, transaction);
                                    _transactionContext.transactionEntities.Update(transaction);
                                    var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == transaction.Id && a.Action == "AML Approval").FirstOrDefaultAsync();
                                    if (activity != null)
                                    {
                                        activity.Status = "Completed";
                                        _transactionContext.ActivityEntities.Update(activity);
                                    }
                                    await _transactionContext.SaveChangesAsync();

                                    await customerLevelBonusServiceBus(transaction);

                                    if (transaction != null)
                                    {
                                        Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, TransactionConstants.DepositCrypto, $"Your {transaction.TxType.ToLower()} of {SetCrypto(transaction.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {TransactionConstants.IsApproved}", TransactionConstants.Exchange, CommonConstants.Customer);
                                        EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Trasaction", "DepositCrypto", transaction.State, _configuration, _logger);
                                    }

                                    var transactionMinimumFee = JsonConvert.DeserializeObject<List<MinimumTransactionFee>>(CommonConnection.TransactionMinimumFee);
                                    var depositCryptoMinimum = transactionMinimumFee.Where(a => a.TransactionType == "DepositCryptoMinFee").FirstOrDefault();
                                    if (Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(transaction.Amount))
                                    {
                                        List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);

                                        var sweepAddress = adminSweepAddresses.Where(a => a.AddressType == "CardCollectionVault" && a.Coin.ToUpper() == transaction.TxWallet.ToUpper() && a.NetWork == transaction.Network).FirstOrDefault();

                                        CryptoSweepingEntity cryptoSweepingEntity = new();
                                        cryptoSweepingEntity.Id = Guid.NewGuid();
                                        cryptoSweepingEntity.CustomerId = transaction.CustomerId;
                                        cryptoSweepingEntity.TransactionId = transaction.Id;
                                        cryptoSweepingEntity.Amount = transaction.Volume;
                                        cryptoSweepingEntity.SourceVaultAccountId = customer?.VaultAccountId;
                                        // cryptoSweepingEntity.SourceAddress = wallet.AccNoOrCryptoAddress;
                                        cryptoSweepingEntity.SourceAddress = transaction.AccNoOrCryptoAddress;
                                        cryptoSweepingEntity.DestinationAddress = sweepAddress.Address;
                                        cryptoSweepingEntity.DestinationVaultId = sweepAddress.VaultId;
                                        cryptoSweepingEntity.WalletCode = transaction.TxWallet;
                                        cryptoSweepingEntity.Network = transaction.Network;
                                        cryptoSweepingEntity.CoinNetworkId = sweepAddress.NetworkId;
                                        cryptoSweepingEntity.State = "Submitted";
                                        cryptoSweepingEntity.CreatedDate = DateTime.UtcNow;
                                        cryptoSweepingEntity.CreatedBy = transaction.CreatedBy;
                                        cryptoSweepingEntity.IsGasFilled = false;
                                        cryptoSweepingEntity.Remarks = "Sweeping from " + cryptoSweepingEntity.SourceVaultAccountId + " to " + cryptoSweepingEntity.DestinationAddress;

                                        _transactionContext.cryptoSweepingEntities.Add(cryptoSweepingEntity);
                                        cryptoSweeping = cryptoSweepingEntity;
                                    }
                                    InsertRegMetadata(transaction.TxRef, transaction.Id, "Deposit", riskscoreResponseDto, riskscoreResponseDto.Status);
                                }
                                else if ((riskscoreResponseDto.Riskscore > CommonConnection.RiskScore &&
                                    (riskscoreResponseDto.Status.Equals("success", StringComparison.OrdinalIgnoreCase) ||
                                    riskscoreResponseDto.Status.Equals("pending", StringComparison.OrdinalIgnoreCase))) ||
                                    riskscoreResponseDto.Status.Equals("failed", StringComparison.OrdinalIgnoreCase))
                                {
                                    await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Deposit AML Failed Due to heavy risk Score", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step4- AMLRiskScore", Guid.Empty, _logger, _configuration);

                                    transaction.State = "Pending";
                                    transaction.AdminState = "Pending";
                                    transaction.Remarks = "Deposit Pending due to AML fail.";
                                    TransactionFillData(riskscoreResponseDto, transaction);
                                    _transactionContext.transactionEntities.Update(transaction);
                                    var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == transaction.Id && a.Action == "AML Approval").FirstOrDefaultAsync();
                                    if (activity != null)
                                    {
                                        activity.Status = "Rejected";
                                        _transactionContext.ActivityEntities.Update(activity);
                                    }
                                    await _transactionContext.SaveChangesAsync();

                                    if (transaction != null)
                                    {
                                        Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, TransactionConstants.DepositCrypto, $"Your {transaction.TxType.ToLower()} of {SetCrypto(transaction.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {TransactionConstants.IsPending}", TransactionConstants.Exchange, CommonConstants.Customer);
                                        EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Trasaction", "DepositCrypto", transaction.State, _configuration, _logger);
                                    }

                                    InsertRegMetadata(transaction.TxRef, transaction.Id, "Deposit", riskscoreResponseDto, "Failed");
                                }
                                else if (riskscoreResponseDto.Status.ToLower() == "pending" && riskscoreResponseDto.Riskscore <= CommonConnection.RiskScore)
                                {
                                    await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Deposit AML Is Pending", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step5- AMLRiskScore", Guid.Empty, _logger, _configuration);

                                    transaction.State = "Pending";
                                    transaction.AdminState = "Pending";
                                    TransactionFillData(riskscoreResponseDto, transaction);
                                    _transactionContext.transactionEntities.Update(transaction);
                                    InsertRegMetadata(transaction.TxRef, transaction.Id, "Deposit", riskscoreResponseDto, riskscoreResponseDto.Status);

                                }
                            }
                            //WITHDRAW
                            else if (aMLServiceBusModelDto.Direction.Equals("withdraw", StringComparison.OrdinalIgnoreCase))
                            {
                                riskscoreResponseDto.Riskscore = (riskscoreResponseDto.Riskscore ?? 0) * 100;
                                await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Withdraw AML Response", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step2- AMLRiskScore", Guid.Empty, _logger, _configuration);

                                if (riskscoreResponseDto.Status.ToLower() == "success" && riskscoreResponseDto.Riskscore <= CommonConnection.RiskScore)
                                {
                                    await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Withdraw AML Success", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step3- AMLRiskScore", Guid.Empty, _logger, _configuration);

                                    ApprovalClass? approvaladminconguration = JsonConvert.DeserializeObject<ApprovalClass>(CommonConnection.AdminApprovals);

                                    if (approvaladminconguration?.IsCryptoWithdrawAdminApprovalRequired == null || approvaladminconguration?.IsCryptoWithdrawAdminApprovalRequired == false)
                                    {
                                        transaction.AdminState = "Approved";
                                    }
                                    transaction.State = "Pending";
                                    TransactionFillData(riskscoreResponseDto, transaction);
                                    var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == transaction.Id && a.Action == "AML Approval").FirstOrDefaultAsync();
                                    if (activity != null)
                                    {
                                        activity.Status = "Completed";
                                        _transactionContext.ActivityEntities.Update(activity);
                                    }

                                    _transactionContext.transactionEntities.Update(transaction);
                                    InsertRegMetadata(transaction.TxRef, transaction.Id, "Withdraw", riskscoreResponseDto, riskscoreResponseDto.Status);

                                    Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, TransactionConstants.WithdrawCrypto, $"Your {transaction.TxType.ToLower()} of {SetCrypto(transaction.Volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {TransactionConstants.IsPending}", TransactionConstants.Exchange, CommonConstants.Customer);
                                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Transaction", "WithdrawCrypto", transaction.State, _configuration, _logger);
                                }
                                else if ((riskscoreResponseDto.Riskscore > CommonConnection.RiskScore &&
                                   (riskscoreResponseDto.Status.Equals("success", StringComparison.OrdinalIgnoreCase) ||
                                   riskscoreResponseDto.Status.Equals("pending", StringComparison.OrdinalIgnoreCase))) ||
                                   riskscoreResponseDto.Status.Equals("failed", StringComparison.OrdinalIgnoreCase))
                                {
                                    await _auditLogInsertion.InsertAuditLog(transaction.CustomerId, "AML", "Withdraw AML Failed Due to heavy risk Score", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step4- AMLRiskScore", aMLServiceBusModelDto.TransactionId, _logger, _configuration);

                                    var walletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletMasterId);
                                    if (walletMaster != null)
                                    {
                                        walletMaster.Available += transaction.Volume;
                                        _transactionContext.customerWalletMasters.Update(walletMaster);

                                        //wallet.Amount += transaction.Volume;
                                        //_transactionContext.customerWallets.Update(wallet);
                                    }

                                    transaction.Remarks = "Withdraw rejected due to AML fail.";
                                    transaction.State = "Rejected";
                                    transaction.AdminState = "Rejected";
                                    TransactionFillData(riskscoreResponseDto, transaction);
                                    var activity = await _transactionContext.ActivityEntities.Where(a => a.TypeId == transaction.Id && a.Action == "AML Approval").FirstOrDefaultAsync();
                                    if (activity != null)
                                    {
                                        activity.Status = "Rejected";
                                        _transactionContext.ActivityEntities.Update(activity);
                                    }
                                    _transactionContext.transactionEntities.Update(transaction);
                                    InsertRegMetadata(transaction.TxRef, transaction.Id, "Withdraw", riskscoreResponseDto, riskscoreResponseDto.Status);
                                    noficationSend = true;
                                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Transaction", "WithdrawCrypto", transaction.State, _configuration, _logger);
                                }
                                else if (riskscoreResponseDto.Status.ToLower() == "pending" && riskscoreResponseDto.Riskscore <= CommonConnection.RiskScore)
                                {
                                    await _auditLogInsertion.InsertAuditLog(aMLServiceBusModelDto.TransactionId, "AML", "Withdraw AML Is Pending", "", "", "", JsonConvert.SerializeObject(riskscoreResponseDto), "Step5- AMLRiskScore", Guid.Empty, _logger, _configuration);

                                    transaction.State = "Pending";
                                    transaction.AdminState = "Pending";
                                    TransactionFillData(riskscoreResponseDto, transaction);
                                    _transactionContext.transactionEntities.Update(transaction);
                                    InsertRegMetadata(transaction.TxRef, transaction.Id, "Withdraw", riskscoreResponseDto, riskscoreResponseDto.Status);
                                    Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, TransactionConstants.WithdrawCrypto, $"Your {transaction.TxType.ToLower()} of {SetCrypto(transaction.Volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {TransactionConstants.IsPending}", TransactionConstants.Exchange, CommonConstants.Customer);
                                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Transaction", "WithdrawCrypto", transaction.State, _configuration, _logger);
                                }
                            }

                            await _transactionContext.SaveChangesAsync();

                            if (aMLServiceBusModelDto.Direction.ToLower() == "withdraw")
                            {
                                if (noficationSend && transaction != null && transaction.Volume.HasValue && transaction.Volume.Value > 0)
                                {
                                    var message = "has been rejected";
                                    Nofitications.SendNofitications(transaction.CustomerId.Value, transaction.TXActionType, $"Your {transaction.TxType.ToLower()} of {SetCrypto(transaction.Volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {message}", TransactionConstants.Exchange, CommonConstants.Customer);

                                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Trasaction", "WithdrawCrypto", transaction.State, _configuration, _logger);
                                }
                                if (transaction.State.ToLower() == "pending")
                                {
                                    List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);

                                    var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "WithdrawVault" && a.Coin.ToUpper() == transaction.TxWallet.ToUpper() && a.NetWork == transaction.Network);

                                    WithdrawalGas withdrawalGas = new();
                                    withdrawalGas.ValutId = collectionVault.VaultId;
                                    withdrawalGas.WalletAddress = collectionVault.Address;
                                    withdrawalGas.NetWork = collectionVault.NetWork;
                                    withdrawalGas.TransactionId = transaction.Id;
                                    await FillFisrtTimeDepositGas(withdrawalGas);
                                }
                            }

                            if (aMLServiceBusModelDto.Direction.Equals("deposit", StringComparison.OrdinalIgnoreCase) && (transaction.State.ToLower() == "approved" || transaction.State.ToLower() == "rejected"))
                            {
                                var transactionMinimumFee = JsonConvert.DeserializeObject<List<MinimumTransactionFee>>(CommonConnection.TransactionMinimumFee);
                                var depositCryptoMinimum = transactionMinimumFee.Where(a => a.TransactionType == "DepositCryptoMinFee").FirstOrDefault();
                                if (Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(transaction.Amount))
                                {
                                    var message = transaction.State.ToLower() == "approved" ? TransactionConstants.hasbeensuccessfullyprocessed : "has been rejected";


                                    Nofitications.SendNofitications(transaction.CustomerId.Value, transaction.TXActionType, $"Your {transaction.TxType.ToLower()} of {SetCrypto(transaction.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {message}", TransactionConstants.Exchange, CommonConstants.Customer);
                                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Trasaction", "DepositCrypto", transaction.State, _configuration, _logger);

                                    await TransactionNotification(transaction, transaction.Amount ?? 0.0M, TransactionConstants.DepositCrypto, "Vaults");

                                    if (transaction.State.ToLower() == "approved")
                                    {
                                        WithdrawalGas withdrawalGas = new();
                                        withdrawalGas.ValutId = cryptoSweeping.SourceVaultAccountId;
                                        withdrawalGas.WalletAddress = cryptoSweeping.SourceAddress;
                                        withdrawalGas.NetWork = cryptoSweeping.Network;
                                        withdrawalGas.TransactionId = cryptoSweeping.TransactionId;
                                        await FillFisrtTimeDepositGas(withdrawalGas);
                                    }
                                }
                            }
                            return "Success";
                        }
                    }
                }
                else
                {
                    _logger.Error("Aml RestClient Failed.", response.Content);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return "Transaction Not Found";
        }

        private async Task<CustomerWalletMaster> WalletAmountAdded(TransactionEntity transaction)
        {
            //var wallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletId);
            //if (wallet != null)
            //{
            var walletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletMasterId);
            if (walletMaster != null)
            {
                walletMaster.Available += transaction.Amount;
                _transactionContext.customerWalletMasters.Update(walletMaster);

                //wallet.Amount += transaction.Amount;
                //_transactionContext.customerWallets.Update(wallet);
            }
            //}

            //return wallet;

            return walletMaster;
        }


        private static void TransactionFillData(RiskscoreResponseDto riskscoreResponseDto, TransactionEntity transaction)
        {
            transaction.AMLStatus = riskscoreResponseDto.Status.ToLower() switch
            {
                "success" => "Approved",
                "pending" => "Pending",
                "failed" => "Rejected",
                _ => riskscoreResponseDto.Status
            };
            if (riskscoreResponseDto.Riskscore > CommonConnection.RiskScore)
            {
                transaction.AMLStatus = "Rejected";
            }
            transaction.RiskScore = riskscoreResponseDto.Riskscore;
            transaction.AMLProvider = riskscoreResponseDto.Provider;
        }

        private void InsertRegMetadata(string addressOrHash, Guid id, string docType, RiskscoreResponseDto response, string status)
        {
            string cleanedJson = string.Empty;
            try
            {
                if (response.Json is string jsonString)
                {
                    cleanedJson = JsonConvert.DeserializeObject<string>(jsonString);
                }
                else
                {
                    cleanedJson = JsonConvert.SerializeObject(response.Json);
                }
            }
            catch
            {
                cleanedJson = JsonConvert.SerializeObject(response.Json);
            }

            RegMetadataEntity regMetadataEntity = new RegMetadataEntity()
            {
                Id = Guid.NewGuid(),
                DocId = id,
                DocType = docType,
                AddressorHash = addressOrHash,
                ProviderId = response.Uid,
                Provider = response.Provider,
                State = status,
                Riskscore = (response.Riskscore ?? 0),
                PdfReport = response.PdfReport,
                ResponseJson = cleanedJson,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "System"
            };
            _transactionContext.RegMetadataEntities.Add(regMetadataEntity);
        }


        public async Task<string> GetTransactionRiskScoreByTxId(Guid id, string provider, string screenName)
        {
            _logger.Verbose(TransactionConstants.GetTransactionRiskScore_Method_Executed_Started);
            _logger.Debug(TransactionConstants.GetTransactionRiskScore_Method_Executed_Started);

            string? result = null;
            provider = provider.ToLower();
            screenName = screenName.ToLower();

            if (screenName == "payee")
            {
                result = await (from payee in _transactionContext.payeeAccounts.AsQueryable()
                                join reg in _transactionContext.RegMetadataEntities on payee.Id equals reg.DocId
                                where payee.Id == id && payee.AMLProvider.ToLower() == provider
                                select reg.ResponseJson).FirstOrDefaultAsync();
            }
            else if (screenName == "transaction")
            {
                result = await (from trans in _transactionContext.transactionEntities.AsQueryable()
                                join reg in _transactionContext.RegMetadataEntities on trans.Id equals reg.DocId
                                where trans.Id == id && trans.AMLProvider.ToLower() == provider
                                select reg.ResponseJson).FirstOrDefaultAsync();
            }

            _logger.Information(TransactionConstants.GetTransactionRiskScore_Method_Executed_Successfully);
            return result ?? string.Empty;
        }

        public async Task<CustomerTransactionKPI> CustomerKPI(Guid? customerId = null)
        {
            CustomerTransactionKPI customerTransactionKPI = new();

            var customerTransactionsData = await _transactionContext.transactionEntities.Where(a => customerId == null || a.CustomerId == customerId).ToListAsync();
            if (customerTransactionsData.Count > 0)
            {
                customerTransactionKPI.TotalTransactionCount = customerTransactionsData.Count();
                customerTransactionKPI.TotalTransactionCount = customerTransactionsData.Where(a => a.AMLStatus?.ToLower() == "rejected").Count();
                customerTransactionKPI.TotalTransactioApprovedCount = customerTransactionsData.Where(a => a.State?.ToLower() == "approved").Count();
                customerTransactionKPI.TotalRiskScoreAverage = customerTransactionsData.Count > 0 ? SetCrypto(customerTransactionsData.Average(a => a.RiskScore) ?? 0.0M) : 0.0M;
            }
            else
            {
                customerTransactionKPI.TotalTransactionCount = 0;
                customerTransactionKPI.TotalTransactioApprovedCount = 0;
                customerTransactionKPI.TotalTransactionRejectedCount = 0;
                customerTransactionKPI.TotalRiskScoreAverage = 0.0M;
            }
            return customerTransactionKPI;
        }

        public async Task ActivityFillgas(WithdrawalGas withdrawalGas)
        {
            var sender = new SBPublisher(_configuration, _logger, _configuration.GetValue<string>("fillgasfee:ServiceBusPublisher"), _configuration.GetValue<string>("fillgasfee:ServiceBusTopic"));

            await sender.SendMessage(withdrawalGas);
        }

        public Task<CustomerTransactionKPI> CustomerKPI(Guid customerId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ChangeBankStatus(string payload)
        {
            if (!string.IsNullOrEmpty(payload) && payload.Contains("VIRTUAL_ACCOUNT.UPDATED"))
            {
                var virtualAccountPayload = JsonConvert.DeserializeObject<VirtualAccountPayload>(payload);

                if (virtualAccountPayload != null)
                {
                    if (virtualAccountPayload.data.status == "ACTIVE")
                    {
                        var bankAccount = await _transactionContext.customerWallets
                            .FirstOrDefaultAsync(x => x.BankVAId == virtualAccountPayload.data.id);

                        if (bankAccount != null)
                        {
                            var transaction = await _transactionContext.transactionEntities.Where(x => x.TypeId == bankAccount.Id).OrderByDescending(x => x.CreatedDate).FirstOrDefaultAsync();
                            bankAccount.BankStatus = "Approved";
                            bankAccount.ModifiedDate = DateTime.UtcNow;
                            if (virtualAccountPayload.data.bankDetails != null)
                            {
                                bankAccount.AccNoOrCryptoAddress = virtualAccountPayload.data.bankDetails.AccountNumber;
                                bankAccount.BIC = virtualAccountPayload.data.bankDetails.Bic;
                                bankAccount.BankDetails = JsonConvert.SerializeObject(virtualAccountPayload.data.bankDetails);
                            }

                            _transactionContext.customerWallets.Update(bankAccount);
                            await _transactionContext.SaveChangesAsync();
                            if (transaction != null)
                            {
                                await customerLevelBonusServiceBus(transaction);
                            }

                            Nofitications.SendNofitications(bankAccount.CustomerId, "Account Creation", $"Your {bankAccount.Currency}  account has been successfully created.", "Banks", "");
                            EmailNotifications.NotificationServiceBus(bankAccount.Id, bankAccount.CustomerId, CommonConstants.Banks, CommonConstants.AccountCreation, CommonConstants.Approved, _configuration, _logger);
                            RegisterPayeesOnBankDto registerPayeesOnBankDto = new RegisterPayeesOnBankDto();
                            registerPayeesOnBankDto.CustomerId = bankAccount.CustomerId;
                            registerPayeesOnBankDto.CustomerWalletId = bankAccount.Id;
                            var serviceBusClient = _configuration.GetSection("PayeesBankAccount:ServiceBusPublisher").Value;
                            var serviceBusTopic = _configuration.GetSection("PayeesBankAccount:ServiceBusTopic").Value;
                            if (serviceBusClient != null && serviceBusTopic != null)
                            {
                                SBPublisher senders = new SBPublisher(_configuration, _logger, serviceBusClient, serviceBusTopic);
                                await senders.SendMessage(registerPayeesOnBankDto);
                            }

                            return true;
                        }
                    }
                    else if (virtualAccountPayload.data.status == "ACTIVATION_FAILED")
                    {
                        var customerWallet = await _transactionContext.customerWallets
                            .FirstOrDefaultAsync(x => x.BankVAId == virtualAccountPayload.data.id);

                        var transaction = await _transactionContext.transactionEntities.Where(x => x.TypeId == customerWallet.Id).OrderByDescending(x => x.CreatedDate).FirstOrDefaultAsync();

                        var paidCustomerWallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletId);

                        await AccountCreationReject(customerWallet, transaction, paidCustomerWallet);
                    }
                }
            }
            return false;
        }
        private async Task AccountCreationReject(CustomerWallet customerWallet, TransactionEntity transaction, CustomerWallet? paidCustomerWallet)
        {
            if (paidCustomerWallet != null)
            {
                paidCustomerWallet.Amount += transaction.Volume;

                var paidCustomerWalletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == paidCustomerWallet.WalletId);

                if (paidCustomerWalletMaster != null)
                {
                    paidCustomerWalletMaster.Available += transaction.Volume;
                    _transactionContext.customerWalletMasters.Update(paidCustomerWalletMaster);
                }
                _transactionContext.customerWallets.Update(paidCustomerWallet);
            }

            transaction.ModifiedDate = DateTime.UtcNow;
            transaction.State = "Rejected";
            transaction.AdminState = "Rejected";
            _transactionContext.transactionEntities.Update(transaction);

            customerWallet.State = "Rejected";
            customerWallet.BankStatus = "Rejected";
            customerWallet.ModifiedDate = DateTime.UtcNow;
            customerWallet.Resonforcancelation = "";

            _transactionContext.customerWallets.Update(customerWallet);
        }

        private async Task<decimal?> CurrencyConverters(string fromCurrency, string toCurrency, decimal? amount)
        {
            try
            {
                if (fromCurrency.Equals(toCurrency, StringComparison.OrdinalIgnoreCase))
                    return amount;

                var rate = await _transactionContext.ExchangeApiRatesEntities
                    .Where(x => x.FromCoin == fromCurrency && x.ToCoin == toCurrency)
                    .OrderByDescending(x => x.Date) // Use Date column to get latest
                    .Select(x => x.Rate)
                    .FirstOrDefaultAsync();

                if (rate == 0 || rate == null)
                    throw new Exception($"Conversion rate not found for {fromCurrency} → {toCurrency}");

                return amount * rate;
            }
            catch (Exception ex)
            {
                _logger.Error("Currency conversion failed", ex);
                return amount;
            }
        }


        public async Task<bool> BankDeposit(BankDepositViewmodel bankDeposit)
        {
            var bankAccount = await _transactionContext.customerWallets
                         .FirstOrDefaultAsync(x => x.BankVAId == bankDeposit.data.to.id);

            var adminAprrovals = _transactionContext.TenantConfigurationEntities.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueOrJson).FirstOrDefault();

            var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);
            var vaultWithdrawDepositRequiresAdminApproval = tenantConfigurationData.bank_deposit_fiat_requires_admin_approval;

            if (bankAccount != null)
            {
                var existingTransaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.CustomerWalletId == bankAccount.Id && x.TransactionReferenceId == bankDeposit.data.id);

                if (existingTransaction != null)
                    return false;

                var customer = await _transactionContext.customerEntities.FirstOrDefaultAsync(x => x.Id == bankAccount.CustomerId);

                var supportedProducts = await _transactionContext.productsEntities.Where(a => a.Code == bankAccount.Currency && a.SupportedActions != null).ToListAsync();

                var product = supportedProducts.FirstOrDefault(p => p.SupportedActions!
                .Any(a => string.Equals(a?.Trim(), TransactionConstants.BANKDEPOSITFIAT, StringComparison.OrdinalIgnoreCase)));

                var usdtworthamount = bankAccount.Currency.ToLower() == CommonConnection.BaseCurrency.ToLower() ? 1 : await CurrencyConverters(bankAccount.Currency, CommonConnection.BaseCurrency, 1);


                var commissions = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType, customer.ReferralValue, customer.Id, product.Id, customer.ReferralPercentage, Convert.ToDecimal(bankDeposit.data.amount), customer.AccountType, customer.AffiliateReferralCode, customer.ReferralCode, TransactionConstants.BANKDEPOSITFIAT, 0, null, null, false, usdtworthamount);

                decimal? beforeBalance = bankAccount.Amount;
                decimal? afterBalance = bankAccount.Amount + Convert.ToDecimal(commissions.ReceivedAmount);

                TransactionEntity transactionEntity = new TransactionEntity();
                FiatSweepingEntity fiatSweepingEntity = new FiatSweepingEntity();

                string txId = GenerateTransactionCode("D");

                if (vaultWithdrawDepositRequiresAdminApproval == "true")
                {
                    var transaction = InsertBankDepositTransaction(bankDeposit, bankAccount, beforeBalance, afterBalance, txId, transactionEntity, commissions, vaultWithdrawDepositRequiresAdminApproval);
                    await _transactionContext.SaveChangesAsync();
                    await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your {transaction.TxType} request for {bankDeposit.data.amount} {transaction.TxWallet} {WalletConstant.hasbeenSubmitted}", WalletConstant.Bank, "");
                    EmailNotifications.NotificationServiceBus(transaction.Id, bankAccount.CustomerId, CommonConstants.BankDepositFiat, CommonConstants.BankDepositFiat, CommonConstants.Submitted, _configuration, _logger);
                    //InsertSweepEntity(bankAccount, customer, commissions, transaction, fiatSweepingEntity);
                }
                else
                {
                    var bankAccountMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == bankAccount.WalletId);

                    if (bankAccountMaster != null)
                    {
                        bankAccountMaster.Available = bankAccountMaster.Available + Convert.ToDecimal(commissions.ReceivedAmount);
                        _transactionContext.customerWalletMasters.Update(bankAccountMaster);
                    }
                    bankAccount.Amount = bankAccount.Amount + Convert.ToDecimal(commissions.ReceivedAmount);
                    _transactionContext.customerWallets.Update(bankAccount);
                    var transaction = InsertBankDepositTransaction(bankDeposit, bankAccount, beforeBalance, afterBalance, txId, transactionEntity, commissions, vaultWithdrawDepositRequiresAdminApproval);
                    await _transactionContext.SaveChangesAsync();
                    //InsertSweepEntity(bankAccount, customer, commissions, transaction);

                    await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your {transaction.TxType} request for {bankDeposit.data.amount} {transaction.TxWallet} {WalletConstant.hasbeenSubmitted}", WalletConstant.Bank, "");

                    EmailNotifications.NotificationServiceBus(transaction.Id, bankAccount.CustomerId, CommonConstants.BankDepositFiat, CommonConstants.BankDepositFiat, CommonConstants.Submitted, _configuration, _logger);
                    await customerLevelBonusServiceBus(transactionEntity);
                }

            }
            return true;
        }

        private void InsertSweepEntity(CustomerWallet bankAccount, CustomerEntity customer, CommissionValues commissions, TransactionEntity transactionEntity, FiatSweepingEntity fiatSweepingEntity)
        {
            fiatSweepingEntity.Id = Guid.NewGuid();
            fiatSweepingEntity.CustomerId = customer.Id;
            fiatSweepingEntity.TransactionId = transactionEntity.Id;
            fiatSweepingEntity.Provider = "Fiat Republic";
            fiatSweepingEntity.FromCurrency = bankAccount.Currency;
            fiatSweepingEntity.Amount = commissions.ReceivedAmount;
            fiatSweepingEntity.SourceAddress = bankAccount.BankReferenceId;
            fiatSweepingEntity.DestinationAddress = "fac_xpn6le15j4pe0v9jo4";
            fiatSweepingEntity.State = TransactionConstants.Submitted;
            fiatSweepingEntity.Remarks = "";
            //fiatSweepingEntity.CreatedBy = customer.FullName;
            fiatSweepingEntity.CreatedDate = DateTime.UtcNow;
            fiatSweepingEntity.RetryCount = 0;
            _transactionContext.fiatSweepingEntities.Add(fiatSweepingEntity);
        }

        public async Task<bool> WalletDeposit(WalletDepositViewModel walletDepositViewModel)
        {
            var adminAprrovals = _transactionContext.TenantConfigurationEntities
                .Where(x => x.Name == "TransactionApproval")
                .Select(x => x.ValueOrJson)
                .FirstOrDefault();

            var existingTransaction = await _transactionContext.transactionEntities
                    .FirstOrDefaultAsync(x => x.TransactionReferenceId == walletDepositViewModel.Pid);

            if (existingTransaction != null)
                return false;

            var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);
            var vaultWithdrawDepositRequiresAdminApproval = tenantConfigurationData.vault_withdraw_deposit_requires_admin_approval;

            walletDepositViewModel.Amount = walletDepositViewModel.Amount / 100;
            walletDepositViewModel.Fee = walletDepositViewModel.Fee / 100;
            walletDepositViewModel.Amount = walletDepositViewModel.Amount + walletDepositViewModel.Fee;

            var ustrd = walletDepositViewModel?.RemittanceInformation?.Ustrd;
            var epochSeconds = Convert.ToDouble(walletDepositViewModel.Added);
            DateTime txDate = DateTimeOffset.FromUnixTimeSeconds((long)epochSeconds).AddMilliseconds((epochSeconds - Math.Floor(epochSeconds)) * 1000).UtcDateTime;

            CustomerEntity customer = null;
            if (!string.IsNullOrWhiteSpace(ustrd))
            {
                customer = await _transactionContext.customerEntities.FirstOrDefaultAsync(x => x.Reference == ustrd);
            }

            string txId = GenerateTransactionCode("D");
            var transactionEntity = new TransactionEntity();

            bool isDone = string.Equals(walletDepositViewModel?.Status, "DONE", StringComparison.OrdinalIgnoreCase);

            if (customer != null && isDone)
            {
                var supportedProducts = await _transactionContext.productsEntities.Where(a => a.Code == walletDepositViewModel.Currency && a.SupportedActions != null).ToListAsync();

                var productsEntity = supportedProducts.FirstOrDefault(p => p.SupportedActions!
                .Any(a => string.Equals(a?.Trim(), "DEPOSITFIAT", StringComparison.OrdinalIgnoreCase)));

                var customerWallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.ProductId == productsEntity.Id &&
                                              x.CustomerId == customer.Id);


                var commissions = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType, customer.ReferralValue, customer.Id, productsEntity.Id, customer.ReferralPercentage, walletDepositViewModel.Amount, customer.AccountType, customer.AffiliateReferralCode, customer.ReferralCode, TransactionConstants.DEPOSITFIAT);

                var customerWalletMaster = await _transactionContext.customerWalletMasters
                    .FirstOrDefaultAsync(x => x.Id == customerWallet.WalletId);

                decimal? beforeBalance = customerWallet.Amount;
                decimal? received = commissions.ReceivedAmount;
                decimal? afterBalance = (customerWallet.Amount ?? 0) + (received ?? 0);
                if (vaultWithdrawDepositRequiresAdminApproval == "false")
                {
                    customerWallet.Amount = afterBalance;
                    customerWalletMaster.Available = (customerWalletMaster.Available ?? 0) + (received ?? 0);

                    _transactionContext.customerWallets.Update(customerWallet);
                    _transactionContext.customerWalletMasters.Update(customerWalletMaster);

                    var transaction = await InsertWalletDepositTransaction(
                        walletDepositViewModel, customerWallet, beforeBalance, afterBalance,
                        txId, transactionEntity, vaultWithdrawDepositRequiresAdminApproval, commissions, txDate);

                    Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your {transaction.TxType} of {walletDepositViewModel.Amount.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {WalletConstant.hasbeensuccessfullySubmitted}", WalletConstant.Exchange);

                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Transaction", "DepositFiat", transaction.State, _configuration, _logger);
                }
                else if (vaultWithdrawDepositRequiresAdminApproval == "true")
                {
                    var transaction = await InsertWalletDepositTransaction(
                        walletDepositViewModel, customerWallet, beforeBalance, afterBalance,
                        txId, transactionEntity, vaultWithdrawDepositRequiresAdminApproval, commissions, txDate);

                    Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your {transaction.TxType} of {walletDepositViewModel.Amount.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {WalletConstant.hasbeensuccessfullySubmitted}", transaction.TxSource);

                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Transaction", "DepositFiat", transaction.State, _configuration, _logger);
                }
            }
            else if (isDone)
            {
                InsertEmptyWalletDepositTransaction(walletDepositViewModel, txId, transactionEntity, vaultWithdrawDepositRequiresAdminApproval, txDate);
            }
            await _transactionContext.SaveChangesAsync();
            return true;
        }


        private async Task<TransactionEntity> InsertWalletDepositTransaction(WalletDepositViewModel walletDepositViewModel, CustomerWallet customerWallet, decimal? beforeBalance, decimal? afterBalance, string txId, TransactionEntity transactionEntity, string vaultWithdrawDepositRequiresAdminApproval, CommissionValues commission, DateTime txDate)
        {
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = customerWallet.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = txDate;
            transactionEntity.TxId = txId;
            transactionEntity.TxType = WalletConstant.Deposit;
            transactionEntity.TxRef = "";
            transactionEntity.TxSource = "Wallets";
            transactionEntity.TxSubType = "Fiat";
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.Volume = commission.RequestedAmount;
            transactionEntity.Amount = commission.ReceivedAmount;
            transactionEntity.Network = customerWallet.Network;
            transactionEntity.AccNoOrCryptoAddress = walletDepositViewModel.Recipient.Number;
            transactionEntity.RateinBase = 0M;
            transactionEntity.Before = beforeBalance;
            transactionEntity.After = afterBalance;
            transactionEntity.AdminState = vaultWithdrawDepositRequiresAdminApproval == "true" ? TransactionConstants.Submitted : TransactionConstants.Approved;
            transactionEntity.State = vaultWithdrawDepositRequiresAdminApproval == "true" ? TransactionConstants.Submitted : TransactionConstants.Approved;
            transactionEntity.Action = "depositfiat";
            transactionEntity.CreatedDate = txDate;
            transactionEntity.SenderName = walletDepositViewModel.Sender.Name;
            transactionEntity.SenderAccountNumber = walletDepositViewModel.Sender.Number;
            transactionEntity.Status = 1;
            transactionEntity.TransactionReferenceId = walletDepositViewModel.Pid;
            //commissions
            transactionEntity.Fee = commission.CommissionValue;
            transactionEntity.TotalComission = commission.TotalComission;
            transactionEntity.Comission = commission.CommissionValue;
            transactionEntity.FlatFee = commission.FlatFee;
            transactionEntity.Profit = commission.Profit;
            transactionEntity.CompanyProfit = commission.CompanyProfit;
            transactionEntity.OurCost = walletDepositViewModel.Fee;
            transactionEntity.CommissionJson = commission.CommissionJson;

            _transactionContext.transactionEntities.Add(transactionEntity);
            return transactionEntity;
        }
        private void InsertEmptyWalletDepositTransaction(WalletDepositViewModel walletDepositViewModel, string txId, TransactionEntity transactionEntity, string vaultWithdrawDepositRequiresAdminApproval, DateTime txDate)
        {
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = null;
            transactionEntity.CustomerWalletId = null;
            transactionEntity.TxDate = txDate;
            transactionEntity.TxId = txId;
            transactionEntity.TxType = WalletConstant.Deposit;
            transactionEntity.TxRef = "";
            transactionEntity.TxSource = "Wallets";
            transactionEntity.TxSubType = "Fiat";
            transactionEntity.TxWallet = walletDepositViewModel.Currency;
            transactionEntity.Volume = walletDepositViewModel.Amount;
            transactionEntity.Amount = walletDepositViewModel.Amount;
            transactionEntity.AccNoOrCryptoAddress = walletDepositViewModel.Recipient.Number;
            transactionEntity.RateinBase = 0M;
            transactionEntity.Before = 0;
            transactionEntity.After = 0;
            transactionEntity.AdminState = vaultWithdrawDepositRequiresAdminApproval == "true" ? TransactionConstants.Submitted : TransactionConstants.Approved;
            transactionEntity.State = vaultWithdrawDepositRequiresAdminApproval == "true" ? TransactionConstants.Submitted : TransactionConstants.Approved;
            transactionEntity.Action = "depositfiat";
            transactionEntity.CreatedDate = txDate;
            transactionEntity.SenderName = walletDepositViewModel.Sender.Name;
            transactionEntity.SenderAccountNumber = walletDepositViewModel.Sender.Number;
            transactionEntity.Status = 1;
            transactionEntity.TransactionReferenceId = walletDepositViewModel.Pid;
            //commissions
            transactionEntity.Fee = 0;
            transactionEntity.TotalComission = 0;
            transactionEntity.Comission = 0;
            transactionEntity.FlatFee = 0;
            transactionEntity.Profit = 0;
            transactionEntity.CompanyProfit = 0;
            transactionEntity.OurCost = walletDepositViewModel.Fee;

            _transactionContext.transactionEntities.Add(transactionEntity);
        }
        private void InsertSweepEntity(CustomerWallet bankAccount, CustomerEntity customer, CommissionValues commissions, TransactionEntity transactionEntity)
        {
            List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSweepAddress>();

            var sweepAddress = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "FiatRepublicMasterAccount" && a.Coin.ToUpper() == transactionEntity.TxWallet.ToUpper());

            if (sweepAddress == null)
                throw new DomainException(TransactionConstants.SweepAddress_not_found);

            FiatSweepingEntity fiatSweepingEntity = new();
            fiatSweepingEntity.Id = Guid.NewGuid();
            fiatSweepingEntity.CustomerId = customer.Id;
            fiatSweepingEntity.TransactionId = transactionEntity.Id;
            fiatSweepingEntity.Provider = "Fiat Republic";
            fiatSweepingEntity.FromCurrency = bankAccount.Currency;
            fiatSweepingEntity.Amount = commissions.ReceivedAmount;
            fiatSweepingEntity.SourceAddress = bankAccount.BankVAId;
            fiatSweepingEntity.DestinationAddress = sweepAddress.Address;
            fiatSweepingEntity.State = TransactionConstants.Submitted;
            fiatSweepingEntity.Remarks = $"Sweep from {bankAccount.BankVAId} to {sweepAddress.Address}";
            //fiatSweepingEntity.CreatedBy = customer.FullName;
            fiatSweepingEntity.CreatedDate = DateTime.UtcNow;
            fiatSweepingEntity.RetryCount = 0;
            _transactionContext.fiatSweepingEntities.Add(fiatSweepingEntity);
        }
        private TransactionEntity InsertBankDepositTransaction(BankDepositViewmodel bankDeposit, CustomerWallet bankAccount, decimal? beforeBalance, decimal? afterBalance, string txId, TransactionEntity transactionEntity, CommissionValues commission, string vaultWithdrawDepositRequiresAdminApproval)
        {
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = bankAccount.CustomerId;
            transactionEntity.CustomerWalletId = bankAccount.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = txId;
            transactionEntity.TxType = WalletConstant.Deposit;
            transactionEntity.TxRef = Guid.NewGuid().ToString();
            transactionEntity.TxSource = "Banks";
            transactionEntity.TxSubType = "Fiat";
            transactionEntity.ProductType = "depositfiat";
            transactionEntity.TxWallet = bankAccount.Currency;
            transactionEntity.Volume = commission.RequestedAmount;
            transactionEntity.Network = bankAccount.Network;
            transactionEntity.AccNoOrCryptoAddress = bankAccount.AccNoOrCryptoAddress;
            transactionEntity.RateinBase = 0M;
            transactionEntity.Before = beforeBalance;
            transactionEntity.After = afterBalance;
            transactionEntity.Action = TransactionConstants.bankdepositfiat;
            transactionEntity.TXActionType = TransactionConstants.BankDeposit;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.Amount = commission.ReceivedAmount;
            //transactionEntity.Fee = commission.Fee;
            transactionEntity.TotalComission = commission.TotalComission;
            transactionEntity.Comission = commission.CommissionValue;
            transactionEntity.FlatFee = commission.FlatFee;
            transactionEntity.Profit = commission.Profit;
            transactionEntity.OurCost = commission.OurCost;
            transactionEntity.NetProfit = commission.NetProfit;
            transactionEntity.AffilateFee = commission.AffilateFee;
            transactionEntity.AffilateFeePercentage = commission.AffilateFeePercentage;
            transactionEntity.CompanyProfit = commission.CompanyProfit;
            transactionEntity.Status = 1;
            string[] parts = bankDeposit.data.reference.Split(new[] { "from " }, StringSplitOptions.None);
            string name = parts.Length > 1 ? parts[1] : string.Empty;
            transactionEntity.SenderName = name;
            transactionEntity.SenderAccountNumber = bankDeposit.data.from.id;
            transactionEntity.AdminState = vaultWithdrawDepositRequiresAdminApproval == "true" ? TransactionConstants.Submitted : TransactionConstants.Approved;
            transactionEntity.State = vaultWithdrawDepositRequiresAdminApproval == "true" ? TransactionConstants.Submitted : TransactionConstants.Approved;
            transactionEntity.CommissionJson = commission.CommissionJson;
            transactionEntity.TransactionReferenceId = bankDeposit.data.id;
            transactionEntity.NetProfitInBase = commission.NetProfitInBase;
            transactionEntity.CompanyProfitInBase = commission.CompanyProfitInBase;
            transactionEntity.ReferenceLevels = commission.RefLevels;
            transactionEntity.TotalReferelAmount = commission.TotalreferelAmount;
            transactionEntity.ReferenceType = commission.RefType;
            transactionEntity.CommissionJson = commission.CommissionJson;
            _transactionContext.transactionEntities.Add(transactionEntity);
            return transactionEntity;
        }



        public async Task<bool> BankWithdraw(BankDepositViewmodel bankWithdraw)
        {
            var bankAccount = await _transactionContext.customerWallets
                .FirstOrDefaultAsync(x => x.BankVAId == bankWithdraw.data.from.id);

            if (bankAccount == null)
                return false;

            var transaction = await _transactionContext.transactionEntities
                .FirstOrDefaultAsync(x => x.CustomerWalletId == bankAccount.Id && x.TransactionReferenceId.ToString() == bankWithdraw.data.id && x.AdminState != TransactionConstants.Rejected);

            if (transaction == null)
                return false;

            transaction.ModifiedDate = DateTime.UtcNow;

            switch (bankWithdraw.data.status)
            {
                case "COMPLETED":
                    transaction.State = "Approved";
                    _transactionContext.transactionEntities.Update(transaction);

                    await _transactionContext.SaveChangesAsync();

                    await Nofitications.SendNofitications(transaction.CustomerId.Value, "Bank Withdraw Fiat", $"Your withdrawal request for {SetFiat(transaction.Volume ?? 0.0m)} {transaction.TxWallet} has been approved.", "Banks", "");
                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, CommonConstants.BankWithdrawFiat, CommonConstants.BankWithdrawFiat, CommonConstants.Approved, _configuration, _logger);
                    await customerLevelBonusServiceBus(transaction);
                    break;

                case "REJECTED":
                    transaction.State = "Rejected";
                    transaction.AdminState = "Rejected";

                    bankAccount.Amount += transaction.Volume;
                    bankAccount.ModifiedDate = DateTime.UtcNow;

                    var walletMaster = await _transactionContext.customerWalletMasters
                        .FirstOrDefaultAsync(x => x.Id == bankAccount.WalletId);

                    if (walletMaster != null)
                    {
                        walletMaster.Available += transaction.Volume;
                        _transactionContext.customerWalletMasters.Update(walletMaster);
                    }

                    _transactionContext.customerWallets.Update(bankAccount);
                    _transactionContext.transactionEntities.Update(transaction);

                    await _transactionContext.SaveChangesAsync();

                    await Nofitications.SendNofitications(bankAccount.CustomerId, "Bank Withdraw Fiat", $"Your withdrawal request for {transaction.Volume:N2} {bankAccount.Currency} has been rejected. The amount has been credited back to your wallet. The funds have been returned to your account.", "Banks", "");
                    EmailNotifications.NotificationServiceBus(bankAccount.Id, bankAccount.CustomerId, CommonConstants.BankWithdrawFiat, CommonConstants.BankWithdrawFiat, CommonConstants.Rejected,
                        _configuration, _logger);
                    break;

                default:
                    return false;
            }
            return true;
        }
        public async Task<bool> UpdatePayeeStatus(string id, string status)
        {
            var payeeAccountDetails = await _transactionContext.payeeAccountsDetailsEntities.FirstOrDefaultAsync(x => x.ProviderRefId == id);
            if (payeeAccountDetails != null)
            {
                var payeeAccount = await _transactionContext.payeeAccounts.FirstOrDefaultAsync(x => x.Id == payeeAccountDetails.TypeId);

                if (status == "ACTIVE")
                {
                    payeeAccountDetails.ProviderStatus = "Approved";
                    payeeAccountDetails.Remarks = "Your payee is now available for transactions.";
                    payeeAccountDetails.ModifiedDate = DateTime.UtcNow;
                    _transactionContext.payeeAccountsDetailsEntities.Update(payeeAccountDetails);
                    await _transactionContext.SaveChangesAsync();
                    if (payeeAccount.CurrencyType.ToLower() == "fiat")
                    {
                        EmailNotifications.NotificationServiceBus(payeeAccount.Id, payeeAccount.CustomerId, "Payee Fiat", "Payee Fiat", "Approved", _configuration, _logger);
                    }
                    else
                    {
                        EmailNotifications.NotificationServiceBus(payeeAccount.Id, payeeAccount.CustomerId, "Payee Crypto", "Payee Crypto", "Approved", _configuration, _logger);
                    }
                }
                else if (status == "REJECTED")
                {
                    payeeAccountDetails.ProviderStatus = "Rejected";
                    payeeAccountDetails.ModifiedDate = DateTime.UtcNow;
                    var transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.PayReceiveABId == payeeAccountDetails.TypeId && x.TxSource.ToLower() == "banks");

                    if (transaction != null)
                    {
                        var customerWallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletId);

                        if (customerWallet != null)
                        {
                            var customerWalletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == customerWallet.WalletId);
                            if (customerWalletMaster != null)
                            {
                                customerWalletMaster.Available += transaction.Volume;
                                _transactionContext.customerWalletMasters.Update(customerWalletMaster);
                            }
                            customerWallet.Amount += transaction.Volume;
                            customerWallet.ModifiedDate = DateTime.UtcNow;
                            _transactionContext.customerWallets.Update(customerWallet);
                            _transactionContext.transactionEntities.Update(transaction);
                        }
                        transaction.State = "Rejected";
                        _transactionContext.Update(transaction);
                    }
                    _transactionContext.payeeAccountsDetailsEntities.Update(payeeAccountDetails);
                    await _transactionContext.SaveChangesAsync();
                    if (payeeAccount.CurrencyType.ToLower() == "fiat")
                    {
                        EmailNotifications.NotificationServiceBus(payeeAccount.Id, payeeAccount.CustomerId, "Payee Fiat", "Payee Fiat", "Rejected", _configuration, _logger);
                    }
                    else
                    {
                        EmailNotifications.NotificationServiceBus(payeeAccount.Id, payeeAccount.CustomerId, "Payee Crypto", "Payee Crypto", "Rejected", _configuration, _logger);
                    }
                }
            }
            return true;
        }

        public async Task<bool> DepositFiat(string payload)
        {
            try
            {
                var inquiryResultViewModel = JsonConvert.DeserializeObject<InquiryResultViewModel>(payload);
                string formattedPartnerReferenceNo = inquiryResultViewModel.originalPartnerReferenceNo.Insert(2, "-");
                var invoiceData = await _transactionContext.InvoiceEntities.FirstOrDefaultAsync(x => x.InvoiceNumber == formattedPartnerReferenceNo);
                var customer = await _transactionContext.customerEntities.Where(x => x.Id == invoiceData.CustomerId).FirstOrDefaultAsync();
                var customerWallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.Id == invoiceData.CustomerWalletId);
                var customerWalletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == customerWallet.WalletId);
                var transactionDta = await _transactionContext.transactionEntities.Where(x => x.TxRef == inquiryResultViewModel.additionalInfo.paymentNtb).FirstOrDefaultAsync();
                if (transactionDta == null)
                {
                    if (inquiryResultViewModel != null && inquiryResultViewModel.latestTransactionStatus == "00")
                    {
                        if (invoiceData != null)
                        {
                            var channelName = AyolinxChannels.GetChannelType(inquiryResultViewModel.additionalInfo.channel);
                            decimal? AfterDiscountCommission = 0.0M;
                            decimal? beforeCustomerWalletBalance = 0.0M;
                            ProductsEntity productsEntity = _transactionContext.productsEntities.AsEnumerable().FirstOrDefault(x => x.SupportedActions != null
                                    && x.SupportedActions.Contains(TransactionConstants.PAYINFIAT) && x.Code == inquiryResultViewModel.amount.currency);
                            TransactionEntity transactionEntity = new();
                            string trxId = GenerateTransactionCode("D");
                            string txId = inquiryResultViewModel.additionalInfo.paymentNtb ?? string.Empty;
                            decimal rateInBase = 0m;
                            decimal price = 0m;
                            decimal? depositCoomission = 0m;

                            var cryptoRatesinusd = _exchangeRates.GeCryproRates(new List<string> { inquiryResultViewModel.amount.currency }, CommonConnection.BaseCurrency).GetAwaiter().GetResult();
                            cryptoRatesinusd.TryGetValue(inquiryResultViewModel.amount.currency, out var usdrate);

                            CommissionValues customerCommissionData = new();
                            customerCommissionData = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType ?? string.Empty, customer.ReferralValue ?? string.Empty, customer.Id, productsEntity.Id, customer.ReferralPercentage, Convert.ToDecimal(inquiryResultViewModel.amount.value), customer.AccountType ?? string.Empty, customer.AffiliateReferralCode ?? string.Empty, customer.ReferralCode ?? string.Empty, TransactionConstants.PAYINFIAT, 0, productsEntity.Name, channelName, null, usdrate);

                            AfterDiscountCommission = (customerCommissionData.TotalComission ?? 0);
                            beforeCustomerWalletBalance = customerWallet.Amount;

                            transactionEntity.Id = Guid.NewGuid();
                            string status = "Approved";
                            TransactionsData transactionsData = new TransactionsData();
                            transactionsData.TxId = trxId;
                            transactionsData.RateInBase = rateInBase;
                            transactionsData.Price = price;
                            transactionsData.TxSource = CommonConstants.Payments;
                            transactionsData.TxSubType = "Fiat";
                            transactionsData.TxType = "PayIn";
                            transactionsData.comissions = AfterDiscountCommission;
                            transactionsData.convertedusdamount = Convert.ToDecimal(inquiryResultViewModel.amount.value);
                            transactionsData.status = status;
                            transactionsData.txRefId = txId;
                            transactionEntity = FillFiatTransactionInsertion(customer, invoiceData, customerWalletMaster, customerWallet, transactionEntity, transactionsData, customerCommissionData, beforeCustomerWalletBalance, channelName);
                            transactionEntity.TxActionFrom = "Deposit";
                            transactionEntity.Remarks = "Deposit Completed";
                            transactionEntity.AdminState = "Approved";
                            transactionEntity.Action = "Deposit";
                            transactionEntity.SourceWallet = "Crypto Wallet";
                            transactionEntity.IsCompleted = true;
                            transactionEntity.TypeId = invoiceData.Id;
                            transactionEntity.Status = 1;
                            transactionEntity.CreatedBy = customer.UserName;
                            transactionEntity.TotalComission = AfterDiscountCommission;
                            //transactionEntity.ProductType = productsEntity.Type;
                            transactionEntity.ProductType = "PayInFiat";
                            transactionEntity.ProductId = productsEntity.Id;
                            //transactionEntity.MerchantId = customerWallet.MerchantId;
                            transactionEntity.AffilateFee = customerCommissionData.AffilateFee;
                            transactionEntity.AffilateCustomerId = customer.ReferralCustomerId;
                            transactionEntity.OurCost = customerCommissionData.OurCost;
                            transactionEntity.TXActionType = transactionEntity.TxType + " " + transactionEntity.TxSubType;
                            transactionEntity.TotalReferelAmount = customerCommissionData.TotalreferelAmount;
                            transactionEntity.ReferenceType = customerCommissionData.RefType;
                            transactionEntity.ReferenceLevels = customerCommissionData.RefLevels;
                            transactionEntity.NetProfit = customerCommissionData.NetProfit;
                            transactionEntity.CompanyProfit = customerCommissionData.CompanyProfit;
                            transactionEntity.NetProfitInBase = customerCommissionData.NetProfitInBase;
                            transactionEntity.CompanyProfitInBase = customerCommissionData.CompanyProfitInBase;
                            _transactionContext.transactionEntities.Add(transactionEntity);

                            invoiceData.PaidAmount = (invoiceData.PaidAmount ?? 0) + Convert.ToDecimal(inquiryResultViewModel.amount.value);
                            invoiceData.DueAmount = (invoiceData.Amount < invoiceData.PaidAmount) ? 0 : (invoiceData.Amount - invoiceData.PaidAmount);
                            if (invoiceData.PaidAmount != 0)
                            {
                                if ((invoiceData.PaymentType == "PaymentLink" || invoiceData.PaymentType == "Payment Link") ? invoiceData.PaidAmount >= invoiceData.Amount : invoiceData.PaidAmount >= invoiceData.Amount)
                                {
                                    invoiceData.InvoiceState = "Paid";
                                }
                                else
                                {
                                    invoiceData.InvoiceState = "Partially Paid";
                                }
                            }

                            //invoiceData.InvoiceState = ((invoiceData.Amount == Convert.ToDecimal(inquiryResultViewModel.amount.value)) || (invoiceData.Amount >= Convert.ToDecimal(inquiryResultViewModel.amount.value))) ? "Paid" : "Partially Paid";
                            invoiceData.TotalAmount = transactionEntity.Volume + AfterDiscountCommission;
                            invoiceData.Commissiosn = AfterDiscountCommission;
                            invoiceData.ModifiedDate = DateTime.UtcNow;
                            invoiceData.ModifiedBy = customer.UserName;
                            _transactionContext.InvoiceEntities.Update(invoiceData);

                            DepositFiattoAmountUpdate(Convert.ToDecimal(inquiryResultViewModel.amount.value), customerWalletMaster, customerWallet, AfterDiscountCommission);

                            await _transactionContext.SaveChangesAsync();
                            //ReCalculateProfit(transactionEntity.Id, transactionEntity.OurCost ?? 0.0M, usdrate);

                            await customerLevelBonusServiceBus(transactionEntity);

                            Nofitications.SendNofitications(transactionEntity.CustomerId ?? Guid.Empty, TransactionConstants.Payments, $"Your {transactionEntity.TxType} of {SetFiat(transactionEntity.Volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transactionEntity.TxWallet} {TransactionConstants.hasbeensuccessfullyprocessed}", TransactionConstants.Payments, CommonConstants.Customer);

                            EmailNotifications.NotificationServiceBus(invoiceData.Id, invoiceData.CustomerId, "payinfiat", "payinfiat", transactionEntity.State, _configuration, _logger);

                            return true;
                        }
                    }
                    else if (inquiryResultViewModel != null && (inquiryResultViewModel.latestTransactionStatus == "05" || inquiryResultViewModel.latestTransactionStatus == "06"))
                    {
                        invoiceData.InvoiceState = "Rejected";
                        invoiceData.ModifiedDate = DateTime.UtcNow;
                        _transactionContext.InvoiceEntities.Update(invoiceData);
                        await _transactionContext.SaveChangesAsync();
                        Nofitications.SendNofitications(customer.Id, TransactionConstants.DepositFiat, $"Your {TransactionConstants.Deposit} of {SetFiat(invoiceData.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {invoiceData.Currency} {TransactionConstants.TransactionHasbeenRejected}", TransactionConstants.Payments, CommonConstants.Customer);
                        EmailNotifications.NotificationServiceBus(invoiceData.Id, invoiceData.CustomerId, "payinfiat", "payinfiat", invoiceData.InvoiceState, _configuration, _logger);
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void DepositFiattoAmountUpdate(decimal? amount, CustomerWalletMaster customerWalletMaster, CustomerWallet customerWallet, decimal? AfterDiscountCommission)
        {
            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available = customerWalletMaster.Available ?? 0.0M;
                decimal? transactionAmount = Convert.ToDecimal(amount);
                customerWalletMaster.Available += (transactionAmount ?? 0.0M) - (AfterDiscountCommission ?? 0);
                _transactionContext.customerWalletMasters.Update(customerWalletMaster);
            }
            if (customerWallet != null)
            {
                customerWallet.Amount = customerWallet.Amount ?? 0.0M;
                decimal? transactionAmount = Convert.ToDecimal(amount);
                customerWallet.Amount += (transactionAmount ?? 0.0M) - (AfterDiscountCommission ?? 0);
                _transactionContext.customerWallets.Update(customerWallet);
            }
        }

        public static TransactionEntity FillFiatTransactionInsertion(CustomerEntity customer, InvoiceEntity invoiceData, CustomerWalletMaster customerWalletMaster, CustomerWallet customerWallet, TransactionEntity transactionEntity, TransactionsData transactionsData, CommissionValues customerCommissionData, decimal? beforeCustomerWalletBalance, string channelName)
        {
            transactionEntity.CustomerId = invoiceData.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = transactionsData.TxId;
            transactionEntity.TxRef = transactionsData.txRefId;
            transactionEntity.TxSource = transactionsData.TxSource;
            transactionEntity.TxSubType = transactionsData.TxSubType;
            transactionEntity.TxType = transactionsData.TxType;
            transactionEntity.TxWallet = invoiceData.Currency;
            transactionEntity.Network = channelName;
            transactionEntity.RateinBase = transactionsData.RateInBase;
            transactionEntity.Price = transactionsData.RateInBase;
            transactionEntity.Volume = customerCommissionData.RequestedAmount ?? 0.00m;
            transactionEntity.Before = beforeCustomerWalletBalance ?? 0.0M;
            transactionEntity.Comission = customerCommissionData.CommissionValue;
            transactionEntity.Amount = customerCommissionData.ReceivedAmount ?? 0.0m;
            transactionEntity.After = ((beforeCustomerWalletBalance ?? 0.00m) + customerCommissionData.ReceivedAmount);
            transactionEntity.Profit = customerCommissionData.Profit;
            transactionEntity.FlatFee = SetCrypto(customerCommissionData.FlatFee ?? 0.0M);
            transactionEntity.AffilateFee = customerCommissionData.AffilateFee;
            transactionEntity.AffilateFeePercentage = customerCommissionData.AffilateFeePercentage;
            transactionEntity.TotalComission = customerCommissionData.TotalComission;
            transactionEntity.CommissionJson = customerCommissionData.CommissionJson;
            transactionEntity.NetProfit = customerCommissionData.NetProfit;
            transactionEntity.CompanyProfit = customerCommissionData.CompanyProfit;

            //transactionEntity.ProductType = string.Equals(transactionsData.TxType, "deposit", StringComparison.OrdinalIgnoreCase) ? "DepositCrypto" : "WithdrawCrypto";
            transactionEntity.State = CommonConnection.IsCardProvider == false ? "Approved" : transactionsData.status;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.CreatedBy = customer.UserName;
            transactionEntity.Status = 1;
            transactionEntity.CustomerWalletMasterId = customerWalletMaster.Id;
            return transactionEntity;
        }


        public async Task<bool> AddNote(TransactionNote model)
        {
            _logger.Verbose(CommonConstants.AddNoteCalledInService);
            _logger.Debug(CommonConstants.AddNoteRetrievingInService);
            var transaction = await _transactionContext.transactionEntities
                .FirstOrDefaultAsync(t => t.Id == model.Id);

            if (transaction == null)
                return false;

            transaction.Remarks = model.Remarks;

            await _transactionContext.SaveChangesAsync();
            _logger.Information(CommonConstants.AddNoteSavedInService);
            return true;
        }

        public async Task<string> AMLRecheck(Guid id)
        {
            RiskscoreResponseDto riskscoreResponseDto = new();
            TransactionEntity transactionEntity = null;
            CryptoSweepingEntity cryptoSweeping = null;
            bool noficationSend = false;
            TransactionEntity transaction = null;
            PayeeAccountsEntity payeeEntity = null;
            var regMetadata = await _transactionContext.RegMetadataEntities.Where(x => x.Id == id && x.State.ToLower() == "pending").OrderBy(x => x.CreatedDate).FirstOrDefaultAsync();
            var docType = regMetadata.DocType?.ToLower();

            if (regMetadata != null)
            {
                if (regMetadata.DocType != null && docType == "payee")
                {
                    payeeEntity = await _transactionContext.payeeAccounts.Where(x => x.Id == regMetadata.DocId).FirstOrDefaultAsync();
                    if (payeeEntity == null)
                    {
                        return "Payee Record not Found";
                    }
                }
                if (docType == "deposit" || docType == "withdraw")
                {
                    transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == regMetadata.DocId);
                    if (transaction == null)
                    {
                        return "Transaction Record not Found";
                    }
                }

                var client = new RestClient($"{CommonConnection.IntegrationURL}api/v1/Common/AMLRecheck");
                var request = new RestRequest();
                request.Method = Method.Post;
                request.AddHeader("Content-Type", "application/json");

                request.AddJsonBody(new AMLRecheckDto
                {
                    ProviderId = regMetadata?.ProviderId

                });

                var response = await client.ExecuteAsync(request);
                if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Content))
                {
                    _logger.Error("AMLRecheck API . StatusCode: {StatusCode}, Content: {Content}",
                        response.StatusCode, response.Content);
                }
                riskscoreResponseDto = JsonConvert.DeserializeObject<RiskscoreResponseDto>(response.Content);
                riskscoreResponseDto.Riskscore = (riskscoreResponseDto.Riskscore ?? 0);
                bool isRiskAcceptable = riskscoreResponseDto.Riskscore <= CommonConnection.RiskScore;
                string amlStatus = riskscoreResponseDto.Status?.ToLower() ?? string.Empty;


                if (regMetadata.DocType != null && docType == "payee")
                {
                    //var isPayeeAdminApproval = JsonConvert.DeserializeObject<PayeeAdminApprovalModel>(CommonConnection.PayeeAdminApproval ?? string.Empty);
                    payeeEntity = await _transactionContext.payeeAccounts.Where(x => x.Id == regMetadata.DocId && x.AMLStatus.ToLower() == "pending" /*&& x.WhiteListState.ToLower() == "pending"*/).FirstOrDefaultAsync();

                    if (payeeEntity != null)
                    {
                        if (amlStatus == "success" && isRiskAcceptable)
                        {
                            _logger.Information(TransactionConstants.AMLRiskScoreUpdate_Method_Direction_Is_Payee_AML_Success);

                            payeeEntity.WhiteListState = "Approved";
                            payeeEntity.Status = RecordStatus.Active;
                            payeeEntity.ModifiedDate = DateTime.UtcNow;

                            payeeEntity.AMLStatus = "Approved";
                        }
                        else if (!isRiskAcceptable && (amlStatus == "success" || amlStatus == "pending" || amlStatus == "failed"))
                        {
                            _logger.Information(TransactionConstants.AMLRiskScoreUpdate_Method_Direction_Is_Payee_AML_Rejected);
                            payeeEntity.WhiteListState = "Rejected";
                            payeeEntity.RejectReason = "AML Rejected";
                            payeeEntity.AMLStatus = "Rejected";
                        }
                        else if (amlStatus == "pending")
                        {
                            _logger.Information(TransactionConstants.AMLRiskScoreUpdate_Method_Direction_Is_Payee_AML_Pending);

                            payeeEntity.WhiteListState = "Pending";

                            payeeEntity.AMLStatus = "Pending";
                        }
                        payeeEntity.RiskScore = riskscoreResponseDto.Riskscore;
                        payeeEntity.AMLProvider = riskscoreResponseDto.Provider;
                        _transactionContext.payeeAccounts.Update(payeeEntity);
                        UpdateRegMetadata(riskscoreResponseDto, regMetadata, payeeEntity.AMLStatus);
                        await _transactionContext.SaveChangesAsync();
                        return "Success";
                    }
                }

                else if (docType == "deposit" || docType == "withdraw")
                {
                    transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == regMetadata.DocId && x.AMLStatus.ToLower() == "pending" && x.State.ToLower() == "pending" && x.AdminState.ToLower() == "pending");

                    if (transaction != null)
                    {
                        var customer = await _transactionContext.customerEntities.FirstOrDefaultAsync(x => x.Id == transaction.CustomerId);
                        // var wallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletId);
                        var wallet = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletMasterId);
                        if (wallet != null)
                        {
                            if (docType == "deposit")
                            {
                                if (amlStatus == "success" && isRiskAcceptable)
                                {
                                    await WalletAmountAdded(transaction);
                                    transaction.AdminState = "Approved";
                                    transaction.State = "Approved";
                                    transaction.Remarks = "Deposit Completed";

                                    var transactionMinimumFee = JsonConvert.DeserializeObject<List<MinimumTransactionFee>>(CommonConnection.TransactionMinimumFee);
                                    var depositCryptoMinimum = transactionMinimumFee.Where(a => a.TransactionType == "DepositCryptoMinFee").FirstOrDefault();
                                    if (Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(transaction.Amount))
                                    {
                                        List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);

                                        var sweepAddress = adminSweepAddresses.Where(a => a.AddressType == "CardCollectionVault" && a.Coin.ToUpper() == transaction.TxWallet.ToUpper() && a.NetWork == transaction.Network).FirstOrDefault();

                                        var IsNativeCoin = await _transactionContext.WalletConfigurationsEntities.Where(a => a.WalletCode == transaction.TxWallet && a.Network == transaction.Network).Select(a => a.IsNativeCoin).FirstOrDefaultAsync();



                                        CryptoSweepingEntity cryptoSweepingEntity = new();
                                        cryptoSweepingEntity.Id = Guid.NewGuid();
                                        cryptoSweepingEntity.CustomerId = transaction.CustomerId;
                                        cryptoSweepingEntity.TransactionId = transaction.Id;
                                        cryptoSweepingEntity.Amount = transaction.Volume;
                                        cryptoSweepingEntity.SourceVaultAccountId = customer?.VaultAccountId;
                                        // cryptoSweepingEntity.SourceAddress = wallet.AccNoOrCryptoAddress;
                                        cryptoSweepingEntity.SourceAddress = transaction.AccNoOrCryptoAddress;
                                        cryptoSweepingEntity.DestinationAddress = sweepAddress.Address;
                                        cryptoSweepingEntity.DestinationVaultId = sweepAddress.VaultId;
                                        cryptoSweepingEntity.WalletCode = transaction.TxWallet;
                                        cryptoSweepingEntity.Network = transaction.Network;
                                        cryptoSweepingEntity.CoinNetworkId = sweepAddress.NetworkId;
                                        cryptoSweepingEntity.State = "Submitted";
                                        cryptoSweepingEntity.CreatedDate = DateTime.UtcNow;
                                        cryptoSweepingEntity.CreatedBy = transaction.CreatedBy;
                                        cryptoSweepingEntity.IsGasFilled = IsNativeCoin != null && IsNativeCoin == true ? true : false;
                                        ;
                                        cryptoSweepingEntity.Remarks = "Sweeping from " + cryptoSweepingEntity.SourceVaultAccountId + " to " + cryptoSweepingEntity.DestinationAddress;

                                        _transactionContext.cryptoSweepingEntities.Add(cryptoSweepingEntity);
                                        cryptoSweeping = cryptoSweepingEntity;
                                        transactionEntity = transaction;
                                    }
                                }
                                else if (!isRiskAcceptable && (amlStatus == "success" || amlStatus == "pending" || amlStatus == "failed"))
                                {
                                    transaction.State = "Rejected";
                                    transaction.AdminState = "Rejected";
                                    transaction.Remarks = "Deposit rejected due to AML fail.";
                                }
                                else if (amlStatus == "pending")
                                {
                                    transaction.State = "Pending";
                                    transaction.AdminState = "Pending";
                                }
                                TransactionFillData(riskscoreResponseDto, transaction);
                                _transactionContext.transactionEntities.Update(transaction);
                                UpdateRegMetadata(riskscoreResponseDto, regMetadata, transaction.AMLStatus);
                            }

                            //WITHDRAW
                            else if (docType == "withdraw")
                            {
                                if (amlStatus == "success" && isRiskAcceptable)
                                {
                                    transaction.State = "Pending";
                                    transaction.AdminState = "Approved";
                                }
                                else if (!isRiskAcceptable && (amlStatus == "success" || amlStatus == "pending" || amlStatus == "failed"))
                                {
                                    //  var walletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == wallet.WalletId);
                                    var walletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletMasterId);
                                    if (walletMaster != null)
                                    {
                                        walletMaster.Available += transaction.Volume;
                                        _transactionContext.customerWalletMasters.Update(walletMaster);

                                        //wallet.Amount += transaction.Volume;
                                        //_transactionContext.customerWallets.Update(wallet);
                                    }
                                    transaction.Remarks = "Withdraw rejected due to AML fail.";
                                    transaction.State = "Rejected";
                                    transaction.AdminState = "Rejected";
                                    transactionEntity = transaction;
                                    noficationSend = true;
                                }
                                else if (amlStatus == "pending")
                                {
                                    transaction.State = "Pending";
                                    transaction.AdminState = "Pending";
                                }
                                TransactionFillData(riskscoreResponseDto, transaction);
                                _transactionContext.transactionEntities.Update(transaction);
                                UpdateRegMetadata(riskscoreResponseDto, regMetadata, transaction.AMLStatus);
                            }

                            await _transactionContext.SaveChangesAsync();

                            if (docType == "withdraw")
                            {
                                if (noficationSend && transactionEntity != null && transactionEntity.Volume.HasValue && transactionEntity.Volume.Value > 0)
                                {
                                    var message = "has been rejected";
                                    Nofitications.SendNofitications(transaction.CustomerId.Value, TransactionConstants.WithdrawCrypto, $"Your {transaction.TxType} of {SetCrypto(transaction.Volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {message}", TransactionConstants.Exchange, CommonConstants.Customer);



                                }
                            }

                            if (docType == "deposit" && (transactionEntity.State.ToLower() == "approved" || transactionEntity.State.ToLower() == "rejected"))
                            {
                                var transactionMinimumFee = JsonConvert.DeserializeObject<List<MinimumTransactionFee>>(CommonConnection.TransactionMinimumFee);
                                var depositCryptoMinimum = transactionMinimumFee.Where(a => a.TransactionType == "DepositCryptoMinFee").FirstOrDefault();
                                if (Convert.ToDecimal(depositCryptoMinimum.Value) <= Convert.ToDecimal(transactionEntity.Amount))
                                {
                                    var message = transactionEntity.State.ToLower() == "approved" ? TransactionConstants.hasbeensuccessfullyprocessed : "has been rejected";
                                    Nofitications.SendNofitications(transaction.CustomerId.Value, TransactionConstants.DepositCrypto, $"Your {transaction.TxType} of {SetCrypto(transaction.Volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {message}", TransactionConstants.Exchange, CommonConstants.Customer);

                                    await TransactionNotification(transaction, transaction.Amount ?? 0.0M, TransactionConstants.DepositCrypto, "Vaults");

                                    if (transactionEntity.State.ToLower() == "approved")
                                    {
                                        WithdrawalGas withdrawalGas = new();
                                        withdrawalGas.ValutId = cryptoSweeping.SourceVaultAccountId;
                                        withdrawalGas.WalletAddress = cryptoSweeping.SourceAddress;
                                        withdrawalGas.NetWork = cryptoSweeping.Network;
                                        withdrawalGas.TransactionId = cryptoSweeping.TransactionId;
                                        await FillFisrtTimeDepositGas(withdrawalGas);
                                    }
                                    if (transactionEntity.State.ToLower() == "rejected")
                                    {
                                        WithdrawalGas withdrawalGas = new();
                                        try
                                        {
                                            withdrawalGas.ValutId = customer?.VaultAccountId;
                                            //  withdrawalGas.WalletAddress = wallet.AccNoOrCryptoAddress;
                                            withdrawalGas.WalletAddress = transaction.AccNoOrCryptoAddress;
                                            withdrawalGas.NetWork = transaction.Network;
                                            withdrawalGas.TransactionId = transaction.Id;


                                            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
                                            await sender.SendMessage(withdrawalGas);
                                        }
                                        catch
                                        {
                                            _logger.Error(TransactionConstants.AML_Deposit_Rejcted_Fill_Gas_Response, withdrawalGas);
                                        }
                                    }
                                }


                            }
                        }
                        return "Success";
                    }
                }
            }
            return "No Pending AML Records Found";
        }

        private void UpdateRegMetadata(RiskscoreResponseDto riskscoreResponseDto, RegMetadataEntity regMetadata, string amlStatus)
        {
            string cleanedJson = string.Empty;
            try
            {
                if (riskscoreResponseDto.Json is string jsonString)
                {
                    cleanedJson = JsonConvert.DeserializeObject<string>(jsonString);
                }
                else
                {
                    cleanedJson = JsonConvert.SerializeObject(riskscoreResponseDto.Json);
                }
            }
            catch
            {
                cleanedJson = JsonConvert.SerializeObject(riskscoreResponseDto.Json);
            }
            regMetadata.ModifiedBy = "System";
            regMetadata.ModifiedDate = DateTime.UtcNow;
            regMetadata.State = amlStatus.ToLower() == "pending" ? "Pending" : amlStatus.ToLower() == "rejected" ? "Rejected" : "Success";
            regMetadata.Riskscore = riskscoreResponseDto.Riskscore;
            regMetadata.PdfReport = riskscoreResponseDto.PdfReport;
            regMetadata.ResponseJson = cleanedJson;
            _transactionContext.RegMetadataEntities.Update(regMetadata);
        }

        public async Task<bool> UpdateEnduserStatus(string id, string status)
        {
            if (status.ToUpper() == "ACTIVE")
            {
                var customerWallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.BankReferenceId == id);

                var product = await _transactionContext.productsEntities.FirstOrDefaultAsync(x => x.Id == customerWallet.ProductId);
                if (customerWallet != null)
                {
                    var virtualAccount = new
                    {
                        FiatAccountId = product.BankFiatAccountId,
                        EndUserId = id
                    };
                    var activity = await _transactionContext.ActivityEntities.FirstOrDefaultAsync(x => x.CustomerId == customerWallet.CustomerId && x.Action == "Create Virtual Account");


                    string payload = JsonConvert.SerializeObject(virtualAccount);

                    RestResponse response = IntegrationPostAync(payload, "bank/createvirtualaccount");
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = response.Content;
                        var reslt = JsonConvert.DeserializeObject<KrakenResponse>(jsonString);


                        if (reslt?.id != null)
                        {
                            customerWallet.BankVAId = reslt.id;
                            _transactionContext.customerWallets.Update(customerWallet);

                            activity.Status = "Pending";

                        }
                        activity.ProviderResponse = reslt.ResponseJson;
                        _transactionContext.ActivityEntities.Update(activity);
                        await _transactionContext.SaveChangesAsync();
                        return true;
                    }
                }
            }
            return false;
        }

        private static RestResponse IntegrationPostAync(string payload, string method)
        {
            RestClient client = new RestClient($"{CommonConnection.IntegrationURL}{method}");
            RestRequest request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", payload, ParameterType.RequestBody);
            var response = client.Execute(request);
            return response;
        }

        #region Raju
        private async Task<ExternalWalletResponseDto> ExternalWalletRegistration(PayeeAccountsEntity payeeEntity)
        {

            var customer = await _transactionContext.customerEntities.Where(x => x.Id == payeeEntity.CustomerId).FirstOrDefaultAsync();
            var name = $"{customer?.FullName ?? "Unknown"}_{payeeEntity?.FavouriteName ?? "Wallet"}_{DateTime.UtcNow.Ticks}";
            var Response = ExternalWalletRegistraion(name, customer.Id.ToString());
            var jsonstring = Response.Content;

            var normalized = TryUnwrapDoubleEncodedJson(jsonstring);
            var jsonStrings = JsonConvert.DeserializeObject<ExternalWalletResponseDto>(normalized);

            return jsonStrings;
        }
        private static string TryUnwrapDoubleEncodedJson(string content)
        {
            content = content?.Trim();
            if (string.IsNullOrEmpty(content)) return content;

            // If the whole payload is a quoted JSON string, unwrap once
            if ((content.StartsWith("\"") && content.EndsWith("\"")) ||
                (content.StartsWith("'") && content.EndsWith("'")))
            {
                try
                {
                    var inner = JsonConvert.DeserializeObject<string>(content);
                    if (!string.IsNullOrWhiteSpace(inner) &&
                        (inner.TrimStart().StartsWith("{") || inner.TrimStart().StartsWith("[")))
                    {
                        return inner;
                    }
                }
                catch { /* not double-encoded, keep as-is */ }
            }

            return content;
        }


        private async Task ExternalWallets(PayeeAccountsEntity payeeEntity, ExternalWalletResponseDto walletResponseDto, PayeeAccountsDetailsEntity payeeAccountsDetails)
        {

            ExternalWalletsReqDto walletsReqDto = new();
            walletsReqDto = AddressExternalWallets(payeeEntity.AccNoorWalletAddress, string.Empty);

            var custwallet = await _transactionContext.customerWallets.Where(x => x.CustomerId == payeeEntity.CustomerId && x.Currency == payeeEntity.WalletCode && x.Network == payeeEntity.Network).Select(x => x.CoinNetworkId).FirstOrDefaultAsync();

            RestResponse response = ExternalWalletsPost($"Fireblocks/external_wallets/{walletResponseDto.Id}/{custwallet}", walletsReqDto);
            string jsonString = response.Content;

            var normalized = TryUnwrapDoubleEncodedJson(jsonString);
            var result = JsonConvert.DeserializeObject<ExternalWalletResponse>(normalized);
            await ExternalWalletsPayeeDetails(payeeEntity, result, payeeAccountsDetails);
        }

        private async Task ExternalWalletsPayeeDetails(PayeeAccountsEntity payeeEntity, ExternalWalletResponse? result, PayeeAccountsDetailsEntity payeeDetails)
        {

            payeeDetails.Id = Guid.NewGuid();
            payeeDetails.TypeId = payeeEntity.Id;
            payeeDetails.ModuleName = "Wallets";
            payeeDetails.ProviderName = "Fireblocks";
            payeeDetails.ProviderRequestJson = JsonConvert.SerializeObject(result);
            payeeDetails.ProviderStatus = result?.status == "WAITING_FOR_APPROVAL" ? "Pending" : (result?.status == "APPROVED") ? "Approved" : (result?.status == "CANCELLED" || result?.status == "REJECTED" || result?.status == "FAILED") ? "Failed" : null;
            payeeDetails.CreatedDate = DateTime.UtcNow;
            payeeDetails.Remarks = result.remarks ?? result.message;

        }

        private static ExternalWalletsReqDto AddressExternalWallets(string address, string tag)
        {
            ExternalWalletsReqDto walletsReqDto = new()
            {
                address = address,
                tag = tag
            };

            return walletsReqDto;
        }
        private static ExternalReqDto AddressExternalWalletsRequest(string name, string refid)
        {
            return new ExternalReqDto
            {
                name = name,
                customerRefId = refid
            };
        }

        private static RestResponse ExternalWalletsPost(string endpoint, object body)
        {
            // Base URL only
            var client = new RestClient(CommonConnection.IntegrationURL);

            // Pass endpoint here instead of ""
            var request = new RestRequest(endpoint, Method.Post);
            request.AddHeader("Content-Type", "application/json");

            request.AddJsonBody(body);

            var response = client.Execute(request);
            return response;
        }

        private static RestResponse ExternalWalletsRegisttration(string endpoint, object body)
        {
            // Base URL only
            var client = new RestClient(CommonConnection.IntegrationURL);

            // Pass endpoint here instead of ""
            var request = new RestRequest(endpoint, Method.Post);
            request.AddHeader("Content-Type", "application/json");

            request.AddJsonBody(body);

            var response = client.Execute(request);
            return response;
        }

        private static RestResponse ExternalWalletRegistraion(string name, string refid)
        {
            var reqDto = AddressExternalWalletsRequest(name, refid);
            RestResponse response = ExternalWalletsRegisttration("Fireblocks/externalwallet", reqDto);

            return response;
        }

        public async Task<bool> RetryTransaction(RetryModel retryModel)
        {
            var transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(a => a.Id == retryModel.Id);

            if (transaction != null && transaction.State != "Approved" && transaction.State != "Rejected" && transaction.TransactionStatus == "Failed")
            {
                transaction.RetryCount = 0;
                transaction.TxRef = null;
                _transactionContext.transactionEntities.Update(transaction);
                await _transactionContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task OpenpaydAccountStatus(OpenpaydAccountStatus? model)
        {
            if (model == null || string.IsNullOrEmpty(model.accountHolderId))
                return;
            var json = JsonConvert.SerializeObject(model);
            var account = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.BankReferenceId == model.accountHolderId && x.Currency.ToLower() == model.currency.ToLower());
            if (account != null)
            {
                var transaction = await _transactionContext.transactionEntities.Where(x => x.TypeId == account.Id).OrderByDescending(x => x.CreatedDate).FirstOrDefaultAsync();
                account.BankStatus = model.status.Equals(CommonConstants.Suspended, StringComparison.OrdinalIgnoreCase) ? CommonConstants.Freeze : model.status.Equals(CommonConstants.Closed, StringComparison.OrdinalIgnoreCase) ? CommonConstants.Closed : model.status.Equals(CommonConstants.Active, StringComparison.OrdinalIgnoreCase) ? CommonConstants.Approved : account.BankStatus;
                account.AccNoOrCryptoAddress = model.iban ?? account.AccNoOrCryptoAddress;
                account.BIC = model.bic ?? account.BIC;
                account.BankVAId = model.internalAccountId;
                account.BBAN = model.iban;
                account.ModifiedDate = DateTime.UtcNow;
                account.BankDetails = json;
                account.AccountId = model.accountId ?? account.AccountId;
                _transactionContext.customerWallets.Update(account);
                await _transactionContext.SaveChangesAsync();


                if (transaction != null && account.BankStatus == CommonConstants.Approved)
                {
                    await customerLevelBonusServiceBus(transaction);
                }

                Nofitications.SendNofitications(account.CustomerId, "Bank Account Creation", $"Your {account.Currency} bank account has been approved. You can now start using it.", "Banks", "");
                EmailNotifications.NotificationServiceBus(account.Id, account.CustomerId, CommonConstants.Banks, CommonConstants.AccountCreation, CommonConstants.Approved, _configuration, _logger);
            }
        }

        public async Task<bool> SavePendingDepositswithModel(OpenpaydPayIn? model)
        {
            var transaction = new TransactionEntity();
            var bankAccount = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.BankVAId == model.internalAccountId);
            var providerConfig = TransactionConfiguration();
            var KYTProvider = providerConfig.GetValueOrDefault("KYT");
            var adminAprrovals = _transactionContext.TenantConfigurationEntities.Where(x => x.Name == "TransactionApproval").Select(x => x.ValueOrJson).FirstOrDefault();
            var tenantConfigurationData = JsonConvert.DeserializeObject<TenentConfigurationViewModel>(adminAprrovals);
            var vaultWithdrawDepositRequiresAdminApproval = tenantConfigurationData.bank_deposit_fiat_requires_admin_approval;
            var rateinBase = _currencyConversion.CurrencyConverters(bankAccount.Currency ?? string.Empty, CommonConnection.BaseCurrency, 1, _cache);

            var transactions = _transactionContext.transactionEntities.Where(x => x.TransactionReferenceId == model.transactionId).FirstOrDefault();
            if (transactions == null)
            {
                var customer = await _transactionContext.customerEntities.FirstOrDefaultAsync(x => x.Id == bankAccount.CustomerId);

                var supportedProducts = await _transactionContext.productsEntities.Where(a => a.Code == bankAccount.Currency && a.SupportedActions != null).ToListAsync();
                var product = supportedProducts.FirstOrDefault(p => p.SupportedActions!.Any(a => string.Equals(a?.Trim(), TransactionConstants.BANKDEPOSITFIAT, StringComparison.OrdinalIgnoreCase)));

                var usdtworthamount = bankAccount.Currency.ToLower() == CommonConnection.BaseCurrency.ToLower() ? 1 : await CurrencyConverters(bankAccount.Currency, CommonConnection.BaseCurrency, 1);

                var commissions = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType, customer.ReferralValue, customer.Id, product.Id, customer.ReferralPercentage, Convert.ToDecimal(model.amount.value), customer.AccountType, customer.AffiliateReferralCode, customer.ReferralCode, TransactionConstants.BANKDEPOSITFIAT, 0, null, null, false, usdtworthamount);

                decimal? beforeBalance = bankAccount.Amount;
                decimal? afterBalance = bankAccount.Amount + Convert.ToDecimal(commissions.ReceivedAmount);

                TransactionEntity transactionEntity = new TransactionEntity();
                transactionEntity.RateinBase = rateinBase;
                FiatSweepingEntity fiatSweepingEntity = new FiatSweepingEntity();

                string txId = GenerateTransactionCode("D");



                if (vaultWithdrawDepositRequiresAdminApproval == "true")
                {

                    transaction = await InsertOpenpaydBankDepositTransaction(model, bankAccount, beforeBalance, afterBalance, txId, transactionEntity, commissions, vaultWithdrawDepositRequiresAdminApproval, KYTProvider, rateinBase);
                    if (KYTProvider != null && (KYTProvider.ToLower() == "sumsub" || KYTProvider.ToLower() == "aml"))
                    {
                        AmlServiceBusModelDto aMLServiceBusModelDto = new();
                        try
                        {
                            aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
                            aMLServiceBusModelDto.Address = transaction.AccNoOrCryptoAddress;
                            aMLServiceBusModelDto.TxHash = transaction.SenderAccountNumber;
                            aMLServiceBusModelDto.Direction = "deposit";
                            aMLServiceBusModelDto.CustomerId = transactionEntity.CustomerId;
                            aMLServiceBusModelDto.Provider = KYTProvider;

                            SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusTopic").Value);
                            await senders.SendMessage(aMLServiceBusModelDto);
                        }
                        catch
                        {
                            _logger.Error("AML ServiceBus Model Object:", aMLServiceBusModelDto);
                        }
                    }
                    await _transactionContext.SaveChangesAsync();
                    await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, "Bank Deposit Fiat", $"Your deposit request for {SetFiat(transactionEntity.Amount ?? 0.00M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} has been submitted.", WalletConstant.Bank);
                    EmailNotifications.NotificationServiceBus(transaction.Id, bankAccount.CustomerId, WalletConstant.BanksDepositFiat, WalletConstant.BanksDepositFiat, WalletConstant.Submitted, _configuration, _logger);
                }

                else
                {
                    if (KYTProvider == null)
                    {
                        var bankAccountMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == bankAccount.WalletId);
                        if (bankAccountMaster != null)
                        {
                            bankAccountMaster.Available = bankAccountMaster.Available + Convert.ToDecimal(commissions.ReceivedAmount);
                            _transactionContext.customerWalletMasters.Update(bankAccountMaster);
                        }
                        bankAccount.Amount = bankAccount.Amount + Convert.ToDecimal(commissions.ReceivedAmount);
                        _transactionContext.customerWallets.Update(bankAccount);
                        if (CommonConnection.IsCommonFiatWallets == "true")
                        {

                            var exchangeWalletList = _transactionContext.customerWallets
                                .Where(x => x.Id != bankAccount.Id && x.Currency == bankAccount.Currency && x.CustomerId == bankAccount.CustomerId && x.Type.ToLower() == "exchange")
                            .ToList();

                            List<CustomerWallet> customerWalletEntityLst = new();
                            List<CustomerWalletMaster> customerWalletMasterEntityLst = new();
                            if (exchangeWalletList.Any())
                            {
                                foreach (var wallet in exchangeWalletList)
                                {
                                    wallet.Amount = (wallet.Amount ?? 0) + Convert.ToDecimal(commissions.ReceivedAmount);
                                    customerWalletEntityLst.Add(wallet);
                                }
                                _transactionContext.customerWallets.UpdateRange(customerWalletEntityLst);
                            }
                        }
                    }
                    transaction = await InsertOpenpaydBankDepositTransaction(model, bankAccount, beforeBalance, afterBalance, txId, transactionEntity, commissions, vaultWithdrawDepositRequiresAdminApproval, KYTProvider, rateinBase);

                    //if (transaction != null && transaction.Comission > 0)
                    //{
                    //    InterTransfer(transaction);
                    //}



                    if (KYTProvider != null && (KYTProvider.ToLower() == "sumsub" || KYTProvider.ToLower() == "aml"))
                    {
                        AmlServiceBusModelDto aMLServiceBusModelDto = new();
                        try
                        {
                            aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
                            aMLServiceBusModelDto.Address = transaction.AccNoOrCryptoAddress;
                            aMLServiceBusModelDto.TxHash = transaction.SenderAccountNumber;
                            aMLServiceBusModelDto.Direction = "deposit";
                            aMLServiceBusModelDto.CustomerId = transactionEntity.CustomerId;
                            aMLServiceBusModelDto.Provider = KYTProvider;

                            SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusTopic").Value);
                            await senders.SendMessage(aMLServiceBusModelDto);

                        }
                        catch
                        {
                            _logger.Error("AML ServiceBus Model Object:", aMLServiceBusModelDto);
                        }
                    }
                    await _transactionContext.SaveChangesAsync();
                    await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, "Bank Deposit Fiat", $"Your deposit request for {SetFiat(transaction.Amount ?? 0.00M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} has been submitted.", WalletConstant.Bank);
                    EmailNotifications.NotificationServiceBus(transaction.Id, bankAccount.CustomerId, WalletConstant.BanksDepositFiat, WalletConstant.BanksDepositFiat, WalletConstant.Submitted, _configuration, _logger);
                }




                decimal ourcost = CommonConnection.IsSandbox == "true" ? 5 : (model.fee?.value ?? 0);
                ReCalculateProfit(transaction.Id, ourcost);

            }
            return true;
        }

        private void InterTransfer(TransactionEntity? transaction)
        {
            InternalTransferVM internalTransModel = new InternalTransferVM()
            {
                DestinationId = transaction.TxWallet.ToLower() == CommonConstants.EUR.ToLower() ? "" : transaction.TxWallet.ToLower() == CommonConstants.GBP.ToLower() ? "" : string.Empty,
                Amount = SetFiat(transaction.Comission ?? 0),
                Description = CommonConstants.FeeTransfer,
                Currency = transaction.TxWallet,
                TransferType = CommonConstants.Openpayd
            };
            var depositPayload = JsonConvert.SerializeObject(internalTransModel);
            _logger.Information(CommonConstants.BankAccountStateChangeThirdpartyIntigrationExecutionStartedInService, depositPayload);
            RestResponse individualResponse = IntegrationPostAync(depositPayload, "bank/OpenpaydInternalTransfer");
        }

        private async Task<TransactionEntity> InsertOpenpaydBankDepositTransaction(OpenpaydPayIn model, CustomerWallet bankAccount, decimal? beforeBalance, decimal? afterBalance, string txId, TransactionEntity transactionEntity, CommissionValues commissions, string vaultWithdrawDepositRequiresAdminApproval, string KYTProvider, decimal? rateinBase)
        {
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = bankAccount.CustomerId;
            transactionEntity.CustomerWalletId = bankAccount.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = txId;
            transactionEntity.TxType = WalletConstant.Deposit;
            transactionEntity.TxRef = Guid.NewGuid().ToString();
            transactionEntity.TxSource = "Banks";
            transactionEntity.TxSubType = "Fiat";
            transactionEntity.ProductType = "depositfiat";
            transactionEntity.TxWallet = bankAccount.Currency;
            transactionEntity.Volume = commissions.RequestedAmount;
            transactionEntity.Network = bankAccount.Network;
            transactionEntity.AccNoOrCryptoAddress = bankAccount.AccNoOrCryptoAddress;
            transactionEntity.RateinBase = 0M;
            transactionEntity.Before = beforeBalance;
            transactionEntity.After = afterBalance;
            transactionEntity.Action = TransactionConstants.bankdepositfiat;
            transactionEntity.TXActionType = TransactionConstants.BankDeposit;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.Amount = commissions.ReceivedAmount;
            transactionEntity.Fee = commissions.Fee;
            transactionEntity.Status = 1;
            transactionEntity.SenderName = model.senderName;
            transactionEntity.SenderAccountNumber = model.senderIban;
            if (KYTProvider == null)
            {
                transactionEntity.AdminState = vaultWithdrawDepositRequiresAdminApproval == "true" ? TransactionConstants.Submitted : TransactionConstants.Approved;
                transactionEntity.State = vaultWithdrawDepositRequiresAdminApproval == "true" ? TransactionConstants.Submitted : TransactionConstants.Approved;
                await customerLevelBonusServiceBus(transactionEntity);
            }
            else
            {
                transactionEntity.AdminState = TransactionConstants.Submitted;
                transactionEntity.State = TransactionConstants.Submitted;
                transactionEntity.AMLStatus = TransactionConstants.Pending;

            }
            transactionEntity.CommissionJson = commissions.CommissionJson;
            transactionEntity.TransactionReferenceId = model.transactionId;

            //commisions
            transactionEntity.TotalComission = commissions.TotalComission;
            transactionEntity.Comission = commissions.CommissionValue;
            transactionEntity.FlatFee = commissions.FlatFee;
            transactionEntity.Profit = commissions.Profit;
            transactionEntity.CompanyProfit = commissions.CompanyProfit;
            transactionEntity.NetProfit = commissions.NetProfit;
            transactionEntity.OurCost = commissions.OurCost;
            transactionEntity.AffilateFee = commissions.AffilateFee;
            transactionEntity.AffilateFeePercentage = commissions.AffilateFeePercentage;
            transactionEntity.RateinBase = rateinBase;
            transactionEntity.Price = rateinBase;
            transactionEntity.NetProfitInBase = commissions.NetProfitInBase;
            transactionEntity.CompanyProfitInBase = commissions.CompanyProfitInBase;
            transactionEntity.ReferenceLevels = commissions.RefLevels;
            transactionEntity.TotalReferelAmount = commissions.TotalreferelAmount;
            transactionEntity.ReferenceType = commissions.RefType;
            transactionEntity.CommissionJson = commissions.CommissionJson;
            _transactionContext.transactionEntities.Add(transactionEntity);
            return transactionEntity;
        }

        public async Task OpenpaydWithdraw(OpenpaydPayoutModel? model, string payload)
        {
            var transaction = await _transactionContext.transactionEntities.Where(x => x.TransactionReferenceId == model.transactionId).FirstOrDefaultAsync();
            var product = await _transactionContext.productsEntities.Where(x => x.Code == transaction.TxWallet).FirstOrDefaultAsync();

            if (transaction != null)
            {
                if (model.status.ToLower() == TransactionConstants.Completed.ToLower())
                {
                    transaction.TransactionStatus = model.status;
                    transaction.ModifiedDate = DateTime.UtcNow;
                    transaction.State = TransactionConstants.Approved;
                    transaction.AdminState = TransactionConstants.Approved;
                    _transactionContext.transactionEntities.Update(transaction);
                    await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, "Bank Withdraw Fiat", $"Your withdrawal request for {SetFiat(transaction.Volume ?? 0.0m).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} has been approved.", TransactionConstants.Bank);
                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId ?? Guid.Empty, WalletConstant.BanksWithdrawFiat, WalletConstant.BanksWithdrawFiat, WalletConstant.Approved, _configuration, _logger);
                    await customerLevelBonusServiceBus(transaction);

                }
                if (model.status.ToLower() == TransactionConstants.Failed.ToLower())
                {
                    transaction.TransactionStatus = TransactionConstants.Rejected;
                    transaction.ModifiedDate = DateTime.UtcNow;
                    transaction.State = TransactionConstants.Rejected;
                    transaction.AdminState = TransactionConstants.Approved;
                    _transactionContext.transactionEntities.Update(transaction);
                    var customerWallet = await _transactionContext.customerWallets.Where(x => x.Id == transaction.CustomerWalletId).FirstOrDefaultAsync();
                    if (customerWallet != null)
                    {
                        customerWallet.Amount = (customerWallet.Amount ?? 0) + transaction.Volume;
                        _transactionContext.customerWallets.Update(customerWallet);

                        var customerwallerMaster = await _transactionContext.customerWalletMasters.Where(x => x.Id == customerWallet.WalletId).FirstOrDefaultAsync();
                        if (customerwallerMaster != null)
                        {
                            customerwallerMaster.Available = (customerwallerMaster.Available ?? 0) + transaction.Volume;
                            _transactionContext.customerWalletMasters.Update(customerwallerMaster);
                        }
                    }
                    if (CommonConnection.IsCommonFiatWallets == "true")
                    {

                        var exchangeWalletList = _transactionContext.customerWallets.Where(x => x.Id != transaction.CustomerWalletId && x.Currency == transaction.TxWallet && x.CustomerId == transaction.CustomerId && x.Type.ToLower() == "exchange")
                            .ToList();
                        List<CustomerWallet> customerWalletEntityLst = new();
                        List<CustomerWalletMaster> customerWalletMasterEntityLst = new();
                        if (exchangeWalletList.Any())
                        {
                            foreach (var wallet in exchangeWalletList)
                            {
                                wallet.Amount = (wallet.Amount ?? 0) + transaction.Volume;
                                customerWalletEntityLst.Add(wallet);
                            }
                            _transactionContext.customerWallets.UpdateRange(customerWalletEntityLst);
                        }
                    }
                    await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, "Bank Withdraw Fiat", $"Your withdrawal request for {SetFiat(transaction.Volume ?? 0.0m).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} has been rejected. The amount has been credited back to your wallet.", TransactionConstants.Bank);
                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId ?? Guid.Empty, WalletConstant.BanksWithdrawFiat, WalletConstant.BanksWithdrawFiat, WalletConstant.Rejected, _configuration, _logger);

                }
                _transactionContext.SaveChanges();

                decimal ourcost = CommonConnection.IsSandbox == "true" ? 5 : (model.fee?.value ?? 0);
                ReCalculateProfit(transaction.Id, ourcost);
            }

        }

        public async Task<string> DepositTransactionStateChange(DepositStateChange depositStateChange)
        {
            var transactionData = await _transactionContext.transactionEntities.Where(a => a.Id == depositStateChange.Id && a.AMLStatus.ToLower() == "rejected").FirstOrDefaultAsync();
            if (transactionData != null)
            {

                if (depositStateChange.State.ToLower() == "approved")
                {

                }
                else if (depositStateChange.State.ToLower() == "rejected")
                {

                }




                return "Transaction Updated Sucessfully";
            }
            else
            {
                throw new DomainException("Transaction was Not Found");
            }
        }
        #endregion

        #region Utila
        public async Task UtilaDeposit(UtilaPayload transactionData)
        {
            _logger.Information(TransactionConstants.UtilaDeposit_Method_Request_Started, transactionData);
            if (transactionData?.details?.transactionStateUpdated?.newState.ToUpper() == "CONFIRMED")
            {
                var data = await _custodianService.GetTransaction(transactionData.resource.Split('/')?.Last());
                await CallBackInsertion(data);

                var response = JsonConvert.DeserializeObject<UtilaTransactionModel>(data);

                if (response.transaction.note.ToUpper() == "SWEEPING FROM CUSTOMER VAULT TO COLLECTION VAULT")
                {
                    _logger.Information(TransactionConstants.UtilaDeposit_Method_Sweeping_Started, response);
                    DepositTransferModel depositTransferModel = new DepositTransferModel();
                    depositTransferModel.data = new();
                    depositTransferModel.data.destination = new();
                    depositTransferModel.data.destinationAddress = response.transaction.transfers.FirstOrDefault()?.destinationAddress.value;
                    depositTransferModel.data.sourceAddress = response.transaction.transfers.FirstOrDefault()?.sourceAddress.value;
                    depositTransferModel.data.txHash = response.transaction.hash;
                    depositTransferModel.data.assetId = response.transaction.transfers.FirstOrDefault()?.asset;
                    depositTransferModel.data.amount = response.transaction.transfers.FirstOrDefault()?.amount;
                    depositTransferModel.data.externalTxId = transactionData.resource.Split('/')?.Last();
                    await CryptoSweepTransactionHashUpdate(depositTransferModel);
                    _logger.Information(TransactionConstants.UtilaDeposit_Method_Sweeping_Completed, response);
                }
                else if (response.transaction.note.ToUpper().Contains("FILLING GAS AMOUNT FROM GAS STATION TO VAULT ACCOUNT"))
                {
                    _logger.Information(TransactionConstants.UtilaDeposit_Method_GasUpdate_Started, response);
                    DepositTransferModel depositTransferModel = new DepositTransferModel();
                    depositTransferModel.data = new();
                    depositTransferModel.data.destination = new();
                    depositTransferModel.data.destinationAddress = response.transaction.transfers.FirstOrDefault()?.destinationAddress.value;
                    depositTransferModel.data.sourceAddress = response.transaction.transfers.FirstOrDefault()?.sourceAddress.value;
                    depositTransferModel.data.txHash = response.transaction.hash;
                    depositTransferModel.data.assetId = response.transaction.transfers.FirstOrDefault()?.asset;
                    depositTransferModel.data.amount = response.transaction.transfers.FirstOrDefault()?.amount;
                    depositTransferModel.data.externalTxId = transactionData.resource.Split('/')?.Last();
                    await CryptoGasUpdate(depositTransferModel);
                    _logger.Information(TransactionConstants.UtilaDeposit_Method_GasUpdate_Completed, response);
                }
                else if (response.transaction.note.ToUpper() == "WALLETS WITHDRAW FROM FBVAULT2EXTERNAL")
                {
                    _logger.Information(TransactionConstants.UtilaDeposit_Method_WithdrawUpdate_Started, response);
                    CallBackTransferModel transactiondata = new CallBackTransferModel();

                    transactiondata.externalTxId = transactionData.resource.Split('/')?.Last();
                    transactiondata.TransactionHas = response.transaction.hash;
                    transactiondata.feeCurrency = response.transaction.transfers.FirstOrDefault()?.asset;
                    transactiondata.DestinationAddress = response.transaction.transfers.FirstOrDefault()?.destinationAddress.value;
                    transactiondata.Asset = response.transaction.transfers.FirstOrDefault()?.asset;

                    await TransactionHashUpdate(transactiondata, false);
                    _logger.Information(TransactionConstants.UtilaDeposit_Method_WithdrawUpdate_Completed, response);

                }
                else
                {
                    var address = response.transaction.transfers.FirstOrDefault()?.destinationAddress.value;
                    var transfer = response?.transaction?.transfers?.FirstOrDefault();
                    var asset = transfer?.asset;

                    var assetLower = asset.ToLower();
                    var result = await (from c in _transactionContext.customerEntities
                                        join cw in _transactionContext.customerWallets
                                            on c.Id equals cw.CustomerId
                                        where cw.Status == 1 && cw.AccNoOrCryptoAddress == address
                                        select new
                                        {
                                            c.VaultAccountId
                                        })
                            .FirstOrDefaultAsync();
                    if (result != null)
                    {
                        DepositTransferModel depositTransferModel = new DepositTransferModel();
                        depositTransferModel.data = new();
                        depositTransferModel.data.destination = new();
                        depositTransferModel.data.destination.id = result.VaultAccountId;
                        depositTransferModel.data.destinationAddress = response.transaction.transfers.FirstOrDefault()?.destinationAddress.value;
                        depositTransferModel.data.sourceAddress = response.transaction.transfers.FirstOrDefault()?.sourceAddress.value;
                        depositTransferModel.data.txHash = response.transaction.hash;
                        depositTransferModel.data.assetId = response.transaction.transfers.FirstOrDefault()?.asset;
                        depositTransferModel.data.amount = response.transaction.transfers.FirstOrDefault()?.amount;
                        var fromCurrency = await _transactionContext.WalletConfigurationsEntities.Where(x => x.CoinNetworkId.ToLower() == assetLower).Select(x => x.WalletCode).FirstOrDefaultAsync();
                        if (fromCurrency != null)
                        {
                            var cryptoRatesinusd = _exchangeRates.GeCryproRates(new List<string> { fromCurrency }, CommonConnection.BaseCurrency).GetAwaiter().GetResult();
                            cryptoRatesinusd.TryGetValue(fromCurrency, out var usdrate);
                            var amountInUsd = Convert.ToDecimal(depositTransferModel.data.amount) * usdrate;
                            _logger.Information(TransactionConstants.Crypto_Deposit_ConversionUsd, usdrate);
                            if (amountInUsd > 1)
                                await CryptoDeposit(depositTransferModel);
                            _logger.Information(TransactionConstants.Crypto_Deposit_Completed, response);
                        }
                    }
                }
            }

            if (transactionData?.details?.transactionStateUpdated?.newState.ToUpper() == "DROPPED")
            {
                _logger.Information(TransactionConstants.UtilaDeposit_Method_Dropped_Started, transactionData);
                var data = await _custodianService.GetTransaction(transactionData.resource.Split('/')?.Last());
                await CallBackInsertion(data);

                var response = JsonConvert.DeserializeObject<UtilaTransactionModel>(data);
                var transactionId = transactionData.resource.Split('/')?.Last();
                var transactionEntity = await _transactionContext.transactionEntities.Where(a => a.TxRef == transactionId).FirstOrDefaultAsync();
                if (transactionEntity != null)
                {
                    transactionEntity.TxRef = response.transaction.hash;
                    transactionEntity.State = "Rejected";
                    transactionEntity.AdminState = "Rejected";
                    transactionEntity.TransactionStatus = "Failed";

                    _transactionContext.transactionEntities.Update(transactionEntity);

                    CustomerWallet? customerWallet = await _transactionContext.customerWallets.Where(a => a.CustomerId == transactionEntity.CustomerId && a.Id == transactionEntity.CustomerWalletId).FirstOrDefaultAsync();
                    if (customerWallet == null)
                    {

                    }
                    else
                    {
                        CustomerWalletMaster? customerWalletMaster = await _transactionContext.customerWalletMasters.Where(a => a.Id == customerWallet.WalletId).FirstOrDefaultAsync();
                        WithdrawaCryptoAmountUpdate(transactionEntity.Volume ?? 0.0m, customerWalletMaster, customerWallet);

                        await TransactionNotification(transactionEntity, transactionEntity.Volume ?? 0, "Withdraw Crypto", "Wallets");
                        await _transactionContext.SaveChangesAsync();
                        Nofitications.SendNofitications(transactionEntity.CustomerId.Value, WalletConstant.withdrawcrypto, "Your " + transactionEntity.TxType.ToLower() + " of " + SetFiat(transactionEntity.Amount ?? 0.00M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transactionEntity.TxWallet + " " + WalletConstant.IsRejscted, WalletConstant.Exchange, CommonConstants.Customer);
                        EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "Transaction", "WithdrawCrypto", transactionEntity.State, _configuration, _logger);
                        _logger.Information(TransactionConstants.UtilaDeposit_Method_Dropped_Completed, response);
                    }
                }

            }
        }

        private static async Task CallBackInsertion(string data)
        {
            var connectionString = CommonConnection.DBConnection;

            using (var connection = new SqlConnection(connectionString))
            {
                const string insertQuery = @"
            INSERT INTO Callbacklogs (CreatorUserId, CreationTime, Source, Payload)
            VALUES (@CreatorUserId, GETDATE(), @Source, @Payload)";

                using (var cmd = new SqlCommand(insertQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@CreatorUserId", 1);
                    cmd.Parameters.AddWithValue("@Source", "Utila");
                    cmd.Parameters.AddWithValue("@Payload", data);

                    await connection.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        #endregion Utila

        public async Task<bool> FundsReversal(FundsReversalModel fundsReversal)
        {
            _logger.Verbose(TransactionConstants.FundsReversal_Method_Executed_Started_In_Service, fundsReversal);
            _logger.Debug(TransactionConstants.FundsReversal_Method_Executed_Started_In_Service, fundsReversal);

            var data = await (from trans in _transactionContext.transactionEntities
                              join cust in _transactionContext.customerEntities
                              on trans.CustomerId equals cust.Id
                              join wallet in _transactionContext.customerWallets
                              on trans.CustomerWalletId equals wallet.Id
                              where trans.Id == fundsReversal.Id && trans.AMLStatus.ToLower() == "rejected" && trans.State.ToLower() == "rejected" && trans.Action.ToUpper() == "DEPOSIT CRYPTO"
                              select new
                              {
                                  Transaction = trans,
                                  cust.VaultAccountId,
                                  wallet
                              }
                              ).FirstOrDefaultAsync();
            if (data == null || data.Transaction == null)
            {
                return false;
            }
            if (data.Transaction.IsFundsReversal != null)
            {
                throw new DomainException("You have already refunded the amount for this transaction.");
            }
            Guid fundReversalId = Guid.NewGuid();
            ResponseModel txData = null;
            var transaction = data.Transaction;
            if (CommonConnection.Provider?.ToLower() == "dfns")
            {
                var vaultIdsData = JsonConvert.DeserializeObject<List<VaultModel>>(data.VaultAccountId);
                var networkId = vaultIdsData.FirstOrDefault(x => x.Network.Equals(data.wallet.CoinNetworkId, StringComparison.OrdinalIgnoreCase));

                txData = _custodianService.Transfer(networkId.WalletId, data.wallet.CoinNetworkId, fundsReversal.Address, transaction.Volume.ToString(), fundReversalId.ToString(), "REVERT_BACK_FUNDS", "", data.wallet.DfnsCoinNetwork, data.wallet.ContractAddress);

                if (string.IsNullOrEmpty(txData.ResponseData))
                {
                    throw new DomainException("Please contact the administration.");
                }
            }
            else
            {
                string vaultAccountId = data.VaultAccountId;
                string coinNetWorkId = data.wallet.CoinNetworkId;
                if (!string.IsNullOrEmpty(vaultAccountId) && !string.IsNullOrEmpty(coinNetWorkId))
                {
                    ICustodianService custodianService = new CustodianApplicationService(_logger);
                    txData = _custodianService.Transfer(vaultAccountId, coinNetWorkId, fundsReversal.Address, transaction.Volume.ToString(), fundReversalId.ToString(), "REVERT_BACK_FUNDS");
                    if (string.IsNullOrEmpty(txData.ResponseData))
                    {
                        throw new DomainException("Please contact the administration.");
                    }
                }

            }
            FundsReversalEntity fundsReversalEntity = new();
            fundsReversalEntity.Id = fundReversalId;
            fundsReversalEntity.TransactionId = fundsReversal.Id;
            fundsReversalEntity.Address = fundsReversal.Address;
            fundsReversalEntity.Amount = fundsReversal.Amount;
            fundsReversalEntity.TransactionType = "Deposit";
            fundsReversalEntity.Currency = fundsReversal.Currency;
            fundsReversalEntity.Network = fundsReversal.Network;
            fundsReversalEntity.Attachments = fundsReversal.Attachments;
            fundsReversalEntity.Remarks = fundsReversal.Remarks;
            fundsReversalEntity.Hash = txData.ResponseData;
            fundsReversalEntity.CreatedBy = "System";
            fundsReversalEntity.ModifiedBy = fundsReversal.ModifiedBy;
            fundsReversalEntity.CreatedDate = DateTime.UtcNow;
            _transactionContext.fundsReversalEntities.Add(fundsReversalEntity);

            transaction.IsFundsReversal = false;
            _transactionContext.Update(transaction);

            await _transactionContext.SaveChangesAsync();

            _logger.Information(TransactionConstants.FundsReversal_Method_Executed_Completed);
            return true;
        }







        public async Task<string> RevertBackFunds(DepositTransferModel transactiondata)
        {
            _logger.Information(Wallet.Infra.WalletLoggers.RevertBackFunds_Method_Request_Came, transactiondata);

            var txHash = await _transactionContext.fundsReversalEntities.FirstOrDefaultAsync(a => a.Hash == transactiondata.data.txHash);
            if (txHash == null)
            {
                var referenceId = transactiondata.data.externalTxId.Split("__")[0];
                if (referenceId != null)
                {
                    var fundsReversal = await _transactionContext.fundsReversalEntities.FirstOrDefaultAsync(a => a.Id == Guid.Parse(referenceId));
                    if (fundsReversal != null)
                    {
                        fundsReversal.Hash = transactiondata?.data?.txHash;
                        fundsReversal.ModifiedDate = DateTime.UtcNow;
                        _transactionContext.fundsReversalEntities.Update(fundsReversal);

                        var transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == fundsReversal.TransactionId);
                        if (transaction != null)
                        {
                            transaction.IsFundsReversal = true;
                            _transactionContext.transactionEntities.Update(transaction);
                        }
                        await _transactionContext.SaveChangesAsync();
                        _logger.Information(Wallet.Infra.WalletLoggers.RevertBackFunds_Method_Executed_Successfully, transactiondata);
                        return "Success";
                    }
                }

            }
            return "Failed";
        }

        public async Task<string> PatchFeeTransaction(string payload)
        {
            const int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    _logger.Information(CommonConstants.PatchFeeTransaction_Method_Request_Came, payload);

                    CardTransReq? cardTransactions = JsonConvert.DeserializeObject<CardTransReq>(payload);
                    if (cardTransactions != null)
                    {
                        var customerWalletData = await _transactionContext.customerWallets.FirstOrDefaultAsync(a => a.AccountId == cardTransactions.cardId);
                        if (customerWalletData != null)
                        {
                            var lstCustomerTransaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(a => a.CustomerWalletId == customerWalletData.Id && a.Action.ToLower() == "patch_fee" && a.TxTradeNo == cardTransactions.taskId && a.TransactionReferenceId == cardTransactions.originalTransactionId);
                            if (lstCustomerTransaction == null)
                            {
                                CurrencyConversion _currencyConversion = new CurrencyConversion();
                                var oneCoinValueinEur = _currencyConversion.CurrencyConverterSecondAPI("EUR", CommonConnection.BaseCurrency, 1, _cache);
                                var oneCoinValueinUsd = _currencyConversion.CurrencyConverterSecondAPI("USD", CommonConnection.BaseCurrency, 1, _cache);

                                TransactionEntity transactionEntity = new();
                                transactionEntity.Id = Guid.NewGuid();
                                transactionEntity.CustomerId = customerWalletData.CustomerId;
                                transactionEntity.CustomerWalletId = customerWalletData.Id;
                                transactionEntity.TxId = GenerateTransactionCode("PF");
                                transactionEntity.TxSource = "Cards";
                                transactionEntity.SourceWallet = "Cards";
                                transactionEntity.TxType = "Withdraw";
                                transactionEntity.TxSubType = "Fiat";
                                transactionEntity.TxWallet = customerWalletData.Currency;
                                transactionEntity.TxRef = cardTransactions.taskId;
                                transactionEntity.AccNoOrCryptoAddress = customerWalletData.AccNoOrCryptoAddress;
                                transactionEntity.Network = customerWalletData.Network;
                                decimal? rateInBase = customerWalletData.Currency == CommonConnection.BaseCurrency ? oneCoinValueinEur : oneCoinValueinUsd;
                                transactionEntity.RateinBase = rateInBase;
                                transactionEntity.Price = 1;
                                transactionEntity.Volume = Convert.ToDecimal(cardTransactions.amount);
                                transactionEntity.Before = customerWalletData.PatchFee;
                                transactionEntity.Amount = Convert.ToDecimal(cardTransactions.amount);
                                transactionEntity.After = customerWalletData.PatchFee + transactionEntity.Volume;
                                transactionEntity.Comission = 0.0M;
                                transactionEntity.Fee = 0.0M;
                                transactionEntity.Profit = 0.0M;
                                transactionEntity.CreatedBy = "System";
                                transactionEntity.CreatedDate = DateTime.UtcNow;
                                transactionEntity.Action = "Patch Fee";
                                transactionEntity.TxActionFrom = transactionEntity.Action;
                                transactionEntity.TxTradeNo = cardTransactions?.taskId;
                                transactionEntity.State = cardTransactions?.status?.ToUpper() == "SUCCESS" ? "Approved" : "Rejected";
                                transactionEntity.AdminState = cardTransactions?.status?.ToUpper() == "SUCCESS" ? "Approved" : "Rejected";
                                transactionEntity.IsCompleted = true;
                                transactionEntity.MerchantName = cardTransactions?.remarks;
                                transactionEntity.Remarks = cardTransactions?.remarks;
                                transactionEntity.TransactionReferenceId = cardTransactions?.originalTransactionId;
                                transactionEntity.ProductId = customerWalletData.ProductId;
                                transactionEntity.Status = (int)RecordStatus.Disable;
                                transactionEntity.TxDate = !string.IsNullOrEmpty(cardTransactions?.transactionDate) ? Convert.ToDateTime(cardTransactions?.transactionDate) : DateTime.UtcNow;

                                var originalVersion = customerWalletData.ConcurrencyStamp;
                                customerWalletData.ConcurrencyStamp = Guid.NewGuid().ToString();
                                _transactionContext.Entry(customerWalletData).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;

                                _transactionContext.transactionEntities.Add(transactionEntity);
                                if (cardTransactions?.status?.ToUpper() == "SUCCESS")
                                {
                                    customerWalletData.PatchFee += Convert.ToDecimal(cardTransactions?.amount);
                                    _transactionContext.customerWallets.Update(customerWalletData);
                                }
                                await _transactionContext.SaveChangesAsync();
                                _logger.Information(CommonConstants.PatchFeeTransaction_Method_Executed_Successfully);
                                return "Success";
                            }
                        }
                    }
                    _logger.Information(CommonConstants.PatchFeeTransaction_Method_Executed_Successfully);
                    return "Failed";
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.Error(ex, "Concurrency exception during DepositTopUp attempt {Attempt}", attempt + 1);
                    _transactionContext.ChangeTracker.Clear();
                    if (attempt == maxRetries - 1)
                        return "Failed";

                    await Task.Delay(Random.Shared.Next(10, 50));
                }
            }
            return "Failed";
        }

        public async Task<bool?> AveniaTransfer(string payload)
        {
            _logger.Information(TransactionConstants.AveniaTransferPayloadReceived, payload);
            var avenia = JsonConvert.DeserializeObject<AveniaResultViewModel>(payload);
            var accountId = avenia.Event.AccountId;
            await Task.Delay(3000);

            if (avenia.Event.Subscription.ToUpper() == "KYC")
            {
                _logger.Information("Processing Avenia KYC event for AccountId: {AccountId}", accountId);
                string kycId = avenia.Event.Data.Attempt.Id.ToString();
                string status = avenia.Event.Data.Attempt.Status?.ToUpper() ?? "";
                string result = avenia.Event.Data.Attempt.Result?.ToUpper() ?? "";

                var providerCustomer = await _transactionContext.providerCustomerEntities
                    .FirstOrDefaultAsync(x => x.ReferenceId == accountId && x.KycReferenceId == kycId);

                if (providerCustomer == null)
                    return false;

                var customer = await _transactionContext.customerEntities
                    .FirstOrDefaultAsync(x => x.Id == providerCustomer.CustomerId);

                if (customer == null)
                    return false;

                var customerWallet = await _transactionContext.customerWallets
                    .FirstOrDefaultAsync(x => x.CustomerId == customer.Id
                                           && x.Provider.ToLower() == "avenia"
                                           && x.State.ToLower() != "approved");

                if (customerWallet == null)
                    return false;

                // 1️⃣ PENDING or PROCESSING
                if (status == "PENDING" || status == "PROCESSING")
                {
                    var response = await AccountInfo(providerCustomer);
                    _logger.Information("Avenia KYC status is {Status} for CustomerId {CustomerId}", status, customer.Id);

                    if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                    {
                        _logger.Error("Avenia AccountInfo API failed for CustomerId: {CustomerId}", customer.Id);
                        return false;
                    }

                    var accountDetails = JsonConvert.DeserializeObject<AveniaAccountInfoViewModel>(response.Content);

                    string formatted = FormatState(status);

                    providerCustomer.KycStatus = formatted;
                    providerCustomer.Remarks = accountDetails.AccountInfo.IdentityStatus;
                    customerWallet.BankStatus = formatted;
                    customerWallet.State = formatted;

                    _transactionContext.providerCustomerEntities.Update(providerCustomer);
                    _transactionContext.customerWallets.Update(customerWallet);
                    await _transactionContext.SaveChangesAsync();

                    _logger.Information("KYC {Status} updated for CustomerId {CustomerId}", status, customer.Id);
                }
                // 2️⃣ COMPLETED → APPROVED
                else if (status == "COMPLETED" && result == "APPROVED")
                {
                    var response = await AccountInfo(providerCustomer);
                    _logger.Information("Avenia KYC status is {Status} for CustomerId {CustomerId}", status, customer.Id);

                    if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                    {
                        _logger.Error("Avenia AccountInfo API failed for CustomerId: {CustomerId}", customer.Id);
                        return false;
                    }

                    var accountDetails = JsonConvert.DeserializeObject<AveniaAccountInfoViewModel>(response.Content);
                    string formatted = FormatState(result);

                    customerWallet.State = formatted;
                    customerWallet.BankStatus = formatted;
                    customerWallet.AccNoOrCryptoAddress = accountDetails.BrCode;

                    providerCustomer.KycStatus = formatted;
                    providerCustomer.Remarks = accountDetails.AccountInfo.IdentityStatus;

                    _transactionContext.customerWallets.Update(customerWallet);
                    _transactionContext.providerCustomerEntities.Update(providerCustomer);
                    await _transactionContext.SaveChangesAsync();

                    Nofitications.SendNofitications(
                        customer.Id,
                        "Account Creation",
                        $"Your {customerWallet.Currency} account request has been approved",
                        TransactionConstants.Payments,
                        "Customer"
                    );

                    EmailNotifications.NotificationServiceBus(
                        customerWallet.Id,
                        customerWallet.CustomerId,
                        TransactionConstants.PayOutCrypto,
                        TransactionConstants.PayOutCrypto,
                        formatted,
                        _configuration,
                        _logger
                    );
                }
                // 3️⃣ COMPLETED → FAILED / REJECTED
                else if (status == "COMPLETED" && (result == "FAILED" || result == "REJECTED"))
                {
                    string formatted = FormatState(result);

                    customerWallet.State = formatted;
                    customerWallet.BankStatus = formatted;
                    customerWallet.Resonforcancelation = avenia.Event.Data.Attempt.ResultMessage;

                    providerCustomer.KycStatus = formatted;
                    providerCustomer.Remarks = avenia.Event.Data.Attempt.ResultMessage;

                    _transactionContext.customerWallets.Update(customerWallet);
                    _transactionContext.providerCustomerEntities.Update(providerCustomer);
                    await _transactionContext.SaveChangesAsync();

                    Nofitications.SendNofitications(
                        customer.Id,
                        "Account Creation",
                        $"Your {customerWallet.Currency} account request has been rejected",
                        TransactionConstants.Payments,
                        "Customer"
                    );

                    EmailNotifications.NotificationServiceBus(
                        customerWallet.Id,
                        customerWallet.CustomerId,
                        TransactionConstants.PayOutCrypto,
                        TransactionConstants.PayOutCrypto,
                        formatted,
                        _configuration,
                        _logger
                    );
                }

                return true;
            }
            else if (avenia?.Event?.Subscription == "TICKET" && (avenia.Event.Data?.Type ?? "").ToUpper() == "TICKET-COMPLETE"
           && (avenia.Event.Data?.Ticket?.Quote?.InputPaymentMethod ?? "").ToUpper() == "INTERNAL" && (avenia.Event.Data?.Ticket?.Quote?.OutputPaymentMethod ?? "").ToUpper() == "INTERNAL"
           && (avenia.Event.Data?.Ticket?.Quote?.InputCurrency.ToUpper() != avenia.Event.Data?.Ticket?.Quote?.OutputCurrency))
            {
                _logger.Information("Processing Avenia TICKET-COMPLETE event for AccountId: {AccountId}", accountId);
                var status = (avenia.Event.Data?.Ticket?.Status ?? "").ToUpper();
                var ticketId = avenia.Event.Data?.Ticket?.Id;

                if (status != "PAID" && status != "FAILED")
                {
                    _logger.Information("Ignoring TICKET-COMPLETE with non-final status: {Status}", status);
                    return true;
                }
                TransactionEntity transaction = await _transactionContext.transactionEntities.Where(x => x.SellOrderId == ticketId && x.State == "pending").FirstOrDefaultAsync();

                if (transaction == null)
                {
                    _logger.Information(
                        "No pending transaction found for TicketId={TicketId}. Probably already processed.",
                        ticketId);
                    return true;
                }

                transaction.State = "Processing";
                transaction.ModifiedDate = DateTime.UtcNow;
                _transactionContext.transactionEntities.Update(transaction);
                await _transactionContext.SaveChangesAsync();

                if (status == "PAID")
                    transaction.State = "Approved";
                else if (status == "FAILED")
                    transaction.State = "Failed";

                transaction.ModifiedDate = DateTime.UtcNow;
                var WalletAmountUpdation = await _transactionContext.customerWallets.Where(a => a.Id == transaction.CustomerWalletId).FirstOrDefaultAsync();
                var WalletmasterAmountUpdation = await _transactionContext.customerWalletMasters.Where(a => a.Id == WalletAmountUpdation.WalletId).FirstOrDefaultAsync();
                if (transaction.State == "Approved")
                {
                    if (transaction.TxType.ToLower() == "buy")
                    {
                        transaction.State = "Approved";
                        transaction.SellOrderId = ticketId;
                        transaction.Remarks = "Approved by provider";
                        _transactionContext.transactionEntities.Update(transaction);
                        if (WalletAmountUpdation != null && transaction != null)
                        {
                            WalletAmountUpdation.Amount += transaction.ToValue;
                            if (WalletmasterAmountUpdation != null)
                                WalletmasterAmountUpdation.Available += transaction.ToValue;

                            _transactionContext.customerWallets.Update(WalletAmountUpdation);
                            if (WalletmasterAmountUpdation != null)
                                _transactionContext.customerWalletMasters.Update(WalletmasterAmountUpdation);
                        }
                        await _auditLogInsertion.InsertAuditLog(transaction.CustomerId, "Exchange", "Buy", "", "", "", JsonConvert.SerializeObject(payload), "After deducting amount:" + transaction.ToValue, null, _logger, _configuration);
                    }
                    else if (transaction.TxType.ToLower() == "sell")
                    {
                        // SELL APPROVED → add fiat
                        if (transaction != null)
                        {
                            WalletAmountUpdation.Amount += transaction.Amount;
                            if (WalletmasterAmountUpdation != null)
                                WalletmasterAmountUpdation.Available += transaction.Amount;

                            _transactionContext.customerWallets.Update(WalletAmountUpdation);
                            if (WalletmasterAmountUpdation != null)
                                _transactionContext.customerWalletMasters.Update(WalletmasterAmountUpdation);
                        }
                    }
                    _logger.Information("Transaction Approved: TxId={TxId}", transaction.TxId);

                    var messageTitle = (transaction.TxType.ToLower() == "sell")
                        ? $"Your sell order has been approved. {SetFiat(transaction.Amount ?? 0.00m)} {transaction.TxWallet} has been credited into your fiat wallet."
                        : $"Your buy order has been approved. {SetCrypto(transaction.Volume ?? 0.0m)} {transaction.TxWith} has been credited into your crypto wallet.";

                    await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, transaction.TxType, messageTitle, "Exchange", "Customer");

                    await _auditLogInsertion.InsertAuditLog(transaction.CustomerId, "Exchange", transaction.TxType, "", "", null,
                        JsonConvert.SerializeObject(transaction), "Exchange-" + transaction.TxType, transaction.Id, _logger, _configuration);
                    if (transaction != null)
                    {
                        decimal fee = transaction.OurCost ?? 0.0m;
                        NewCommissionCalculation.ReCalculateProfit(transaction.Id, fee);
                    }
                    var totalReferalAmount = transaction.TotalReferelAmount ?? 0;

                    if (transaction.ReferenceLevels != null && totalReferalAmount > 0 && transaction.State.ToLower() == "approved")
                    {
                        await _auditLogInsertion.InsertAuditLog(transaction.CustomerId, "Exchange", "Referralbonus If started", "", "", "", "", "Referralbonus", transaction.Id, _logger, _configuration);

                        CustomerLevelBonusDto customerLevelBonusDto = new CustomerLevelBonusDto();
                        {
                            customerLevelBonusDto.TransactionId = transaction.Id;
                            customerLevelBonusDto.CustomerId = transaction.CustomerId!.Value;
                        }
                        await _auditLogInsertion.InsertAuditLog(transaction.CustomerId, "Exchange", "Referralbonus servicebus started", "", "", "", "", "Referralbonus", transaction.Id, _logger, _configuration);

                        SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);
                        await sender.SendMessage(customerLevelBonusDto);
                        await _auditLogInsertion.InsertAuditLog(transaction.CustomerId, "Exchange", "Referralbonus servicebus completed", "", "", "", "", "Referralbonus", transaction.Id, _logger, _configuration);
                    }
                }
                else if (transaction.State == "Failed")
                {
                    var failureReason = avenia.Event.Data?.Ticket?.FailureReason;

                    if (transaction.TxType.ToLower() == "buy")
                    {
                        transaction.State = "Failed";
                        transaction.Remarks = failureReason;
                        _transactionContext.transactionEntities.Update(transaction);
                        // BUY FAILED → refund fiat
                        if (transaction != null && WalletAmountUpdation != null)
                        {
                            WalletAmountUpdation.Amount += transaction.ToValue;
                            if (WalletmasterAmountUpdation != null)
                                WalletmasterAmountUpdation.Available += transaction.ToValue;

                            _transactionContext.customerWallets.Update(WalletAmountUpdation);
                            if (WalletmasterAmountUpdation != null)
                                _transactionContext.customerWalletMasters.Update(WalletmasterAmountUpdation);
                        }
                    }
                    else if (transaction.TxType.ToLower() == "sell")
                    {
                        if (transaction != null && WalletAmountUpdation != null)
                        {
                            WalletAmountUpdation.Amount += transaction.ToValue;
                            if (WalletmasterAmountUpdation != null)
                                WalletmasterAmountUpdation.Available += transaction.ToValue;

                            _transactionContext.customerWallets.Update(WalletAmountUpdation);
                            if (WalletmasterAmountUpdation != null)
                                _transactionContext.customerWalletMasters.Update(WalletmasterAmountUpdation);
                        }
                    }

                    _logger.Information("Transaction Failed: TxId={TxId}, Reason={Reason}",
                        transaction.TxId,
                        failureReason);

                    var messageTitle = (transaction.TxType.ToLower() == "sell") ? "Your sell order is failed" : "Your buy order is failed";

                    await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, transaction.TxType, messageTitle, "Exchange", "");

                    await _auditLogInsertion.InsertAuditLog(transaction.CustomerId, "Exchange", transaction.TxType, "", "",
                        null, JsonConvert.SerializeObject(transaction), "Exchange-" + transaction.TxType + "-Failed", transaction.Id, _logger, _configuration);
                }



                await _transactionContext.SaveChangesAsync();
                return true;
            }




            else if (avenia.Event.Subscription == "TICKET"
         && (avenia.Event.Data?.Ticket?.Quote?.InputPaymentMethod ?? "").ToUpper() == "PIX")
            {
                var ticketId = avenia.Event.Data?.Ticket?.Id;
                var eventType = (avenia.Event.Data?.Type ?? "").ToUpper();

                _logger.Information("Avenia PIX callback received. Type: {Type}, TicketId: {TicketId}, AccountId: {AccountId}",
                    eventType, ticketId, avenia.Event.AccountId);

                if (string.IsNullOrWhiteSpace(ticketId))
                {
                    _logger.Warning("PIX callback ignored: TicketId is empty. AccountId: {AccountId}", avenia.Event.AccountId);
                    return true;
                }
                var transaction = await _transactionContext.transactionEntities
                    .FirstOrDefaultAsync(t => t.TxRef == ticketId);

                if (eventType == "DEPOSIT-PROCESSING")
                {
                    _logger.Information("Deposit execution started. TicketId: {TicketId}", ticketId);
                    if (transaction != null)
                    {
                        _logger.Information("Transaction already exists for TicketId: {TicketId}. Skipping insertion.", ticketId);
                        return true;
                    }

                    var (providerCustomer, customer) = await GetCustomerByAccountId(avenia.Event.AccountId);
                    if (providerCustomer == null || customer == null)
                        return true;

                    var (wallet, walletMaster, product) = await GetBrlWalletAndMaster(customer.Id);
                    if (wallet == null || walletMaster == null || product == null)
                        return true;

                    var inputAmount = Convert.ToDecimal(avenia.Event.Data.Ticket.Quote.InputAmount);

                    var inFeeObj = avenia.Event.Data.Ticket.Quote.AppliedFees
                        .FirstOrDefault(x => (x.Type ?? "").ToUpper() == "IN FEE");

                    decimal inFeeAmount = 0m;
                    if (inFeeObj != null && !string.IsNullOrWhiteSpace(inFeeObj.Amount))
                        inFeeAmount = decimal.Parse(inFeeObj.Amount, CultureInfo.InvariantCulture);

                    var cryptoRatesinusd = _exchangeRates
                        .GeCryproRates(new List<string> { wallet.Currency }, CommonConnection.BaseCurrency)
                        .GetAwaiter().GetResult();

                    cryptoRatesinusd.TryGetValue(wallet.Currency, out var usdrate);

                    var commission = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission,
                        customer.MemberShipType ?? string.Empty,
                        customer.ReferralValue ?? string.Empty, customer.Id, product.Id, customer.ReferralPercentage, inputAmount, customer.AccountType ?? string.Empty,
                        customer.AffiliateReferralCode ?? string.Empty, customer.ReferralCode ?? string.Empty, TransactionConstants.PAYINFIAT,
                        0, product.Name, null, null, usdrate);

                    var netAmount = inputAmount - (commission.TotalComission ?? 0m);
                    if (netAmount < 0) netAmount = 0m;

                    var txEntity = await DepositTransactionInsertion(customer, wallet, walletMaster, ticketId, inputAmount, inFeeAmount, commission, netAmount);
                    _logger.Information("Deposit transaction created. TxId: {TxId}, TicketId: {TicketId}", txEntity.TxId, ticketId);
                    return true;
                }


                else if (eventType == "DELIVERY-PROCESSING" || eventType == "DEPOSIT-SUCCESS")
                {
                    _logger.Information("Updating transaction state to Pending. TicketId: {TicketId}", ticketId);

                    if (transaction == null)
                    {
                        _logger.Warning("Transaction not found for TicketId: {TicketId} while setting Pending", ticketId);
                        return true;
                    }

                    transaction.State = "Pending";
                    transaction.AdminState = "Pending";
                    transaction.ModifiedDate = DateTime.UtcNow;

                    await _transactionContext.SaveChangesAsync();

                    _logger.Information("Transaction updated to Pending. TicketId: {TicketId}", ticketId);
                    return true;
                }
                else if (eventType == "DELIVERY-SUCCESS")
                {
                    _logger.Information("Processing DELIVERY-SUCCESS. TicketId: {TicketId}, AccountId: {AccountId}",
                        ticketId, avenia.Event.AccountId);

                    if (transaction == null)
                    {
                        _logger.Warning("Transaction not found for TicketId: {TicketId} on DELIVERY-SUCCESS", ticketId);
                        return true;
                    }

                    if ((transaction.State ?? "").ToUpper() == "APPROVED")
                    {
                        _logger.Information("Transaction already approved for TicketId: {TicketId}. Skipping.", ticketId);
                        return true;
                    }

                    var (providerCustomer, customer) = await GetCustomerByAccountId(avenia.Event.AccountId);
                    if (providerCustomer == null || customer == null)
                        return true;

                    var (wallet, walletMaster, product) = await GetBrlWalletAndMaster(customer.Id);
                    if (wallet == null || walletMaster == null)
                        return true;

                    var credit = transaction.Amount ?? 0m;

                    wallet.Amount += credit;
                    walletMaster.Available = (walletMaster.Available ?? 0m) + credit;
                    transaction.State = "Approved";
                    transaction.AdminState = "Approved";
                    transaction.ModifiedDate = DateTime.UtcNow;


                    //Sweep table insertion 
                    //List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSweepAddress>();  // //need to pass here AveniaWalletAddress from configuration
                    //var sweepAddress = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "walletAddress" && a.Coin.ToUpper() == transaction.TxWallet.ToUpper());
                    //if (sweepAddress == null)
                    //{
                    //    throw new DomainException(TransactionConstants.SweepAddress_not_found);

                    //}


                    var aveniaMainAccountData = await _transactionContext.TenantConfigurationEntities.FirstOrDefaultAsync(a => a.Name == "AveniaMainAccountWalletDetails");
                    var wallets = JsonConvert.DeserializeObject<List<AveniaWalletConfig>>(aveniaMainAccountData.ValueOrJson)
                                 ?? new List<AveniaWalletConfig>();
                    var tronAddress = wallets.FirstOrDefault(w => w.Chain.Equals("TRON", StringComparison.OrdinalIgnoreCase))?.WalletAddress;

                    if (string.IsNullOrWhiteSpace(tronAddress))
                        throw new DomainException("TRON wallet address not found in configuration.");

                    var existingSweep = await _transactionContext.fiatSweepingEntities.FirstOrDefaultAsync(s => s.TransactionReference == ticketId && s.Provider == "Avenia");
                    var fromCurrency = (avenia.Event.Data?.Ticket.Quote.InputCurrency ?? "").ToUpper();
                    var toCurrency = (avenia.Event.Data?.Ticket.Quote.OutputCurrency ?? "").ToUpper();

                    if (existingSweep == null)
                    {
                        FiatSweepingEntity fiatSweeping = new()
                        {
                            Id = Guid.NewGuid(),
                            CustomerId = customer.Id,
                            TransactionId = transaction.Id,
                            TransactionReference = ticketId,
                            TxDate = DateTime.UtcNow,
                            Amount = transaction.Amount,
                            SourceAddress = wallet.AccNoOrCryptoAddress,
                            DestinationAddress = tronAddress,
                            FromCurrency = fromCurrency,
                            ToCurrency = toCurrency,
                            Provider = "Avenia",
                            ProviderState = "Submitted",
                            State = "Submitted",
                            CreatedDate = DateTime.UtcNow,
                            RetryCount = 0,
                            Remarks = "Sweeping from Avenia subaccount wallet to master wallet"
                        };

                        _transactionContext.fiatSweepingEntities.Add(fiatSweeping);
                        _logger.Information("Fiat sweep inserted. TicketId: {TicketId}, Destination: {Destination}",
       ticketId, tronAddress);
                    }
                    else
                    {
                        _logger.Information("Fiat sweep already exists. TicketId: {TicketId}. Skipping sweep insert.", ticketId);
                    }

                    await _transactionContext.SaveChangesAsync();

                    _logger.Information("Wallet credited + transaction approved. TicketId: {TicketId}, Credit: {Credit}",
                        ticketId, credit);

                    return true;
                }

                _logger.Information("PIX event ignored (unsupported type). Type: {Type}, TicketId: {TicketId}", eventType, ticketId);
                return true;
            }




            else if (avenia.Event.Subscription == "TICKET"
        && (avenia.Event.Data?.Ticket?.Quote?.InputPaymentMethod ?? "").ToUpper() == (avenia.Event.Data?.Ticket?.Quote?.OutputPaymentMethod ?? "").ToUpper() && (avenia.Event.Data?.Ticket?.Quote?.InputCurrency.ToUpper() == avenia.Event.Data?.Ticket?.Quote?.OutputCurrency.ToUpper()))
            {
                _logger.Information("Sweep method execution started");

                var eventType = (avenia.Event.Data?.Type ?? "").ToUpper();
                string? externalIdStr = avenia?.Event?.Data?.Ticket?.ExternalId;
                if (!System.Guid.TryParse(externalIdStr, out var externalId))
                {
                    return false;
                }

                var status = (avenia.Event.Data?.Ticket?.Status ?? "").ToUpper();

                if (eventType == "DELIVERY-SUCCESS" && status == "PAID")
                {
                    var sweepTransaction = await _transactionContext.fiatSweepingEntities.FirstOrDefaultAsync(a => a.Id == externalId);
                    if (sweepTransaction != null)

                    {
                        sweepTransaction.State = "Approved";
                        sweepTransaction.ProviderState = "Approved";
                        sweepTransaction.ModifiedDate = DateTime.UtcNow;
                        _transactionContext.fiatSweepingEntities.Update(sweepTransaction);
                        await _transactionContext.SaveChangesAsync();

                    }
                }
            }


            _logger.Information(TransactionConstants.AveniaTransferProcessedSuccessfully);
            return true;
        }


        private async Task<TransactionEntity> DepositTransactionInsertion(CustomerEntity customer, CustomerWallet wallet, CustomerWalletMaster walletMaster, string ticketId, decimal inputAmount, decimal inFeeAmount, CommissionValues commission, decimal netAmount)
        {
            var transactionEntity = new TransactionEntity
            {
                Id = Guid.NewGuid(),
                CustomerId = customer.Id,
                ProductId = wallet.ProductId,
                TxId = GenerateTransactionCode("D"),
                TxRef = ticketId,
                TxDate = DateTime.UtcNow,
                TxSource = "Payments",
                TxType = "PayIn",
                TxSubType = wallet.CurrencyType,
                TxWallet = wallet.Currency,
                AccNoOrCryptoAddress = wallet.AccNoOrCryptoAddress,

                Volume = inputAmount,
                Before = wallet.Amount,
                Amount = netAmount,
                After = wallet.Amount + netAmount,

                Remarks = "BRL Deposit processing",
                State = "Pending",
                AdminState = "Pending",
                Status = (int)RecordStatus.Active,
                CreatedDate = DateTime.UtcNow,

                TxActionFrom = "PayIn Fiat",
                Action = "Deposit",
                ProductType = "PayIn Fiat",
                TXActionType = "PayIn Fiat",

                CustomerWalletId = wallet.Id,
                CustomerWalletMasterId = walletMaster.Id,

                Comission = commission.CommissionValue,
                TotalComission = commission.TotalComission,
                Profit = commission.Profit,
                NetProfit = commission.NetProfit,
                NetProfitInBase = commission.NetProfitInBase,
                CompanyProfit = commission.CompanyProfit,
                CompanyProfitInBase = commission.CompanyProfitInBase,
                TotalReferelAmount = commission.TotalreferelAmount,
                OurCost = inFeeAmount,
                Fee = commission.Fee,
                ReferenceLevels = commission.RefLevels,
                ReferenceType = commission.RefType
            };

            await _transactionContext.AddAsync(transactionEntity);
            await _transactionContext.SaveChangesAsync();
            return transactionEntity;
        }

        private async Task<(ProviderCustomerEntity providerCustomer, CustomerEntity customer)> GetCustomerByAccountId(string accountId)
        {
            var providerCustomer = await _transactionContext.providerCustomerEntities
                .FirstOrDefaultAsync(a => a.ReferenceId == accountId);

            if (providerCustomer == null)
                return (null, null);

            var customer = await _transactionContext.customerEntities
                .FirstOrDefaultAsync(c => c.Id == providerCustomer.CustomerId);

            return (providerCustomer, customer);
        }


        private async Task<(CustomerWallet wallet, CustomerWalletMaster walletMaster, ProductsEntity product)> GetBrlWalletAndMaster(Guid customerId)
        {
            var wallet = await _transactionContext.customerWallets
                .FirstOrDefaultAsync(w => w.CustomerId == customerId && w.Currency == "BRL");

            if (wallet == null)
                return (null, null, null);

            var walletMaster = await _transactionContext.customerWalletMasters
                .FirstOrDefaultAsync(m => m.Id == wallet.WalletId);

            var product = await _transactionContext.productsEntities
                .FirstOrDefaultAsync(p => p.Id == wallet.ProductId);

            return (wallet, walletMaster, product);
        }

        private string FormatState(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;
            return char.ToUpper(value[0]) + value.Substring(1).ToLower();
        }


        // BUY APPROVED: add CRYPTO
        private void ApplyBuyApprove(TransactionEntity cryptoTx, CustomerWallet cryptoWallet, CustomerWalletMaster cryptoMaster)
        {
            if (cryptoTx == null || cryptoWallet == null)
                return;

            cryptoWallet.Amount += cryptoTx.Volume;
            if (cryptoMaster != null)
            {
                cryptoMaster.Available += cryptoTx.Volume;
            }

            _transactionContext.customerWallets.Update(cryptoWallet);
            if (cryptoMaster != null)
                _transactionContext.customerWalletMasters.Update(cryptoMaster);
        }

        // SELL APPROVED: add FIAT
        private void ApplySellApprove(TransactionEntity fiatTx, CustomerWallet fiatWallet, CustomerWalletMaster fiatMaster)
        {
            if (fiatTx == null || fiatWallet == null)
                return;

            fiatWallet.Amount += fiatTx.Amount;
            if (fiatMaster != null)
            {
                fiatMaster.Available += fiatTx.Amount;
            }

            _transactionContext.customerWallets.Update(fiatWallet);
            if (fiatMaster != null)
                _transactionContext.customerWalletMasters.Update(fiatMaster);
        }

        // BUY FAILED: refund FIAT
        private void ApplyBuyReject(TransactionEntity fiatTx, CustomerWallet fiatWallet, CustomerWalletMaster fiatMaster)
        {
            if (fiatTx == null || fiatWallet == null)
                return;

            fiatWallet.Amount += fiatTx.Amount;
            if (fiatMaster != null)
            {
                fiatMaster.Available += fiatTx.Amount;
            }

            _transactionContext.customerWallets.Update(fiatWallet);
            if (fiatMaster != null)
                _transactionContext.customerWalletMasters.Update(fiatMaster);
        }

        // SELL FAILED: refund CRYPTO
        private void ApplySellReject(TransactionEntity cryptoTx, CustomerWallet cryptoWallet, CustomerWalletMaster cryptoMaster)
        {
            if (cryptoTx == null || cryptoWallet == null)
                return;

            cryptoWallet.Amount += cryptoTx.Amount;
            if (cryptoMaster != null)
            {
                cryptoMaster.Available += cryptoTx.Amount;
            }

            _transactionContext.customerWallets.Update(cryptoWallet);
            if (cryptoMaster != null)
                _transactionContext.customerWalletMasters.Update(cryptoMaster);
        }


        private async Task<RestResponse> AccountInfo(ProviderCustomerEntity? providerCustomer)
        {
            string url = $"api/v1/SubAccount/Info/{providerCustomer.ReferenceId}";
            return await FillRestAPIExecution(string.Empty, url, Method.Get);
        }
        private async Task<RestResponse> FillRestAPIExecution(string req, string url, Method method)
        {
            var client = new RestClient(CommonConnection.MestaProviderBaseUrl + url);
            var request = new RestRequest
            {
                Method = method
            };

            if (!string.IsNullOrEmpty(req))
            {
                request.AddJsonBody(req);
                request.AddHeader("Content-Type", "application/json");
            }

            request.AddHeader("customerToken", CommonConnection.CustomerToken);

            return await client.ExecuteAsync(request);
        }






        #region rainCallbacks


        public async Task HandleRequested(RainBody? body, string? type)
        {
            try
            {
                if (body == null)
                    return;

                var spend = body.spend;
                if (spend == null)
                    return;

                var card = await _transactionContext.customerWallets.FirstOrDefaultAsync(c => c.CardTradeNo == spend.cardId);
                if (card == null)
                    return;

                var program = await _transactionContext.productsEntities.FirstOrDefaultAsync(c => c.Id == card.ProductId);
                if (program == null)
                    return;

                // Determine managed type
                var isRainManaged = program.ManagedType == "Rain-managed";
                if (isRainManaged)
                {
                    _logger.Information("Rain-managed program: ignoring requested event");
                    return;
                }

                // Self-managed: perform balance check
                var available = card.Amount; // assuming Amount = current available balance
                var requestAmount = spend.authorizedAmount / 100;

                string decision = available >= requestAmount ? "approved" : "declined";
                string reason = available >= requestAmount ? "Sufficient balance" : "Insufficient funds";

                if (decision == "approved")
                {
                    card.Amount -= requestAmount;
                    _transactionContext.customerWallets.Update(card);

                    var walletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(c => c.Id == card.WalletId);
                    if (walletMaster != null)
                    {
                        walletMaster.Available -= requestAmount;
                        _transactionContext.customerWalletMasters.Update(walletMaster);
                    }
                }


                //_logger.Information("Processing hold transaction.");
                //// Duplicate transaction check
                //var existingTxn = await _transactionContext.transactionEntities.FirstOrDefaultAsync(t => t.TxTradeNo == body.id);
                //if (existingTxn != null)
                //{
                //    _logger.Warning("Duplicate transaction detected. TransactionId: {TransactionId}", body.transaction_id);
                //    return BuildError("CARD0002", "Duplicate transaction", "Transaction ID already processed");
                //}
                //var updateWallets = await _walletContext.customerWalletMasters.Where(w => w.CustomerId == card.CustomerId && w.Type.ToLower() == "crypto" && (w.Available ?? 0) > 0).ToListAsync();

                //(isAmountAvailable, deductValues) = await CheckingAmount(authAmount, 0, 0, authAmount, (Guid)card.CustomerId, card.HoldAmount, card.Currency, card.ProductId, updateWallets);
                //if (!isAmountAvailable)
                //{
                //    _logger.Warning("Insufficient balance for hold.");
                //    return BuildError("CARD0001", "Insufficient balance", $"Insufficient balance for amount {authAmount}");
                //}
                //consumeRequestDto.Payload = payload;
                //consumeRequestDto.DeductAmountList = JsonConvert.SerializeObject(deductValues);
                //await ConsumeRequestInsertion(consumeRequestDto, provider, type, card, "Pending", "Withdraw");
                //decimal updatedBalances = 0;
                //foreach (var w in updateWallets)
                //{
                //    updatedBalances += GetCryptoInCurrency(w.Currency, card.Currency.ToUpper(), w.Available ?? 0);
                //}

                await SendRainAuthorizationResponseAsync(body.id, decision, reason);
                await _transactionContext.SaveChangesAsync();


            }
            catch (Exception ex)
            {
                _logger.Error("Error in HandleRequested: {Message}", ex.Message);
            }
        }

        private async Task SendRainAuthorizationResponseAsync(string transactionId, string status, string reason)
        {
            try
            {
                var apiUrl = $"https://api.rain.com/v1/transactions/{transactionId}/authorization-response";

                var payload = new
                {
                    status = status,    // "approved" or "declined"
                    reason = reason
                };

                using (var http = new HttpClient())
                {
                    http.DefaultRequestHeaders.Add("Authorization", $"Bearer {"RainApiKey"}");
                    http.DefaultRequestHeaders.Add("Accept", "application/json");

                    var json = JsonConvert.SerializeObject(payload);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await http.PostAsync(apiUrl, content);
                    var respContent = await response.Content.ReadAsStringAsync();

                    _logger.Information("Rain authorization response: {0}", respContent);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Error sending Rain authorization response: {Message}", ex.Message);
            }
        }

        public async Task HandleCreated(RainBody? body, string? type)
        {
            try
            {
                CardTransReq cardTransactions = new CardTransReq();
                TransactionEntity transactionEntity = new();
                string txId = "";
                if (type?.ToLower() == "spend")
                {

                    cardTransactions = FillRainCallBackPayload(body, cardTransactions);
                    txId = cardTransactions.notifyType.ToLower() == "consume" ? GenerateTransactionCode("C") : GenerateTransactionCode("F");
                    var customerWalletData = await _transactionContext.customerWallets.FirstOrDefaultAsync(c => c.CardTradeNo == body.spend.cardId);
                    if (customerWalletData == null)
                        return;

                    var program = await _transactionContext.productsEntities.FirstOrDefaultAsync(c => c.Id == customerWalletData.ProductId);
                    if (program == null)
                        return;

                    var transactions = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.TxTradeNo == body.id);
                    if (transactions != null)
                        return;

                    if (transactions == null)
                    {
                        string transactionType = (cardTransactions.notifyType.ToLower() == "consume" || cardTransactions.notifyType.ToLower() == "spend") ? "C" : cardTransactions.notifyType.ToLower() == "withdraw" ? "W" : cardTransactions.notifyType.ToLower() == "settlement" ? "C" : cardTransactions.notifyType.ToLower() == "maintenancefee" ? "M" : "F";

                        //CustomerConsumeInsertion(cardTransactions, customerWalletData, transactionEntity, transactionType);
                        if (customerWalletData != null && cardTransactions.status.ToUpper() == "PENDING")
                        {
                            decimal? Cardtranscationamounts = Convert.ToDecimal(cardTransactions.amount);
                            customerWalletData.Amount -= Cardtranscationamounts;
                            _transactionContext.customerWallets.Update(customerWalletData);
                            var customerWalletMasterData = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(c => c.Id == customerWalletData.WalletId);

                            if (customerWalletMasterData != null)
                            {
                                customerWalletMasterData.Available -= Cardtranscationamounts;
                                _transactionContext.customerWalletMasters.Update(customerWalletMasterData);
                            }
                        }
                        decimal? rateInBase = _currencyConversion.CurrencyConverterSecondAPI(customerWalletData.Currency, CommonConnection.BaseCurrency, 1, _cache);

                        transactionEntity = FillHandleCreatedTransaction(customerWalletData, cardTransactions, Convert.ToDecimal(cardTransactions.amount), transactionEntity, rateInBase, txId);

                        if (cardTransactions?.notifyType?.ToLower() == "fee" || cardTransactions?.notifyType?.ToLower() == "settlement" || cardTransactions?.notifyType?.ToLower() == "withdraw" || cardTransactions.notifyType.ToLower() == "maintenancefee")
                        {
                            var products = await _transactionContext.productsEntities.Where(x => x.Id == customerWalletData.ProductId && x.IsAutoSettlemet == true).FirstOrDefaultAsync();
                            if (products != null)
                            {
                                transactionEntity.State = "Approved";
                                transactionEntity.AdminState = "Approved";
                                transactionEntity.PreSettlementAmount = transactionEntity.Amount;
                                transactionEntity.PreSettlementDate = transactionEntity.TxDate;
                            }
                            else if (cardTransactions?.notifyType?.ToLower() == "withdraw")
                            {
                                transactionEntity.State = "Approved";
                                transactionEntity.AdminState = "Approved";
                            }
                        }
                        _transactionContext.transactionEntities.Add(transactionEntity);
                        _logger.Information(CommonConstants.CardTransactionsDetils_Method_TransactionEntity_Data, transactionEntity);
                        await _transactionContext.SaveChangesAsync();

                        if ((cardTransactions.notifyType.ToLower() == "settlement" || cardTransactions.notifyType.ToLower() == "consume") && cardTransactions.status.ToUpper() == "SUCCESS")
                        {
                            await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Online Payment", "Cards");
                        }
                        else if ((cardTransactions.notifyType.ToLower() == "settlement" || cardTransactions.notifyType.ToLower() == "consume") && cardTransactions.status.ToUpper() == "FAILED")
                        {
                            await TransactionconsumeNotification(transactionEntity, transactionEntity.Amount.Value, "Your Online Payment Rejected", "Cards");
                        }
                        else if (cardTransactions.notifyType.ToLower() == "fee" && cardTransactions.status.ToUpper() == "SUCCESS")
                        {
                            await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Online Payment Fee", "Cards");
                        }
                        else if (cardTransactions.notifyType.ToLower() == "withdraw" && cardTransactions.status.ToUpper() == "SUCCESS")
                        {
                            await TransactionNotification(transactionEntity, transactionEntity.Amount.Value, "Your  Withdraw Transaction", "Cards");
                        }
                    }
                }

                if (type?.ToLower() == "collateral")
                {

                    string refereceid = "";
                    var providerCustomers = await _transactionContext.providerCustomerEntities.FirstOrDefaultAsync(c => c.CompanyId == body.Collateral.companyId);
                    if (providerCustomers == null)
                    {
                        var provider = await _transactionContext.providerCustomerEntities.FirstOrDefaultAsync(c => c.ReferenceId == body.Collateral.userId);
                        if (provider == null)
                        {
                            return;
                        }
                        refereceid = provider.ReferenceId;
                    }
                    else
                    {
                        refereceid = providerCustomers.ReferenceId;

                    }

                    var customerWalletData = await _transactionContext.customerWallets.Where(c => c.CardsReferenceId == refereceid).ToListAsync();
                    if (customerWalletData == null || customerWalletData.Count < 1)
                        return;

                    //var program = await _transactionContext.productsEntities.FirstOrDefaultAsync(c => c.Id == customerWalletData.ProductId);
                    //if (program == null)
                    //    return;

                    var transactions = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.TxTradeNo == body.id);
                    if (transactions != null)
                        throw new Exception("");

                    if (transactions == null)
                    {
                        if (customerWalletData != null && customerWalletData.Count > 0)
                        {
                            var amount = body.Collateral.amount / 100;
                            customerWalletData.ForEach(c => c.Amount += amount);
                            _transactionContext.customerWallets.UpdateRange(customerWalletData);
                            var masterids = customerWalletData.Select(c => c.WalletId).ToList();
                            var customerWalletMasterData = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(c => masterids.Contains(c.Id));
                            if (customerWalletMasterData != null)
                            {
                                customerWalletMasterData.Available += body.Collateral.amount / 100;
                                _transactionContext.customerWalletMasters.UpdateRange(customerWalletMasterData);
                            }
                            await _transactionContext.SaveChangesAsync();
                        }

                    }



                }
            }
            catch
            {
            }
        }

        private CardTransReq FillRainCallBackPayload(RainBody body, CardTransReq cardTransactions)
        {
            decimal? Cardtranscationamount = body.spend.authorizedAmount / 100M;
            cardTransactions.amount = Cardtranscationamount.ToString();
            cardTransactions.notifyType = "consume";
            cardTransactions.status = body.spend.status;
            cardTransactions.taskId = body.id;
            cardTransactions.cardId = body.spend.cardId;
            cardTransactions.transactionDate = body.spend.authorizedAt.ToString();
            return cardTransactions;
        }

        private TransactionEntity FillHandleCreatedTransaction(CustomerWallet customerWalletData, CardTransReq cardTransactions, decimal? amount, TransactionEntity transactionEntity, decimal? rateInBase, string txId)
        {
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.CustomerId = customerWalletData.CustomerId;
            transactionEntity.CustomerWalletId = customerWalletData.Id;
            transactionEntity.TxId = txId;
            transactionEntity.TxSource = TransactionConstants.Cards;
            transactionEntity.TxType = TransactionConstants.Withdraw;
            transactionEntity.TxSubType = customerWalletData.CurrencyType;
            transactionEntity.TxWallet = customerWalletData.Currency;
            transactionEntity.TxRef = cardTransactions.taskId;
            transactionEntity.AccNoOrCryptoAddress = customerWalletData.AccNoOrCryptoAddress;
            transactionEntity.Network = customerWalletData.Network;
            transactionEntity.RateinBase = rateInBase;
            transactionEntity.Price = 1;
            transactionEntity.Volume = amount;
            transactionEntity.Before = customerWalletData.Amount;
            transactionEntity.Amount = amount;
            transactionEntity.After = customerWalletData.Amount - amount;
            transactionEntity.Comission = 0.0M;
            transactionEntity.TotalComission = 0.0M;
            transactionEntity.Fee = 0.0M;
            transactionEntity.Profit = 0.0M;
            transactionEntity.CreatedBy = "System";
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.SourceWallet = "Cards";
            transactionEntity.Action = cardTransactions.notifyType.ToLower() == "consume" || cardTransactions.notifyType.ToLower() == "settlement" ? "Consume" : cardTransactions.notifyType.ToLower() == "withdraw" ? "Withdraw" : cardTransactions.notifyType.ToLower() == "settlement" ? "consume" : "Fee";
            transactionEntity.State = cardTransactions.status.ToUpper() == "PENDING" ? "Pending" : "Rejected";
            transactionEntity.AdminState = cardTransactions.status.ToUpper() == "PENDING" ? "Pending" : "Rejected";
            transactionEntity.IsCompleted = true;
            transactionEntity.Remarks = cardTransactions.remarks;
            transactionEntity.TxTradeNo = cardTransactions.taskId;
            transactionEntity.TransactionReferenceId = cardTransactions.originalTransactionId;
            transactionEntity.ProductId = customerWalletData.ProductId;
            transactionEntity.Status = 1;
            transactionEntity.TxDate = !string.IsNullOrEmpty(cardTransactions.transactionDate) ? Convert.ToDateTime(cardTransactions.transactionDate) : DateTime.UtcNow;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            return transactionEntity;
        }


        public async Task HandleUpdated(RainBody body, string? type)
        {
            if (body == null)
                return;

            var spend = body.spend;
            if (spend == null)
                return;

            var txn = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.TxTradeNo == body.id);
            if (txn == null)
                return;

            txn.State = body.spend.status;  // e.g., "clearing", "reversed"
            txn.TxDate = DateTime.UtcNow;

            _transactionContext.transactionEntities.Update(txn);
            await _transactionContext.SaveChangesAsync();

        }

        public async Task HandleCompleted(RainBody body, string? type)
        {
            if (body == null)
                return;

            var spend = body.spend;
            if (spend == null)
                return;

            var transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.TxTradeNo == body.id);
            if (transaction == null)
                return;

            var card = await _transactionContext.customerWallets.FirstOrDefaultAsync(c => c.Id == transaction.CustomerWalletId);
            if (card == null)
                return;

            var program = await _transactionContext.productsEntities.FirstOrDefaultAsync(c => c.Id == transaction.ProductId);
            if (program == null)
                return;

            bool isRainManaged = program.ManagedType == "Rain-managed";

            if (!isRainManaged)
            {
                // Release held funds if previously deducted
                // If it’s a reversal/refund, add back the amount
                if (body.spend.status == "reversed")
                {
                    card.Amount += transaction.Amount ?? 0;
                    var walletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(c => c.Id == card.WalletId);
                    if (walletMaster != null)
                    {
                        walletMaster.Available += transaction.Amount ?? 0;
                        _transactionContext.customerWalletMasters.Update(walletMaster);
                    }
                    _transactionContext.customerWallets.Update(card);
                }
            }
            transaction.State = "Approved";
            transaction.AdminState = "Approved";
            transaction.Status = 1;
            transaction.TxDate = DateTime.UtcNow;
            _transactionContext.transactionEntities.Update(transaction);
            await _transactionContext.SaveChangesAsync();
            await TransactionNotification(transaction, transaction.Amount.Value, "Online Payment", "Cards");
        }


        public async Task HandleReversal(RainBody? body, string? type)
        {
            try
            {
                if (body == null)
                    return;

                var txnId = body.id;
                var spend = body.spend;
                var cardid = body.spend.cardId;
                if (spend == null)
                    return;

                var txn = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.TxTradeNo == txnId);
                if (txn == null)
                    return;

                var card = await _transactionContext.customerWallets.FirstOrDefaultAsync(c => c.CardTradeNo == cardid);
                if (card == null)
                    return;

                var program = await _transactionContext.productsEntities.FirstOrDefaultAsync(c => c.Id == card.ProductId);
                if (program == null)
                    return;

                bool isRainManaged = program.ManagedType == "Rain-managed";

                // If self-managed, release held funds back
                decimal amount = Math.Abs(txn.Amount ?? 0);
                if (!isRainManaged)
                {
                    card.Amount += amount;
                    _transactionContext.customerWallets.Update(card);

                    var walletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(c => c.Id == card.WalletId);
                    if (walletMaster != null)
                    {
                        walletMaster.Available += amount;
                        _transactionContext.customerWalletMasters.Update(walletMaster);
                    }
                }
                string txId = GenerateTransactionCode("D");
                TransactionEntity transaction = new();
                FillHandleReversalTransactionInsertion(card, amount, txId, transaction, txnId);
                await _transactionContext.SaveChangesAsync();
                await TransactionNotification(transaction, transaction.Amount.Value, "Online Payment", "Cards");
            }
            catch (Exception ex)
            {
                _logger.Error("Error in HandleReversal: {Message}", ex.Message);
            }
        }

        private void FillHandleReversalTransactionInsertion(CustomerWallet card, decimal amount, string txId, TransactionEntity transaction, string taskId)
        {
            transaction.Id = Guid.NewGuid();
            transaction.CustomerId = card.CustomerId;
            transaction.CustomerWalletId = card.Id;
            transaction.TxDate = DateTime.UtcNow;
            transaction.TxId = txId;
            transaction.TxSource = TransactionConstants.Cards;
            transaction.TxType = TransactionConstants.Deposit;
            transaction.TxSubType = card.CurrencyType;
            transaction.TxWallet = card.Currency;
            transaction.TxRef = taskId;
            transaction.Network = card.Network;
            //transaction.RateinBase = rateInBase;
            transaction.Price = 1;
            transaction.Volume = amount;
            transaction.Before = card.Amount;
            transaction.Amount = amount;
            transaction.After = card.Amount + amount;
            transaction.Comission = 0.0M;
            transaction.TotalComission = 0.0M;
            transaction.Fee = 0.0M;
            transaction.Profit = 0.0M;
            transaction.CreatedBy = "System";
            transaction.State = TransactionConstants.Pending;
            transaction.AdminState = TransactionConstants.Pending;
            transaction.Status = 1;
            transaction.CreatedDate = DateTime.UtcNow;
            transaction.SourceWallet = "Cards";
            transaction.IsCompleted = true;
            transaction.TxTradeNo = taskId;
            transaction.ProductId = card.ProductId;
            _transactionContext.transactionEntities.Add(transaction);

        }

        public async Task HandleRefundCreated(RainBody body, string? type)
        {
            try
            {
                if (body == null)
                    return;

                //var refundId = body.id;
                var spend = body.spend;
                //var cardid = body.spend.cardId;
                //var notifyType = body.type;
                //var status = body.spend.status;
                CardTransReq cardTransReq = new();
                var payloadData = FillRainCallBackPayload(body, cardTransReq);

                if (spend == null)
                    return;
                var card = await _transactionContext.customerWallets.FirstOrDefaultAsync(c => c.CardTradeNo == payloadData.cardId);
                if (card == null)
                    return;

                var program = await _transactionContext.productsEntities.FirstOrDefaultAsync(c => c.Id == card.ProductId);
                if (program == null)
                    return;

                var originalTxn = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.CustomerWalletId == card.Id && c.TxTradeNo == payloadData.taskId);
                if (originalTxn == null)
                    return;

                TransactionEntity transactionEntity = new();
                string txId = GenerateTransactionCode("D");
                FillHandleReversalTransactionInsertion(card, Convert.ToDecimal(payloadData.amount), txId, transactionEntity, payloadData.taskId);

                await _transactionContext.SaveChangesAsync();

                _logger.Information("Refund created for TxnId {0}", payloadData.taskId);

            }
            catch (Exception ex)
            {
                _logger.Error("Error in HandleRefundCreated: {Message}", ex.Message);
            }
        }

        public async Task HandleRefundCompleted(RainBody? body, string? type)
        {
            try
            {
                if (body == null)
                    return;

                var refundId = body.id;
                var spend = body.spend;
                var cardid = body.spend.cardId;

                if (spend == null)
                    return;

                var refundTxn = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.TxTradeNo == refundId);
                if (refundTxn == null)
                    return;

                var card = await _transactionContext.customerWallets.FirstOrDefaultAsync(c => c.CardTradeNo == cardid);
                if (card == null)
                    return;

                // Credit back refund amount
                card.Amount += (card.Amount ?? 0) + (refundTxn.Amount ?? 0);
                _transactionContext.customerWallets.Update(card);

                var walletMaster = await _transactionContext.customerWalletMasters.FirstOrDefaultAsync(c => c.Id == card.WalletId);
                if (walletMaster != null)
                {
                    walletMaster.Available += (walletMaster.Available ?? 0) + (refundTxn.Amount ?? 0);
                    _transactionContext.customerWalletMasters.Update(walletMaster);
                }


                refundTxn.State = "Approved";
                refundTxn.AdminState = "Approved";
                refundTxn.ModifiedDate = DateTime.UtcNow;

                _transactionContext.transactionEntities.Update(refundTxn);
                await _transactionContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.Error("Error in HandleRefundCompleted: {Message}", ex.Message);
            }
        }


        public async Task UpdateUserStatus(UserStatusDto? body)
        {
            try
            {
                if (body == null)
                    return;
                var txnId = body.id;
                var transactionEntity = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.TxTradeNo == body.id);
                if (transactionEntity == null)
                {
                    transactionEntity = await _transactionContext.transactionEntities.FirstOrDefaultAsync(c => c.TxTradeNo == body.companyId);
                }
                if (transactionEntity == null)
                    return;
                var customerWallet = await _transactionContext.customerWallets.FirstOrDefaultAsync(c => c.Id == transactionEntity.TypeId);
                if (customerWallet == null)
                    return;
                var customer = await _transactionContext.customerEntities.FirstOrDefaultAsync(c => c.Id == transactionEntity.CustomerId);
                if (customer == null)
                    return;

                if (body?.applicationStatus?.ToLower() == "approved")
                {
                    var providerCustomers = _transactionContext.providerCustomerEntities.Where(c => c.ReferenceId == body.id).FirstOrDefault();
                    if (providerCustomers == null)
                    {
                        ProviderCustomerEntity providerCustomersEntity = new ProviderCustomerEntity()
                        {
                            Id = Guid.NewGuid(),
                            CustomerId = customerWallet.CustomerId,
                            Provider = customerWallet.Provider,
                            ReferenceId = body?.id,
                            CreatedBy = "Syatem",
                            CreatedDate = DateTime.UtcNow,
                            ProductId = customerWallet.ProductId,
                            CompanyId = body?.companyId

                        };
                        _transactionContext.providerCustomerEntities.Add(providerCustomersEntity);
                    }


                    IProviderService rainServices = new RainApplicationService(_logger, _configuration, _cache);
                    var key = await ProviderKeysInfoNew(customerWallet.Provider);
                    string userid = body.id;
                    if (customer?.AccountType?.ToLower() == "business")
                    {
                        userid = body.companyId;
                    }
                    RainResponseDto response = await rainServices.GetContractAddress(userid, key, customer?.AccountType);
                    customerWallet.Resonforcancelation = body?.applicationReason;
                    customerWallet.RainDepositAddress = customerWallet.RainDepositAddress == null ? response?.referenceId : customerWallet.RainDepositAddress;
                    customerWallet.CardsReferenceId = body?.id;
                    customerWallet.AdminState = "Approved";
                    _transactionContext.customerWallets.Update(customerWallet);
                    await _transactionContext.SaveChangesAsync();
                    return;
                }
                else if (body?.applicationStatus?.ToLower() == "needsverification")
                {
                    customerWallet.Resonforcancelation = body?.applicationReason;
                    _transactionContext.customerWallets.Add(customerWallet);
                    await _transactionContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Error in HandleReversal: {Message}", ex.Message);
            }
        }

        #endregion rainCallbacks







        public async Task createcard(Guid cardid, Guid customerId)
        {
            _logger.Information(Wallet.Infra.WalletLoggers.raincreatecardexecutionstarted, cardid);

            var customerWallets = await _transactionContext.customerWallets.Where(a => a.CustomerId == customerId && a.Id == cardid && (a.Provider.ToLower() == ProviderConstants.rain || a.Provider.ToLower() == ProviderConstants.straitsx)).ToListAsync();
            if (customerWallets.Count > 0)
            {
                var customerWallet = customerWallets.Where(a => a.Id == cardid && a.State.ToLower() != "approved" && a.CardTradeNo == null && a.CardsReferenceId != null).FirstOrDefault();

                if (customerWallet != null)
                {
                    var providerCustomers = await _transactionContext.providerCustomerEntities.FirstOrDefaultAsync(a => a.CustomerId == customerWallet.CustomerId && a.Provider.ToLower() == customerWallet.Provider.ToLower() && a.ReferenceId == customerWallet.CardsReferenceId);

                    if (providerCustomers != null)
                    {
                        var products = await _transactionContext.productsEntities.FirstOrDefaultAsync(a => a.Id == customerWallet.ProductId);
                        var customers = await _transactionContext.customerEntities.FirstOrDefaultAsync(a => a.Id == customerWallet.CustomerId);
                        var customerIdTypes = await _transactionContext.customerIdTypes.FirstOrDefaultAsync(a => a.UserId == customers.UserId && a.ProductType.ToLower() == "cards" && a.Country != null);
                        CountryEntity countryEntity = new CountryEntity();

                        if ((customerIdTypes != null && customerIdTypes?.Country != null))
                        {
                            countryEntity = _transactionContext.countryEntities.Where(c => c.Name.ToLower() == customerIdTypes.Country.ToLower()).FirstOrDefault();

                        }

                        var address = _transactionContext.addressEntities.Where(c => c.CustomerId == customers.Id).FirstOrDefault();

                        //AddressEntity address = new AddressEntity();
                        //if (customerWallet?.ShippingAddressId != null)
                        //{
                        //    address = _transactionContext.addressEntities.Where(c => c.Id == customerWallet.ShippingAddressId).FirstOrDefault();

                        //}
                        //address = _transactionContext.addressEntities.Where(c => c.CustomerId == customers.Id).FirstOrDefault();
                        if ((address != null && address?.Country != null) && customers.AccountType.ToLower() == "personal")
                        {
                            countryEntity = _transactionContext.countryEntities.Where(c => c.Name.ToLower() == address.Country.ToLower()).FirstOrDefault();

                        }

                        ActivateDto activateDto = new ActivateDto()
                        {
                            userId = providerCustomers.ReferenceId,
                            cardId = customerWallet.CardsReferenceId,
                            type = customerWallet.CardType,
                            frequency = customerWallet.Frequency,
                            amount = customerWallet.DailyLimit,
                            firstName = customers.FirstName,
                            lastName = customers.LastName,
                            mobileCode = customers.PhoneCode,
                            mobileNumber = customers.PhoneNo,
                            currency = products.Code,
                            status = customerWallet.CardType?.ToLower() == "physical" ? "notActivated" : "active",

                            SHippingAddress = new SHippingAddress()
                            {
                                line1 = customers.AccountType.ToLower() == "busiess" ? customerIdTypes?.Line1 : address.AddressLine1,
                                city = customers.AccountType.ToLower() == "busiess" ? customerIdTypes?.City : address.City,
                                postalCode = customers.AccountType.ToLower() == "busiess" ? customerIdTypes?.PostalCode : address.PostalCode,
                                countryCode = customers.AccountType.ToLower() == "busiess" ? countryEntity?.IsoTwo : countryEntity.IsoTwo,
                                phoneNumber = customers.AccountType.ToLower() == "busiess" ? customerIdTypes?.MobileNumber : address.PhoneNumber,
                                method = "standard",
                            }
                        };

                        var key = await ProviderKeysInfoNew(customerWallet.Provider);
                        RainResponseDto response = null;
                        switch (products.Provider.ToLower())
                        {
                            case ProviderConstants.rain:
                                activateDto.cardId = customerWallet.CardTradeNo;
                                IProviderService rainServices = new RainApplicationService(_logger, _configuration, _cache);
                                response = await rainServices.activatecard(activateDto, key);
                                break;

                            case ProviderConstants.straitsx:
                                key.ProgramId = products.ProviderId;
                                activateDto.ihaveaCard = customerWallet.IHaveCard;
                                activateDto.envelopeNo = customerWallet.EnvelopeNumber;

                                IProviderService straitsxService = new StraitsxApplicationService(_logger, _configuration, _cache);
                                response = await straitsxService.activatecard(activateDto, key);
                                break;
                        }



                        if (response?.status?.ToLower() == "active")
                        {
                            customerWallet.CardTradeNo = response.cardid;
                            customerWallet.AdminState = "Approved";
                            _transactionContext.customerWallets.Update(customerWallet);
                            var transactionListCustomerData = await _transactionContext.transactionEntities.Where(a => a.TypeId == customerWallet.Id).ToListAsync();
                            foreach (var transaction in transactionListCustomerData)
                            {
                                transaction.State = "Approved";
                                transaction.AdminState = "Approved";
                                //transaction.AccNoOrCryptoAddress = customerWallet.AccountNumber == null ? string.Empty : customerWallet.AccountNumber;
                                transaction.IsCompleted = true;
                                transaction.OurCost = 0.0M;
                                transaction.Remarks = "Fireblocks Approved";
                                _transactionContext.transactionEntities.Update(transaction);
                            }
                            await _transactionContext.SaveChangesAsync();
                            WebhookRes webhookRes = new WebhookRes();
                            webhookRes.TaskId = response.cardid;
                            webhookRes.CardId = response.cardid;
                            webhookRes.NotifyType = "createcard";
                            webhookRes.Status = "Success";
                            webhookRes.Remarks = "Success";
                            var payload = JsonConvert.SerializeObject(webhookRes);
                            await _walletApplicationService.UpdateCardDetails(payload);
                        }
                        else if (response?.status?.ToLower() == "failed")
                        {
                            WebhookRes webhookRes = new WebhookRes();
                            webhookRes.TaskId = response.cardid;
                            webhookRes.CardId = response.cardid;
                            webhookRes.NotifyType = "createcard";
                            webhookRes.Status = "failed";
                            webhookRes.Remarks = "failed";
                            var payload = JsonConvert.SerializeObject(webhookRes);
                            await _walletApplicationService.UpdateCardDetails(payload);
                        }
                        else if (response?.status?.ToLower() == "notactivated")
                        {
                            customerWallet.State = "Pending";
                            customerWallet.CardTradeNo = response.cardid;
                            _transactionContext.customerWallets.Update(customerWallet);
                            await _transactionContext.SaveChangesAsync();
                        }


                    }

                }
            }
        }




        private async Task<ProviderInfoDto> ProviderKeysInfoNew(string provider)
        {
            provider = provider?.ToLower() == ProviderConstants.NaramaxHuitong ? "uppfo" : provider;

            var providerKeys = _transactionContext.providerKeyEntities.FirstOrDefault(a => a.Provider.ToLower() == provider.ToLower());
            ProviderInfoDto providerInformation = new();
            if (providerKeys != null)
            {
                providerInformation.PrivateKey = providerKeys.PrivateKey;
                providerInformation.PublicKey = providerKeys.PublicKey;
                providerInformation.ApiKey = providerKeys.ApiKey;
                providerInformation.Kid = providerKeys.Kid;
            }
            else
            {
                return null;
            }
            return providerInformation;
        }



        public async Task UpdaterainuserStatusAndAddress(Guid cardid)
        {
            _logger.Information(Wallet.Infra.WalletLoggers.raincreatecardexecutionstarted, cardid);

            var customerWallets = await _transactionContext.customerWallets.Where(a => a.Id == cardid && a.Provider.ToLower() == ProviderConstants.rain).ToListAsync();
            if (customerWallets.Count > 0)
            {
                var customerWallet = customerWallets.Where(a => a.Id == cardid && a.CardsReferenceId != null).FirstOrDefault();

                if (customerWallet != null)
                {
                    var customer = _transactionContext.customerEntities.Where(c => c.Id == customerWallet.CustomerId).FirstOrDefault();

                    IProviderService rainServices = new RainApplicationService(_logger, _configuration, _cache);
                    var key = await ProviderKeysInfoNew(customerWallet.Provider);
                    UserOrCompanyResonseDto userOrCompanyResonse = await rainServices.GetArthaUserStatus(customerWallet.CardsReferenceId, key, customer?.AccountType);
                    if (userOrCompanyResonse == null && customer?.AccountType?.ToLower() == "business")
                    {
                        userOrCompanyResonse = await rainServices.GetArthaUserStatus(customerWallet.CardsReferenceId, key, "personal");

                    }
                    if (userOrCompanyResonse != null && userOrCompanyResonse?.id != null && userOrCompanyResonse?.applicationStatus?.ToLower() == "approved")
                    {
                        var providerCustomers = await _transactionContext.providerCustomerEntities.FirstOrDefaultAsync(a => a.CustomerId == customerWallet.CustomerId && a.Provider.ToLower() == customerWallet.Provider.ToLower() && a.ReferenceId == userOrCompanyResonse.id);
                        if (providerCustomers == null)
                        {
                            ProviderCustomerEntity providerCustomersEntity = new ProviderCustomerEntity()
                            {
                                Id = Guid.NewGuid(),
                                CustomerId = customerWallet.CustomerId,
                                Provider = customerWallet.Provider,
                                ReferenceId = userOrCompanyResonse?.id,
                                CreatedBy = "Syatem",
                                CreatedDate = DateTime.UtcNow,
                                ProductId = customerWallet.ProductId,
                                CompanyId = userOrCompanyResonse?.companyId

                            };
                            _transactionContext.providerCustomerEntities.Add(providerCustomersEntity);

                            string userid = userOrCompanyResonse.id;
                            if (customer?.AccountType?.ToLower() == "business")
                            {
                                userid = userOrCompanyResonse.companyId;
                            }

                            RainResponseDto response = await rainServices.GetContractAddress(userid, key, customer?.AccountType);

                            customerWallet.Resonforcancelation = userOrCompanyResonse?.applicationReason;
                            customerWallet.RainDepositAddress = customerWallet.RainDepositAddress == null ? response?.referenceId : customerWallet.RainDepositAddress;
                            customerWallet.CardsReferenceId = userOrCompanyResonse?.id;
                            customerWallet.AdminState = "Approved";
                            _transactionContext.customerWallets.Update(customerWallet);
                            await _transactionContext.SaveChangesAsync();
                            return;
                        }
                        else
                        {
                            string userid = userOrCompanyResonse.id;
                            if (customer?.AccountType?.ToLower() == "business")
                            {
                                userid = userOrCompanyResonse.companyId;
                            }
                            RainResponseDto response = await rainServices.GetContractAddress(userid, key, customer?.AccountType);
                            customerWallet.RainDepositAddress = customerWallet.RainDepositAddress == null ? response?.referenceId : customerWallet.RainDepositAddress;
                            customerWallet.CardsReferenceId = userOrCompanyResonse?.id;
                            _transactionContext.customerWallets.Update(customerWallet);
                            await _transactionContext.SaveChangesAsync();
                        }
                    }
                    else if (userOrCompanyResonse?.applicationStatus?.ToLower() == "needsverification")
                    {
                        customerWallet.Resonforcancelation = userOrCompanyResonse?.applicationReason;
                        _transactionContext.customerWallets.Update(customerWallet);
                        await _transactionContext.SaveChangesAsync();
                    }

                }

            }
        }

        public async Task UpdateAMLStatus(AMLCallbackResponse? amlData)
        {
            if (amlData?.uid != null && amlData?.status.ToLower() == "success")
            {
                var regMetadaDate = await _transactionContext.RegMetadataEntities.Where(x => x.ProviderId == amlData.uid && x.State.ToLower() == "pending").FirstOrDefaultAsync();
                if (regMetadaDate != null)
                    await AMLRecheck(regMetadaDate.Id);
            }
        }

        public async Task<string?> TopUpPendingTransactions(Guid? transcationId)
        {
            var transactionTopUpData = await _transactionContext.transactionEntities.Where(x => x.Id == transcationId).FirstOrDefaultAsync();
            if (transactionTopUpData?.TxType.ToLower() == "deposit" && transactionTopUpData?.State.ToLower() == "pending".ToLower() && transactionTopUpData.Action == "Top up Card" && transactionTopUpData?.TransactionStatus?.ToLower() == "initiating")
            {
                if (transactionTopUpData.TxTradeNo == string.Empty || transactionTopUpData.TxTradeNo == null)
                {
                    if (CommonConnection.IsCardProvider == true)
                    {
                        decimal? transactionTopUpAmount = (transactionTopUpData.Amount ?? 0.0M);

                        var CustomerwalletandProductData = await (from custwallet in _transactionContext.customerWallets
                                                                  join productData in _transactionContext.productsEntities
                                                                  on custwallet.ProductId equals productData.Id
                                                                  where custwallet.Id == transactionTopUpData.CustomerWalletId
                                                                  select new { custwallet, productData }).FirstOrDefaultAsync();
                        if (CustomerwalletandProductData != null)
                        {
                            var customerwalletFiatData = CustomerwalletandProductData.custwallet;
                            var ProductFiatData = CustomerwalletandProductData.productData;
                            if (ProductFiatData != null && customerwalletFiatData != null)
                            {
                                var providerbalancesdata = await _providerService.MerchantBalance();
                                if (providerbalancesdata.Count > 0)
                                {
                                    var providerData = providerbalancesdata.Where(a => a?.type?.ToLower() == ProductFiatData?.DashBoardProvider?.ToLower()).FirstOrDefault();
                                    if (providerData != null)
                                    {
                                        decimal? providerBalance = Convert.ToDecimal(providerData?.amount);
                                        if (transactionTopUpAmount <= providerBalance)
                                        {
                                            CardTopUpDto cardtopupReqDto = new();
                                            cardtopupReqDto.cardId = customerwalletFiatData?.AccountId;
                                            CardTopUpResponse cardTopUp = await TopUpProviderCalling(transactionTopUpData, customerwalletFiatData, ProductFiatData, cardtopupReqDto);

                                            if (!string.IsNullOrEmpty(cardTopUp.taskId))
                                            {
                                                transactionTopUpData.TxTradeNo = cardTopUp.taskId;
                                                transactionTopUpData.TxRef = cardTopUp.taskId;
                                                transactionTopUpData.TransactionStatus = "Initiated";
                                                _transactionContext.transactionEntities.Update(transactionTopUpData);
                                                await _transactionContext.SaveChangesAsync();
                                            }
                                        }

                                    }
                                }
                            }
                        }

                    }
                    return "No Records";
                }
                else
                {
                    throw new DomainException("Already it is Processing");
                }
            }
            else
            {
                throw new DomainException("You should select top Up record");
            }

        }


        //Sathosi

        public async Task SaveDepositSathoshiCryptoTransaction(DepositTransferModel transactiondata, Guid customerId, Guid payeeId)
        {
            TransactionEntity transactionEntity = new TransactionEntity();
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.TxSource = "Wallets";
            transactionEntity.TxSubType = "Crypto";
            transactionEntity.TxType = "Deposit";
            transactionEntity.TxActionFrom = "Deposit";
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.Remarks = "Sathoshi Test Transaction Completed";
            transactionEntity.AdminState = "Disabled";
            transactionEntity.State = "Disabled";
            transactionEntity.Action = "Deposit";
            transactionEntity.SourceWallet = "Crypto Wallet";
            transactionEntity.IsCompleted = true;
            transactionEntity.Status = 3;
            transactionEntity.CreatedBy = "System";
            transactionEntity.ProductType = "DepositCrypto";
            transactionEntity.CustomerId = customerId;
            transactionEntity.Amount = Convert.ToDecimal(transactiondata.data.amount);
            transactionEntity.Volume = transactionEntity.Amount;
            transactionEntity.TxRef = transactiondata.data.txHash;
            transactionEntity.PayReceiveABId = payeeId;
            transactionEntity.SenderAccountNumber = transactiondata.data.sourceAddress;
            transactionEntity.AccNoOrCryptoAddress = transactiondata.data.destinationAddress;
            _transactionContext.transactionEntities.Add(transactionEntity);
            await _transactionContext.SaveChangesAsync();
        }

        public async Task SaveDFNSDepositSathoshiCryptoTransaction(DfnsDepositTransfer transactiondatas, Guid customerId, Guid payeeId)
        {
            var assetDecimals = transactiondatas.data?.blockchainEvent.metadata.asset.decimals ?? 0.0;
            TransactionEntity transactionEntity = new TransactionEntity();
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.TxSource = "Wallets";
            transactionEntity.TxSubType = "Crypto";
            transactionEntity.TxType = "Deposit";
            transactionEntity.TxActionFrom = "Deposit";
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.Remarks = "Sathoshi Test Transaction Completed";
            transactionEntity.AdminState = "Disabled";
            transactionEntity.State = "Disabled";
            transactionEntity.Action = "Deposit";
            transactionEntity.SourceWallet = "Crypto Wallet";
            transactionEntity.IsCompleted = true;
            transactionEntity.Status = 3;
            transactionEntity.CreatedBy = "System";
            transactionEntity.ProductType = "DepositCrypto";
            transactionEntity.CustomerId = customerId;
            transactionEntity.Amount = transactiondatas.data.blockchainEvent.value / (decimal)Math.Pow(10, assetDecimals);
            transactionEntity.Volume = transactionEntity.Amount;
            transactionEntity.TxRef = transactiondatas.data.blockchainEvent.txHash;
            transactionEntity.PayReceiveABId = payeeId;
            transactionEntity.SenderAccountNumber = transactiondatas.data.blockchainEvent.from;
            transactionEntity.AccNoOrCryptoAddress = transactiondatas.data.blockchainEvent.to;
            _transactionContext.transactionEntities.Add(transactionEntity);
            await _transactionContext.SaveChangesAsync();
        }



        public async Task HandleCardTransaction(string payload, Guid id, string source)
        {
            try
            {
                var reqpauload = JsonConvert.DeserializeObject<TransactionCallBackDto>(payload);
                if (reqpauload != null)
                {
                    if (!string.IsNullOrEmpty(reqpauload.type))
                    {
                        var activationCodes = await _transactionContext.activationCodesEntities.FirstOrDefaultAsync(c => c.CardNo == reqpauload.cardNo);

                        var card = await _transactionContext.customerWallets.Where(x => x.CardTradeNo == reqpauload.merchantOrderNo && x.Provider.ToLower() == TransactionConstants.Wasabi).FirstOrDefaultAsync();

                        if (card != null && reqpauload?.type?.ToLower() == "create" && reqpauload?.status?.ToLower() == "success" && card?.CardType?.ToLower() == "virtual")
                        {
                            //var providerdetails = await ProviderKeysInfo(card.Provider);
                            // IProviderService IWasabiServices = new WasabiApplicationService(_configuration, _logger);
                            // var response = await IWasabiServices.CardDetails(reqpauload?.cardNo, providerdetails, null);


                            // card.AccNoOrCryptoAddress = response?.CardNumber;
                            card.AccountId = reqpauload?.cardNo;
                            card.CardTradeNo = card.AccountId;
                            _transactionContext.customerWallets.Update(card);
                            await _transactionContext.SaveChangesAsync();

                            WebhookRes res = new();
                            res.TaskId = reqpauload?.cardNo;
                            res.NotifyType = "CreatedCard";
                            res.CardId = reqpauload?.cardNo;
                            res.Status = "Success";
                            res.Remarks = string.Empty;
                            var jsonres = JsonConvert.SerializeObject(res);
                            await _walletApplicationService.UpdateCardDetails(jsonres);

                        }
                        if (card != null && reqpauload?.type?.ToLower() == "create" && reqpauload?.status?.ToLower() == "success" && card?.CardType?.ToLower() == "physical")
                        {
                            if (activationCodes != null && card.State.ToLower() != "approved")
                            {
                                var providerkeys = await ProviderKeysInfo(card.Provider);
                                ActivationDto activationDto = new ActivationDto();
                                activationDto.cardNo = reqpauload.cardNo;
                                activationDto.pin = card.EnvelopeNumber;
                                activationDto.activeCode = activationCodes.Values;
                                activationDto.noPinPaymentAmount = "0";
                                activationDto.PublicKey = providerkeys.PublicKey;
                                activationDto.PrivateKey = providerkeys.PrivateKey;
                                activationDto.ApiKey = providerkeys.ApiKey;

                                IProviderService wasabiService = new WasabiApplicationService(_configuration, _logger);
                                var response = await wasabiService.ApplyPhysicalCardActivation(activationDto);
                            }
                            else if (card.State.ToLower() != "approved")
                            {
                                var providerkeys = await ProviderKeysInfo(card.Provider);
                                IProviderService wasabiServices = new WasabiApplicationService(_configuration, _logger);
                                var responsecode = await wasabiServices.GetActivationCode(reqpauload.cardNo, providerkeys);
                                if (responsecode != null)
                                {
                                    ActivationDto activationDto = new ActivationDto();
                                    activationDto.cardNo = reqpauload.cardNo;
                                    activationDto.pin = card.EnvelopeNumber;
                                    activationDto.activeCode = responsecode;
                                    activationDto.noPinPaymentAmount = "0";
                                    activationDto.PublicKey = providerkeys.PublicKey;
                                    activationDto.PrivateKey = providerkeys.PrivateKey;
                                    activationDto.ApiKey = providerkeys.ApiKey;

                                    IProviderService wasabiService = new WasabiApplicationService(_configuration, _logger);
                                    var response = await wasabiService.ApplyPhysicalCardActivation(activationDto);
                                }
                            }
                        }


                        var customerWallet = await _transactionContext.customerWallets.Where(x => x.CardTradeNo == reqpauload.cardNo && x.Provider.ToLower() == TransactionConstants.Wasabi).FirstOrDefaultAsync();

                        if (customerWallet != null && reqpauload?.type?.ToLower() == "deposit" && reqpauload?.status?.ToLower() == "success")
                        {
                            var transaction = await _transactionContext.transactionEntities.Where(x => x.TxTradeNo == reqpauload.orderNo).FirstOrDefaultAsync();

                            if (transaction != null && transaction.State.ToLower() == "pending" && transaction.Action.ToLower() == "top up card")
                            {
                                WebhookRes res = new();
                                res.TaskId = reqpauload?.orderNo;
                                res.NotifyType = "RECHARGE";
                                res.CardId = customerWallet?.CardTradeNo;
                                res.Status = reqpauload.status == "success" ? "Success" : reqpauload.status;
                                res.Remarks = string.Empty;
                                var topUpObj = JsonConvert.SerializeObject(res);
                                await UpdateDeposit(topUpObj);
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }

        public async Task HandleAuthTransaction(string payload, Guid id, string source)
        {
            try
            {
                var reqPayload = JsonConvert.DeserializeObject<AuthTransactionDto>(payload);

                if (reqPayload == null || string.IsNullOrWhiteSpace(reqPayload.cardNo))
                    return;

                var card = await _transactionContext.customerWallets.FirstOrDefaultAsync(x => x.CardTradeNo == reqPayload.cardNo && x.Provider.ToLower() == TransactionConstants.Wasabi.ToLower());

                if (card == null)
                    return;

                var existingTransactions = await _transactionContext.transactionEntities.Where(x => x.TxTradeNo == reqPayload.tradeNo && x.CustomerWalletId == card.Id).ToListAsync();

                decimal authAmount = ParseDecimal(reqPayload.authorizedAmount);
                decimal settleAmount = ParseDecimal(reqPayload.settleAmount);
                decimal fee = ParseDecimal(reqPayload.fee);
                decimal crossBoardFee = ParseDecimal(reqPayload.crossBoardFee);

                string status = reqPayload?.status?.ToLower() switch
                {
                    "succeed" or "authorized" => "Success",
                    "failed" => "Failed",
                    _ => reqPayload?.status
                };

                string merchantRemarks = string.IsNullOrWhiteSpace(reqPayload?.merchantName) ? null : Regex.Replace(reqPayload.merchantName, @"\s+", " ").Trim();

                string txType = reqPayload?.type?.ToLower() switch
                {
                    "auth" or "maintain_fee" => "Consume",
                    "void" or "refund" => "Refund",
                    _ => string.Empty
                };

                DateTime txDate = GetTransactionDate(reqPayload.transactionTime);

                if (!existingTransactions.Any() && !string.IsNullOrEmpty(txType))
                {
                    authAmount += crossBoardFee;

                    if (txType == "Refund")
                    {
                        var refundPayload = CardCallbackFill(
                            "Refund",
                            reqPayload.tradeNo,
                            card.CardTradeNo,
                            authAmount.ToString(),
                            status,
                            merchantRemarks,
                            reqPayload.tradeNo,
                            txDate,
                            merchantRemarks,
                            reqPayload.merchantData?.categoryCode,
                            reqPayload.merchantData?.country,
                            fee);

                        await CardTransactionsRefundDetils(refundPayload);
                    }
                    else if (txType == "Consume")
                    {
                        var consumePayload = CardCallbackFill(
                            "Consume",
                            reqPayload.tradeNo,
                            card.CardTradeNo,
                            authAmount.ToString(),
                            status,
                            merchantRemarks,
                            reqPayload.tradeNo,
                            txDate,
                            merchantRemarks,
                            reqPayload.merchantData?.categoryCode,
                            reqPayload.merchantData?.country,
                            fee);

                        await CardWasbaiTransactionsDetils(consumePayload);

                        if (settleAmount > 0)
                        {
                            var settlementPayload = CardCallbackFill(
                                "Settlement",
                                reqPayload.tradeNo,
                                card.CardTradeNo,
                                settleAmount.ToString(),
                                status,
                                merchantRemarks,
                                reqPayload.tradeNo,
                                txDate,
                                merchantRemarks,
                                reqPayload.merchantData?.categoryCode,
                                reqPayload.merchantData?.country);

                            await CardTransactionsDetils(settlementPayload);
                        }
                    }
                }
                else
                {
                    var consumeTx = existingTransactions.FirstOrDefault(x =>
                        x.Action.ToLower() == "consume");

                    if (consumeTx != null && (consumeTx.Fee ?? 0) == 0 && fee > 0)
                    {
                        var walletMaster = await _transactionContext.customerWalletMasters
                            .FirstOrDefaultAsync(x => x.Id == card.WalletId);

                        card.Amount -= fee;
                        _transactionContext.customerWallets.Update(card);

                        if (walletMaster != null)
                        {
                            walletMaster.Available -= fee;
                            _transactionContext.customerWalletMasters.Update(walletMaster);
                        }

                        consumeTx.Fee = fee;
                        _transactionContext.transactionEntities.Update(consumeTx);

                        await _transactionContext.SaveChangesAsync();
                    }

                    if (consumeTx != null &&
                        txType == "Consume" &&
                        (status == "Success" || status == "Failed") &&
                        consumeTx.PreSettlementAmount == null &&
                        consumeTx.PreSettlementDate == null &&
                        settleAmount > 0)
                    {
                        var settlementPayload = CardCallbackFill(
                            "Settlement",
                            consumeTx.TxTradeNo,
                            card.CardTradeNo,
                            (authAmount + crossBoardFee).ToString(),
                            status,
                            merchantRemarks,
                            consumeTx.TxTradeNo,
                            txDate,
                            merchantRemarks,
                            reqPayload.merchantData?.categoryCode,
                            reqPayload.merchantData?.country);

                        await CardTransactionsDetils(settlementPayload);
                    }
                }
            }
            catch
            {

            }
        }

        private static decimal ParseDecimal(string value)
        {
            return decimal.TryParse(value, out var result) ? result : 0m;
        }

        private static DateTime GetTransactionDate(long transactionTime)
        {
            try
            {
                return DateTimeOffset.FromUnixTimeMilliseconds(transactionTime).UtcDateTime;
            }
            catch
            {
                return DateTime.UtcNow;
            }
        }

        private static string CardCallbackFill(
                                string notifyType,
                                string taskId,
                                string cardId,
                                string amount,
                                string status,
                                string remarks,
                                string originalTxId,
                                DateTime? txDate,
                                string merchantName,
                                string merchantCategoryCode,
                                string merchantCountry,
                                decimal? fee = null)
        {
            var cardTransReq = new CardTransReq
            {
                notifyType = notifyType,
                taskId = taskId,
                cardId = cardId,
                amount = amount,
                status = status,
                remarks = remarks,
                transactionDate = txDate?.ToString(),
                originalTransactionId = originalTxId,
                merchantName = merchantName,
                merchantCategoryCode = merchantCategoryCode,
                merchantCountry = merchantCountry,
                fee = fee?.ToString()
            };

            return JsonConvert.SerializeObject(cardTransReq);
        }
        public async Task HandleFeePatch(string payload, Guid id, string source)
        {
            try
            {
                var reqPayload = JsonConvert.DeserializeObject<CardFeeTransaction>(payload);
                if (reqPayload != null)
                {
                    string txType = reqPayload?.type?.ToLower() switch
                    {
                        "card_patch_fee" => "card_patch_fee",
                        "card_patch_cross_border" => "card_patch_fee",
                        _ => string.Empty
                    };
                    if (txType != string.Empty)
                    {
                        WebhookRes res = new();
                        res.TaskId = reqPayload?.cardNo;
                        res.NotifyType = "CARD_FEE_PATCH";
                        res.CardId = reqPayload?.cardNo;
                        res.Status = "Success";
                        res.Remarks = string.Empty;

                        await PatchFeeTransaction(payload);
                    }
                }
            }
            catch
            {
            }
        }

        public async Task Handle3ds(string payload, Guid id, string source)
        {
            var reqpauload = JsonConvert.DeserializeObject<CardTransactionDto>(payload);
            if (reqpauload != null)
            {
                if (!string.IsNullOrEmpty(reqpauload.type) && reqpauload.type.ToLower() == "activation_code")
                {
                    var card = await _transactionContext.customerWallets.Where(x => x.CardTradeNo == reqpauload.cardNo && x.Provider.ToLower() == TransactionConstants.Wasabi).FirstOrDefaultAsync();

                    if (card != null && card.State.ToLower() != "approved")
                    {
                        var providerkeys = await ProviderKeysInfo(card.Provider);

                        ActivationDto activationDto = new ActivationDto();
                        activationDto.cardNo = reqpauload.cardNo;
                        activationDto.pin = card.EnvelopeNumber;
                        activationDto.activeCode = reqpauload.values;
                        activationDto.noPinPaymentAmount = "0";
                        activationDto.PublicKey = providerkeys.PublicKey;
                        activationDto.PrivateKey = providerkeys.PrivateKey;
                        activationDto.ApiKey = providerkeys.ApiKey;

                        IProviderService IWasabiServices = new WasabiApplicationService(_configuration, _logger);
                        var response = await IWasabiServices.ApplyPhysicalCardActivation(activationDto);

                    }
                    else
                    {
                        ActivationCodesEntity activationCodesEntity = new ActivationCodesEntity()
                        {
                            Id = Guid.NewGuid(),
                            CardNo = reqpauload.cardNo,
                            TradeNo = reqpauload.tradeNo,
                            Values = reqpauload.values,
                            Type = reqpauload.type,
                            TransactionTime = reqpauload.transactionTime,
                            ExpirationTime = reqpauload.expirationTime,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = "System"
                        };
                        _transactionContext.activationCodesEntities.Add(activationCodesEntity);
                        await _transactionContext.SaveChangesAsync();
                    }
                }
            }
        }


        public async Task HandleCardHolder(string payload, Guid id, string source)
        {
            try
            {
                var reqpauload = JsonConvert.DeserializeObject<CardHolderDto>(payload);
                if (reqpauload != null)
                {
                    var card = await _transactionContext.customerWallets.Where(x => x.CardsReferenceId == reqpauload.holderId.ToString() && x.Provider.ToLower() == TransactionConstants.Wasabi && x.CardTradeNo == null).FirstOrDefaultAsync();
                    if (card != null)
                    {
                        if (reqpauload?.status?.ToLower() == "reject")
                        {
                            card.State = "Rejected";
                            card.AdminState = "Rejected";
                            card.Resonforcancelation = reqpauload?.respMsg;
                            _transactionContext.customerWallets.Update(card);
                            var cryptoTransactionData = await _transactionContext.transactionEntities.Where(a => a.TypeId == card.Id).FirstOrDefaultAsync();
                            if (cryptoTransactionData != null)
                            {
                                if (card.AssignedTo != null)
                                {
                                    var customerData = await _transactionContext.customerEntities.Where(a => a.Id == card.AssignedTo).FirstOrDefaultAsync();
                                    if (customerData != null)
                                    {
                                        customerData.State = "Rejected";
                                        customerData.KYCState = "Rejected";
                                        customerData.KycRemarks = reqpauload?.respMsg;
                                        customerData.ReKYC = "reapply";
                                    }
                                }
                                var customerWalletmastercrypto = await _transactionContext.customerWalletMasters.Where(a => a.Id == cryptoTransactionData.CustomerWalletMasterId).FirstOrDefaultAsync();
                                if (customerWalletmastercrypto != null)
                                {
                                    customerWalletmastercrypto.Available += cryptoTransactionData.Volume;
                                    var originalVersion = customerWalletmastercrypto.ConcurrencyStamp;
                                    customerWalletmastercrypto.ConcurrencyStamp = Guid.NewGuid().ToString();
                                    _transactionContext.Entry(customerWalletmastercrypto).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;
                                    _transactionContext.customerWalletMasters.Update(customerWalletmastercrypto);
                                    cryptoTransactionData.State = "Rejected";
                                    cryptoTransactionData.AdminState = "Rejected";
                                    cryptoTransactionData.Remarks = cryptoTransactionData.Remarks;
                                    _transactionContext.transactionEntities.Update(cryptoTransactionData);
                                }
                            }
                            await _transactionContext.SaveChangesAsync();

                            if (card != null)
                            {
                                string msg = null;
                                msg = "Your " + card.ProductName + " Card Activation is Rejected due to " + card.Resonforcancelation;
                                await Nofitications.SendNofitications(card.CustomerId, "Card Rejected", msg, TransactionConstants.cards, "");
                                EmailNotifications.NotificationServiceBus(card.Id, card.CustomerId, WalletConstant.cards, "Card Creation", WalletConstant.Rejected, _configuration, _logger);
                            }
                        }
                        else if (reqpauload?.status?.ToLower() == "pass_audit")
                        {
                            if (card.CardType.ToLower() == "physical")
                            {
                                await PhysicalCardCreation(card);
                            }

                            if (card.CardType.ToLower() == "virtual")
                            {
                                await VirtualCardCreation(card);
                            }
                        }

                    }

                }
            }

            catch
            {

            }
        }

        private async Task<bool> VirtualCardCreation(CustomerWallet card)
        {
            var product = await _transactionContext.productsEntities.FirstOrDefaultAsync(x => x.Id == card.ProductId && x.Provider.ToLower() == ProviderConstants.wasabi);
            if (product != null)
            {
                var transaction = await _transactionContext.transactionEntities.FirstOrDefaultAsync(x => x.TypeId == card.Id);
                if (transaction == null)
                {
                    return true;
                }

                var keys = await ProviderKeysInfo(product.Provider);

                WewallexCardCreation cardCreation = new();
                cardCreation.CardHolderId = card.CardsReferenceId;
                cardCreation.ProviderProgramId = product.ProviderId;
                cardCreation.ProviderFirstRechargeAmount = transaction.FirstRechargeFee;
                cardCreation.MerchantOrderNo = card.Id.ToString();

                IProviderService providerService = new WasabiApplicationService(_configuration, _logger);
                var responseDtos = await providerService.OpenVirtualCard(cardCreation, keys);

                if (responseDtos != null && !string.IsNullOrEmpty(responseDtos.referenceId))
                {
                    card.CardTradeNo = responseDtos.referenceId;
                    _transactionContext.customerWallets.Update(card);

                    if (transaction?.FirstRechargeFee > 0)
                    {
                        CommissionValues? customerCommissionData = new CommissionValues();

                        var customervalutData = await _transactionContext.customerEntities.FirstOrDefaultAsync(x => x.Id == card.CustomerId);

                        customerCommissionData = _newCommissionCalculation.NewCalculateComission(customervalutData.IsCustomCommission, customervalutData.MemberShipType, customervalutData.ReferralValue, customervalutData.Id, product.Id, customervalutData.ReferralPercentage, transaction.Volume, customervalutData.AccountType, customervalutData.AffiliateReferralCode, customervalutData.ReferralCode, WalletConstant.Cards);

                        TransactionEntity deposittransactionEntity = new();
                        deposittransactionEntity.Id = Guid.NewGuid();

                        FirstTimeRechagreInsertion(card, (customerCommissionData.FirstRechargeAmount ?? 0.0M), card.CardTradeNo, transaction, deposittransactionEntity);

                        deposittransactionEntity.AccNoOrCryptoAddress = CommonConnection.IsCardProvider == true ? "XXXX XXXX XXXX XXXX" : card.AccNoOrCryptoAddress;

                        _transactionContext.transactionEntities.Add(deposittransactionEntity);

                        transaction.State = "Approved";
                        transaction.AdminState = "Approved";
                        transaction.Remarks = "Provider Approved";
                        _transactionContext.transactionEntities.Update(transaction);
                    }
                    await _transactionContext.SaveChangesAsync();

                    await Nofitications.SendNofitications(transaction.CustomerId.Value, product.Name + " " + "Apply", "Your " + transaction.TxType + " of " + SetCrypto(transaction.Volume ?? 0.0M) + " " + transaction.TxWallet + " has been successfully processed", TransactionConstants.Exchange, "");
                    return true;
                }
            }
            return false;
        }

        private async Task PhysicalCardCreation(CustomerWallet? card)
        {
            WebhookRes res = new();
            res.TaskId = card?.CardTradeNo;
            res.NotifyType = "kycstatus";
            res.CardId = card?.CardTradeNo;
            res.Status = "Success";
            res.Remarks = string.Empty;

            var physicalJson = JsonConvert.SerializeObject(res);
            await _walletApplicationService.UpdatekyCstatusCardDetails(physicalJson);
        }

        private void FirstTimeRechagreInsertion(CustomerWallet customerWalletEntityFiat, decimal productFee, string cardId, TransactionEntity withdrawtransactionEntity, TransactionEntity deposittransactionEntity)
        {
            deposittransactionEntity.CustomerId = customerWalletEntityFiat.CustomerId;
            deposittransactionEntity.CustomerWalletId = customerWalletEntityFiat.Id;
            deposittransactionEntity.TxDate = DateTime.UtcNow;
            string depositTrxid = GenerateTransactionCode("D");

            var depositrateinbase = _currencyConversion.CurrencyConverterSecondAPI(customerWalletEntityFiat.Currency, CommonConnection.BaseCurrency, 1, _cache);
            decimal? firstRechargeAmount = customerWalletEntityFiat.Currency.ToUpper() == "EUR" ? productFee * 0.96M : productFee;

            deposittransactionEntity.TxId = depositTrxid;
            deposittransactionEntity.RateinBase = depositrateinbase;
            deposittransactionEntity.TxRef = cardId;
            deposittransactionEntity.TxSource = "Cards";
            deposittransactionEntity.TxType = "Deposit";
            deposittransactionEntity.TxSubType = "Fiat";
            deposittransactionEntity.TxWallet = customerWalletEntityFiat.Currency;
            deposittransactionEntity.AccNoOrCryptoAddress = withdrawtransactionEntity.AccNoOrCryptoAddress;
            deposittransactionEntity.Network = customerWalletEntityFiat.Network;
            deposittransactionEntity.Price = 1;
            deposittransactionEntity.Volume = firstRechargeAmount;
            deposittransactionEntity.Before = customerWalletEntityFiat.Amount;
            deposittransactionEntity.Amount = firstRechargeAmount;
            deposittransactionEntity.After = customerWalletEntityFiat.Amount + firstRechargeAmount;
            deposittransactionEntity.Comission = 0.0M;
            deposittransactionEntity.Fee = 0.0M;
            deposittransactionEntity.Profit = 0.0M;
            deposittransactionEntity.Remarks = CommonConnection.IsCardProvider == true ? "First Recharge Pending" : "First Recharge Completed";
            deposittransactionEntity.State = CommonConnection.IsCardProvider == true ? "Pending" : "Approved";
            deposittransactionEntity.AdminState = CommonConnection.IsCardProvider == true ? "Pending" : "Approved";
            deposittransactionEntity.Status = (int?)RecordStatus.Active;
            deposittransactionEntity.CreatedDate = DateTime.UtcNow;
            deposittransactionEntity.CreatedBy = "System";
            deposittransactionEntity.TxActionFrom = "Recharge";
            deposittransactionEntity.Action = "First Recharge";
            deposittransactionEntity.SourceWallet = "Cards";
            deposittransactionEntity.ProductId = customerWalletEntityFiat.ProductId;
            deposittransactionEntity.ProductType = "cards";
            deposittransactionEntity.TXActionType = "First Recharge";
        }

        public async Task HandlePhysicalCardEvent(string payload, Guid id, string source)
        {
            try
            {
                var reqpauload = JsonConvert.DeserializeObject<TransactionCallBackDto>(payload);
                if (reqpauload != null)
                {
                    if (!string.IsNullOrEmpty(reqpauload.type))
                    {
                        if (reqpauload.type.ToLower() == "card_activated" && reqpauload?.status.ToLower() == "success")
                        {
                            WebhookRes res = new();
                            res.TaskId = reqpauload?.cardNo;
                            res.NotifyType = "CreatedCard";
                            res.CardId = reqpauload?.cardNo;
                            res.Status = "Success";
                            res.Remarks = string.Empty;

                            await _walletApplicationService.UpdateCardDetails(payload);
                        }

                        if (reqpauload.type.ToLower() == "card_activated" && reqpauload?.status.ToLower() == "failed")
                        {
                            WebhookRes res = new();
                            res.TaskId = reqpauload?.cardNo;
                            res.NotifyType = "CreatedCard";
                            res.CardId = reqpauload?.cardNo;
                            res.Status = "Failed";
                            res.Remarks = string.Empty;

                            await _walletApplicationService.UpdateCardDetails(payload);
                        }
                    }
                }
            }
            catch
            {
            }
        }

        public Task HandleWorkEvent(string payload, Guid id, string source)
        {
            throw new NotImplementedException();
        }

        public async Task HandlewalletransactionEvent(string payload, Guid id, string source)
        {
            try
            {
                var reqpayload = JsonConvert.DeserializeObject<WalletTransactionCallBackDto>(payload);

                if (reqpayload == null || string.IsNullOrEmpty(reqpayload.type))
                    return;

                if (!reqpayload.type.Equals("chain_deposit", StringComparison.OrdinalIgnoreCase) && reqpayload.status.Equals("success", StringComparison.OrdinalIgnoreCase))
                    return;

                var transaction = await _transactionContext.merchantTransactionEntities.FirstOrDefaultAsync(x => x.TxTradeNo == reqpayload.orderNo);

                if (transaction != null)
                    return;

                var providerBalance = await _transactionContext.providerBalances
                    .FirstOrDefaultAsync(x =>
                        x.ProviderName.ToLower() == "wasabi" &&
                        x.ModuleName.ToLower() == "cards");

                if (providerBalance == null || string.IsNullOrEmpty(providerBalance.ProviderBalanceDetails))
                    return;

                var balances = JsonConvert.DeserializeObject<List<ProviderCoinBalance>>(providerBalance.ProviderBalanceDetails);

                if (balances == null || balances.Count == 0)
                    return;

                string currency = reqpayload.currency?.ToUpper();
                decimal txAmount = Convert.ToDecimal(reqpayload.txAmount);

                var coinBalance = balances.FirstOrDefault(x => x.Coin.ToUpper() == currency);

                var beforeBalance = coinBalance.Balance;
                if (coinBalance != null)
                {
                    coinBalance.Balance += txAmount;
                }

                providerBalance.ProviderBalance = (providerBalance.ProviderBalance ?? 0m) + txAmount;
                providerBalance.ProviderBalanceDetails = JsonConvert.SerializeObject(balances);
                _transactionContext.providerBalances.Update(providerBalance);

                MerchantTransactionEntity merchantTransaction = new();
                merchantTransaction.Id = Guid.NewGuid();
                merchantTransaction.TxId = GenerateTransactionCode("MT");
                merchantTransaction.TxTradeNo = reqpayload.orderNo;
                merchantTransaction.TxSource = "Cards";
                merchantTransaction.TxType = "Deposit";
                merchantTransaction.TxSubType = "Crypto";
                merchantTransaction.Currency = reqpayload.currency;
                merchantTransaction.Network = reqpayload.chain;
                merchantTransaction.BalanceBefore = beforeBalance;
                merchantTransaction.BalanceAfter = coinBalance?.Balance;
                merchantTransaction.State = "Approved";
                merchantTransaction.Status = (int)RecordStatus.Active;
                merchantTransaction.Remarks = reqpayload.remark;
                merchantTransaction.Provider = "Wasabi";
                merchantTransaction.CreatedBy = "System";
                merchantTransaction.CreatedDate = DateTime.UtcNow;
                _transactionContext.merchantTransactionEntities.Add(merchantTransaction);

                await _transactionContext.SaveChangesAsync();
            }
            catch
            {

            }
        }
        public async Task SaveDepositUtilaSathoshiCryptoTransaction(UtilaTransactionModel transactiondatas, Guid customerId, Guid payeeId)
        {
            var transfer = transactiondatas?.transaction?.transfers?.FirstOrDefault();

            TransactionEntity transactionEntity = new TransactionEntity();
            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.TxSource = "Wallets";
            transactionEntity.TxSubType = "Crypto";
            transactionEntity.TxType = "Deposit";
            transactionEntity.TxActionFrom = "Deposit";
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.Remarks = "Sathoshi Test Transaction Completed";
            transactionEntity.AdminState = "Disabled";
            transactionEntity.State = "Disabled";
            transactionEntity.Action = "Deposit";
            transactionEntity.SourceWallet = "Crypto Wallet";
            transactionEntity.IsCompleted = true;
            transactionEntity.Status = 3;
            transactionEntity.CreatedBy = "System";
            transactionEntity.ProductType = "DepositCrypto";
            transactionEntity.CustomerId = customerId;
            transactionEntity.Amount = (decimal?)transfer?.amount;
            transactionEntity.Volume = transactionEntity.Amount;
            transactionEntity.TxRef = transactiondatas.transaction.hash;
            transactionEntity.PayReceiveABId = payeeId;
            transactionEntity.SenderAccountNumber = transfer?.sourceAddress?.value;
            transactionEntity.AccNoOrCryptoAddress = transfer.destinationAddress.value;
            _transactionContext.transactionEntities.Add(transactionEntity);
            await _transactionContext.SaveChangesAsync();
        }

        public async Task<string> CardCreation(CardCreationModel cardCreation)
        {
            try
            {
                var card = await _transactionContext.customerWallets
                    .FirstOrDefaultAsync(x =>
                        x.Id == cardCreation.WalletId &&
                        x.Provider.ToLower() == TransactionConstants.Wasabi.ToLower());

                if (card != null)
                {
                    if (card.CardType.ToLower() == "physical")
                    {
                        await PhysicalCardCreation(card);

                        return "Physical Card Created.";
                    }

                    if (card.CardType.ToLower() == "virtual")
                    {
                        await VirtualCardCreation(card);

                        return "Virtual Card Created.";
                    }
                }
                return "Unsupported card type";
            }
            catch (Exception ex)
            {
                _logger.Information(ex.Message, "Error occurred during card creation");
                return "Error occurred during card creation";
            }
        }

        private async Task customerLevelBonusServiceBus(TransactionEntity txndata)
        {
            decimal? referralamount = txndata.TotalReferelAmount ?? 0;
            if (txndata.ReferenceLevels != null && referralamount > 0 && txndata.State.ToLower() == "approved" && txndata.AdminState.ToLower() == "approved")
            {
                var json = string.Empty;
                CustomerLevelBonusDto customerLevelBonus = new();
                try
                {
                    customerLevelBonus.TransactionId = txndata.Id;
                    customerLevelBonus.CustomerId = txndata.CustomerId.Value;

                    json = JsonConvert.SerializeObject(customerLevelBonus);
                    _logger.Information(Wallet.Infra.WalletLoggers.CustomerLevelBonus_Request_Object, json);

                    SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);

                    await senders.SendMessage(customerLevelBonus);
                }
                catch
                {
                    _logger.Error(Wallet.Infra.WalletLoggers.CustomerLevelBonusDto_Service_Bus_Failed, json);
                }
            }
        }

        public async Task StripeCallbackAsync(stripeCallbackResponse? stripeData)
        {
            _logger.Information(TransactionConstants.stripeCallbackExecutionStarted, stripeData);
            if (stripeData != null)
            {
                var customer = await _transactionContext.customerEntities.Where(x => x.Id.ToString() == stripeData.Data.Object.Description).FirstOrDefaultAsync();
                if (customer != null && stripeData.Type == TransactionConstants.payment_intent_created)
                {
                    customer.PaymentStatus = TransactionConstants.Initiated;
                    _transactionContext.customerEntities.Update(customer);
                }
                else if (customer != null && stripeData.Type == TransactionConstants.payment_intent_succeeded)
                {
                    customer.PaymentStatus = "Paid";
                    customer.RegisteredAmount = (stripeData.Data.Object.Amount / 100);
                    _transactionContext.customerEntities.Update(customer);

                    Nofitications.SendNofitications(customer.Id, "Payment Approved", $"Your payment has been completed successfully.", CommonConstants.Exchange, "Customer");

                }
                await _transactionContext.SaveChangesAsync();
                _logger.Information(TransactionConstants.stripeCallbackExecutionCompeleted, stripeData);
            }
        }
    }
}
