using Core.API.Modules.Common.Entities;
using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Customer.ViewModels;
using Core.API.Modules.Wallet.Entites;
using Core.API.Modules.Wallet.ViewModel;
using Core.API.Utils;
using Dapr.Client.Autogen.Grpc.v1;
using Kendo.Mvc.Extensions;
using Microsoft.Azure.KeyVault.Models;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NeoBankContainers.Services.Core.API.Controllers.Common;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;


//using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.Context;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Infra;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Kyc.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Context;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Infra;
using NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Context;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using NeoBankContainers.Services.Core.API.Modules.Wallet.ViewModel;
using NeoBankContainers.Services.Core.API.WrapperModel;
using Nethereum.RPC.Eth.DTOs;
using Nethereum.Web3;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PdfSharpCore.Pdf.IO;
using RestSharp;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Net.Http.Headers;
using System.Numerics;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Yellowblock.OtherParties;
using Yellowblock.OtherParties.Services;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using Yellowblock.Utils.ViewModel;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Yellowblock.Utils.CurrencyConversion;
using static Yellowblock.Utils.EmailClient;
using static Yellowblock.Utils.NewCommissionCalculation;
using CustomerEntity = NeoBankContainers.Services.Core.API.Modules.Wallet.Entites.CustomerEntity;
using ILogger = Serilog.ILogger;
using ProductsEntity = NeoBankContainers.Services.Core.API.Modules.Wallet.Entites.ProductsEntity;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.AppicationService
{
    public class WalletApplicationService : IWalletApplicationService
    {
        private readonly WalletContext _walletContext;
        private readonly IProviderService _providerService;
        private readonly ICustodianService _custodianService;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;
        private readonly IMemoryCache _cache;
        private readonly IPaymentProviderService _mestaProviderService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string Customer_Token = CommonConnection.CustomerToken;

        public WalletApplicationService(IConfiguration configuration, WalletContext walletContext, IProviderService providerService, ICustodianService custodianService, ILogger logger, IMemoryCache cache, IPaymentProviderService mestaProviderService, IHttpContextAccessor httpContextAccessor)
        {
            _walletContext = walletContext;
            _configuration = configuration;
            _providerService = providerService;
            _custodianService = custodianService;
            _logger = logger;
            _cache = cache;
            _mestaProviderService = mestaProviderService;
            _httpContextAccessor = httpContextAccessor;
        }

        private readonly ExchangeRates _exchangeRates = new();

        private readonly CurrencyConversion _currencyConversion = new();
        private readonly AuditLogInsertion _auditLogInsertion = new();
        private readonly EmailClient emailClient = new();
        private readonly NewCommissionCalculation _newCommissionCalculation = new();
        private readonly ActivityLogs _activityLogs = new();
        private readonly AuditlogInfo _auditlogInfo = new();
        private static readonly HttpClient _httpClient = new HttpClient();
        private static readonly Dictionary<string, bool> _mfaVerifiedStore = new Dictionary<string, bool>();
        List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)> DeductAmountList = new();

        #region Used Wallets

        public async Task<List<Kpis>> GetCustomerBalances(Guid customerId)
        {
            try
            {
                var kpisList = new List<Kpis>();

                var walletData = await (from cw in _walletContext.customerWalletEntities
                                        join cwm in _walletContext.customerWalletMasters
                                            on cw.WalletId equals cwm.Id
                                        where cw.CustomerId == customerId
                                        select new
                                        {
                                            CustomerWallet = cw,
                                            CustomerWalletMaster = cwm
                                        }).ToListAsync();

                var customerWallets = walletData.Select(x => x.CustomerWallet).ToList();

                var customerWalletMasters = walletData.Select(x => x.CustomerWalletMaster).GroupBy(x => x.Id).Select(g => g.First()).ToList();

                var wallets = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customerId)
                    .Select(x => new
                    {
                        x.Currency,
                        x.Logo
                    }).ToListAsync();

                var currencies = customerWalletMasters
                    .Where(x => !string.IsNullOrEmpty(x.CurrencyCode))
                    .Select(x => x.CurrencyCode!)
                    .Distinct()
                    .ToList();

                var exchangeRatesDict = await _exchangeRates.GeCryproRates(currencies);

                // --- Crypto Balances ---
                var cryptoCoins = customerWalletMasters
                    .Where(w => (w.Type?.ToLower() ?? "") == DashBoardLoggerConstants.crypto)
                    .GroupBy(w => w.CurrencyCode)
                    .Select(g => new CustomerAssestVM
                    {
                        Currency = g.Key,
                        Amount = g.Sum(x => x.Available ?? 0)
                    }).OrderByDescending(x => x.Currency).ToList();

                decimal totalCryptoUsd = 0;
                foreach (var coin in cryptoCoins)
                {
                    if (string.IsNullOrEmpty(coin.Currency)) continue;
                    var rate = exchangeRatesDict.TryGetValue(coin.Currency, out var r) ? r : 0;
                    totalCryptoUsd += (coin.Amount ?? 0.0m) * rate;
                }

                kpisList.Add(new Kpis
                {
                    Name = "Crypto Balance",
                    Value = SetFiat(totalCryptoUsd),
                    IsCount = false,
                    BaseCurrency = CommonConnection.BaseCurrency
                });

                // --- Fiat Balances ---
                var fiatWallets = customerWallets
      .Where(w => (w.CurrencyType?.ToLower() ?? "") == "fiat" && (w.AppName?.ToLower() ?? "") == "wallets")
      .GroupBy(w => w.Currency)
      .Select(g => new
      {
          Currency = g.Key,
          Amount = g.Sum(x => x.Amount ?? 0)
      })
      .OrderByDescending(x => x.Currency).ToList();

                decimal totalFiatUsd = 0;
                foreach (var fiat in fiatWallets)
                {
                    if (string.IsNullOrEmpty(fiat.Currency)) continue;
                    var rate = fiat.Currency == "USD" ? 1 : exchangeRatesDict.TryGetValue(fiat.Currency, out var r) ? r : 0;
                    totalFiatUsd += fiat.Amount * rate;
                }

                kpisList.Add(new Kpis
                {
                    Name = "Fiat Balance",
                    Value = SetFiat(totalFiatUsd),
                    IsCount = false,
                    BaseCurrency = CommonConnection.BaseCurrency
                });

                return kpisList;
            }
            catch (Exception ex)
            {
                throw; // ✅ Better than throw ex
            }

        }



        public async Task<List<Kpis>> GetCustomerWalletBalances(Guid customerId)
        {
            try
            {
                var kpisList = new List<Kpis>();

                var walletData = await (from cw in _walletContext.customerWalletEntities
                                        join cwm in _walletContext.customerWalletMasters
                                            on cw.WalletId equals cwm.Id
                                        where cw.CustomerId == customerId
                                        select new
                                        {
                                            CustomerWallet = cw,
                                            CustomerWalletMaster = cwm
                                        }).ToListAsync();

                var customerWallets = walletData.Select(x => x.CustomerWallet).ToList();

                var customerWalletMasters = walletData.Select(x => x.CustomerWalletMaster).GroupBy(x => x.Id).Select(g => g.First()).ToList();

                var wallets = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customerId)
                    .Select(x => new
                    {
                        x.Currency,
                        x.Logo
                    }).ToListAsync();

                var currencies = customerWalletMasters
                    .Where(x => !string.IsNullOrEmpty(x.CurrencyCode))
                    .Select(x => x.CurrencyCode!)
                    .Distinct()
                    .ToList();

                var exchangeRatesDict = await _exchangeRates.GeCryproRates(currencies);

                // --- Crypto Balances ---
                var cryptoCoins = customerWalletMasters
                    .Where(w => (w.Type?.ToLower() ?? "") == DashBoardLoggerConstants.crypto)
                    .GroupBy(w => w.CurrencyCode)
                    .Select(g => new CustomerAssestVM
                    {
                        Currency = g.Key,
                        Amount = g.Sum(x => x.Available ?? 0)
                    }).OrderByDescending(x => x.Currency).ToList();

                decimal totalCryptoUsd = 0;
                foreach (var coin in cryptoCoins)
                {
                    if (string.IsNullOrEmpty(coin.Currency)) continue;
                    var rate = exchangeRatesDict.TryGetValue(coin.Currency, out var r) ? r : 0;
                    totalCryptoUsd += (coin.Amount ?? 0.0m) * rate;
                }

                kpisList.Add(new Kpis
                {
                    Name = "Crypto Balance",
                    Value = SetFiat(totalCryptoUsd),
                    IsCount = false,
                    BaseCurrency = CommonConnection.BaseCurrency
                });

                // --- Fiat Balances ---
                var fiatWallets = customerWallets
.Where(w => (w.CurrencyType?.ToLower() ?? "") == "fiat" && (w.AppName?.ToLower() ?? "") == "wallets")
.GroupBy(w => w.Currency)
.Select(g => new
{
    Currency = g.Key,
    Amount = g.Sum(x => x.Amount ?? 0)
})
.OrderByDescending(x => x.Currency).ToList();

                decimal totalFiatUsd = 0;
                foreach (var fiat in fiatWallets)
                {
                    if (string.IsNullOrEmpty(fiat.Currency)) continue;
                    var rate = fiat.Currency == "USD" ? 1 : exchangeRatesDict.TryGetValue(fiat.Currency, out var r) ? r : 0;
                    totalFiatUsd += fiat.Amount * rate;
                }

                kpisList.Add(new Kpis
                {
                    Name = "Fiat Balance",
                    Value = SetFiat(totalFiatUsd),
                    IsCount = false,
                    BaseCurrency = CommonConnection.BaseCurrency
                });

                return kpisList;
            }
            catch (Exception ex)
            {
                throw; // ✅ Better than throw ex
            }

        }


        public async Task<Guid> CustomerApplyCard(CallBackTransferModel transactiondata, bool ischangemessage = false)
        {
            _logger.Verbose(CommonConstants.CustomerApplyCard_Method_Request_Came, transactiondata, ischangemessage);
            _logger.Debug(CommonConstants.CustomerApplyCard_Method_Request_Came, transactiondata, ischangemessage);
            if (!string.IsNullOrEmpty(transactiondata.externalTxId))
            {
                var transactionHash = await _walletContext.transactionEntities.Where(a => a.TxRef == transactiondata.TransactionHas).FirstOrDefaultAsync();
                if (transactionHash == null)
                {
                    var transactionId = transactiondata.externalTxId.Split("__")[0];
                    var transactionCustomerData = await _walletContext.transactionEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefaultAsync();
                    if (transactionCustomerData != null)
                    {
                        if (transactiondata != null && (transactiondata.status.ToUpper() == "COMPLETED" && transactiondata.subStatus.ToUpper() == "CONFIRMED") && transactiondata.operation.ToUpper() == "TRANSFER")
                        {
                            var customervalutData = await _walletContext.customerEntities.Where(c => c.Id == transactionCustomerData.CustomerId).FirstOrDefaultAsync();
                            if (customervalutData != null)
                            {
                                ExchangeTicker exchangeTicker = new();
                                AddressEntity? customerAddress = new();
                                UserProfileEntity? userProfileEntity = new();
                                CustomerIdTypesEntity? customerIdTypesEntity = new();
                                var productsData = await _walletContext.productsEntities.Where(a => a.Id == transactionCustomerData.ProductId).FirstOrDefaultAsync();

                                CommissionValues? customerCommissionData = new CommissionValues();

                                customerCommissionData = _newCommissionCalculation.NewCalculateComission(customervalutData.IsCustomCommission, customervalutData.MemberShipType, customervalutData.ReferralValue, customervalutData.Id, productsData.Id, customervalutData.ReferralPercentage, transactionCustomerData.Volume, customervalutData.AccountType, customervalutData.AffiliateReferralCode, customervalutData.ReferralCode, WalletConstant.Cards);
                                var customerCardWalletData = await _walletContext.customerWalletEntities.Where(a => a.ProductId == productsData.Id && a.CustomerId == customervalutData.Id && (a.State == "Approved" || a.State.ToLower() == "pending" || a.State.ToLower() == "submitted") && a.CardTradeNo == null && a.Id == transactionCustomerData.TypeId).FirstOrDefaultAsync();
                                KYCDto kycDto = new();
                                if (productsData?.KycRequiredWhileApplyCard == true && productsData.KycRequirements != "nokyc" && (productsData?.CardType?.ToLower() == "virtual" || productsData.CardType?.ToLower() == "physical"))
                                {
                                    customerIdTypesEntity = await _walletContext.CustomerIdTypesEntities.Where(a => a.ProductId == customerCardWalletData.Id).FirstOrDefaultAsync();
                                    if (productsData.IsDummyAddress == true)
                                    {
                                        customerAddress = _walletContext.addressEntities.Where(a => a.CustomerId == customervalutData.Id && a.IsDummyAddress == true).FirstOrDefault();
                                    }
                                    else
                                    {
                                        customerAddress = _walletContext.addressEntities.Where(a => a.KycId == customerIdTypesEntity.Id).FirstOrDefault();
                                    }
                                    userProfileEntity = await _walletContext.userProfileEntities.Where(a => a.ExternalUserId == customervalutData.UserId).FirstOrDefaultAsync();
                                    if (customerCardWalletData.AssignedTo != null)
                                    {
                                        var customerEmploayeeData = await _walletContext.customerEntities.Where(a => a.Id == customerCardWalletData.AssignedTo).FirstOrDefaultAsync();
                                        if (customerEmploayeeData != null)
                                        {
                                            userProfileEntity = await _walletContext.userProfileEntities.Where(a => a.ExternalUserId == customerEmploayeeData.UserId || a.ExternalUserId == customerEmploayeeData.Id).FirstOrDefaultAsync();
                                        }
                                    }
                                    kycDto = FillModelFireblocks2CardCreationModel(kycDto, customerAddress, userProfileEntity, productsData.Id.ToString(), customerIdTypesEntity, customervalutData, productsData.KycNote);
                                }
                                else if (productsData.KycRequirements.ToLower() != "nokyc" && (productsData.KycRequiredWhileApplyCard == false || productsData.KycRequiredWhileApplyCard == null))
                                {

                                    try
                                    {
                                        var customerIdTypesEntity1 = await _walletContext.CustomerIdTypesEntities.Where(a => a.ProductId == customerCardWalletData.Id).FirstOrDefaultAsync();
                                    }
                                    catch (Exception EX)
                                    {

                                        throw EX;
                                    }
                                    customerIdTypesEntity = await _walletContext.CustomerIdTypesEntities.Where(a => a.ProductId == customerCardWalletData.Id).FirstOrDefaultAsync();
                                    if (productsData.IsDummyAddress == true)
                                    {
                                        customerAddress = _walletContext.addressEntities.Where(a => a.CustomerId == customervalutData.Id && a.IsDummyAddress == true).FirstOrDefault();
                                    }
                                    else
                                    {
                                        customerAddress = _walletContext.addressEntities.Where(a => a.KycId == customerIdTypesEntity.Id).FirstOrDefault();
                                    }
                                    userProfileEntity = await _walletContext.userProfileEntities.Where(a => a.ExternalUserId == customervalutData.Id || a.ExternalUserId == customervalutData.UserId).FirstOrDefaultAsync();
                                    kycDto = FillModelFireblocks2CardCreationModel(kycDto, customerAddress, userProfileEntity, productsData.Id.ToString(), customerIdTypesEntity, customervalutData, productsData.KycNote);
                                }
                                ResponseDto responseDto = new();
                                CustomerUpdateWalletAddress customerUpdateWalletAddress = new();
                                if (CommonConnection.IsCardProvider == true)
                                {
                                    if (productsData.IsAutoSend == true)
                                    {

                                        decimal? cardCreationProviderAmountSweepAmount = (customerCommissionData.PRIssuingFee ?? 0.0M) + (customerCommissionData.FirstRechargeAmount ?? 0.0M);
                                        customerUpdateWalletAddress = _providerService.UpdateWalletAddress(cardCreationProviderAmountSweepAmount, transactionCustomerData.TxWallet, transactionCustomerData.Network, customerCardWalletData.ProviderProgramId);
                                        if (customerUpdateWalletAddress.status.ToLower() == "success")
                                        {

                                            switch (productsData.Provider.ToLower())
                                            {
                                                case Yellowblock.OtherParties.Infra.ProviderConstants.arthapay:
                                                    responseDto = await _providerService.CreateCards(kycDto, productsData.KycRequirements, productsData.CardType, productsData.ProviderId);

                                                    break;
                                                case Yellowblock.OtherParties.Infra.ProviderConstants.rain:

                                                    var keys = await ProviderKeysInfo(productsData.Provider);
                                                    var providerCustomers = await _walletContext.providerCustomersEntities.FirstOrDefaultAsync(c => c.CustomerId == transactionCustomerData.CustomerId && c.ProductId == productsData.Id);
                                                    //kycDto.tronAddress = customerWalletEntity.AccNoOrCryptoAddress;
                                                    IProviderService providerService = new RainApplicationService(_logger, _configuration, _cache);

                                                    ArthaCardResponseDtos responseDtos = await providerService.ArthaCreatePersonalUser(kycDto, keys, providerCustomers.ReferenceId, productsData.ProviderId);
                                                    // ArthaCardResponseDtos responseDtos = await providerService.ArthaCreateVirtualCard(kycDto, keys, providerCustomers.ReferenceId, productsData.ProviderId);

                                                    break;

                                                default:
                                                    break;
                                            }
                                        }

                                    }
                                    else
                                    {
                                        switch (productsData.Provider.ToLower())
                                        {
                                            case Yellowblock.OtherParties.Infra.ProviderConstants.arthapay:
                                                responseDto = await _providerService.CreateCards(kycDto, productsData.KycRequirements, productsData.CardType, productsData.ProviderId);

                                                break;
                                            case Yellowblock.OtherParties.Infra.ProviderConstants.rain:
                                                var keys = await ProviderKeysInfo(productsData.Provider);
                                                var providerCustomers = await _walletContext.providerCustomersEntities.FirstOrDefaultAsync(c => c.CustomerId == transactionCustomerData.CustomerId && c.ProductId == productsData.Id);
                                                IProviderService providerService = new RainApplicationService(_logger, _configuration, _cache);
                                                //kycDto.tronAddress = customerWalletEntity.AccNoOrCryptoAddress;
                                                ArthaCardResponseDtos responseDtos = await providerService.ArthaCreatePersonalUser(kycDto, keys, providerCustomers?.ReferenceId, productsData.ProviderId);
                                                // ArthaCardResponseDtos responseDtos = await providerService.ArthaCreateVirtualCard(kycDto, keys, providerCustomers?.ReferenceId, productsData.ProviderId);
                                                if (responseDtos?.status?.ToLower() == "success")
                                                {


                                                    ProviderCustomersEntity providerCustomersEntity = new ProviderCustomersEntity()
                                                    {
                                                        Id = Guid.NewGuid(),
                                                        CustomerId = transactionCustomerData.CustomerId,
                                                        Provider = productsData.Provider,
                                                        ReferenceId = responseDtos.taskid,
                                                        CreatedBy = "Syatem",
                                                        CreatedDate = DateTime.UtcNow,
                                                        ProductId = productsData.Id,
                                                    };
                                                    _walletContext.providerCustomersEntities.Add(providerCustomersEntity);

                                                    //ActivateDto activateDto = new ActivateDto()
                                                    //{
                                                    //    userId = providerCustomers.ReferenceId,
                                                    //    type = productsData.CardType,
                                                    //    frequency = customerWalletEntity.Frequency,//
                                                    //    amount = customerWalletEntity.DailyLimit,
                                                    //    status = "active"
                                                    //};


                                                    //var providerkeys = await ProviderKeysInfo(productsData.Provider);
                                                    //RainResponseDto response = await providerService.activatecard(activateDto, providerkeys);
                                                    //if (response?.status?.ToLower() == "active")
                                                    //{
                                                    //    WebhookRes webhookRes = new WebhookRes();
                                                    //    webhookRes.TaskId = response.cardid;
                                                    //    webhookRes.CardId = response.cardid;
                                                    //    webhookRes.NotifyType = "createcard";
                                                    //    webhookRes.Status = "Success";
                                                    //    webhookRes.Remarks = "Success";
                                                    //    var payload = JsonConvert.SerializeObject(webhookRes);
                                                    //    await UpdateCardDetails(payload);
                                                    //}
                                                    //if (response?.status?.ToLower() == "failed")
                                                    //{
                                                    //    WebhookRes webhookRes = new WebhookRes();
                                                    //    webhookRes.TaskId = response.cardid;
                                                    //    webhookRes.CardId = response.cardid;
                                                    //    webhookRes.NotifyType = "createcard";
                                                    //    webhookRes.Status = "failed";
                                                    //    webhookRes.Remarks = "failed";
                                                    //    var payload = JsonConvert.SerializeObject(webhookRes);
                                                    //    await UpdateCardDetails(payload);
                                                    //}

                                                }
                                                break;

                                            default:
                                                break;
                                        }
                                    }

                                    customerCardWalletData.CardTradeNo = responseDto.cardId;
                                    //customerCardWalletData.AdminState = productsData.CardType?.ToLower() == "physical" ? "Requested" : responseDto.cardid != null ? "Submitted" : "Failed";
                                    var iscardAdminApproval = JsonConvert.DeserializeObject<CardAdminApproval>(CommonConnection.CardAdminApproval);
                                    customerCardWalletData.AdminState = iscardAdminApproval.IsCardAdminApproval == true ? "Approved" : "Submitted";
                                    customerCardWalletData.State = customerCardWalletData.CardType.ToLower() == "virtual" ? "Pending" : "Submitted";
                                    _walletContext.customerWalletEntities.Update(customerCardWalletData);
                                }
                                if (CommonConnection.IsCardProvider == false && customerCommissionData?.FirstRechargeAmount > 0)
                                {
                                    customerCardWalletData = await _walletContext.customerWalletEntities.Where(a => a.ProductId == productsData.Id && a.CustomerId == customervalutData.Id && a.State == "Approved" && a.CardTradeNo == null).FirstOrDefaultAsync();

                                    decimal? firstRechargeAmount = customerCardWalletData?.Currency.ToUpper() == "EUR" ? customerCommissionData.FirstRechargeAmount * 0.96M : customerCommissionData.FirstRechargeAmount;

                                    customerCardWalletData.Amount = (customerCardWalletData.Amount ?? 0.0m) + firstRechargeAmount;
                                    customerCardWalletData.CardTradeNo = CommonConnection.IsCardProvider == false ? Guid.NewGuid().ToString() : null;
                                    customerCardWalletData.AccountId = customerCardWalletData.CardTradeNo;
                                    _walletContext.customerWalletEntities.Update(customerCardWalletData);

                                    var customerWalletMaster = await _walletContext.customerWalletMasters.Where(a => a.Id == customerCardWalletData.WalletId).FirstOrDefaultAsync();
                                    if (customerWalletMaster != null)
                                    {
                                        customerWalletMaster.Available += firstRechargeAmount;
                                        _walletContext.customerWalletMasters.Update(customerWalletMaster);
                                    }
                                }

                                UpdateStatus(customerCardWalletData, "Pending");
                                if (responseDto.cardid == null && CommonConnection.IsCardProvider == true)
                                {
                                    UpdateStatus(customerCardWalletData, "Failed");
                                }
                                if (customerCommissionData?.FirstRechargeAmount > 0)
                                {
                                    TransactionEntity deposittransactionEntity = new();
                                    deposittransactionEntity.Id = Guid.NewGuid();
                                    FirstTimeRechagreInsertion(customerCardWalletData, customerCommissionData, responseDto, transactionCustomerData, deposittransactionEntity, exchangeTicker);
                                    deposittransactionEntity.AccNoOrCryptoAddress = "XXXX XXXX XXXX XXXXX";
                                    _walletContext.transactionEntities.Add(deposittransactionEntity);
                                }
                                transactionCustomerData.State = "Approved";
                                transactionCustomerData.AdminState = "Approved";
                                transactionCustomerData.TxRef = transactiondata.TransactionHas;
                                transactionCustomerData.IsCompleted = true;

                                if (CommonConnection.Provider == "Aggregator")
                                {
                                    string gasCoinId = GasStationFeeCurrency.GetGasCoinId(transactiondata.feeCurrency);
                                    transactionCustomerData.OurCost = transactiondata.networkFee == null ? 0.0M : _providerService.CryptoToFiatConverter(gasCoinId, "USD", Convert.ToDecimal(transactiondata.networkFee));
                                }
                                transactionCustomerData.Remarks = ischangemessage ? "Manually Approved" : "Provider Approved";
                                _walletContext.transactionEntities.Update(transactionCustomerData);

                                UpdateActivity(Guid.Parse(transactionId), "Crypto Transaction");
                                UpdateActivity(Guid.Parse(transactionId), "Aggregator");
                                await _walletContext.SaveChangesAsync();
                                await _auditlogInfo.AuditlogEvent(customerCardWalletData.CustomerId, "Physical Card", "Step-0", _logger, _configuration);
                                if (productsData.KycRequiredWhileApplyCard == false && customerCardWalletData.IHaveCard == true)
                                {
                                    await Task.Delay(3000);

                                    await _auditlogInfo.AuditlogEvent(customerCardWalletData.CustomerId, "Physical Card step-1", "Step-1", _logger, _configuration);
                                    PhysicalApplyCardVM physicalApplyCardVM = new();
                                    physicalApplyCardVM.CardId = customerCardWalletData.Id;
                                    physicalApplyCardVM.CustomerId = customerCardWalletData.CustomerId.Value;
                                    physicalApplyCardVM.HandHoldingIdPhoto = customerCardWalletData.AdditioanldocforActiveCard;
                                    physicalApplyCardVM.CardNumber = customerCardWalletData.AccNoOrCryptoAddress;
                                    physicalApplyCardVM.EnvelopeNumber = customerCardWalletData.EnvelopeNumber;
                                    await _auditlogInfo.AuditlogEvent(customerCardWalletData.CustomerId, "Physical Card step-2", "Step-2", _logger, _configuration);

                                    await CustomerPhysicalApplyCard(physicalApplyCardVM);
                                }
                                if (transactionCustomerData.Amount > 0)
                                {
                                    await TransactionNotification(transactionCustomerData, transactionCustomerData.Volume ?? 0.0M, productsData.Name + " " + "Apply", "Cards");
                                    Nofitications.SendNofitications(transactionCustomerData.CustomerId.Value, productsData.Name + " " + "Apply", "Your " + transactionCustomerData.TxType + " of " + SetCrypto(transactionCustomerData.Volume ?? 0.0M) + " " + transactionCustomerData.TxWallet + " has been successfully processed", TransactionConstants.Exchange, "");
                                }
                                if (CommonConnection.IsCardProvider == false)
                                {
                                    Nofitications.SendNofitications(customerCardWalletData.CustomerId.Value, customerCardWalletData.ProductName + " " + "Activation Successful", "Your " + customerCardWalletData.ProductName + " has been successfully activated", TransactionConstants.cards, "");
                                }
                            }
                        }
                    }
                }
            }
            _logger.Verbose(CommonConstants.CustomerApplyCard_Method_Executed_Successfully);

            return Guid.NewGuid();

        }




        private async Task<ProviderInfoDto> ProviderKeysInfo(string provider)
        {
            provider = provider?.ToLower() == Yellowblock.OtherParties.Infra.ProviderConstants.NaramaxHuitong ? "uppfo" : provider;

            var providerKeys = _walletContext.providerKeyEntities.FirstOrDefault(a => a.Provider.ToLower() == provider.ToLower());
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
        public async Task<string> CustomerQuickLinks(CustomerQuickLinks customerQuickLinks)
        {
            var customerData = await _walletContext.customerEntities.Where(a => a.Id == customerQuickLinks.CustomerId).FirstOrDefaultAsync();
            if (customerData != null)
            {
                var customerWalletData = await _walletContext.customerWalletEntities.Where(a => a.Id == customerQuickLinks.Id && a.CustomerId == customerQuickLinks.CustomerId).FirstOrDefaultAsync();
                if (customerWalletData != null)
                {
                    var productsData = await _walletContext.productsEntities.Where(a => a.Id == customerWalletData.ProductId).FirstOrDefaultAsync();
                    if (productsData?.IsEnvelopeVerfiy == true)
                    {
                        var cardMemeberNumber = await _walletContext.ImportDetails.Where(a => a.MemberNumber == customerQuickLinks.EnvelopeNumber && a.ProgramId == Guid.Parse(productsData.ProviderId)).FirstOrDefaultAsync();
                        if (cardMemeberNumber?.MemberNumber == null)
                        {
                            throw new DomainException("Please enter a valid member number");
                        }
                        var customerWalletFiat = await _walletContext.customerWalletEntities.Where(a => a.EnvelopeNumber == customerQuickLinks.EnvelopeNumber && a.ProviderProgramId == productsData.ProviderId && a.State.ToLower() != "rejected").FirstOrDefaultAsync();
                        if (customerWalletFiat != null)
                        {
                            throw new DomainException("This member number is already used");
                        }
                    }
                    customerWalletData.AccNoOrCryptoAddress = customerQuickLinks.CardNumber;
                    customerWalletData.EnvelopeNumber = customerQuickLinks.EnvelopeNumber;
                    customerWalletData.BankStatus = "Binding";
                    customerWalletData.AdditioanldocforActiveCard = customerQuickLinks.HandHoldingIdPhoto;
                    _walletContext.customerWalletEntities.Update(customerWalletData);
                    if (productsData.KycRequiredWhileApplyCard == true)
                    {
                        PhysicalApplyCardVM physicalApplyCardVM = new();
                        physicalApplyCardVM.CardId = customerWalletData.Id;
                        physicalApplyCardVM.CustomerId = customerData.Id;
                        physicalApplyCardVM.HandHoldingIdPhoto = customerQuickLinks.HandHoldingIdPhoto;
                        physicalApplyCardVM.CardNumber = customerQuickLinks.CardNumber;
                        physicalApplyCardVM.EnvelopeNumber = customerQuickLinks.EnvelopeNumber;
                        await CustomerPhysicalApplyCard(physicalApplyCardVM);
                    }



                    await _walletContext.SaveChangesAsync();
                }
                return customerWalletData.Id.ToString();
            }
            return "Failed";
        }

        public List<BanksLookup> GetBanksByCurrency(string bankName, Guid customerId)
        {
            _logger.Verbose(WalletLoggers.GetBanksDetailsByCustomerId_Execution_Started, customerId);
            _logger.Debug(WalletLoggers.GetBanksDetailsByCustomerId_Execution_Started, customerId);
            List<BanksLookup> lstbankDetail = GetbankDetails(bankName, customerId);
            _logger.Verbose(WalletLoggers.GetBanksDetailsByCustomerId_Execution_Completed_Successfully, customerId);
            return lstbankDetail;
        }

        private List<BanksLookup> GetbankDetails(string bankName, Guid customerId)
        {
            bankName = bankName == "null" ? "" : bankName;

            var rawList =
            (
                from product in _walletContext.productsEntities
                join productpair in _walletContext.productPairsEntities
                    on product.Id equals productpair.ProductId
                join fiataccounts in _walletContext.exchangeFiatAccountsEntities
                    on productpair.Id equals fiataccounts.ProductPairId
                join customerWallet in _walletContext.customerWalletEntities
                    on product.Code equals customerWallet.Currency
                where customerWallet.CustomerId == customerId
                      && (string.IsNullOrEmpty(bankName) ||
                          string.Equals(fiataccounts.Name ?? string.Empty,
                                        bankName,
                                        StringComparison.OrdinalIgnoreCase))
                      && fiataccounts.Status == RecordStatus.Active
                select new { fiataccounts, customerWallet, product }
            )
            .ToList() // materialize SQL
            .Where(x => x.product.SupportedActions != null &&
                        x.product.SupportedActions.Any(a =>
                            a.Trim().Equals("WITHDRAWFIAT", StringComparison.OrdinalIgnoreCase))) // now safe
            .GroupBy(a => a.fiataccounts.Currency)
            .Select(a => new BanksLookup
            {
                Id = Guid.NewGuid(),
                Name = a.Key,
                BankDetails = a
                    .Select(bd => new LookupDetailsModel
                    {
                        Id = bd.fiataccounts.Id,
                        BankId = bd.product.Id,
                        Name = bd.fiataccounts.Name,
                        AccountNumber = bd.fiataccounts.AccountOrIbanNumber
                    })
                    .DistinctBy(x => x.Id)
                    .ToList()
            })
            .OrderByDescending(x => x.Name)
            .ToList();

            return rawList;
        }



        public async Task<Guid> CustomerApplyCardFirstRechangre(DepositTransferModel transactiondata, bool ischangemessage = false)
        {
            if (!string.IsNullOrEmpty(transactiondata.data.externalTxId))
            {
                var transactionHash = _walletContext.transactionEntities.Where(a => a.TxRef == transactiondata.data.txHash).FirstOrDefault();
                if (transactionHash == null)
                {
                    var transactionId = transactiondata.data.externalTxId.Split("__")[0];
                    var transactionCustomerData = _walletContext.transactionEntities.Where(a => a.Id == Guid.Parse(transactionId)).FirstOrDefault();
                    if (transactionCustomerData != null)
                    {
                        if (transactiondata != null && transactiondata.data != null && transactiondata.data.status.ToUpper() == "COMPLETED" && transactiondata.data.subStatus.ToUpper() == "CONFIRMED" && transactiondata.data.operation.ToUpper() == "TRANSFER")
                        {
                            var customervalutData = await _walletContext.customerEntities.Where(c => c.VaultAccountId == transactiondata.data.source.Id).FirstOrDefaultAsync();
                            if (customervalutData != null)
                            {
                                decimal? oneCoinValueMetaf = 0.0M;
                                decimal? OneCoinMetaftoUSDT = 0.0M;
                                ExchangeTicker exchangeTicker = new();
                                var productsData = await _walletContext.productsEntities.Where(a => a.Id == transactionCustomerData.ProductId).FirstOrDefaultAsync();
                                CommissionValues commissionData = new();
                                commissionData = _newCommissionCalculation.NewCalculateComission(customervalutData.IsCustomCommission, customervalutData.MemberShipType, customervalutData.ReferralValue,
              customervalutData.Id, productsData.Id, customervalutData.ReferralPercentage, transactionCustomerData.Amount ?? 0.00m,
              customervalutData.AccountType, customervalutData.AffiliateReferralCode, customervalutData.ReferralCode, WalletConstant.WITHDRAWCRYPTO);


                                var customerWalletEntity = await _walletContext.customerWalletEntities.Where(a => a.Id == transactionCustomerData.CustomerWalletId).FirstOrDefaultAsync();
                                var customerMasterList = await _walletContext.customerWalletMasters.Where(a => a.Id == customerWalletEntity.WalletId).ToListAsync();
                                (exchangeTicker, oneCoinValueMetaf, OneCoinMetaftoUSDT) = await MetafConvsertion(customerWalletEntity);
                                var customerAddress = await _walletContext.addressEntities.Where(a => a.CustomerId == customerWalletEntity.CustomerId && a.IsDefault).FirstOrDefaultAsync();
                                var userProfileEntity = await _walletContext.userProfileEntities.Where(a => a.ExternalUserId == customervalutData.UserId).FirstOrDefaultAsync();
                                var customerIdTypesEntity = await _walletContext.CustomerIdTypesEntities.Where(a => a.UserId == customervalutData.UserId).FirstOrDefaultAsync();

                                ResponseDto responseDto = new();
                                KYCDto kycDto = new();
                                kycDto = FillModel2CardCreationModel(kycDto, customerAddress, userProfileEntity, productsData.ProviderId, customerIdTypesEntity, customervalutData, productsData.KycRequirements);
                                responseDto = await _providerService.CreateCards(kycDto, productsData.KycRequirements, productsData.CardType, productsData.ProviderId);
                                CustomerWalletEntity customerWalletEntityFiat = new();
                                customerWalletEntityFiat = InsertionCustomerWalletCard(productsData, customerMasterList, customervalutData.Id);

                                customerWalletEntityFiat.State = CommonConnection.IsCardProvider == false ? "Approved" : responseDto.cardid != null ? "Submitted" : "Failed";
                                customerWalletEntityFiat.AdminState = productsData.CardType?.ToLower() == "physical" ? "Requested" : responseDto.cardid != null ? "Submitted" : "Failed";
                                customerWalletEntityFiat.CardTradeNo = responseDto?.cardid;

                                CustomerCardsOperationsEntity cardsOperationsEntity = new CustomerCardsOperationsEntity();
                                cardsOperationsEntity.Id = Guid.NewGuid();
                                cardsOperationsEntity.CustomerId = customerWalletEntityFiat.CustomerId;
                                cardsOperationsEntity.ResponseStatus = "Submitted";
                                cardsOperationsEntity.CreatedDate = DateTime.UtcNow;
                                cardsOperationsEntity.CreatedBy = customervalutData.UserName;
                                cardsOperationsEntity.DocId = customerWalletEntityFiat.Id;
                                _walletContext.CustomerCardsOperationsEntities.Add(cardsOperationsEntity);
                                await _walletContext.customerWalletEntities.AddAsync(customerWalletEntityFiat);

                                UpdateStatus(customerWalletEntityFiat, "Pending");
                                if (commissionData?.FirstRechargeAmount > 0)
                                {
                                    TransactionEntity deposittransactionEntity = new();
                                    deposittransactionEntity.Id = Guid.NewGuid();
                                    FirstTimeRechagreInsertion(customerWalletEntityFiat, commissionData, responseDto, transactionCustomerData, deposittransactionEntity, exchangeTicker);
                                    _walletContext.transactionEntities.Add(deposittransactionEntity);
                                }
                                if (commissionData?.FirstRechargeAmount > 0 && productsData.CardType == "Virtual")
                                {
                                    var providerAddress = EnvConfiguration.GetENVConfiguration.Providers.FirstOrDefault(a => a.ProductId == transactionCustomerData.ProductId && a.WalletType == "CardFee");
                                    if (!string.IsNullOrEmpty(providerAddress?.ProviderAddress))
                                    {
                                        var firstTimeRechangreTransaction = _walletContext.transactionEntities.Where(a => a.ProductId == productsData.Id && a.CustomerId == customerWalletEntity.CustomerId && a.Remarks == "First Recharge Pending").FirstOrDefault();

                                        Guid firstTimeRechangreId = firstTimeRechangreTransaction != null ? firstTimeRechangreTransaction.Id : Guid.NewGuid();

                                        var fbResponse = _custodianService.Transfer(customervalutData.VaultAccountId, customerWalletEntity.CoinNetworkId, providerAddress.ProviderAddress, Convert.ToString(commissionData.FirstRechargeAmount ?? 0.0M), firstTimeRechangreId.ToString(), "CARD FIRST RECHARGE FEE", providerAddress.ProviderId, productsData.DfnsCoinNetwork, customerWalletEntity.ContractAddress);
                                    }
                                }
                                transactionCustomerData.State = responseDto?.cardid != null ? "Approved" : "Failed";
                                transactionCustomerData.AdminState = responseDto?.cardid != null ? "Approved" : "Failed";
                                transactionCustomerData.TxRef = transactiondata.data.txHash;
                                transactionCustomerData.IsCompleted = true;
                                //transactionCustomerData.Remarks = ischangemessage == true ? "Manually Approved" : responseDto?.cardid != null ? "Aggregator Approved" : responseDto?.remarks;
                                _walletContext.transactionEntities.Update(transactionCustomerData);
                                await _walletContext.SaveChangesAsync();
                                await TransactionNotification(transactionCustomerData, transactionCustomerData.Volume ?? 0.0M, productsData.Name + " " + "Apply", "Cards");
                            }
                        }
                    }
                }
            }
            return Guid.NewGuid();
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

                var metfaOneCoinValues = JsonConvert.DeserializeObject<MetfaOneCoinValues>(responseBody);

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

        public async Task<bool> UpdatekyCstatusCardDetails(string payload)
        {
            _logger.Verbose(CommonConstants.UpdatekyCstatusCardDetails_Method_Request_Came, payload);
            _logger.Debug(CommonConstants.UpdatekyCstatusCardDetails_Method_Request_Came, payload);
            WebhookRes cardCreationRes = new();
            cardCreationRes = JsonConvert.DeserializeObject<WebhookRes>(payload);
            var cardData = await _walletContext.customerWalletEntities.Where(x => x.CardTradeNo.ToLower() == cardCreationRes.TaskId.ToLower()).FirstOrDefaultAsync();
            CustomerCardsOperationsEntity cardsOperationsEntity = new CustomerCardsOperationsEntity();
            if (cardData != null && cardData.State.ToLower() != "approved" && cardData.State.ToLower() != "suspended" && cardCreationRes?.Status.ToUpper() == "SUCCESS")
            {
                cardsOperationsEntity.Id = Guid.NewGuid();
                cardsOperationsEntity.CustomerId = cardData.CustomerId.Value;
                cardsOperationsEntity.RequestNumber = cardCreationRes.TaskId;
                cardsOperationsEntity.ResponseStatus = "Kyc Pending";
                cardsOperationsEntity.CreatedDate = DateTime.UtcNow;
                cardsOperationsEntity.CreatedBy = "System";
                cardsOperationsEntity.DocId = cardData.Id;
                _walletContext.CustomerCardsOperationsEntities.Add(cardsOperationsEntity);

                cardData.State = "CardBinding";
                _walletContext.customerWalletEntities.Update(cardData);
                await _walletContext.SaveChangesAsync();
                if (cardData?.IHaveCard == true)
                {
                    if (!string.IsNullOrEmpty(cardData.AccNoOrCryptoAddress))

                    {
                        var customerData = await _walletContext.customerEntities.Where(a => a.Id == cardData.CustomerId).FirstOrDefaultAsync();
                        if (customerData != null)
                        {
                            var customerkycdata = await _walletContext.CustomerIdTypesEntities.Where(a => a.UserId == customerData.UserId).FirstOrDefaultAsync();
                            if (customerkycdata != null)
                            {
                                PhysicalApplyCardVM physicalApplyCardVM = new();
                                physicalApplyCardVM.CardId = cardData.Id;
                                physicalApplyCardVM.CustomerId = cardData.CustomerId.Value;
                                physicalApplyCardVM.HandHoldingIdPhoto = cardData.AdditioanldocforActiveCard;
                                physicalApplyCardVM.CardNumber = cardData.AccNoOrCryptoAddress;
                                physicalApplyCardVM.EnvelopeNumber = cardData.EnvelopeNumber;
                                await CustomerPhysicalApplyCard(physicalApplyCardVM);
                            }
                        }
                    }
                }
                else
                {
                    Nofitications.SendNofitications(cardData.CustomerId.Value, cardData.ProductName + " " + "Card Apply", "Your KYC has been successfully approved. Please proceed to link your card", TransactionConstants.cards, "");
                }
            }
            else if (cardData?.State?.ToLower() != "approved" && cardData?.State.ToLower() != "rejected" && cardCreationRes?.Status?.ToUpper() == "FAILED")
            {
                cardData.State = "Rejected";
                cardData.Resonforcancelation = cardCreationRes.Remarks;
                cardsOperationsEntity.Id = Guid.NewGuid();
                cardsOperationsEntity.CustomerId = cardData.CustomerId.Value;
                cardsOperationsEntity.RequestNumber = cardCreationRes.TaskId;
                cardsOperationsEntity.ResponseStatus = cardData.State;
                cardsOperationsEntity.CreatedDate = DateTime.UtcNow;
                cardsOperationsEntity.CreatedBy = "System";
                cardsOperationsEntity.DocId = cardData.Id;
                _walletContext.CustomerCardsOperationsEntities.Add(cardsOperationsEntity);
                _walletContext.customerWalletEntities.Update(cardData);
                string msg = null;
                msg = "Your KYC has been rejected. Please reapply for the card. " + cardCreationRes.Remarks;
                Nofitications.SendNofitications(cardData.CustomerId.Value, cardData.ProductName + " " + "Rejected", msg, TransactionConstants.cards, "");
            }
            await _walletContext.SaveChangesAsync();
            _logger.Verbose(CommonConstants.UpdatekyCstatusCardDetails_Method_Executed_Successfully);
            return true;
        }

        public async Task<Guid> CustomerPhysicalApplyCard(PhysicalApplyCardVM physicalApplyCardVM)
        {
            await _auditlogInfo.AuditlogEvent(physicalApplyCardVM.CustomerId, "Physical Card step-1", "Step-3", _logger, _configuration);

            var customerData = await _walletContext.customerEntities.Where(a => a.Id == physicalApplyCardVM.CustomerId).FirstOrDefaultAsync();
            if (customerData != null)
            {
                var customerWalletData = await _walletContext.customerWalletEntities.Where(a => a.CustomerId == physicalApplyCardVM.CustomerId && a.Id == physicalApplyCardVM.CardId).FirstOrDefaultAsync();
                if (customerWalletData != null)
                {
                    QuickLinks quickLinks = new();
                    var productsData = await _walletContext.productsEntities.Where(a => a.Id == customerWalletData.ProductId).FirstOrDefaultAsync();
                    BindingCardNumber bindingCard = new();
                    if (CommonConnection.IsCardProvider == true && productsData.KycRequiredWhileApplyCard == true)
                    {
                        quickLinks.cardId = customerWalletData.CardTradeNo;
                        quickLinks.envelopeNo = customerWalletData?.EnvelopeNumber;
                        quickLinks.cardNumber = customerWalletData?.AccNoOrCryptoAddress;
                        quickLinks.handHoldIdPhoto = productsData?.AdditionalDocforActiveCard != null ? customerWalletData?.AdditioanldocforActiveCard : null;
                        quickLinks.kyc = null;
                        bindingCard = await _providerService.CustomerCardQuickLink(quickLinks);
                    }
                    else if (CommonConnection.IsCardProvider == true && productsData.KycRequiredWhileApplyCard == false)
                    {
                        await _auditlogInfo.AuditlogEvent(physicalApplyCardVM.CustomerId, "Physical Card step-2", "Step-4", _logger, _configuration);
                        AddressEntity customerAddress = new();
                        UserProfileEntity userProfileEntity = new();
                        CustomerIdTypesEntity customerIdTypesEntity = new();
                        if (productsData.KycRequiredWhileApplyCard == false && productsData.KycRequirements.ToLower() != "nokyc")
                        {
                            customerIdTypesEntity = await _walletContext.CustomerIdTypesEntities.Where(a => a.ProductId == customerWalletData.Id).FirstOrDefaultAsync();
                            customerAddress = await _walletContext.addressEntities.Where(a => a.CustomerId == customerWalletData.CustomerId && a.KycId == customerIdTypesEntity.Id).FirstOrDefaultAsync();
                            userProfileEntity = await _walletContext.userProfileEntities.Where(a => a.ExternalUserId == customerData.UserId).FirstOrDefaultAsync();
                        }
                        KYCDto kycDto = new();
                        if (productsData.KycRequirements.ToLower() != "nokyc")
                        {
                            await _auditlogInfo.AuditlogEvent(physicalApplyCardVM.CustomerId, "Physical Card step-3", "Step-5", _logger, _configuration);
                            quickLinks.cardId = customerWalletData.CardTradeNo;
                            quickLinks.envelopeNo = customerWalletData.EnvelopeNumber;
                            quickLinks.cardNumber = customerWalletData.AccNoOrCryptoAddress;
                            quickLinks.handHoldIdPhoto = productsData?.AdditionalDocforActiveCard != null ? customerWalletData?.AdditioanldocforActiveCard : null;
                            kycDto = FillModel2CardCreationModel(kycDto, customerAddress, userProfileEntity, productsData.ProviderId, customerIdTypesEntity, customerData, productsData.KycNote);
                            quickLinks.kyc = null;
                            await _auditlogInfo.AuditlogEvent(physicalApplyCardVM.CustomerId, "Physical Card step-4", "Step-6", _logger, _configuration);

                            bindingCard = await _providerService.CustomerCardQuickLink(quickLinks);
                        }
                    }
                    if (bindingCard?.cardid != null || CommonConnection.IsCardProvider == false)
                    {
                        customerWalletData.State = CommonConnection.IsCardProvider == true ? "Reviewing" : "Approved";
                        if (customerWalletData.IHaveCard != true)
                        {
                            customerWalletData.AccNoOrCryptoAddress = CommonConnection.IsCardProvider == true ? physicalApplyCardVM.CardNumber : GenerateNumber.Generate16DigitNumber();
                        }
                        _walletContext.customerWalletEntities.Update(customerWalletData);
                        await _walletContext.SaveChangesAsync();
                    }
                }
                return customerWalletData.Id;
            }
            return Guid.NewGuid();
        }

        public async Task<bool> UpdateCardDetails(string payload)
        {
            const int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    _logger.Verbose(CommonConstants.UpdateCardDetails_Method_Request_Came, payload);
                    _logger.Debug(CommonConstants.UpdateCardDetails_Method_Request_Came, payload);
                    WebhookRes cardCreationRes = new();
                    CustomerCardsOperationsEntity cardsOperationsEntity = new CustomerCardsOperationsEntity();
                    cardCreationRes = JsonConvert.DeserializeObject<WebhookRes>(payload);
                    var cardData = await _walletContext.customerWalletEntities.Where(x => x.CardTradeNo.ToLower() == cardCreationRes.TaskId.ToLower()).FirstOrDefaultAsync();
                    var transactionData = await _walletContext.transactionEntities.Where(a => a.CustomerWalletId == cardData.Id).FirstOrDefaultAsync();

                    if (cardData != null && cardData.State.ToLower() != "approved" && cardData.State.ToLower() != "suspended" && cardCreationRes?.Status.ToUpper() == "SUCCESS")
                    {

                        var customerMasterData = await _walletContext.customerWalletMasters.Where(a => a.Id == cardData.WalletId).FirstOrDefaultAsync();

                        if (transactionData != null)
                        {
                            customerMasterData.Available += transactionData.Amount;
                            _walletContext.customerWalletMasters.Update(customerMasterData);

                            cardData.Amount += transactionData.Amount;

                            transactionData.State = "Approved";
                            transactionData.AdminState = "Approved";
                            transactionData.IsCompleted = true;
                            transactionData.Remarks = "First Recharge Completed";
                            transactionData.AccNoOrCryptoAddress = "XXXX XXXX XXXX XXXX";
                            _walletContext.transactionEntities.Update(transactionData);
                        }
                        cardData.AccountHolderStatus = "OpeningActivated";
                        cardData.AccountId = cardCreationRes.CardId;
                        cardData.State = "Active";
                        cardData.AccNoOrCryptoAddress = cardData.CardType.ToLower() == "physical" ? cardData.AccNoOrCryptoAddress : "XXXX XXXX XXXX XXXX";
                        cardData.AdminState = "Approved";




                        var originalVersion = cardData.ConcurrencyStamp;
                        cardData.ConcurrencyStamp = Guid.NewGuid().ToString();
                        _walletContext.Entry(cardData).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;

                        if (cardData.AssignedTo != null && cardData.AssignedTo != Guid.Empty)
                        {
                            var customerEmployeeData = await _walletContext.customerEntities.Where(a => a.Id == cardData.AssignedTo).FirstOrDefaultAsync();
                            if (customerEmployeeData != null)
                            {
                                customerEmployeeData.State = "Approved";
                                customerEmployeeData.KYCState = "Approved";
                                customerEmployeeData.KycRemarks = null;
                                _walletContext.customerEntities.Update(customerEmployeeData);
                            }
                        }

                        _walletContext.customerWalletEntities.Update(cardData);

                        cardsOperationsEntity.Id = Guid.NewGuid();
                        cardsOperationsEntity.CustomerId = cardData.CustomerId.Value;
                        cardsOperationsEntity.RequestNumber = cardCreationRes.TaskId;
                        cardsOperationsEntity.ResponseStatus = "openingactivated";
                        cardsOperationsEntity.CreatedDate = DateTime.UtcNow;
                        cardsOperationsEntity.CreatedBy = "System";
                        cardsOperationsEntity.DocId = cardData.Id;
                        _walletContext.CustomerCardsOperationsEntities.Add(cardsOperationsEntity);

                        //Send Pin Mail To User
                        await SendPintoMail(cardData);
                        await _walletContext.SaveChangesAsync();

                        var cryptoTransaction = await _walletContext.transactionEntities.FirstOrDefaultAsync(a => a.TypeId == cardData.Id);
                        if (cryptoTransaction != null && cryptoTransaction?.State?.ToLower() == "approved" && cryptoTransaction?.AdminState?.ToLower() == "approved" && cryptoTransaction.TotalReferelAmount > 0.0M && cryptoTransaction.ReferenceLevels != null)
                        {
                            var json = string.Empty;
                            CustomerLevelBonusDto customerLevelBonus = new();
                            try
                            {
                                customerLevelBonus.TransactionId = cryptoTransaction.Id;
                                customerLevelBonus.CustomerId = cryptoTransaction.CustomerId.Value;

                                json = JsonConvert.SerializeObject(customerLevelBonus);
                                _logger.Information(WalletLoggers.CustomerLevelBonus_Request_Object, json);

                                SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);

                                await senders.SendMessage(customerLevelBonus);
                            }
                            catch
                            {
                                _logger.Error(WalletLoggers.CustomerLevelBonusDto_Service_Bus_Failed, json);
                            }
                        }

                        if (cardData != null)
                        {
                            await ActivationNotification(cardData, cardData.ProductName + " " + "Activation Successfull", "Cards");
                            await Nofitications.SendNofitications(cardData.CustomerId.Value, cardData.ProductName + " " + "Activation Successful", "Your " + cardData.ProductName + " has been successfully activated", TransactionConstants.cards, "");

                            EmailNotifications.NotificationServiceBus(cardData.Id, cardData.CustomerId.Value, WalletConstant.cards, "Card Creation", WalletConstant.Approved, _configuration, _logger);
                        }
                    }
                    else if (cardData?.State?.ToLower() != "approved" && cardData?.State.ToLower() != "rejected" && cardCreationRes?.Status?.ToUpper() == "FAILED")
                    {
                        var cryptoTransactionData = await _walletContext.transactionEntities.Where(a => a.TypeId == cardData.Id).FirstOrDefaultAsync();
                        if (cryptoTransactionData != null)
                        {

                            var customerWalletmastercrypto = await _walletContext.customerWalletMasters.Where(a => a.Id == cryptoTransactionData.CustomerWalletMasterId).FirstOrDefaultAsync();
                            if (customerWalletmastercrypto != null)
                            {
                                customerWalletmastercrypto.Available += cryptoTransactionData.Volume;
                                var originalVersion = cardData.ConcurrencyStamp;
                                customerWalletmastercrypto.ConcurrencyStamp = Guid.NewGuid().ToString();
                                _walletContext.Entry(customerWalletmastercrypto).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;
                                _walletContext.customerWalletMasters.Update(customerWalletmastercrypto);
                                cryptoTransactionData.State = "Rejected";
                                cryptoTransactionData.AdminState = "Rejected";
                                cryptoTransactionData.Remarks = cardCreationRes.Remarks;
                                _walletContext.transactionEntities.Update(cryptoTransactionData);
                            }

                        }
                        cardData.State = "Rejected";
                        cardData.AdminState = "Rejected";
                        cardData.Resonforcancelation = cardCreationRes.Remarks;
                        if (transactionData != null)
                        {
                            transactionData.State = "Rejected";
                            transactionData.AdminState = "Rejected";
                            transactionData.IsCompleted = true;
                            transactionData.Remarks = "First Recharge Rejected";
                            transactionData.AccNoOrCryptoAddress = "XXXX XXXX XXXX XXXX";
                            _walletContext.transactionEntities.Update(transactionData);
                        }

                        cardsOperationsEntity.Id = Guid.NewGuid();
                        cardsOperationsEntity.CustomerId = cardData.CustomerId.Value;
                        cardsOperationsEntity.RequestNumber = cardCreationRes.TaskId;
                        cardsOperationsEntity.ResponseStatus = cardData.State;
                        cardsOperationsEntity.CreatedDate = DateTime.UtcNow;
                        cardsOperationsEntity.CreatedBy = "System";
                        cardsOperationsEntity.DocId = cardData.Id;
                        _walletContext.CustomerCardsOperationsEntities.Add(cardsOperationsEntity);

                        _walletContext.customerWalletEntities.Update(cardData);
                        await _walletContext.SaveChangesAsync();

                        if (cardData != null)
                        {
                            string msg = null;
                            msg = "Your " + cardData.ProductName + " Card Activation is Rejected due to " + cardCreationRes.Remarks;
                            await CardRejectNotification(cardData, "Card Rejected", msg, "Cards");
                            await Nofitications.SendNofitications(cardData.CustomerId.Value, "Card Rejected", msg, TransactionConstants.cards, "");

                            EmailNotifications.NotificationServiceBus(cardData.Id, cardData.CustomerId.Value, WalletConstant.cards, "Card Creation", WalletConstant.Rejected, _configuration, _logger);
                        }
                    }
                    _logger.Verbose(CommonConstants.UpdateCardDetails_Method_Executed_Successfully);
                    return true;
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.Error(ex, "Concurrency exception during DepositTopUp attempt {Attempt}", attempt + 1);
                    _walletContext.ChangeTracker.Clear();
                    if (attempt == maxRetries - 1)
                        return false;

                    await Task.Delay(Random.Shared.Next(10, 50));
                }
                catch (DomainException ex)
                {
                    _logger.Error(ex, "DepositTopUp failed");
                    return false;
                }
            }
            return false;
        }




        public async Task<bool> UpdateCardStatus(string payload)
        {
            try
            {
                _logger.Information(CommonConstants.UpdateCardStatus_Method_Request_Came, payload);
                CardStatusRes cardStatus = new();
                cardStatus = JsonConvert.DeserializeObject<CardStatusRes>(payload);
                var cardsData = await (from wallet in _walletContext.customerWalletEntities.AsQueryable()
                                       join operations in _walletContext.CustomerCardsOperationsEntities.AsQueryable()
                                       on wallet.Id equals operations.DocId
                                       where wallet.AccountId == cardStatus.cardId && operations.RequestNumber.ToLower() == cardStatus.taskId.ToLower()
                                       select new { wallet, operations }).FirstOrDefaultAsync();
                if (cardsData.wallet != null && cardsData.operations != null)
                {
                    if (cardStatus.status.ToUpper() == "SUCCESS" && cardsData?.operations?.ResponseStatus?.ToLower() == "pending")
                    {
                        var opertionstatuts = cardsData.operations.RequestedStatus;
                        cardsData.wallet.State = opertionstatuts.ToLower() == WalletConstant.freezepending.ToLower() ? "Freezed" : opertionstatuts.ToLower() == WalletConstant.UnfreezePending.ToLower() ? "Approved" : "Approved";
                        _walletContext.customerWalletEntities.Update(cardsData.wallet);
                        cardsData.operations.ResponseStatus = cardsData.wallet.State;
                        cardsData.operations.Remarks = cardStatus.remarks;
                        _walletContext.CustomerCardsOperationsEntities.Update(cardsData.operations);
                    }
                    else if (cardStatus.status.ToUpper() == "FAILED" && cardsData?.operations?.ResponseStatus?.ToLower() == "pending")
                    {
                        string opertionStatuts = cardsData.operations.RequestedStatus;
                        cardsData.operations.ResponseStatus = opertionStatuts.ToLower() == WalletConstant.freezepending.ToLower() ? "Freeze failed" : "Unfreeze failed";
                        cardsData.operations.Remarks = cardStatus.remarks;
                        _walletContext.CustomerCardsOperationsEntities.Update(cardsData.operations);
                        cardsData.wallet.State = "Approved";
                        _walletContext.customerWalletEntities.Update(cardsData.wallet);
                    }
                }
                _walletContext.SaveChanges();
                if (cardsData.operations.RequestedStatus.ToLower() == WalletConstant.freezepending.ToLower() && cardStatus.status.ToUpper() == "SUCCESS")
                {
                    Nofitications.SendNofitications(cardsData.wallet.CustomerId.Value, cardsData.wallet.ProductName + " " + "Freezed", "Your " + cardsData.wallet.ProductName + " " + "Successfully Freezed.", TransactionConstants.cards, "");
                    EmailNotifications.NotificationServiceBus(cardsData.wallet.Id, cardsData.wallet.CustomerId.Value, WalletConstant.cards, "Card Freeze", "Freezed", _configuration, _logger);
                }
                else if (cardsData.operations.RequestedStatus.ToLower() == WalletConstant.freezepending.ToLower() && cardStatus.status.ToUpper() == "FAILED")
                {
                    Nofitications.SendNofitications(cardsData.wallet.CustomerId.Value, cardsData.wallet.ProductName + " " + "Freezed", "Your " + cardsData.wallet.ProductName + " " + "Freezeing Failed.", TransactionConstants.cards, "");
                }
                else if (cardsData.operations.RequestedStatus.ToLower() == WalletConstant.Unfreezepending.ToLower() && cardStatus.status.ToUpper() == "SUCCESS")
                {
                    Nofitications.SendNofitications(cardsData.wallet.CustomerId.Value, cardsData.wallet.ProductName + " " + "Unfreezed", "Your " + cardsData.wallet.ProductName + " " + "Successfully Unfreezed.", TransactionConstants.cards, "");
                    EmailNotifications.NotificationServiceBus(cardsData.wallet.Id, cardsData.wallet.CustomerId.Value, WalletConstant.cards, "Card UnFreeze", WalletConstant.Approved, _configuration, _logger);
                }
                else if (cardsData.operations.RequestedStatus.ToLower() == WalletConstant.Unfreezepending.ToLower() && cardStatus.status.ToUpper() == "FAILED")
                {
                    Nofitications.SendNofitications(cardsData.wallet.CustomerId.Value, cardsData.wallet.ProductName + " " + "Unfreezed", "Your " + cardsData.wallet.ProductName + " " + "Unfreezeing Failed.", TransactionConstants.cards, "");
                }
                _logger.Information(CommonConstants.UpdateCardStatus_Method_Executed_Successfully);
                return true;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Cards };
                _logger.Error(WalletConstant.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public HyperPayCardApplicationResult CardStatusUpdate(string cardTradeNo)
        {
            HyperPayCardApplicationResult hyperPayCard = _providerService.CardStatusUpdate(cardTradeNo);
            return hyperPayCard;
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


        public async Task<bool> SaveBuyOrSell(WebhookData webhookData)
        {
            var appname = "Web3Exchange";
            var buyorselltransaction = await _walletContext.transactionEntities.Where(c => c.TxRef == webhookData.id).FirstOrDefaultAsync();
            var customer = _walletContext.customerEntities.Where(c => c.Id == Guid.Parse(webhookData.partnerCustomerId)).FirstOrDefault();
            var customermasterCryptoWallet = await _walletContext.customerWalletMasters.Where(x => x.CustomerId == customer.Id && x.CurrencyCode == webhookData.cryptoCurrency && x.AppName.ToLower() == appname.ToLower()).FirstOrDefaultAsync();

            if (buyorselltransaction != null)
            {
                string status = webhookData.status.ToUpper() == "AWAITING_PAYMENT_FROM_USER" ? "Submitted" : (webhookData.status.ToUpper() == "PAYMENT_DONE_MARKED_BY_USER" || webhookData.status.ToUpper() == "PENDING_DELIVERY_FROM_TRANSAK" || webhookData.status.ToUpper() == "PROCESSING") ? "Pending" : webhookData.status.ToUpper() == "COMPLETED" ? "Approved" : null;
                buyorselltransaction.State = status;
                buyorselltransaction.Remarks = webhookData.status;
                _walletContext.transactionEntities.Update(buyorselltransaction);
                if (buyorselltransaction.TxType == "Buy" && status == "Approved")
                {
                    CustomerWalletEntity customerCryptoWallets = await FillBuyCryptoWalletAmountUpdation(buyorselltransaction, customer, customermasterCryptoWallet);
                    Nofitications.SendNofitications(buyorselltransaction.CustomerId.Value, "Buy", "Your " + buyorselltransaction.TxType + " of " + (buyorselltransaction.Volume ?? 0).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + buyorselltransaction.TxWith + " has been successfully processed", appname, "");
                }
                if (buyorselltransaction.TxType == "Sell" && status == "Approved")
                {
                    CustomerWalletEntity customerCryptoWallets = await FillSellCryptoWalletAmountUpdations(buyorselltransaction, customer, customermasterCryptoWallet);

                    Nofitications.SendNofitications(buyorselltransaction.CustomerId.Value, WalletConstant.Sell, "Your " + buyorselltransaction.TxType + " of " + (buyorselltransaction.Volume ?? 0).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + buyorselltransaction.TxWith + " " + WalletConstant.hasBeenSuccessFullyProcessed, appname, "");
                }
                await _walletContext.SaveChangesAsync();
            }
            else
            {
                if (!string.IsNullOrEmpty(webhookData.isBuyOrSell) && webhookData.isBuyOrSell.ToLower() == "buy" || webhookData.isBuyOrSell.ToLower() == "sell")
                {
                    string type = webhookData.isBuyOrSell.ToLower() == "buy" ? "Buy" : "Sell";

                    CustomerWalletEntity customerCryptoWallet = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customer.Id && x.Currency == webhookData.cryptoCurrency && x.Type.ToLower() == appname.ToLower()).FirstOrDefaultAsync();

                    TransactionEntity transactionEntity = new();
                    string isbuyorsell = webhookData.isBuyOrSell.ToLower() == "buy" ? "B" : "S";
                    string status = webhookData.status.ToUpper() == "AWAITING_PAYMENT_FROM_USER" ? "Submitted" : (webhookData.status.ToUpper() == "PAYMENT_DONE_MARKED_BY_USER" || webhookData.status.ToUpper() == "PENDING_DELIVERY_FROM_TRANSAK") ? "Pending" : webhookData.status.ToUpper() == "COMPLETED" ? "Approved" : webhookData.status;
                    string trxId = GenerateTransactionId.GetTransactionId(isbuyorsell, DateTime.Now);
                    Guid? customerId = customer.Id;

                    FillBuyorSellTransactionInsertion(transactionEntity, webhookData, trxId, type, status, customerId);

                    if (type == "Sell" && status == "Approved")
                    {
                        transactionEntity.CustomerWalletId = type == "Sell" ? customerCryptoWallet.Id : /*customerCryptoWallet.paymentId*/  Guid.Empty;
                        CustomerWalletEntity customerCryptoWallets = await FillSellCryptoWalletAmountUpdations(transactionEntity, customer, customermasterCryptoWallet);
                    }

                    if (type == "Buy" && status == "Approved")
                    {
                        CustomerWalletEntity customerCryptoWallets = await FillBuyCryptoWalletAmountUpdation(transactionEntity, customer, customermasterCryptoWallet);
                    }

                    _walletContext.transactionEntities.Add(transactionEntity);
                    await _walletContext.SaveChangesAsync();
                }
            }
            return true;
        }

        public async Task<DepositFiat> GetDepositssById(Guid id)
        {
            _logger.Verbose(WalletLoggers.GetFiatDepositByIdExecuting, id);
            _logger.Debug(WalletLoggers.GetFiatDepositByIdExecuting, id);

            var result = await (from customer in _walletContext.customerEntities.AsQueryable()
                                join transaction in _walletContext.transactionEntities.AsQueryable()
                                on customer.Id equals transaction.CustomerId
                                join banks in _walletContext.exchangeFiatAccountsEntities.AsQueryable()
                                on transaction.TypeId equals banks.Id
                                where transaction.Id == id
                                select new DepositFiat
                                {
                                    Id = transaction.Id,
                                    CustomerId = transaction.CustomerId,
                                    UserName = customer.UserName,
                                    Name = customer.FullName,
                                    Email = customer.Email,
                                    AccountType = customer.AccountType,
                                    ReferenceId = customer.Reference,
                                    Currency = transaction.TxWallet,
                                    BankId = transaction.TypeId,
                                    GrossAmount = transaction.Volume,
                                    //Status = transaction.Status,
                                    Date = transaction.TxDate,
                                    //CreatedDate = transaction.CreatedDate,
                                    //ModifiedDate = transaction.ModifiedDate,
                                    SenderBankName = transaction.SenderBankName,
                                    SenderAccountNumber = transaction.SenderAccountNumber,
                                    NetAmount = transaction.Amount,
                                    SenderName = transaction.SenderName,
                                    ComissionValue = transaction.Comission,
                                    Profit = transaction.Profit,
                                    State = transaction.State,
                                    BankAccountNumber = banks.AccountOrIbanNumber,
                                    BankName = banks.Name,
                                }).FirstOrDefaultAsync();
            _logger.Verbose(WalletLoggers.GetFiatDepositExecutionCompleted, id);

            return result ?? new DepositFiat();
        }

        public async Task<bool> SaveArcanaDepositCrypto(ArcanaDepositCryptoDto arcanaDepositCrypto)
        {
            var transaction = await _walletContext.transactionEntities.Where(c => arcanaDepositCrypto.txs.Select(c => c.hash).ToList().Contains(c.TxRef)).FirstOrDefaultAsync();

            var customer = _walletContext.customerEntities.Where(c => arcanaDepositCrypto.erc20Transfers.Select(c => c.to).ToList().Contains(c.WalletAddress)).FirstOrDefault();

            if (transaction != null)
            {

                string status = arcanaDepositCrypto.confirmed == true ? WalletConstant.Approved : WalletConstant.Submitted;
                transaction.State = status;
                _walletContext.transactionEntities.Update(transaction);

                if (status == WalletConstant.Approved)
                {
                    var customerWallet = await _walletContext.customerWalletEntities.Where(c => c.Id == transaction.CustomerWalletId && c.CustomerId == transaction.CustomerId).FirstOrDefaultAsync();

                    var customerWalletMaster = await _walletContext.customerWalletMasters.Where(c => c.Id == customerWallet.WalletId && c.CustomerId == transaction.CustomerId).FirstOrDefaultAsync();
                    ArcanaDepositCryptoAmountUpdate(transaction.Amount.Value, customerWalletMaster, customerWallet, 0);
                    await _walletContext.SaveChangesAsync();

                    Nofitications.SendNofitications(transaction.CustomerId.Value, "Deposit Crypto", "Your " + transaction.TxType + " of " + (transaction.Amount ?? 0).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transaction.TxWallet + " has been successfully Approved", transaction?.TxSource, CommonConstants.Customer);
                }
            }
            else
            {
                var customerWallet = _walletContext.customerWalletEntities.Where(c => c.CustomerId == customer.Id && arcanaDepositCrypto.erc20Transfers.Select(t => t.to).Contains(c.AccNoOrCryptoAddress)).FirstOrDefault();

                if (customerWallet == null)
                {
                    throw new DomainException("Customer wallet not found for provided address.");
                }

                var customerWalletMaster = _walletContext.customerWalletMasters.Where(c => c.Id == customerWallet.WalletId).FirstOrDefault();

                if (customerWalletMaster == null)
                {
                    throw new DomainException("Customer wallet master not found.");
                }
                decimal? amount = Convert.ToDecimal(arcanaDepositCrypto.erc20Transfers.FirstOrDefault().valueWithDecimals ?? "0.0M");

                TransactionEntity transactionEntity = new();
                string status = arcanaDepositCrypto.confirmed == true ? WalletConstant.Pending : WalletConstant.Submitted;

                string trxId = GenerateTransactionCode("D");
                Guid? customerId = customer.Id;
                transactionEntity.Amount = amount;
                transactionEntity.TxWallet = customerWallet.Currency;
                transactionEntity.Network = customerWallet.Network;
                transactionEntity.CustomerWalletId = customerWallet.Id;
                transactionEntity.TxSource = customerWallet.Type;
                transactionEntity.TypeId = customerWallet.Id;
                transactionEntity.CreatedBy = customer.FullName;
                FillDepositCryptoTransactionInsertion(transactionEntity, arcanaDepositCrypto, trxId, "Deposit", status, customerId);
                _walletContext.transactionEntities.Add(transactionEntity);
                await _walletContext.SaveChangesAsync();
                if (status == WalletConstant.Submitted)
                {
                    Nofitications.SendNofitications(transactionEntity.Id, "Deposit Crypto", "Your" + transactionEntity.TxType + " of " + (transactionEntity.Amount ?? 0).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transactionEntity.TxWallet + " hasbeensuccessfullyprocessed", transactionEntity?.TxSource, CommonConstants.Customer);
                }
            }
            return true;
        }

        public static TransactionEntity FillDepositCryptoTransactionInsertion(TransactionEntity transactionEntity, ArcanaDepositCryptoDto webhookData, string txid, string type, string status, Guid? customerId)
        {
            var address = webhookData.txs.FirstOrDefault();
            if (address != null)
            {
                transactionEntity.AccNoOrCryptoAddress = address.fromAddress;
                transactionEntity.TxRef = address.hash;
                transactionEntity.Comission = SetCrypto(Web3.Convert.FromWei(BigInteger.Parse(address.gasPrice)));
            }
            transactionEntity.CustomerId = customerId;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = txid;
            transactionEntity.TxSubType = WalletConstant.Crypto;
            transactionEntity.TxType = type;
            transactionEntity.RateinBase = 0;
            transactionEntity.Price = transactionEntity.Amount;
            transactionEntity.Volume = transactionEntity.Price;
            transactionEntity.Before = 0;
            transactionEntity.Amount = transactionEntity.Price;
            transactionEntity.After = 0;
            transactionEntity.Fee = 0;
            transactionEntity.Profit = 0;
            transactionEntity.State = status;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.Status = RecordStatus.Active;
            return transactionEntity;
        }

        public static TransactionEntity FillBuyorSellTransactionInsertion(TransactionEntity transactionEntity, WebhookData webhookData, string txid, string type, string status, Guid? customerId)
        {
            transactionEntity.AccNoOrCryptoAddress = webhookData.walletAddress;
            transactionEntity.CustomerId = customerId;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = txid;
            transactionEntity.TxRef = webhookData.id;
            transactionEntity.TxSource = "Web3Exchange";
            transactionEntity.TxSubType = WalletConstant.Crypto;
            transactionEntity.TxType = type;
            transactionEntity.TxWallet = webhookData.fiatCurrency;
            transactionEntity.TxWith = webhookData.cryptoCurrency;
            transactionEntity.Network = webhookData.network;
            transactionEntity.RateinBase = 0;
            transactionEntity.Price = Convert.ToDecimal(webhookData.fiatAmount);
            transactionEntity.Volume = Convert.ToDecimal(webhookData.cryptoAmount);
            transactionEntity.Before = 0;
            transactionEntity.Comission = Convert.ToDecimal(webhookData.totalFeeInFiat);
            transactionEntity.Amount = Convert.ToDecimal(webhookData.fiatAmount);
            transactionEntity.After = 0;
            transactionEntity.Fee = 0;
            transactionEntity.Profit = 0;
            transactionEntity.State = status;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.Status = RecordStatus.Active;
            transactionEntity.Remarks = webhookData.status;
            return transactionEntity;
        }

        public HyperPayMerchantAmountResult MerchantBalance(string coin)
        {
            HyperPayMerchantAmountResult hyperPayCard = new();
            return hyperPayCard;
        }
        public async Task<List<ProviderBalance>> MerchantBalanceWasabi()
        {
            var result = new List<ProviderBalance>();
            var providers = await _walletContext.productsEntities.Where(p => p.Type != null && p.Type.ToLower() == "cards" && p.Provider != null && p.Provider != "" && p.Status == RecordStatus.Active).Select(p => p.Provider).Distinct().ToListAsync();
            if (providers == null || providers.Count == 0)
                return result;
            foreach (var provider in providers)
            {
                if (string.IsNullOrWhiteSpace(provider))
                    continue;
                var keys = await ProviderKeysInfo(provider);
                switch (provider.Trim().ToLower())
                {
                    case "arthapay":
                        {
                            IProviderService arthaPayService = new ProviderApplicationService(_logger, _configuration, _cache);
                            var balances = await arthaPayService.MerchantBalance();
                            if (balances != null && balances.Count > 0)
                                balances = balances.Where(a => a.type != null).ToList();
                            result.AddRange(balances);
                            break;
                        }
                    //case "wasabi":
                    //    {
                    //        //IProviderService wasabiService = new WasabiApplicationService(_configuration, _logger);
                    //        //var balances = await wasabiService.ProviderBalance(keys);
                    //        //if (balances != null && balances.Count > 0)
                    //        //    balances = balances.Where(a => a.type != null).ToList();
                    //        //result.AddRange(balances);
                    //        //break;
                    //    }
                    default:
                        break;
                }
            }
            return result;
        }

        public async Task<string> UpdateCardDetailsforCustomer()
        {
            var customerWalletCardsLstData = await _walletContext.customerWalletEntities.Where(a => a.Type.ToLower() == "cards" && a.AccNoOrCryptoAddress == "XXXX XXXX XXXX XXXX").ToListAsync();

            if (customerWalletCardsLstData.Count > 0)
            {
                string? cardnumber = null;
                foreach (var customerWallet in customerWalletCardsLstData)
                {
                    if (customerWallet.AccNoOrCryptoAddress == "XXXX XXXX XXXX XXXX")
                    {
                        HyperpayCardsDetails hyperpayCards = new();

                        //hyperpayCards = await _providerService.CardDetails(customerWallet.AccountId);

                        ProviderInformationDto providerInformationDto = new();
                        var keys = await ProviderKeysInfo(customerWallet.Provider);
                        if (keys != null)
                        {
                            providerInformationDto.PublicKey = keys.PublicKey;
                            providerInformationDto.PrivateKey = keys.PrivateKey;
                            providerInformationDto.ApiKey = keys.ApiKey;
                            providerInformationDto.Kid = keys.Kid;
                        }
                        if (customerWallet != null)
                        {
                            switch (customerWallet.Provider.ToLower())
                            {
                                case "arthapay":
                                    IProviderService IArthaPayServices = new ProviderApplicationService(_logger, _configuration, _cache);
                                    hyperpayCards = await IArthaPayServices.CardDetails(customerWallet.AccountId);
                                    break;

                                case "wasabi":
                                    IProviderService IWasabiServices = new WasabiApplicationService(_configuration, _logger);
                                    hyperpayCards = await IWasabiServices.CardDetails(customerWallet.AccountId, providerInformationDto, null);
                                    break;

                                default:
                                    break;
                            }
                        }
                        cardnumber = hyperpayCards?.CardNumber;
                        if (!string.IsNullOrEmpty(cardnumber) && cardnumber.Length > 6)
                        {
                            string maskedCardNumber = string.Concat(cardnumber.AsSpan(0, 4), " XXXX XXXX ", cardnumber.AsSpan(cardnumber.Length - 4));
                            customerWallet.AccNoOrCryptoAddress = maskedCardNumber;
                        }
                        _walletContext.customerWalletEntities.Update(customerWallet);
                    }

                    var transactionFirstRechargeData = await _walletContext.transactionEntities.Where(a => a.CustomerWalletId == customerWallet.Id && a.Action == "First Recharge").FirstOrDefaultAsync();
                    if (transactionFirstRechargeData != null && !string.IsNullOrEmpty(cardnumber))
                    {
                        string maskedCardNumber = string.Concat(cardnumber.AsSpan(0, 4), " XXXX XXXX ", cardnumber.AsSpan(cardnumber.Length - 4));
                        transactionFirstRechargeData.AccNoOrCryptoAddress = maskedCardNumber;
                        _walletContext.transactionEntities.Update(transactionFirstRechargeData);
                    }
                }
                await _walletContext.SaveChangesAsync();
                return customerWalletCardsLstData.Count.ToString() + " Records Updated";
            }
            return "There is No cards Records";
        }



        public async Task<bool> UpdateMestaBeneficiaryStatus(MestaCommonCallbackRes res)
        {

            var entityId = res?.Entity?.Id;
            var status = res?.Entity?.Data?.Status;

            if (!string.IsNullOrEmpty(res.Id) && status != null)//&& res.Status.ToLower() == CommonConstants.Approved.ToLower()
            {
                var payees = await _walletContext.PayeeAccountEntities.Where(c => c.BeneficiaryId == Guid.Parse(res.Id)).FirstOrDefaultAsync();
                if (payees != null)
                {
                    var details = await _walletContext.payeeAccountsDetailsEntities.FirstOrDefaultAsync(x => x.TypeId == payees.Id && x.ModuleName == "Mesta");
                    if (details != null)
                    {

                        details.ProviderStatus = status.ToLower() == CommonConstants.Approved.ToLower() ? "Approved" : (status.ToLower() == "failed" ? "Rejected" : status);
                        _walletContext.payeeAccountsDetailsEntities.Update(details);
                    }
                    _walletContext.PayeeAccountEntities.Update(payees);
                }
                await _walletContext.SaveChangesAsync();
            }
            return true;
        }

        public async Task<bool> UpdateMestaSenderStatus(MestaCommonCallbackRes res)
        {
            if (res.Id != null)
            {
                Thread.Sleep(30000);
                var customerData = await _walletContext.customerEntities.Where(c => c.SenderId == res.Id).FirstOrDefaultAsync();
                if (customerData != null && customerData.State.ToLower() == WalletConstant.approved && string.IsNullOrEmpty(customerData.PaymentAddress))
                {
                    var wallets = await _mestaProviderService.GetWallets(Guid.Parse(customerData.SenderId));
                    if (wallets != null && wallets.Count > 0)
                    {
                        string walletAddress = wallets.Select(x => x.Address).FirstOrDefault() ?? string.Empty;
                        if (!string.IsNullOrEmpty(walletAddress))
                        {
                            customerData.PaymentAddress = JsonConvert.SerializeObject(wallets);
                        }
                    }
                    _walletContext.customerEntities.Update(customerData);
                }
                await _walletContext.SaveChangesAsync();
            }
            return true;
        }

        public async Task<bool> UpdateMestaOrderStatus(MestaCommonCallbackRes res)
        {

            var entityId = res?.Entity?.Id;
            var status = res?.Entity?.Data?.Status;

            Guid withdrawTransactionId = Guid.NewGuid();
            if (!string.IsNullOrEmpty(res.Id))
            {
                var transaction = await _walletContext.transactionEntities.Where(c => c.SellOrderId == res.Entity.Id).FirstOrDefaultAsync();
                if (transaction != null)
                {

                    CustomerWalletEntity? customerWallet = await _walletContext.customerWalletEntities.Where(a => a.CustomerId == transaction.CustomerId && a.Id == transaction.CustomerWalletId/* && a.Type == transaction.TxSource*/).FirstOrDefaultAsync();

                    CustomerEntity customerEntity = await _walletContext.customerEntities.Where(x => x.Id == transaction.CustomerId).FirstOrDefaultAsync();
                    if (customerWallet != null)
                    {
                        //var merchants = await _walletContext.MerchantEntities.FirstOrDefaultAsync(x => x.Id == customerWallet.MerchantId);

                        if (status == WalletConstant.awaiting_funds || status == "created")
                        {
                            var orderAddress = new OrderAddressReq
                            {
                                OrderId = res.Entity.Id
                            };
                            OrderAddressDto response = await _mestaProviderService.GetMestaOrderAddress(orderAddress);
                            //
                            //response.Address = "TTHxjZaZKB8qcxu2MzCLRYLD9knP6dai8";
                            if (!string.IsNullOrEmpty(response?.Address))
                            {
                                if (CommonConnection.IsOnlyWhitelistAddresses == "true")
                                {
                                    ExternalWalletResponseDto externalWallet = new();

                                    externalWallet = await ExternalWalletRegistration(customerEntity);
                                    if (externalWallet != null)
                                    {
                                        await ExternalWallets(customerWallet.CoinNetworkId, response.Address, externalWallet);
                                    }

                                }
                                string transactionRemarks = TransactionConstants.PAYMENTSPAYOUTTRANSACTIONS;

                                var fbResponse = _custodianService.Transfer(
                                    customerEntity?.VaultAccountId,
                                    customerWallet.CoinNetworkId,
                                    response.Address,
                                    Convert.ToString(transaction.ReceivedAmount),
                                    withdrawTransactionId.ToString(),
                                    transactionRemarks,
                                    customerWallet.ContractAddress
                                );
                            }


                        }
                    }
                    if (status == WalletConstant.Success)
                    {
                        transaction.State = CommonConstants.Approved;
                        transaction.ReceivedAmount = Convert.ToDecimal(res.Entity.Data.AcceptedGrossSourceAmount ?? "0");

                        _walletContext.transactionEntities.Update(transaction);

                        UpdateActivity(transaction.Id, "Payout Crypto");
                    }
                }

                await _walletContext.SaveChangesAsync();
            }
            return true;
        }


        private async Task ExternalWallets(CustomerWalletEntity custwallet, string address, ExternalWalletResponseDto walletResponseDto)
        {

            ExternalWalletsReqDto walletsReqDto = new();
            walletsReqDto = AddressExternalWallets(address, string.Empty);



            RestResponse response = ExternalWalletsPost($"Fireblocks/external_wallets/{walletResponseDto.Id}/{custwallet}", walletsReqDto);
            string jsonString = response.Content;

            var normalized = TryUnwrapDoubleEncodedJson(jsonString);
            var result = JsonConvert.DeserializeObject<ExternalWalletResponse>(normalized);
            //await ExternalWalletsPayeeDetails(payeeEntity, result, payeeAccountsDetails);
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


        private static ExternalWalletsReqDto AddressExternalWallets(string address, string tag)
        {
            ExternalWalletsReqDto walletsReqDto = new()
            {
                address = address,
                tag = tag
            };

            return walletsReqDto;
        }


        private async Task<ExternalWalletResponseDto> ExternalWalletRegistration(CustomerEntity customer)
        {


            //var name = $"{customer?.FullName ?? "Unknown"}_{payeeCrypto?.FavouriteName ?? "Wallet"}_{DateTime.UtcNow.Ticks}";
            var name = $"{customer?.FullName ?? "Unknown"}_{DateTime.UtcNow.Ticks}";
            var Response = ExternalWalletRegistraion(name, customer.Id.ToString());
            var jsonstring = Response.Content;

            var normalized = TryUnwrapDoubleEncodedJson(jsonstring);
            var jsonStrings = JsonConvert.DeserializeObject<ExternalWalletResponseDto>(normalized);

            return jsonStrings;
        }

        private static RestResponse ExternalWalletRegistraion(string name, string refid)
        {
            var reqDto = AddressExternalWalletsRequest(name, refid);
            RestResponse response = ExternalWalletsRegisttration("Fireblocks/externalwallet", reqDto);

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

        private async Task ExternalWallets(string? coinNetworkId, string address, ExternalWalletResponseDto walletResponseDto)
        {

            ExternalWalletsReqDto walletsReqDto = new();
            walletsReqDto = AddressExternalWallets(address, string.Empty);

            RestResponse response = ExternalWalletsPost($"Fireblocks/external_wallets/{walletResponseDto.Id}/{coinNetworkId}", walletsReqDto);
            string jsonString = response.Content;

            var normalized = TryUnwrapDoubleEncodedJson(jsonString);
            var result = JsonConvert.DeserializeObject<ExternalWalletResponse>(normalized);
            //await ExternalWalletsPayeeDetails(payeeEntity, result, payeeAccountsDetails);
        }
        private static ExternalReqDto AddressExternalWalletsRequest(string name, string refid)
        {
            return new ExternalReqDto
            {
                name = name,
                customerRefId = refid
            };
        }
        public LookupDetailsModel GetCustomerDetailsByRefrence(string reference)
        {
            _logger.Information(WalletLoggers.Deposit_Fiat_AccountByRefrence_Execution_Started);
            LookupDetailsModel lookup = GetCustomerData(reference);
            _logger.Information(WalletLoggers.Deposit_Fiat_AccountByRefrence_Execution_Completed_Sucessfully);
            return lookup;
        }

        public async Task<DepositFiat> SaveDepositFiat(DepositFiat depositFiatModel, string? ipAddress)
        {
            var customer = await _walletContext.customerEntities.FirstOrDefaultAsync(x => x.Id == depositFiatModel.CustomerId);
            var providerConfig = TransactionConfiguration();
            var KYTProvider = providerConfig.GetValueOrDefault("TravelRule");
            if (customer != null)
            {
                DepositFiatValidations(depositFiatModel, customer);
                var banks = await _walletContext.exchangeFiatAccountsEntities.FirstOrDefaultAsync(x => x.Id == depositFiatModel.BankId);
                if (banks == null)
                {
                    throw new DomainException("Bank doesn't exist.");
                }
                var customerWalletEntity = await _walletContext.customerWalletEntities.Where(a => a.CustomerId == depositFiatModel.CustomerId && a.Currency.ToUpper() == depositFiatModel.Currency && a.Type == "exchange").FirstOrDefaultAsync();
                var products = await _walletContext.productsEntities.FirstOrDefaultAsync(x => x.Code == depositFiatModel.Currency && x.Id == customerWalletEntity.ProductId);
                var transaction = await _walletContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == depositFiatModel.Id);
                if (transaction == null)
                {
                    //decimal? ourCost = 0, string? currency = null, string? channel = null, bool? includeIssuesingFee = true,
                    var rateinBase = _currencyConversion.CurrencyConverters(depositFiatModel.Currency, CommonConnection.BaseCurrency, 1, _cache);
                    CommissionValues customerCommissionData = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType, customer.ReferralValue, customer.Id, products.Id, customer.ReferralPercentage, depositFiatModel.GrossAmount, customer.AccountType, customer.AffiliateReferralCode, customer.ReferralCode, WalletConstant.DEPOSITFIAT, 0, null, null, false, rateinBase);
                    if (customerCommissionData.TotalComission >= depositFiatModel.GrossAmount)
                        throw new DomainException(WalletConstant.WeCanNotProcessThisRequestSinceCommissionIsMoreThanOrEqualToRequestedAmount);
                    transaction = FillTransactionInsert(depositFiatModel, products, customerWalletEntity, customerCommissionData, rateinBase, banks, customer, KYTProvider, ipAddress);

                }
                await _walletContext.SaveChangesAsync();
                decimal amount = transaction.Amount.Value;
                Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your {transaction.TxType.ToLower()} of {amount.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {WalletConstant.IsSubmitted}", WalletConstant.Exchange, "");
                _auditLogInsertion.InsertAuditLog(transaction.CustomerId, WalletConstant.Transaction, WalletConstant.Deposit, "", "", depositFiatModel.Metadata, JsonConvert.SerializeObject(depositFiatModel), "Deposit Fiat", transaction.Id, _logger, _configuration);

                EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "DepositFiat", "DepositFiat", transaction
                    .State, _configuration, _logger);

                if (KYTProvider != null && KYTProvider.ToLower() == "sumsub")
                {
                    AmlServiceBusModelDto aMLServiceBusModelDto = new();
                    try
                    {
                        aMLServiceBusModelDto.TransactionId = transaction.Id;
                        aMLServiceBusModelDto.Asset = transaction.Network;
                        aMLServiceBusModelDto.Address = transaction.AccNoOrCryptoAddress;
                        aMLServiceBusModelDto.Direction = "deposit";
                        aMLServiceBusModelDto.CustomerId = transaction.CustomerId;
                        aMLServiceBusModelDto.Provider = KYTProvider;

                        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusTopic").Value);
                        await senders.SendMessage(aMLServiceBusModelDto);
                    }
                    catch
                    {
                        _logger.Error("AML Service Bus Model Withdraw Object", aMLServiceBusModelDto);
                    }
                }
            }
            return depositFiatModel;
        }

        public async Task<DepositFiat> UpdateDepositFiat(DepositFiat depositFiatModel)
        {
            var transaction = await _walletContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == depositFiatModel.Id);
            if (transaction != null)
            {
                transaction.TxDate = depositFiatModel?.Date ?? DateTime.UtcNow;
                transaction.SenderName = depositFiatModel?.SenderName;
                transaction.SenderAccountNumber = depositFiatModel?.SenderAccountNumber;
                transaction.SenderBankName = depositFiatModel?.SenderBankName;
                transaction.ModifiedDate = DateTime.UtcNow;
                transaction.ModifiedBy = depositFiatModel?.Modifiedby;
                _walletContext.transactionEntities.Update(transaction);
            }
            await _walletContext.SaveChangesAsync();
            _auditLogInsertion.InsertAuditLog(transaction.CustomerId, WalletConstant.Transaction, WalletConstant.Deposit, "", "", depositFiatModel.Metadata, JsonConvert.SerializeObject(depositFiatModel), "Update depositfiat", transaction.Id, _logger, _configuration);

            return depositFiatModel;
        }
        public async Task<DepositFiatState> DepositFiat(DepositFiatState depositFiatStateChnage, string action)
        {
            const int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    _logger.Verbose(WalletLoggers.FiatDepositStatechangeExecuting);
                    _logger.Debug(WalletLoggers.FiatDepositStatechangeExecuting);

                    var transaction = await _walletContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == depositFiatStateChnage.Id);
                    if (transaction == null)
                    {
                        throw new DomainException(WalletLoggers.TransactionNotFound);
                    }
                    var providerConfig = TransactionConfiguration();
                    var KYTProvider = providerConfig.GetValueOrDefault("TravelRule");
                    if (KYTProvider != null && KYTProvider.ToLower() == "sumsub")
                    {
                        var amlStatus = transaction?.AMLStatus?.ToLower();
                        var newState = depositFiatStateChnage.State?.ToLower();

                        // Block only when KYT is still pending AND admin tries to approve or reject
                        if (amlStatus == "pending" &&
                            (newState == "approved" || newState == "rejected"))
                        {
                            throw new DomainException("KYT is pending. Complete KYT review before approving or rejecting this transaction");
                        }
                    }
                    decimal amount = transaction.Amount.Value;
                    if ((depositFiatStateChnage.State?.ToLower() == "pending" || depositFiatStateChnage.State?.ToLower() == "rejected") && transaction != null)
                    {
                        transaction.ModifiedBy = depositFiatStateChnage.ModifiedBy;
                        transaction.State = depositFiatStateChnage.State;
                        transaction.AdminState = depositFiatStateChnage.State;
                        _walletContext.transactionEntities.Update(transaction);
                    }
                    await DepositfiatApproved(depositFiatStateChnage, transaction);
                    _logger.Verbose(WalletLoggers.FiatDepositStatechangeExecutionCompleted);
                    await _walletContext.SaveChangesAsync();


                    if (transaction != null)
                    {
                        if (transaction.TxSource != null && transaction.TxSource.ToLower() == "banks")
                        {
                            Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, "Bank Deposit Fiat", $"Your deposit request for {amount.ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} " + (depositFiatStateChnage.State?.ToLower() == "pending" ? "is pending" : depositFiatStateChnage.State?.ToLower() == "approved" ? "has been approved. The amount has been credited to your wallet." : "has been rejected."), WalletConstant.Exchange, "");
                            EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, CommonConstants.BankDepositFiat, CommonConstants.BankDepositFiat, transaction.State, _configuration, _logger);
                        }
                        else
                        {
                            Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your deposit of {amount.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} " + (depositFiatStateChnage.State?.ToLower() == "pending" ? "is pending" : depositFiatStateChnage.State?.ToLower() == "approved" ? "has been approved." : "has been rejected."), WalletConstant.Exchange, "");
                            EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "DepositFiat", "DepositFiat", depositFiatStateChnage.State, _configuration, _logger);
                        }
                    }

                    //List<EmailNotification> res = JsonConvert.DeserializeObject<List<EmailNotification>>(CommonConnection.EmailNotifications);
                    //var vaultsNotification = res?.FirstOrDefault(n => n.Name == "Vaults");

                    //if (vaultsNotification != null && vaultsNotification.IsEnables)
                    //{
                    //    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, _configuration, _logger);
                    //}

                    return depositFiatStateChnage;
                }

                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.Error(ex, "Concurrency exception during deposit fiat attempt {Attempt}", attempt + 1);
                    _walletContext.ChangeTracker.Clear();
                    if (attempt == maxRetries - 1)
                        throw new DomainException(WalletConstant.PleaseTryAfterSomeTime);
                    await Task.Delay(Random.Shared.Next(10, 50));
                }
            }
            throw new DomainException(WalletConstant.PleaseTryAfterSomeTime);
        }

        public async Task<DepositFiatState> WithdrawFiat(DepositFiatState depositFiatStateChnage, string action)
        {
            _logger.Verbose(WalletLoggers.FiatWithdrawStatechangeExecuting);
            _logger.Debug(WalletLoggers.FiatWithdrawStatechangeExecuting);
            var transaction = await _walletContext.transactionEntities.FirstOrDefaultAsync(x => x.Id == depositFiatStateChnage.Id);
            if (transaction == null)
            {
                throw new DomainException(WalletLoggers.TransactionNotFound);
            }
            var providerConfig = TransactionConfiguration();
            var KYTProvider = providerConfig.GetValueOrDefault("TravelRule");
            if (KYTProvider != null && KYTProvider.ToLower() == "sumsub")
            {
                var amlStatus = transaction?.AMLStatus?.ToLower();
                var newState = depositFiatStateChnage.State?.ToLower();

                // Block only when KYT is still pending AND admin tries to approve or reject
                if (amlStatus == "pending" &&
                    (newState == "approved" || newState == "rejected"))
                {
                    throw new DomainException("KYT is pending. Complete KYT review before approving or rejecting this transaction");
                }
            }
            decimal amount = transaction.Volume.Value;

            var payee = await _walletContext.PayeeAccountEntities.FirstOrDefaultAsync(x => x.CustomerId == transaction.CustomerId && x.Id == transaction.PayReceiveABId);
            if (payee != null && (payee.WhiteListState != "Approved" || payee.IsCoolingPeriod == true))
            {
                throw new DomainException("Payee approval is pending, and the cooling period is not yet complete.");
            }
            var iaAnyPendingCases = await _walletContext.caseEntity.Where(x => x.TypeId == transaction.Id && x.State != null && x.State.ToLower() != "approved").AnyAsync();
            if (iaAnyPendingCases)
            {
                throw new DomainException(WalletConstant.Your_case_is_not_closed_Approval_cannot_be_granted);
            }

            if (transaction.TxSource == "Banks" && depositFiatStateChnage.State?.ToLower() == "approved")
            {
                var customerWalletDetails = await _walletContext.customerWalletEntities.FirstOrDefaultAsync(x => x.CustomerId == transaction.CustomerId && x.Id == transaction.CustomerWalletId && x.Currency == transaction.TxWallet);


                var wallet = await _walletContext.customerWalletEntities.FirstOrDefaultAsync(x => x.Id == transaction.CustomerWalletId);
                if (CommonConnection.IsSandbox == "true")
                {
                    transaction.TransactionReferenceId = Guid.NewGuid().ToString();

                    transaction.ModifiedDate = DateTime.UtcNow;
                    transaction.ModifiedBy = depositFiatStateChnage.ModifiedBy;
                    transaction.AdminState = depositFiatStateChnage.State;
                    transaction.State = depositFiatStateChnage.State;
                    _walletContext.transactionEntities.Update(transaction);
                    await _walletContext.SaveChangesAsync();

                    await Nofitications.SendNofitications(transaction.CustomerId.Value, "Bank Withdraw Fiat", $"Your withdrawal request for {transaction.Volume.Value.ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} has been approved.", "Bank", "");
                    EmailNotifications.NotificationServiceBus(wallet.Id, wallet.CustomerId.Value, CommonConstants.BankWithdrawFiat, CommonConstants.BankWithdrawFiat, CommonConstants.Approved, _configuration, _logger);
                }
                else
                {
                    var product = await _walletContext.productsEntities.FirstOrDefaultAsync(a => a.Id == wallet.ProductId);

                    if (product?.Provider == null)
                        throw new Exception("Product provider is missing.");

                    switch (product.Provider.ToLower())
                    {
                        case "openpayd":
                            await OpenpayWithdrawFillMethod(transaction.CustomerId ?? Guid.Empty, customerWalletDetails, product, transaction, payee);
                            break;

                        case "fiatrepublic":
                            await FiatRepublicFillMethod(transaction, amount, payee, wallet);
                            break;
                    }

                    transaction.ModifiedDate = DateTime.UtcNow;
                    transaction.ModifiedBy = depositFiatStateChnage.ModifiedBy;
                    transaction.AdminState = depositFiatStateChnage.State;
                    transaction.State = CommonConstants.Pending;
                    _walletContext.transactionEntities.Update(transaction);
                }


            }
            else if (transaction.TxSource == "Banks" && depositFiatStateChnage.State?.ToLower() == "pending")
            {
                transaction.ModifiedDate = DateTime.UtcNow;
                transaction.ModifiedBy = depositFiatStateChnage.ModifiedBy;
                transaction.AdminState = depositFiatStateChnage.State;
                transaction.State = CommonConstants.Pending;
                _walletContext.transactionEntities.Update(transaction);
            }


            if ((depositFiatStateChnage.State?.ToLower() == "pending" || depositFiatStateChnage.State?.ToLower() == "approved") && transaction != null && transaction.TxSource != "Banks")
            {
                transaction.ModifiedDate = DateTime.UtcNow;
                transaction.ModifiedBy = depositFiatStateChnage.ModifiedBy;
                transaction.AdminState = depositFiatStateChnage.State;
                transaction.State = depositFiatStateChnage.State;
                _walletContext.transactionEntities.Update(transaction);
            }
            if (depositFiatStateChnage.State?.ToLower() == "approved")
            {
                var rateinBase = _currencyConversion.CurrencyConverters(transaction.TxWallet, CommonConnection.BaseCurrency, 1, _cache);
                ReCalculateProfit(transaction.Id, transaction.OurCost ?? 0.0m, rateinBase);
            }
            await TransactionRejected(depositFiatStateChnage, transaction);
            _logger.Verbose(WalletLoggers.FiatWithdrawStatechangeExecutionCompleted);
            UpdateWithdrawActivity((depositFiatStateChnage.Id), (depositFiatStateChnage.State), "WithdrawFiat");

            await _walletContext.SaveChangesAsync();
            await customerLevelBonusServiceBus(transaction);

            if (transaction.TxSource.ToLower() != "banks")
            {
                Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, WalletConstant.WithdrawFiat, $"Your {transaction.TxType.ToLower()} of {amount.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {(depositFiatStateChnage.State?.ToLower() == "pending" ? WalletConstant.ispending : depositFiatStateChnage.State?.ToLower() == "approved" ? WalletConstant.IsApproved : WalletConstant.IsRejscted)}", WalletConstant.Exchange, WalletConstant.Customer);
                _auditLogInsertion.InsertAuditLog(transaction.CustomerId, WalletConstant.Transaction, WalletConstant.Statechange, "", "", depositFiatStateChnage.Metadata, JsonConvert.SerializeObject(depositFiatStateChnage), "Withdraw Statechange", transaction.Id, _logger, _configuration);
                if (transaction != null)
                {
                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "WithdrawFiat", "WithdrawFiat", depositFiatStateChnage.State, _configuration, _logger);
                }
            }
            else if (depositFiatStateChnage.State?.ToLower() == "rejected" && transaction.TxSource.ToLower() == "banks")
            {
                await Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, "Bank Withdraw Fiat", $"Your withdrawal request for {amount.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transaction.TxWallet} {(depositFiatStateChnage.State?.ToLower() == "pending" ? "is pending." : depositFiatStateChnage.State?.ToLower() == "approved" ? "has been approved." : "has been rejected. The amount has been credited back to your wallet.")}", WalletConstant.Exchange, "");

                _auditLogInsertion.InsertAuditLog(transaction.CustomerId, WalletConstant.Transaction, WalletConstant.Statechange, "", "", depositFiatStateChnage.Metadata, JsonConvert.SerializeObject(depositFiatStateChnage), "Withdraw Statechange", transaction.Id, _logger, _configuration);
                if (transaction != null)
                {
                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, CommonConstants.BankWithdrawFiat, CommonConstants.BankWithdrawFiat, CommonConstants.Rejected, _configuration, _logger);
                }
            }

            return depositFiatStateChnage;
        }

        private async Task FiatRepublicFillMethod(TransactionEntity? transaction, decimal amount, PayeeAccountEntity? payee, CustomerWalletEntity? wallet)
        {
            var payeeDetails = await _walletContext.payeeAccountsDetailsEntities.FirstOrDefaultAsync(x => x.TypeId == payee.Id && x.ModuleName == "Banks" && x.ProviderStatus == "Approved");

            if (payeeDetails == null)
                throw new DomainException("withdrawal cannot proceed without payee approval.");
            var paymentRequest = new CreatePaymentRequest
            {
                paymentScheme = transaction.PaymentType,
                amount = amount.ToString("F2", CultureInfo.InvariantCulture),
                fromId = wallet.BankVAId,
                toId = payeeDetails.ProviderRefId,
                reference = "Fiat Withdrawal",
                BankType = "FiatRepublic"
            };

            string payload = JsonConvert.SerializeObject(paymentRequest);
            BankWithdrawActivity(transaction, payload);

            string method = "bank/createwithdrawal";
            var response = IntegrationPostAync(payload, method);

            if (response.IsSuccessStatusCode)
            {
                string jsonString = response.Content;
                var result = JsonConvert.DeserializeObject<KrakenResponse>(jsonString);

                var existingWithdrawalActivity = await _walletContext.ActivityEntities
                    .FirstOrDefaultAsync(x => x.Feature == "Banks" &&
                                              x.Action == "Create Withdrawal" &&
                                              x.CustomerId == transaction.CustomerId && x.TypeId == transaction.TypeId);
                if (result?.id != null)
                {
                    transaction.TransactionReferenceId = result.id;

                    existingWithdrawalActivity.Status = "Completed";
                    existingWithdrawalActivity.ProviderResponse = result.ResponseJson;
                    _walletContext.ActivityEntities.Update(existingWithdrawalActivity);
                }
            }
        }

        private void BankWithdrawActivity(TransactionEntity? transaction, string payload)
        {
            var activityDocument = new ActivityModel
            {
                CustomerId = transaction.CustomerId,
                TypeId = transaction.Id,
                Feature = "Banks",
                Action = "Create Withdrawal",
                RouteMethod = "activity/createwithdrawal",
                Payload = payload,
                RetryCount = 0,
                Status = "Submitted",
                Recorder = 3,
                Url = CommonConnection.ActivityURL
            };

            _activityLogs.InsertActivityLog(activityDocument);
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

        private async Task DepositfiatApproved(DepositFiatState depositFiatStateChnage, TransactionEntity? transaction)
        {
            if (transaction != null && depositFiatStateChnage.State?.ToLower() == "approved")
            {
                var customerWallet = await _walletContext.customerWalletEntities.FirstOrDefaultAsync(x => x.CustomerId == transaction.CustomerId && x.Id == transaction.CustomerWalletId && x.Currency == transaction.TxWallet);

                if (customerWallet != null)
                {
                    customerWallet.Amount = (customerWallet.Amount ?? 0) +transaction.Amount;
                    var originalVersions = customerWallet.ConcurrencyStamp;
                    customerWallet.ConcurrencyStamp = Guid.NewGuid().ToString();
                    _walletContext.Entry(customerWallet).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersions;
                    var customerWalletMaster = await _walletContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == customerWallet.WalletId);

                    if (customerWalletMaster != null)
                    {
                        customerWalletMaster.Available = (customerWalletMaster.Available ?? 0) + transaction.Amount;
                        var originalVersion = customerWalletMaster.ConcurrencyStamp;
                        customerWalletMaster.ConcurrencyStamp = Guid.NewGuid().ToString();
                        _walletContext.Entry(customerWalletMaster).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;
                        _walletContext.customerWalletMasters.Update(customerWalletMaster);
                    }
                    _walletContext.customerWalletEntities.Update(customerWallet);
                }
                if (CommonConnection.IsCommonFiatWallets == "true" && customerWallet.Type.ToLower() == "banks" && transaction.TxSubType.ToLower() == "fiat" && transaction.TxSource.ToLower() == "banks")
                {

                    var exchangeWalletList = _walletContext.customerWalletEntities
                        .Where(x => x.Id != transaction.CustomerWalletId && x.Currency == transaction.TxWallet && x.CustomerId == transaction.CustomerId)
                        .ToList();
                    List<CustomerWalletEntity> customerWalletEntityLst = new();
                    List<CustomerWalletMasterEntity> customerWalletMasterEntityLst = new();
                    if (exchangeWalletList.Any())
                    {
                        foreach (var wallet in exchangeWalletList)
                        {
                            wallet.Amount = (wallet.Amount ?? 0) + transaction.Amount;
                            customerWalletEntityLst.Add(wallet);
                        }
                        _walletContext.customerWalletEntities.UpdateRange(customerWalletEntityLst);

                    }
                }
                if (transaction.TxDate != null)
                {
                    transaction.TxDate = DateTime.UtcNow;
                }
                else
                {
                    transaction.TxDate = DateTime.UtcNow;
                }
                transaction.ModifiedDate = DateTime.UtcNow;
                transaction.State = depositFiatStateChnage.State;
                transaction.AdminState = depositFiatStateChnage.State;
                _walletContext.transactionEntities.Update(transaction);

                //if (transaction.TxSource.ToLower() != "banks")
                //{
                //    var products = await _walletContext.productsEntities.Where(x => x.Code.ToLower() == transaction.TxWallet.ToLower()).FirstOrDefaultAsync();
                //    if (products.Provider.ToLower() == CommonConstants.Openpayd.ToLower())
                //    {
                //        InterTransfer(transaction);
                //    }
                //}
                var rateinBase = _currencyConversion.CurrencyConverters(transaction.TxWallet, CommonConnection.BaseCurrency, 1, _cache);
                ReCalculateProfit(transaction.Id, transaction.OurCost ?? 0.0m, rateinBase);
                await customerLevelBonusServiceBus(transaction);

            }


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

        private async Task TransactionRejected(DepositFiatState depositFiatStateChnage, TransactionEntity? transaction)
        {
            if (transaction != null && depositFiatStateChnage.State?.ToLower() == "rejected")
            {
                var customerWallet = await _walletContext.customerWalletEntities.FirstOrDefaultAsync(x => x.CustomerId == transaction.CustomerId && x.Id == transaction.CustomerWalletId && x.Currency == transaction.TxWallet);

                if (customerWallet != null)
                {
                    customerWallet.Amount += transaction.Volume;

                    var customerWalletMaster = await _walletContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == customerWallet.WalletId);

                    if (customerWalletMaster != null)
                    {
                        customerWalletMaster.Available += transaction.Volume;
                        _walletContext.customerWalletMasters.Update(customerWalletMaster);
                    }
                    _walletContext.customerWalletEntities.Update(customerWallet);
                }
                if (CommonConnection.IsCommonFiatWallets == "true" && customerWallet.Type.ToLower() == "banks" && transaction.TxSubType.ToLower() == "fiat" && transaction.TxSource.ToLower() == "banks")
                {

                    var exchangeWalletList = _walletContext.customerWalletEntities.Where(x => x.Id != transaction.CustomerWalletId && x.Currency == transaction.TxWallet && x.CustomerId == transaction.CustomerId)
                        .ToList();
                    List<CustomerWalletEntity> customerWalletEntityLst = new();
                    List<CustomerWalletMasterEntity> customerWalletMasterEntityLst = new();
                    if (exchangeWalletList.Any())
                    {
                        foreach (var wallet in exchangeWalletList)
                        {
                            wallet.Amount = (wallet.Amount ?? 0) + transaction.Volume;
                            customerWalletEntityLst.Add(wallet);
                        }
                        _walletContext.customerWalletEntities.UpdateRange(customerWalletEntityLst);
                    }
                }
                if (transaction.TxDate != null)
                {
                    transaction.TxDate = DateTime.UtcNow;
                }
                else
                {
                    transaction.TxDate = DateTime.UtcNow;
                }
                transaction.ModifiedDate = DateTime.UtcNow;
                transaction.State = depositFiatStateChnage.State;
                transaction.AdminState = depositFiatStateChnage.State;
                transaction.Remarks = depositFiatStateChnage.Remarks;
                _walletContext.transactionEntities.Update(transaction);
                await _walletContext.SaveChangesAsync();
            }
        }
        private async Task InsertSweepEntity(TransactionEntity transactionEntity, string state)
        {
            if (transactionEntity.TxSource == WalletConstant.Banks && state == WalletConstant.Approved)
            {
                var customer = await _walletContext.customerEntities.FirstOrDefaultAsync(x => x.Id == transactionEntity.CustomerId);
                if (customer == null)
                    return;

                var customerWallet = await _walletContext.customerWalletEntities.FirstOrDefaultAsync(x => x.Id == transactionEntity.CustomerWalletId);

                if (customerWallet == null)
                    return;

                List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSweepAddress>();

                var sweepAddress = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "FiatRepublicMasterAccount" && a.Coin.ToUpper() == transactionEntity.TxWallet.ToUpper());

                if (sweepAddress == null)
                    throw new DomainException(TransactionConstants.SweepAddress_not_found);

                var fiatSweepingEntity = new FiatSweepingEntity
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customer.Id,
                    TransactionId = transactionEntity.Id,
                    Provider = WalletConstant.FiatRepublic,
                    Currency = customerWallet.Currency,
                    Amount = transactionEntity.Volume,
                    SourceAccountId = customerWallet.BankVAId,
                    DestinationAccountId = sweepAddress.Address,
                    State = TransactionConstants.Submitted,
                    Remarks = $"Sweep from {customerWallet.BankVAId} to {sweepAddress.Address}",
                    CreatedBy = customer.FullName,
                    CreatedDate = DateTime.UtcNow,
                    RetryCount = 0
                };
                _walletContext.fiatSweepingEntities.Add(fiatSweepingEntity);
            }
        }
        private static void UpdateWithdrawActivity(Guid id, string state, string feature)
        {
            try
            {
                string updateQuery = @"UPDATE [Common].[Activity] SET Status = @status WHERE TypeId = @typeId AND Feature=@feature";

                using (SqlConnection conn = new SqlConnection(CommonConnection.DBConnection))
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@status", state);
                    cmd.Parameters.AddWithValue("@typeId", id);
                    cmd.Parameters.AddWithValue("@feature", feature);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                string updateQuery = @"UPDATE [Common].[Activity] SET Status = @status WHERE TypeId = @typeId AND Feature=@feature";

                using (SqlConnection conn = new SqlConnection(CommonConnection.DBConnection))
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@status", ex.Message);
                    cmd.Parameters.AddWithValue("@typeId", id);
                    cmd.Parameters.AddWithValue("@feature", feature);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static decimal SetCryptoNetwork(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 4 ? v2.Remove(4).TrimEnd('0') : v2.TrimEnd('0');
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            return value;
        }

        public async Task<AssetDetails> WithdrawCurrency(Guid customerId, Guid id, string actiontype)
        {
            var wallets = await (from product in _walletContext.productsEntities
                                 join wallet in _walletContext.customerWalletEntities
                                 on product.Id equals wallet.ProductId
                                 join customer in _walletContext.customerEntities
                                 on wallet.CustomerId equals customer.Id
                                 join comdetail in _walletContext.commissionEntities
                                 on customer.CommissionMasterId equals comdetail.CommissionsMasterId into commissionGroup
                                 from comdetail in commissionGroup.DefaultIfEmpty()
                                 where customer.Id == customerId
                                       && product.Status == RecordStatus.Active
                                       && comdetail.Action.ToUpper() == actiontype.ToUpper()
                                       && (comdetail == null || comdetail.ProductId == product.Id)
                                       && wallet.Status == (int)RecordStatus.Active
                                       && wallet.Id == id
                                       && wallet.CustomerId == customerId
                                 select new { product, wallet, comdetail }).ToListAsync();

            var lstCustomerWalletData = wallets
                .Where(x => x.product.SupportedActions != null &&
                            x.product.SupportedActions.Any(a => a.Trim().ToUpper() == actiontype.ToUpper()))
                .Select(x => new AssetDetails
                {
                    Id = x.wallet.Id,
                    Name = x.wallet.Currency,
                    Code = x.wallet.Currency,
                    Type = x.wallet.CurrencyType,
                    Network = x.wallet.Network,
                    Image = x.wallet.Logo,
                    Amount = SetFiat(x.wallet.Amount ?? 0),
                    MinLimit = x.comdetail?.MinLimit,
                    MaxLimit = x.comdetail?.MaxLimit,
                    Address = x.wallet.AccNoOrCryptoAddress,
                    Remarks = x.product.Remarks
                }).FirstOrDefault();

            return lstCustomerWalletData;
        }


        public async Task<VaultSummary> Wallets(Guid customerId, string action)
        {
            _logger.Verbose(WalletLoggers.VaultsCryptoExecuting);

            var wallets = await _walletContext.customerWalletMasters.Where(x => x.CustomerId == customerId && x.Type == "crypto")
               .Select(x => new
               {
                   x.Id,
                   x.CurrencyCode,
                   x.Currency,
                   x.Logo,
                   Available = x.Available ?? 0m
               }).ToListAsync();

            if (wallets.Count == 0)
            {
                return new VaultSummary();
            }

            var cryptoCodes = wallets.Select(x => x.CurrencyCode).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();

            var exchangeRates = await _exchangeRates.GeCryproRates(cryptoCodes);

            var assets = new List<Asset>(wallets.Count);
            decimal totalUsd = 0m;

            foreach (var w in wallets)
            {
                var amount = SetCrypto(w.Available);
                decimal amountInUsd = 0m;

                if (!string.IsNullOrEmpty(w.CurrencyCode) &&
                    exchangeRates.TryGetValue(w.CurrencyCode, out var rate))
                {
                    amountInUsd = rate * amount;
                    totalUsd += amountInUsd;
                }

                assets.Add(new Asset
                {
                    Id = w.Id,
                    Code = w.CurrencyCode,
                    Name = w.Currency,
                    Image = w.Logo,
                    Amount = amount,
                    AmountInBase = SetFiat(amountInUsd)
                });
            }

            var walletName = string.Join(", ", assets.Select(x => x.Code).Where(x => !string.IsNullOrEmpty(x)).Distinct());

            _logger.Verbose(WalletLoggers.VaultsCryptoExecutionCompleted);

            return new VaultSummary
            {
                TotalInBaseAmount = SetFiat(totalUsd),
                Wallets = new List<VaultDetails>
                {
                    new VaultDetails
                    {
                        Id = customerId,
                        Name = walletName,
                        TotalBalanceInUsd = SetFiat(totalUsd),
                        Assets = assets
                    }
                }
            };
        }


        public async Task<List<AssetDetails>> CryproDetails(string currency, Guid customerId, Guid? cardId = null, string? action = null)
        {
            _logger.Verbose(WalletLoggers.CryptoWalletsByAssetCodeExecuting);
            _logger.Debug(WalletLoggers.CryptoWalletsByAssetCodeExecuting);

            var lstCustomerWalletData = (await (from wallet in _walletContext.customerWalletEntities
                                                join product in _walletContext.productsEntities
                                                    on wallet.ProductId equals product.Id into productGroup
                                                from product in productGroup.DefaultIfEmpty()
                                                join customer in _walletContext.customerEntities
                                                    on wallet.CustomerId equals customer.Id
                                                join comdetail in _walletContext.commissionEntities
                                                    on customer.CommissionMasterId equals comdetail.CommissionsMasterId into commissionGroup
                                                from comdetail in commissionGroup.DefaultIfEmpty()
                                                where customer.Id == customerId
                                                    && comdetail.Action.ToLower() == action.ToLower()
                                                    && wallet.Status == (int)RecordStatus.Active
                                                    && wallet.Currency == currency
                                                    && wallet.CustomerId == customerId
                                                    && (product == null ||
                                                          (product.Code == currency &&
                                                           product.Status == RecordStatus.Active &&
                                                           product.Network == wallet.Network))
                                                select new
                                                {
                                                    product,
                                                    wallet,
                                                    comdetail
                                                }).ToListAsync()).Where(x => x.product == null ||
                                         (x.product.SupportedActions != null &&
                                          x.product.SupportedActions.Any(a => a.Equals(action, StringComparison.OrdinalIgnoreCase)))
                                    && (x.comdetail == null || x.comdetail.ProductId == x.product.Id)
                                    && (x.comdetail?.Action?.Equals(action, StringComparison.OrdinalIgnoreCase) ?? true)).Select(x => new AssetDetails
                                    {
                                        Id = x.wallet.Id,
                                        Name = x.wallet.Network,
                                        Code = x.wallet.Network,
                                        CoinCode = x.wallet.Currency,
                                        Network = x.wallet.Network,
                                        Type = x.wallet.CurrencyType,
                                        Image = x.wallet.Logo,
                                        MinLimit = x.comdetail?.MinLimit,
                                        MaxLimit = x.comdetail?.MaxLimit,
                                        Address = x.wallet.AccNoOrCryptoAddress,
                                        Remarks = x.product?.Remarks
                                    })
                                  .GroupBy(a => new { a.Id, a.CoinCode, a.Network })
                                  .Select(g => g.First())
                                  .ToList();


            _logger.Verbose(WalletLoggers.CryptoWalletsByAssetCodeExecutioncompleted);
            return lstCustomerWalletData.OrderByDescending(a => a.Name).ToList();
        }

        //public async Task<string> SaveMerchant(Vault saveMerchant, string appName, Guid customerId)
        //{
        //    _logger.Verbose(WalletLoggers.SaveVaultsExecutionStartedInService, saveMerchant);
        //    _logger.Debug(WalletLoggers.SaveVaultsExecutionStartedInService, saveMerchant);

        //    await merchantValidations(customerId);

        //    return await CreateVault(saveMerchant, appName, customerId);
        //}

        public async Task<CryptoWithdrawSummary> cryptoConfirm(Crypto crypto, Guid customerId)
        {
            _logger.Verbose(WalletConstant.WithdrawConfirmTraceExecutionStarted);
            string address = "";
            decimal? afterDiscountCommission = 0.0M;
            decimal amountInBase = 1.08M;

            CryptoWithdrawSummary cryptoWithdrawSummary = new CryptoWithdrawSummary();

            //var customerWallet = _walletContext.customerWalletEntities.Where(a => a.CustomerId == customerId && a.Id == crypto.CryptorWalletId).FirstOrDefault();
            //var customerWalletMaster = _walletContext.customerWalletMasters.Where(a => a.Id == customerWallet.WalletId).FirstOrDefault();   // join

            var walletData = (from cw in _walletContext.customerWalletEntities
                              join cwm in _walletContext.customerWalletMasters
                                  on cw.WalletId equals cwm.Id
                              where cw.CustomerId == customerId
                                    && cw.Id == crypto.CryptorWalletId
                              select new
                              {
                                  CustomerWallet = cw,
                                  CustomerWalletMaster = cwm
                              }).FirstOrDefault();

            var customerWallet = walletData?.CustomerWallet;
            var customerWalletMaster = walletData?.CustomerWalletMaster;


            if (customerWalletMaster == null)
            {
                throw new DomainException("There is no Wallet Record Found");
            }

            if (crypto.Amount > customerWalletMaster.Available)
            {
                string message = $"Insufficient balance in {customerWalletMaster.Available} and on the {customerWallet.Network} network.";
                throw new DomainException(message);
            }

            var payee = await _walletContext.PayeeAccountEntities.Where(c => c.Id == crypto.PayeeId).FirstOrDefaultAsync();

            if (payee == null)
            {
                throw new DomainException("There is no Payee Record Found");
            }

            var customer = await _walletContext.customerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();

            var productsEntity = await _walletContext.productsEntities.Where(c => c.Network == customerWallet.Network && c.Code == customerWallet.Currency && c.Type.ToLower() == WalletConstant.Crypto).FirstOrDefaultAsync();


            Comissioncalculations(cryptoWithdrawSummary, customer, productsEntity, crypto);
            if (cryptoWithdrawSummary.Fee >= crypto.Amount)
            {
                throw new DomainException(WalletConstant.WeCanNotProcessThisRequestSinceCommissionIsMoreThanOrEqualToRequestedAmount);
            }

            var exchangeRatesDict = await _exchangeRates.GeCryproRates(new List<string> { customerWallet.Currency! });

            cryptoWithdrawSummary.Amount = crypto.Amount;
            cryptoWithdrawSummary.CryptorWalletId = customerWallet.Id;//
            cryptoWithdrawSummary.PayeeId = payee.Id;
            cryptoWithdrawSummary.Network = customerWallet.Network;
            cryptoWithdrawSummary.WalletCode = customerWallet.Currency;
            cryptoWithdrawSummary.ExchangeRate = SetFiat(exchangeRatesDict[customerWallet.Currency]);
            cryptoWithdrawSummary.WalletAddress = payee.AccNoorWalletAddress;
            var timer = CommonConnection.TimerConfigurations;
            cryptoWithdrawSummary.Timer = JsonDocument.Parse(timer).RootElement.GetProperty("withdarwcrypto").GetString();
            _ = Task.Run(() => _auditlogInfo.AuditlogEvent(customerWallet.Id, WalletConstant.Withdrawcrypto, crypto.Metadata ?? string.Empty, _logger, _configuration));
            _logger.Information(WalletConstant.WithdrawConfirmTraceExecutionDone);
            return cryptoWithdrawSummary;
        }

        public async Task<string> CryptoWithdraw(Crypto cryptoViewModel, string type, Guid customerId, string? ipAddress)
        {
            string obj = JsonConvert.SerializeObject(cryptoViewModel);
            _logger.Information(WalletConstant.CryptoWithdraw_Method_Execution_Started_In_Service, obj, type);
            CustomerEntity? customer = await _walletContext.customerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer == null)
            {
                throw new DomainException("There is no customer Record Found");
            }
            var providerConfig = TransactionConfiguration();
            var KYTProvider = providerConfig.GetValueOrDefault("TravelRule");
            //CustomerWalletEntity? customerWallet = await _walletContext.customerWalletEntities.Where(a => a.CustomerId == customerId && a.Id == cryptoViewModel.CryptorWalletId).FirstOrDefaultAsync(); //join
            //CustomerWalletMasterEntity? customerWalletMaster = await _walletContext.customerWalletMasters.Where(a => a.Id == customerWallet.WalletId).FirstOrDefaultAsync(); //validation
            var walletData = (from cw in _walletContext.customerWalletEntities
                              join cwm in _walletContext.customerWalletMasters
                                  on cw.WalletId equals cwm.Id
                              where cw.CustomerId == customerId
                              && cw.Id == cryptoViewModel.CryptorWalletId
                              select new
                              {
                                  CustomerWallet = cw,
                                  CustomerWalletMaster = cwm
                              }).FirstOrDefault();

            var customerWallet = walletData?.CustomerWallet;
            var customerWalletMaster = walletData?.CustomerWalletMaster;

            PayeeAccountEntity? payeeAccountEntity = await _walletContext.PayeeAccountEntities.Where(a => a.Id == cryptoViewModel.PayeeId).FirstOrDefaultAsync();


            WithdrawCryptoValidations(cryptoViewModel, customerWallet, customer, payeeAccountEntity, customerWalletMaster); //customer validation

            var configs = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(CommonConnection.NotificationsEnabled);
            bool isSignalrEnabled = Convert.ToBoolean(configs[0]["IsSignalrEnabled"] ?? false);


            decimal? beforeCustomerWalletBalance = customerWalletMaster.Available;


            ProductsEntity? productsEntity = await _walletContext.productsEntities.Where(a => a.Code == customerWallet.Currency && a.Network == customerWallet.Network &&
             a.Id == customerWallet.ProductId).FirstOrDefaultAsync();
            List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
            var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "WithdrawVault" && a.Coin.ToUpper() == productsEntity.Code.ToUpper() && a.NetWork == productsEntity.Network);


            var transactionEntity = await InsertWithdrawaTransactionMethod(payeeAccountEntity, cryptoViewModel, customerWallet, productsEntity, beforeCustomerWalletBalance, customer, collectionVault, KYTProvider, ipAddress, customerWalletMaster);

            WithdrawaCryptoAmountUpdate(cryptoViewModel, customerWalletMaster, customerWallet);
            var sweepConfig = JsonConvert.DeserializeObject<AutoSweep>(CommonConnection.AutoSweep);

            WithdrawalGas withdrawalGas = new WithdrawalGas();

            withdrawalGas.ValutId = collectionVault.VaultId;
            withdrawalGas.WalletAddress = collectionVault.Address;
            withdrawalGas.NetWork = collectionVault.NetWork;
            withdrawalGas.TransactionId = transactionEntity.Id;




            var activities = new List<ActivityEntitiy>
{
    new ActivityEntitiy
    {
        Id = Guid.NewGuid(),
        TypeId = transactionEntity.Id,
        Feature = "WithdrawCrypto",
        Payload = null,
        Action = "Transaction insert",
        RetryCount = 0,
        Status = "Completed",
        CreatedAt = DateTime.UtcNow,
        Recorder = 1,
        RouteMethod = "",
        CustomerId = customer.Id
    }
};

            if (KYTProvider != null && (KYTProvider.ToLower() == "sumsub" || KYTProvider.ToLower() == "aml"))
            {
                activities.Add(new ActivityEntitiy
                {
                    Id = Guid.NewGuid(),
                    TypeId = transactionEntity.Id,
                    Feature = "WithdrawCrypto",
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

            activities.AddRange(new[]
            {
    new ActivityEntitiy
    {
        Id = Guid.NewGuid(),
        TypeId = transactionEntity.Id,
        Feature = "WithdrawCrypto",
        Payload = JsonConvert.SerializeObject(withdrawalGas),
        Action = "Fill gas",
        RetryCount = 0,
        Status = "Pending",
        CreatedAt = DateTime.UtcNow,
        Recorder = 3,
        RouteMethod = "activity/fillgas",
        CustomerId = customer.Id
    },
    new ActivityEntitiy
    {
        Id = Guid.NewGuid(),
        TypeId = transactionEntity.Id,
        Feature = "WithdrawCrypto",
        Payload = JsonConvert.SerializeObject(transactionEntity.Id),
        Action = "Transfer",
        RetryCount = 0,
        Status = "Pending",
        CreatedAt = DateTime.UtcNow,
        Recorder = 4,
        RouteMethod = "activity/withdrawcrypto/transfer",
        CustomerId = customer.Id
    }
});

            _walletContext.ActivityEntities.AddRange(activities);

            await _walletContext.SaveChangesAsync();
            Nofitications.SendNofitications(transactionEntity.CustomerId.Value, transactionEntity.TXActionType, "Your " + transactionEntity.TxType.ToLower() + " of " + cryptoViewModel.Amount?.ToString("N8", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.') + " " + transactionEntity.TxWallet + " " + WalletConstant.ispending, WalletConstant.Exchange, CommonConstants.Customer);

            _ = Task.Run(() => _auditlogInfo.AuditlogEvent(transactionEntity.Id, WalletConstant.withdrawcrypto, cryptoViewModel.Metadata ?? string.Empty, _logger, _configuration));
            await _auditLogInsertion.InsertAuditLog(customer.Id, WalletConstant.Vaults, WalletConstant.Withdraw, "", "", cryptoViewModel.Metadata, JsonConvert.SerializeObject(cryptoViewModel), "Withdraw Crypto", transactionEntity.Id, _logger, _configuration);

            EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "Transaction", "WithDrawCrypto", transactionEntity.State, _configuration, _logger);



            if ((CommonConnection.ApplicationName != "Web3" && KYTProvider == null) || payeeAccountEntity.IsOnTheGo == true)
            {
                await withdrawfillgas(withdrawalGas);
            }
            await SignalrEnabled(type, isSignalrEnabled, transactionEntity);
            await _auditLogInsertion.InsertAuditLog(customer.Id, WalletConstant.Vaults, WalletConstant.Withdraw, "", "", cryptoViewModel.Metadata, JsonConvert.SerializeObject(cryptoViewModel), "Withdraw crypto", transactionEntity.Id, _logger, _configuration);

            _logger.Information(WalletConstant.CryptoWithdraw_Method_Execution_Completed);

            #region OLDCode
            //if (CommonConnection.IsAMLEnabled)
            //{
            //    AmlServiceBusModelDto aMLServiceBusModelDto = new();
            //    try
            //    {
            //        aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
            //        aMLServiceBusModelDto.Asset = transactionEntity.Network;
            //        aMLServiceBusModelDto.Address = transactionEntity.AccNoOrCryptoAddress;
            //        aMLServiceBusModelDto.Direction = "withdraw";

            //        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("aMLRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("aMLRiskScoreExchangaPay:ServiceBusTopic").Value);
            //        await senders.SendMessage(aMLServiceBusModelDto);
            //    }
            //    catch
            //    {
            //        _logger.Error("AML Service Bus Model Withdraw Object", aMLServiceBusModelDto);
            //    }
            //}
            //if (CommonConnection.IsKYTEnabled  )
            //{
            //    AmlServiceBusModelDto aMLServiceBusModelDto = new();
            //    try
            //    {
            //        aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
            //        aMLServiceBusModelDto.Asset = transactionEntity.Network;
            //        aMLServiceBusModelDto.Address = transactionEntity.AccNoOrCryptoAddress;
            //        aMLServiceBusModelDto.Direction = "withdraw";
            //        aMLServiceBusModelDto.CustomerId = transactionEntity.CustomerId;

            //        SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("aMLRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("aMLRiskScoreExchangaPay:ServiceBusTopic").Value);
            //        await senders.SendMessage(aMLServiceBusModelDto);
            //    }
            //    catch
            //    {
            //        _logger.Error(" Sumsub Model Object:", aMLServiceBusModelDto);
            //    }
            //}

            #endregion OLDCode

            if (KYTProvider != null && (KYTProvider.ToLower() == "sumsub" || KYTProvider.ToLower() == "aml"))
            {
                AmlServiceBusModelDto aMLServiceBusModelDto = new();
                try
                {
                    aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
                    aMLServiceBusModelDto.Asset = transactionEntity.Network;
                    aMLServiceBusModelDto.Address = transactionEntity.AccNoOrCryptoAddress;
                    aMLServiceBusModelDto.Direction = "withdraw";
                    aMLServiceBusModelDto.CustomerId = transactionEntity.CustomerId;
                    aMLServiceBusModelDto.Provider = KYTProvider;

                    SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusTopic").Value);
                    await senders.SendMessage(aMLServiceBusModelDto);
                }
                catch
                {
                    _logger.Error("AML Service Bus Model Withdraw Object", aMLServiceBusModelDto);
                }
            }

            return "Success";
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
        public async Task<FiatAssets> GetDepositFiatVaults(Guid customerId, string actiontype)
        {
            _logger.Verbose(WalletLoggers.DepositFiatVaultsExecuting);
            _logger.Debug(WalletLoggers.DepositFiatVaultsExecuting);

            FiatAssets fiatAssets = new FiatAssets();

            string? isPooledFiatEnabled = await _walletContext.customerEntities.Where(x => x.Id == customerId).Select(v => v.PooledAccount).FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(isPooledFiatEnabled) && isPooledFiatEnabled.Equals("enabled", StringComparison.OrdinalIgnoreCase))
                fiatAssets = await GetDepositFiat(customerId, actiontype);

            _logger.Verbose(WalletLoggers.DepositFiatVaultsExectionCompleted);

            return fiatAssets;
        }

        public async Task<List<Bank>> DepositCurrencyBanks(Guid customerId, string currency, string actiontype)
        {
            _logger.Verbose(WalletLoggers.Get_Banks_Execution_Started_In_service);
            _logger.Debug(WalletLoggers.Get_Banks_Execution_Started_In_service);

            var customerData = await _walletContext.customerEntities
                .FirstOrDefaultAsync(c => c.Id == customerId);

            var currencyLower = currency?.ToLower() ?? string.Empty;
            var normalizedAction = actiontype.ToUpper()?.Trim() ?? string.Empty;

            var initialQuery = from product in _walletContext.productsEntities
                               join pair in _walletContext.productPairsEntities on product.Id equals pair.ProductId into pairJoin
                               from productPair in pairJoin.DefaultIfEmpty()
                               join account in _walletContext.exchangeFiatAccountsEntities on productPair.Id equals account.ProductPairId
                               where product.Code.ToLower() == currencyLower
                                     && product.SupportedActions != null
                                     && productPair != null
                                     && account.Status == RecordStatus.Active
                               orderby account.Name
                               select new { product, account };

            // Switch to client-side for the part EF cannot translate
            var filteredData = (await initialQuery.ToListAsync())
                .Where(x => x.product.SupportedActions.Any(a => a.Trim() == normalizedAction))
                .Select(x => new Bank
                {
                    Id = x.account.Id,
                    Name = x.account.Name,
                    Address = x.account.BankAddress,
                    AccountOrIbanNumber = !string.IsNullOrEmpty(x.account.AccountOrIbanNumber)
                        ? AesEncryptDecrypt.EncryptString(x.account.AccountOrIbanNumber)
                        : null,
                    RoutingNumber = x.account.RoutingNumber,
                    SwiftOrBicCode = x.account.SwiftOrBicCode,
                    AccountName = x.account.AccountName,
                    BeneficiaryReferenceNumber = x.account.BeneficiaryReferenceNumber,
                    BeneficiaryName = x.account.BeneficiaryName,
                    Reference = customerData?.Reference != null
                        ? AesEncryptDecrypt.EncryptString(customerData.Reference)
                        : null,
                    PostalCode = string.IsNullOrWhiteSpace(x.account.PostalCode) ? null : x.account.PostalCode
                }).ToList();

            _logger.Verbose(WalletLoggers.ExchangeFiatWalletsExecutionCompleted);
            return filteredData;
        }


        public async Task<FiatWithdrawSummary> FiatSummary(Fiat fiatsummaryVm, Guid customerId)
        {
            _logger.Verbose(WalletLoggers.WithdrawFiatSummaryExecutionStartedInService);
            _logger.Debug(WalletLoggers.WithdrawFiatSummaryExecutionStartedInService);
            FiatWithdrawSummary fiatWithdrawSummary = new FiatWithdrawSummary();
            DecryptFiatSummary(fiatWithdrawSummary);

            decimal? afterDiscountCommission = 0.0M;
            var walletData = await _walletContext.customerWalletEntities.Where(x => x.Id == fiatsummaryVm.FiatWalletId && x.CustomerId == customerId).FirstOrDefaultAsync();
            var customer = await _walletContext.customerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (walletData != null && customer != null)
            {
                if (fiatsummaryVm.Amount > walletData.Amount)
                {
                    throw new DomainException(WalletConstant.Insufficientbalance);
                }

                ProductsEntity? productsEntity = await _walletContext.productsEntities.Where(x => x.Id == walletData.ProductId && x.Code == walletData.Currency).FirstOrDefaultAsync();

                var commissions = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType, customer.ReferralValue, customer.Id, productsEntity.Id, customer.ReferralPercentage, Convert.ToDecimal(fiatsummaryVm.Amount), customer.AccountType, customer.AffiliateReferralCode, customer.ReferralCode, WalletConstant.WITHDRAWFIAT, 0, null, null, false, 0.0m);
                afterDiscountCommission = SetCrypto(commissions.TotalComission ?? 0);

                if (afterDiscountCommission >= fiatsummaryVm.Amount)
                {
                    throw new DomainException(TransactionConstants.Wecannotprocessthisrequestsincethecommissionismorethanorequaltotherequestedamount);
                }

                PayeeAccountEntity? payeeAcc = await _walletContext.PayeeAccountEntities.Where(x => x.Id == fiatsummaryVm.PayeeId).FirstOrDefaultAsync();
                if (payeeAcc != null)
                {
                    FillPayeeDetails(fiatWithdrawSummary, payeeAcc, commissions);
                }

                fiatWithdrawSummary.FiatWalletId = walletData.Id;
                var timer = CommonConnection.TimerConfigurations;
                fiatWithdrawSummary.Timer = JsonDocument.Parse(timer).RootElement.GetProperty("withdarwfiat").GetString();
            }
            _ = Task.Run(() => _auditlogInfo.AuditlogEvent(customer.Id, WalletConstant.WithdrawFiat, fiatsummaryVm.Metadata ?? string.Empty, _logger, _configuration));
            _logger.Verbose(WalletLoggers.WithdrawFiatSummaryExecutionCompleted);
            return fiatWithdrawSummary;
        }

        private static void DecryptFiatSummary(FiatWithdrawSummary fiatWithdrawSummary)
        {
            if (!string.IsNullOrWhiteSpace(fiatWithdrawSummary.AccountNumber))
            {
                fiatWithdrawSummary.AccountNumber = AesEncryptDecrypt.DecryptString(fiatWithdrawSummary.AccountNumber);
            }
        }
        public async Task<IQueryable<WalletTransaction>> GetTransactions(Guid customerId, string action, string type, string currency)
        {
            _logger.Verbose(WalletLoggers.DepositCryptoTransactionsExectionStarted);
            _logger.Debug(WalletLoggers.DepositCryptoTransactionsExectionStarted);
            string currencylower = currency?.Trim().ToLower();
            var data = _walletContext.transactionEntities.Where(t => t.CustomerId == customerId && t.Status == RecordStatus.Active && t.TxSource == "Wallets" && t.TxType.ToLower() == action && t.TxSubType.ToLower() == type && (currency != null ? t.TxWallet.ToLower() == currency.ToLower() : true)).OrderByDescending(t => t.TxDate).Take(5).Select(t => new WalletTransaction
            {
                Id = t.Id,
                Code = t.TxWallet,
                NetAmount = AmountTransactions(t.TxType ?? string.Empty, t.TxSubType ?? string.Empty, t.Amount ?? 0.0M),
                Amount = AmountTransactions(t.TxType ?? string.Empty, t.TxSubType ?? string.Empty, t.Volume ?? 0.0M),
                Fee = t.TotalComission,
                Date = t.TxDate,
                State = t.State,
                TxId = t.TxId,
                Type = t.TxType + " " + t.TxSubType,
                Network = t.Network,
                WalletAddress = t.AccNoOrCryptoAddress,
                IsWhiteListed = t.TxType + " " + t.TxSubType == "Deposit Fiat" ? true : !CommonConnection.IsDepositTravelRuleEnabled || t.PayReceiveABId != null
            }).AsQueryable();
            _logger.Debug(WalletLoggers.DepositCryptoTransactionsExectionCompleted);

            return data;
        }

        public async Task<string> WithdrawFiatData(Fiat model, Guid customerId, string? ipAddress)
        {
            const int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    _logger.Verbose(WalletLoggers.Withdraw_Fiat_Summary_Execution_Completed_In_service, model);
                    var providerConfig = TransactionConfiguration();
                    var KYTProvider = providerConfig.GetValueOrDefault("TravelRule");
                    await CustomerSecuirtyValidations(customerId);
                    CustomerWalletEntity customerWallet = await _walletContext.customerWalletEntities.Where(a => a.CustomerId == customerId && a.Id == model.FiatWalletId).FirstOrDefaultAsync();
                    WithdrwaFiatValidations(model, customerWallet);

                    var exwallets = await _walletContext.exchangeFiatAccountsEntities.Where(x => x.Currency == customerWallet.Currency&&x.Status==RecordStatus.Active).FirstOrDefaultAsync();

                    CustomerWalletMasterEntity customerWalletMaster = await _walletContext.customerWalletMasters.Where(a => a.Id == customerWallet.WalletId).FirstOrDefaultAsync();

                    ProductsEntity productsEntity = await _walletContext.productsEntities.Where(x => x.Code == customerWallet.Currency && x.Id == customerWallet.ProductId).FirstOrDefaultAsync();

                    TransactionEntity transactionEntity = new();

                    CustomerEntity customer = await _walletContext.customerEntities.Where(x => x.Id == customerWallet.CustomerId).FirstOrDefaultAsync();

                    var payeeDetails = await _walletContext.PayeeAccountEntities.Where(x => x.Id == model.PayeeId && x.CustomerId == customerId).FirstOrDefaultAsync();

                    if (payeeDetails != null)
                    {
                        transactionEntity = InsertWithdrawaFiatTransaction(model, customerWallet, productsEntity, transactionEntity, customer, payeeDetails, customerId, exwallets, KYTProvider, ipAddress, customerWalletMaster);
                    }
                    else
                    {
                        throw new DomainException("Invalid Payee");
                    }

                    WithdrawaFiatAmountUpdate(model, customerWalletMaster, customerWallet);


                    FillWithdrawActivity(model, customerId, transactionEntity);
                    await _walletContext.SaveChangesAsync();

                    await Nofitications.SendNofitications(transactionEntity.CustomerId.Value, WalletConstant.WithdrawFiat, "Your " + transactionEntity.TxType.ToLower() + " of " + SetFiat(model.Amount).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + " " + transactionEntity.TxWallet + " " + WalletConstant.ispending, WalletConstant.Exchange, CommonConstants.Customer);

                    _ = Task.Run(() => _auditlogInfo.AuditlogEvent(transactionEntity.Id, WalletConstant.WithdrawFiat, model.Metadata ?? string.Empty, _logger, _configuration));
                    await _auditLogInsertion.InsertAuditLog(customer.Id, WalletConstant.Vaults, WalletConstant.Withdraw, "", "", model.Metadata, JsonConvert.SerializeObject(model), "Withdraw Fiat", transactionEntity.Id, _logger, _configuration);

                    EmailNotifications.NotificationServiceBus(transactionEntity.Id, transactionEntity.CustomerId.Value, "Transaction", "WithdrawFiat", transactionEntity.State, _configuration, _logger);

                    if (KYTProvider != null && KYTProvider.ToLower() == "sumsub")
                    {
                        AmlServiceBusModelDto aMLServiceBusModelDto = new();
                        try
                        {
                            aMLServiceBusModelDto.TransactionId = transactionEntity.Id;
                            aMLServiceBusModelDto.Asset = transactionEntity.Network;
                            aMLServiceBusModelDto.Address = transactionEntity.AccNoOrCryptoAddress;
                            aMLServiceBusModelDto.Direction = "withdraw";
                            aMLServiceBusModelDto.CustomerId = transactionEntity.CustomerId;
                            aMLServiceBusModelDto.Provider = KYTProvider;

                            SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusPublisher").Value, _configuration.GetSection("AmlRiskScoreExchangaPay:ServiceBusTopic").Value);
                            await senders.SendMessage(aMLServiceBusModelDto);
                        }
                        catch
                        {
                            _logger.Error("AML Service Bus Model Withdraw Object", aMLServiceBusModelDto);
                        }
                    }
                    return "Success";
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.Error(ex, "Concurrency exception during withdraw fiat attempt {Attempt}", attempt + 1);
                    _walletContext.ChangeTracker.Clear();
                    if (attempt == maxRetries - 1)
                        throw new DomainException(WalletConstant.PleaseTryAfterSomeTime);
                    await Task.Delay(Random.Shared.Next(10, 50));
                }
            }
            throw new DomainException(WalletConstant.PleaseTryAfterSomeTime);


        }


        private void FillWithdrawActivity(Fiat model, Guid customerId, TransactionEntity transactionEntity)
        {
            var activity = new ActivityModel
            {
                CustomerId = customerId,
                TypeId = transactionEntity.Id,
                Action = "Withdraw",
                Payload = JsonConvert.SerializeObject(model),
                RetryCount = 0,
                Status = transactionEntity.State ?? string.Empty,
                Feature = "WithdrawFiat",
                RouteMethod = "activity/withdrawfiat/withdraw"
            };
            _activityLogs.InsertActivityLog(activity);
        }

        public async Task<IQueryable<AssetDetails>> CustomerWallets(Guid customerId)
        {
            var customerWalletQuery = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customerId && (x.Type != "Cards" && x.Type != "Banks")).ToListAsync();

            var cryptoCoins = customerWalletQuery
                .Where(x => !string.IsNullOrEmpty(x.Currency))
                .Select(x => x.Currency)
                .Distinct().ToList();

            var exchangeRatesDict = await _exchangeRates.GeCryproRates(cryptoCoins);

            var memberWalletsResult = customerWalletQuery.Select(w =>
                {
                    exchangeRatesDict.TryGetValue(w.Currency ?? "", out var rate);
                    return new AssetDetails
                    {
                        Id = w.Id,
                        Name = w.ProductName,
                        Network = w.Network,
                        Code = w.Currency,
                        Image = w.Logo,
                        Type = w.CurrencyType,
                        Amount = w.Amount,
                        Address = w.AccNoOrCryptoAddress,
                        AmountInBase = SetFiat((w.Amount ?? 0) * rate)
                    };
                }).OrderByDescending(c => c.Type).DistinctBy(a => a.Id).AsQueryable();

            return memberWalletsResult;
        }

        //public async Task<IQueryable<AssetDetails>> CustomerWallets(Guid customerId)
        //{
        //    var memberWalletsResult = (from customer in _walletContext.customerEntities
        //                               join custWallet in _walletContext.customerWalletEntities
        //                               on customer.Id equals custWallet.CustomerId
        //                               join product in _walletContext.productsEntities
        //                               on custWallet.Currency equals product.Code
        //                               where customer.Id == customerId
        //                               select new AssetDetails
        //                               {
        //                                   Id = custWallet.Id,
        //                                   Name = custWallet.ProductName,
        //                                   Network = custWallet.Network,
        //                                   Code = custWallet.Currency,
        //                                   Image = product.Logo,
        //                                   Type = custWallet.Type,
        //                                   Amount = custWallet.Amount,

        //                                   Address = custWallet.AccNoOrCryptoAddress,

        //                                   //Address = custWallet.CurrencyType.ToLower() == "crypto" ? custWallet.AccNoOrCryptoAddress != null ?
        //                                   //custWallet.AccNoOrCryptoAddress : null : custWallet.CurrencyType.ToLower() == "fiat" ?
        //                                   //custWallet.AccNoOrCryptoAddress.Length >= 8 ?
        //                                   //$"{custWallet.AccNoOrCryptoAddress.Substring(0, 4)} xxxx xxxx {custWallet.AccNoOrCryptoAddress.Substring(custWallet.AccNoOrCryptoAddress.Length - 4)}"
        //                                   //: custWallet.AccNoOrCryptoAddress : null,

        //                                   AmountInBase = SetFiat(GetCryptoInCurrency(custWallet.Currency, "USD", custWallet.Amount ?? 0.0M, _logger)),
        //                               }).OrderByDescending(c => c.Type).ToList().DistinctBy(a => a.Id);

        //    return memberWalletsResult.AsQueryable();
        //}

        public async Task<DepositFiatCommission> CalculateCommission(Guid customerId, Guid bankId, decimal grossAmount)
        {
            _logger.Verbose(WalletLoggers.AdminDepositFiatCommissionCalculationexecuting);
            _logger.Debug(WalletLoggers.AdminDepositFiatCommissionCalculationexecuting);

            DepositFiatCommission commission = new DepositFiatCommission();
            var customer = await _walletContext.customerEntities.FirstOrDefaultAsync(x => x.Id == customerId);
            if (customer != null)
            {
                var productData = await _walletContext.productsEntities.Where(a => a.Id == bankId).FirstOrDefaultAsync();

                if (productData != null)
                {
                    CommissionValues customerCommissionData = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType, customer.ReferralValue, customer.Id, productData.Id, customer.ReferralPercentage, grossAmount, customer.AccountType, customer.AffiliateReferralCode, customer.ReferralCode, WalletConstant.DEPOSITFIAT);

                    commission.CommissionValue = SetFiat(customerCommissionData.TotalComission ?? 0.0m);
                    commission.GrossAmount = SetFiat(customerCommissionData.RequestedAmount ?? 0.0m);
                    commission.NetAmount = SetFiat((customerCommissionData.RequestedAmount ?? 0.0m) - (customerCommissionData.TotalComission ?? 0.0m));
                    commission.Profit = SetFiat(customerCommissionData.TotalComission ?? 0.0m);

                    return commission;
                }
            }
            _logger.Verbose(WalletLoggers.AdminDepositFiatCommissionCalculationcompleted);
            return commission;
        }

        public async Task<TransactionsGraph> TransactionsLineGraph(Guid customerId, int? days)
        {
            _logger.Verbose(WalletLoggers.TransactionsLineGraphCalledInService);
            _logger.Debug(WalletLoggers.TransactionsLineGraphRetrievingInService);
            days = days == null ? 7 : days;
            var transactionsGraphModel = new TransactionsGraph
            {
                TransactionsModels = new List<TransactionType>()
            };

            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand("[dbo].[GetWeeklyTransactionSummary]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TxSource", "Wallets");
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    command.Parameters.AddWithValue("@Days", days);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var data = new List<(DateTime Date, string TxType, decimal Amount)>();

                        while (await reader.ReadAsync())
                        {
                            var date = reader.GetDateTime(reader.GetOrdinal("TransactionDate"));
                            var txType = reader.IsDBNull(reader.GetOrdinal("TxType"))
                                ? "Unknown"
                                : reader.GetString(reader.GetOrdinal("TxType"));
                            var amount = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD"));

                            data.Add((date, txType, amount));
                        }

                        var colorMap = new Dictionary<string, (string SeriesColor, string PointColor, bool ColorByPoint)>
                {
                    { "deposit", ("#71D875", "#28A745", false) },
                    { "payin", ("#FFA500", "#FF9800", false) },
                    { "payout", ("#007BFF", "#3399FF", false) },
                    { "withdraw", ("#E6BEFF", "#FF5733", false) }
                };

                        var grouped = data
                            .GroupBy(d => d.TxType)
                            .Select(g =>
                            {
                                var key = g.Key.ToLower();
                                var colors = colorMap.ContainsKey(key)
                                    ? colorMap[key]
                                    : (SeriesColor: "#CCCCCC", PointColor: "#999999", ColorByPoint: false);

                                return new TransactionType
                                {
                                    Name = g.Key,
                                    ColorByPoint = colors.ColorByPoint,
                                    Color = colors.SeriesColor,
                                    Data = g.Select(x => new WeeklyTransactions
                                    {
                                        Name = x.Date.ToString("dd MMM"),
                                        YAxis = (double)x.Amount,
                                        Color = colors.PointColor
                                    }).ToList()
                                };
                            }).ToList();

                        transactionsGraphModel.TransactionsModels = grouped;
                    }
                }
            }

            _logger.Information(WalletLoggers.TransactionsLineGraphMethodExecutionCompleted);
            return transactionsGraphModel;
        }
        #endregion Used Wallets

        #region Private Methods
        private async Task CustomerSecuirtyValidations(Guid CustomerId)
        {
            var customerSecurity = await _walletContext.customersSecurityEntities.Where(a => a.CustomerId == CustomerId).ToListAsync();
            if (customerSecurity.Count > 0 && (!customerSecurity.Any(a => a.IsEnable == true)))
            {
                throw new DomainException(WalletConstant.Withoutverificationsyoucantwithdraw);
            }
        }
        private static async Task<CustomerIdTypesEntity> HandHoldingCardPhoto(PhysicalApplyCardVM physicalApplyCardVM, CustomerIdTypesEntity customerIdTypesEntity)
        {
            var fileExtension = Path.GetExtension(physicalApplyCardVM.HandHoldingIdPhoto);
            if (fileExtension != CommonConstants.Jpg && fileExtension != CommonConstants.Pdf && fileExtension != CommonConstants.Png)
            {
                throw new DomainException(WalletConstant.Invalid_file_format_Only_JPG_PDF_and_PNG_formats_are_allowed);
            }
            if (physicalApplyCardVM.HandHoldingIdPhoto == null)
            {
                throw new DomainException("Hand Holding ID Photo is missing");
            }
            return customerIdTypesEntity;
        }

        private async Task SendPintoMail(CustomerWalletEntity cardData)
        {
            var productData = await _walletContext.productsEntities.Where(a => a.Id == cardData.ProductId).FirstOrDefaultAsync();
            if (productData != null && productData.IsEnvelopeVerfiy == true)
            {
                var customer = await _walletContext.customerEntities.Where(c => c.Id == cardData.CustomerId).FirstOrDefaultAsync();
                if (customer != null)
                {
                    var importDetails = await _walletContext.ImportDetails.Where(c => c.MemberNumber == cardData.EnvelopeNumber && c.ProgramId == Guid.Parse(productData.ProviderId)).FirstOrDefaultAsync();
                    if (importDetails != null && importDetails?.Pin != null)
                    {
                        string adminEmail = null;
                        var configurationData = EnvConfiguration.GetValueFromConfiguration(CommonConnection.DBConnection).FirstOrDefault();
                        if (configurationData?.ValueorJson != null)
                        {
                            Common.ViewModel.ConfigurationVm metafConfigurationData = JsonConvert.DeserializeObject<Common.ViewModel.ConfigurationVm>(configurationData.ValueorJson);
                            adminEmail = metafConfigurationData.SupportEmail;
                        }
                        var (emailtemplate, subjecttemplate) = EmailTemplate();
                        string CardNumber = cardData.AccNoOrCryptoAddress.Length == 16 ? cardData.AccNoOrCryptoAddress.Substring(12, 4) : cardData.AccNoOrCryptoAddress.Substring(15, 4);
                        string cardtemplate = null;
                        cardtemplate = emailtemplate.Replace("{{CardName}}", productData.Name).Replace("{{UserName}}", customer.FullName).Replace("{{CardName}}", productData.Name).Replace("{{CardNumber}}", CardNumber).Replace("{{Pin}}", importDetails.Pin).Replace("{{SupportEmail}}", adminEmail);
                        Email emailClass = new Email();
                        emailClass.IsHtml = true;
                        emailClass.ToAddress = customer.Email;
                        emailClass.Subject = subjecttemplate;
                        emailClass.Body = cardtemplate;
                        var isMailSend = emailClient.SendMailgun(emailClass, "", customer.Email, adminEmail);
                    }
                }
            }
        }

        private static (string, string) EmailTemplate()
        {
            string query = "select Subject,Templatecontent from common.Template where code='CardsetPin'";

            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
            SqlCommand sqlCommand = new(query, sqlConnection);
            sqlConnection.Open();
            sqlCommand.CommandType = CommandType.Text;
            SqlDataReader dr = sqlCommand.ExecuteReader();
            string template = null;
            string mailSubject = null;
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

        private async Task CardRejectNotification(CustomerWalletEntity customerWallet, string Title, string message, string appName)
        {
            MobileNotification notification = new MobileNotification
            {
                CustomerId = customerWallet.CustomerId,
                Message = message,
                Title = Title,
                AppName = appName
            };

            _logger.Information("Notification Service Bus Excuted Successfully", notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }

        private async Task ActivationNotification(CustomerWalletEntity customerWallet, string Title, string appName)
        {
            MobileNotification notification = new MobileNotification
            {
                CustomerId = customerWallet.CustomerId,
                Message = "Your " + customerWallet.ProductName + " has been successfully activated",
                Title = Title,
                AppName = appName
            };

            _logger.Information(WalletLoggers.NotificationServiceBusExcutedSuccessfully, notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }

        private KYCDto FillModel2CardCreationModel(KYCDto kycDto, AddressEntity address, UserProfileEntity userProfile, string cardTypeId, CustomerIdTypesEntity customerIdTypes, CustomerEntity customerEntity, string kycState)
        {
            CountryEntity countryDataEntity = new();
            TownEntity townEntity = new();
            if (address != null)
            {
                countryDataEntity = _walletContext.countryEntities.Where(a => a.Name.ToLower() == address.Country.ToLower()).FirstOrDefault();
                if (countryDataEntity != null)
                {
                    townEntity = _walletContext.townEntities.Where(a => a.Town == address.Town).FirstOrDefault();
                }
            }
            List<string> errors = new List<string>();
            List<string> lstKycdata = kycState.Split(',').ToList();
            foreach (var kycData in lstKycdata)
            {
                switch (kycData.ToLower())
                {
                    case "fullname":
                        kycDto = FillFullNameData(customerEntity, customerIdTypes, kycDto, errors, userProfile);
                        break;
                    case "fullnameonly":
                        kycDto = FillFullNameOnlyData(customerEntity, customerIdTypes, kycDto, errors);
                        break;
                    case "comms":
                        kycDto = FillCommsData(customerEntity, customerIdTypes, kycDto, errors);
                        break;
                    case "basic":
                        kycDto = FillCommsData(customerEntity, customerIdTypes, kycDto, errors);
                        break;
                    case "emergencycontact":
                        kycDto = FillEmergencyContactData(userProfile, kycDto, errors);
                        break;
                    case "address":
                        if (address != null)
                        {
                            kycDto = FillAddressData(address, kycDto, errors);
                        }
                        break;
                    case "fulladdress":
                        kycDto = FillFullAddressData(address, kycDto, countryDataEntity, townEntity, errors);
                        break;
                    case "handedpassport":
                        kycDto = FillHandHoldidPhotoData(customerIdTypes, kycDto, errors);
                        break;
                    case "face":
                        kycDto = FillFaceData(customerIdTypes, kycDto, errors);
                        break;
                    case "sign":
                        kycDto = FillSignData(customerIdTypes, kycDto, errors);
                        break;
                    case "biomatric":
                        kycDto = FillBiomatricData(customerIdTypes, kycDto, errors);
                        break;
                    case "passportonly":
                        kycDto = FillPassportOnlyData(customerIdTypes, kycDto, errors);
                        break;
                    case "passport":
                        kycDto = FillPassportData(customerIdTypes, kycDto, errors);
                        break;
                    default:
                        _auditLogInsertion.InsertAuditLog(customerEntity.Id, "Customer Card Creation", "Kyc Details", "", "", "", JsonConvert.SerializeObject(errors), "Customer Kyc Details Missing", Guid.Empty);
                        throw new DomainException(WalletConstant.PleaseTryAfterSomeTime);
                }
            }
            if (errors.Count > 0)
            {
                string errorMessage = string.Join(",  ", errors);
                _auditLogInsertion.InsertAuditLog(customerEntity.Id, "Card Creation", "Kyc Details", "", "", "", JsonConvert.SerializeObject(errors), "Customer Kyc Not Completed", Guid.Empty);

                throw new KycDomainException(errorMessage);
            }
            return kycDto;
        }

        private TransactionEntity TransactionInsertion(PayeeAccountEntity payeeAccountEntity, Crypto transactionViewModel, CustomerWalletEntity customerWallet,
            ProductsEntity productsEntity, CustomerEntity customer, string txId, Guid withdrawTransactionId, decimal? rateInBase, decimal price, string TxSubType, string TxType, CommissionValues customerCommissionData, string adminstate, string fireBlockWithdrawalData, TransactionEntity transactionEntity, string KYTProvider, string? ipAddress, CustomerWalletMasterEntity customerWalletMaster)
        {

            transactionEntity.Id = withdrawTransactionId;
            transactionEntity.TxId = txId;
            transactionEntity.CustomerId = customer.Id;
            transactionEntity.CustomerWalletId = customerWallet.Id;//
            transactionEntity.PayReceiveABId = payeeAccountEntity.Id;
            transactionEntity.AccNoOrCryptoAddress = payeeAccountEntity.AccNoorWalletAddress;
            transactionEntity.RateinBase = rateInBase;
            transactionEntity.Price = price;
            transactionEntity.TxSource = "Wallets";
            transactionEntity.Network = customerWallet.Network;
            transactionEntity.SourceWallet = "Crypto Wallet";
            transactionEntity.TxSubType = TxSubType;
            transactionEntity.TxType = TxType;
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.Comission = customerCommissionData.CommissionValue;
            transactionEntity.Profit = customerCommissionData.Profit;
            transactionEntity.CompanyProfit = customerCommissionData.CompanyProfit;
            transactionEntity.CommissionJson = customerCommissionData.CommissionJson;
            transactionEntity.FlatFee = customerCommissionData.FlatFee;
            transactionEntity.TotalComission = customerCommissionData.TotalComission;
            transactionEntity.AffilateFee = customerCommissionData.AffilateFee;
            transactionEntity.AffilateFeePercentage = customerCommissionData.AffilateFeePercentage;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.TxRef = fireBlockWithdrawalData;
            transactionEntity.Volume = transactionViewModel.Amount;
            transactionEntity.Amount = (transactionViewModel.Amount - (customerCommissionData.TotalComission ?? 0.0m));
            transactionEntity.TxRef = fireBlockWithdrawalData;
            transactionEntity.Action = "Withdraw";
            transactionEntity.SourceWallet = "Crypto Wallet";
            transactionEntity.TxActionFrom = CommonConnection.Provider;
            transactionEntity.AdminState = adminstate;
            transactionEntity.Status = RecordStatus.Active;
            transactionEntity.AffilateCustomerId = customer.ReferralCustomerId;
            transactionEntity.State = "Pending";
            transactionEntity.ProductId = productsEntity.Id;
            transactionEntity.ProductType = productsEntity.Type;
            transactionEntity.Before = customerWalletMaster.Available ?? 0.0m;
            transactionEntity.After = transactionEntity.Before - transactionViewModel.Amount;
            transactionEntity.TXActionType = "Withdraw Crypto";
            transactionEntity.CompanyProfitInBase = customerCommissionData.CompanyProfitInBase;
            transactionEntity.NetProfitInBase = customerCommissionData.NetProfitInBase;
            transactionEntity.NetProfit = customerCommissionData.NetProfit;
            transactionEntity.OurCost = customerCommissionData.OurCost;
            transactionEntity.ReferenceLevels = customerCommissionData.RefLevels;
            transactionEntity.TotalReferelAmount = customerCommissionData.TotalreferelAmount;
            transactionEntity.CustomerWalletMasterId = customerWalletMaster.Id;
            transactionEntity.ReferenceType = customerCommissionData.RefType;
            if (KYTProvider?.ToLower() == "sumsub" || KYTProvider?.ToLower() == "aml")
            {
                transactionEntity.AdminState = adminstate;
                transactionEntity.State = "Pending";
                transactionEntity.AMLStatus = "Pending";
            }
            transactionEntity.IpAddress = ipAddress;
            _walletContext.transactionEntities.Add(transactionEntity);

            return transactionEntity;
        }

        //private async Task<FiatAssets> GetDepositFiat(Guid customerId)
        //{
        //    var customerWallet = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customerId).ToListAsync();

        //    var cryptoCoins = customerWallet.Select(p => p.Currency).ToList();

        //    var exchangeRatesDict = await _exchangeRates.GeCryproRates(cryptoCoins);

        //    var fiatWallets = (from cw in _walletContext.customerWalletEntities
        //                       join product in _walletContext.productsEntities
        //                       on cw.ProductId equals product.Id
        //                       where cw.CustomerId == customerId
        //                             && cw.CurrencyType != null && cw.CurrencyType.ToLower() == "fiat"
        //                       select new { cw, product })
        //                   .AsEnumerable()
        //                   .Where(x => x.product.SupportedActions != null
        //                            && x.product.SupportedActions.Any(a => a.Trim() == "DEPOSITFIAT" || a.Trim() == "PAYINFIAT")
        //                            && x.product.CurrencyType != null && x.product.CurrencyType.ToLower() == "fiat")
        //                   .Select(x => new Asset
        //                   {
        //                       Id = x.cw.Id,
        //                       Code = x.cw.Currency,
        //                       Image = x.cw.Logo,
        //                       Amount = x.cw.Amount ?? 0.0m,
        //                   })
        //                   .OrderByDescending(a => a.Amount)
        //                   .ThenBy(a => a.Code)
        //                   .ToList();
        //    decimal totalBalanceInUSD = 0.0m;

        //    foreach (var wallet in fiatWallets)
        //    {

        //        var code = wallet.Code ?? string.Empty;
        //        var conversionRate = wallet.Code == CommonConnection.BaseCurrency ? 1 : exchangeRatesDict[wallet.Code];
        //        var amount = SetFiat(wallet.Amount ?? 0.0m);
        //        totalBalanceInUSD += amount * conversionRate;
        //    }

        //    return new FiatAssets
        //    {
        //        TotalBalanceInUSD = Math.Round(totalBalanceInUSD, 2),
        //        Assets = fiatWallets
        //    };
        //}


        private async Task<FiatAssets> GetDepositFiat(Guid customerId, string actiontype)
        {

            var customerWallet = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customerId).ToListAsync();
            var cryptoCoins = customerWallet.Select(p => p.Currency).ToList();
            var exchangeRatesDict = await _exchangeRates.GeCryproRates(cryptoCoins);

            var customer = await _walletContext.customerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();


            var fiatWallets = await (from product in _walletContext.productsEntities
                                     join cw in _walletContext.customerWalletEntities.Where(c => c.CustomerId == customerId
                                     && c.CurrencyType != null && c.CurrencyType.ToLower() == "fiat")
                                     on product.Id equals cw.ProductId
                                     into cwJoin
                                     from cw in cwJoin.DefaultIfEmpty()
                                     where product.Status == RecordStatus.Active
                                     && (product.CurrencyType != null && product.CurrencyType.ToLower() == "fiat")
                                     select new { cw, product }).ToListAsync();

            List<Guid> productIds = fiatWallets.Select(fw => fw.product.Id).ToList();
            var commissionEntities = await _walletContext.commissionEntities.Where(c => productIds.Contains(c.ProductId)).ToListAsync();


            var filteredWallets = fiatWallets.Where(x => (x.product.SupportedActions?.Any(a => a.Trim() == actiontype) ?? false) || (x.product.SharedFeatures?.Any(a => a.Trim() == actiontype) ?? false)).Select(x =>
            {
                var commission = commissionEntities.FirstOrDefault(c => c.ProductId == x.product.Id && c.Status == 1);
                return new Asset
                {
                    Id = x.cw?.Id ?? x.product.Id,
                    Code = x.cw?.Currency ?? x.product.Code,
                    Name = x.product.Name,
                    Image = x.cw?.Logo ?? x.product.Logo,
                    Amount = x.cw?.Amount ?? 0.0m,
                    ActionType = string.Join(",", (x.product.SupportedActions ?? new List<string>()).ToArray()),
                    AccountStatus = x.cw?.BankStatus ?? null,
                    MinLimit = commission?.MinLimit,
                    MaxLimit = commission?.MaxLimit,
                    // AccountCreationFee = (commission?.IssuingFee ?? 0),
                    AccountCreationFee = commissionEntities.Where(x => x.CommissionsMasterId == customer.CommissionMasterId && x.Action.ToUpper() == "BANKACCOUNTCREATION").Select(x => x.IssuingFee).FirstOrDefault() ?? 0,
                    KycState = x.cw?.KycState,
                    Note = x.product.Note,
                    ProductId = x.product.Id,
                    Remarks = FillBankNote(x.product.Remarks, actiontype == "DEPOSITFIAT" ? "Deposit" : "Withdraw")

                };
            }).OrderByDescending(a => a.Amount).ThenBy(a => a.Code).ToList();

            decimal totalBalanceInUSD = 0.0m;

            foreach (var wallet in filteredWallets)
            {

                var code = wallet.Code ?? string.Empty;
                var conversionRate = wallet.Code == CommonConnection.BaseCurrency ? 1 : exchangeRatesDict.TryGetValue(wallet.Code, out var rate) ? rate : 0;
                var amount = SetFiat(wallet.Amount ?? 0.0m);
                totalBalanceInUSD += amount * conversionRate;
            }

            return new FiatAssets
            {
                TotalBalanceInUSD = Math.Round(totalBalanceInUSD, 2),
                Assets = filteredWallets
            };
        }


        private static string FillBankNote(string? remarks, string type)
        {
            if (string.IsNullOrEmpty(remarks))
                return null;

            using var document = System.Text.Json.JsonDocument.Parse(remarks);
            var root = document.RootElement;

            foreach (var item in root.EnumerateArray())
            {
                if (item.TryGetProperty("Type", out var typeProp) &&
                    string.Equals(typeProp.GetString(), type, StringComparison.OrdinalIgnoreCase))
                {
                    if (item.TryGetProperty("Note", out var noteProp))
                        return noteProp.GetString();
                }
            }

            return null;
        }

        private async Task SignalrEnabled(string type, bool isSignalrEnabled, TransactionEntity transactionEntity)
        {
            if (isSignalrEnabled)
            {
                if (type == WalletConstant.Exchange)
                {

                    AuditlogModel? auditlogModel = null;

                    auditlogModel = FillAuditlogModel(transactionEntity.CustomerId, transactionEntity.Id, CommonConstants.Exchange, CommonConstants.WithdrawCrypto, "Common.AuditLogs", "Withdraw Crypto successfully", true, null);
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("auditlogs:ServiceBusPublisher").Value, _configuration.GetSection("auditlogs:ServiceBusTopic").Value);
                    await sender.SendMessage(auditlogModel);
                }
            }
        }

        private async Task withdrawfillgas(WithdrawalGas withdrawalGas)
        {

            SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
            await senders.SendMessage(withdrawalGas);
        }

        private void WithdrawaCryptoAmountUpdate(Crypto transactionViewModel, CustomerWalletMasterEntity customerWalletMaster, CustomerWalletEntity customerWallet)
        {
            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available -= transactionViewModel.Amount;
                _walletContext.customerWalletMasters.Update(customerWalletMaster);
            }
            //if (customerWallet != null)
            //{
            //    customerWallet.Amount -= transactionViewModel.Amount;
            //    _walletContext.customerWalletEntities.Update(customerWallet);
            //}
        }

        private async Task<TransactionEntity> InsertWithdrawaTransactionMethod(PayeeAccountEntity payeeAccountEntity, Crypto transactionViewModel, CustomerWalletEntity customerWallet, ProductsEntity productsEntity, decimal? beforeCustomerWalletBalance, CustomerEntity customer, AdminSweepAddress collectionVault, string KYTProvider, string? ipAddress, CustomerWalletMasterEntity customerWalletMaster)
        {
            string txId = GenerateTransactionCode("W");
            Guid withdrawTransactionId = Guid.NewGuid();
            decimal? rateInBase = _providerService.CryptoToFiatConverter(customerWallet.Currency ?? string.Empty, CommonConnection.BaseCurrency, 1);
            decimal price = 1;
            string? TxSubType = productsEntity.CurrencyType;
            string TxType = TransactionConstants.Withdraw;

            decimal? ourCommission = 0M;
            CommissionValues customerCommissionData = new();

            customerCommissionData = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType ?? string.Empty, customer.ReferralValue ?? string.Empty, customer.Id, productsEntity.Id, customer.ReferralPercentage, Convert.ToDecimal(transactionViewModel.Amount), customer.AccountType ?? string.Empty, customer.AffiliateReferralCode ?? string.Empty, customer.ReferralCode ?? string.Empty, WalletConstant.WITHDRAWCRYPTO, 0, null, null, false, rateInBase);
            ourCommission = customerCommissionData.TotalComission ?? 0.0m;


            ApprovalClass? approvaladminconguration = JsonConvert.DeserializeObject<ApprovalClass>(CommonConnection.AdminApprovals);
            string status = approvaladminconguration?.IsCryptoWithdrawAdminApprovalRequired == true ? TransactionConstants.Submitted : TransactionConstants.Approved;
            string? adminstate = null;
            string? fireBlockWithdrawalData = null;
            TransactionEntity transactionEntity = new();
            //fireBlockWithdrawalData = TransactionApproved(transactionViewModel, productsEntity, collectionVault, withdrawTransactionId, ourCommission, status, customerId, payeeAccountEntity, customerWallet);

            if (approvaladminconguration?.IsCryptoWithdrawAdminApprovalRequired == null || approvaladminconguration?.IsCryptoWithdrawAdminApprovalRequired == false)
            {
                transactionEntity.State = payeeAccountEntity.IsOnTheGo == true ? "Submitted" : "Pending";
                adminstate = "Approved";
                //transactionEntity.Remarks = $"Waiting for Approval";
                await _auditLogInsertion.InsertAuditLog(customer.Id, "Exchange", "Withdraw", "", "", "", JsonConvert.SerializeObject(transactionViewModel), "Withdraw Completed " + fireBlockWithdrawalData, Guid.Empty, _logger, _configuration);
            }
            else
            {
                transactionEntity.State = payeeAccountEntity.IsOnTheGo == true ? "Submitted" : "Pending";
                adminstate = "Pending";
            }

            transactionEntity = TransactionInsertion(payeeAccountEntity, transactionViewModel, customerWallet, productsEntity, customer,
                txId, withdrawTransactionId, rateInBase, price, TxSubType, TxType, customerCommissionData, adminstate, fireBlockWithdrawalData,
                transactionEntity, KYTProvider, ipAddress, customerWalletMaster);

            return transactionEntity;
        }

        private string TransactionApproved(Crypto transactionViewModel, ProductsEntity productsEntity, AdminSweepAddress collectionVault, Guid withdrawTransactionId, decimal? ourCommission, string status, Guid customerId, PayeeAccountEntity payeeAccountEntity, CustomerWalletEntity customerWallet)
        {
            //string fireBlockWithdrawalData = string.Empty;
            ResponseModel responseModel = new();
            if (status.ToLower() == TransactionConstants.approved.ToLower())
            {
                var fireblocksamount = transactionViewModel.Amount - ourCommission;


                if (collectionVault != null)
                {
                    responseModel = _custodianService.Transfer(collectionVault.VaultId, customerWallet.CoinNetworkId, payeeAccountEntity.AccNoorWalletAddress, Convert.ToString(fireblocksamount), withdrawTransactionId.ToString(), TransactionConstants.WALLETSWITHDRAW, null, customerWallet.DfnsCoinNetwork, customerWallet.ContractAddress);
                }
            }

            return responseModel.ResponseData;
        }

        private static void FillPayeeDetails(FiatWithdrawSummary commissionSummary, PayeeAccountEntity payeeAcc, CommissionValues commissions)
        {
            commissionSummary.WhitelistName = payeeAcc.FavouriteName;
            commissionSummary.AccountNumber = !string.IsNullOrWhiteSpace(payeeAcc.AccNoorWalletAddress) ? payeeAcc.AccNoorWalletAddress : payeeAcc.IBAN;
            commissionSummary.PaymentType = payeeAcc.PaymentType;
            commissionSummary.BeneficiaryName = payeeAcc.AccountType?.ToLower() == "personal" ? $"{payeeAcc.FirstName} {payeeAcc.LastName}" : payeeAcc.FirstName;
            commissionSummary.Amount = commissions.RequestedAmount ?? 0;
            commissionSummary.EffectiveFee = commissions.TotalComission;
            commissionSummary.ReceiveAmount = (commissions.RequestedAmount - commissions.TotalComission);
            commissionSummary.PayeeId = payeeAcc.Id;
            commissionSummary.HolderName = payeeAcc.HolderName;
            commissionSummary.BankName = payeeAcc.BankName;
        }

        //private async Task merchantValidations(Guid customerId)
        //{
        //    var merchantsofCustomer = await _walletContext.MerchantEntities.Where(a => a.CustomerId == customerId).ToListAsync();
        //    if (merchantsofCustomer.Count > 3)
        //    {
        //        throw new DomainException(WalletLoggers.WalletslimitreachedYoucantcreatemorethan3wallets);
        //    }
        //}

        //private async Task<string> CreateVault(Vault saveMerchant, string appName, Guid customerId)
        //{
        //    MerchantEntity? merchant = await _walletContext.MerchantEntities.Where(a => a.CustomerId == customerId && a.Name == saveMerchant.Name).FirstOrDefaultAsync();

        //    if (merchant == null)
        //    {
        //        MerchantEntity merchants = AddMerchant(saveMerchant, customerId);
        //        await _walletContext.SaveChangesAsync();
        //        if (appName == "Web3Payments")
        //        {
        //            var products = await _walletContext.productsEntities.Where(c => c.Type == "Web3Exchange").ToListAsync();
        //            await customerWalletsCreation(merchants.CustomerId, products, merchants.Id, appName);
        //        }
        //        else
        //        {
        //            await Web2Merchatwallets(merchants, customerId);
        //        }
        //        _ = Task.Run(() => _auditlogInfo.AuditlogEvent(merchants.CustomerId, WalletConstant.Vaults, saveMerchant.Metadata ?? string.Empty, _logger, _configuration));

        //        EmailNotifications.NotificationServiceBus(merchants.Id, merchants.CustomerId, WalletConstant.Vaults, "ValutCreation", "", _configuration, _logger);
        //        _logger.Information(WalletLoggers.SaveMerchantExecutionCompletedInService);

        //        return WalletLoggers.Merchantsavedsuccessfully;
        //    }
        //    else
        //    {
        //        throw new DomainException(WalletLoggers.MerchantAlreadyExists);
        //    }
        //}

        //private async Task Web2Merchatwallets(MerchantEntity merchants, Guid customerId)
        //{
        //    Merchants merchants1 = new Merchants();
        //    merchants1.CustomerId = merchants.CustomerId;
        //    merchants1.Id = merchants.Id;
        //    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("merchantwalletsVerification:ServiceBusPublisher").Value, _configuration.GetSection("merchantwalletsVerification:ServiceBusTopic").Value);
        //    await sender.SendMessage(merchants1);

        //    if (CommonConnection.IsMestaProvider == "true")
        //    {
        //        var customerData = await _walletContext.customerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
        //        if (customerData == null)
        //        {
        //            throw new InvalidOperationException("customer not found");
        //        }
        //        _walletContext.customerEntities.Update(customerData);
        //        await _walletContext.SaveChangesAsync();
        //    }
        //}

        //private MerchantEntity AddMerchant(Vault saveMerchant, Guid customerId)
        //{
        //    var merchants = new MerchantEntity
        //    {
        //        Id = Guid.NewGuid(),
        //        CustomerId = customerId,
        //        Name = saveMerchant.Name,
        //        CreatedDate = DateTime.UtcNow,
        //        Status = RecordStatus.Active,
        //    };
        //    _walletContext.MerchantEntities.Add(merchants);
        //    return merchants;
        //}

        private async Task customerWalletsCreation(Guid customerId, List<ProductsEntity> products, Guid id, string appName)
        {
            if (products.Count > 0)
            {
                int recorder = 0;
                var customerWalletMasters = new List<CustomerWalletMasterEntity>();
                var customerWallets = new List<CustomerWalletEntity>();
                foreach (var item in products)
                {
                    recorder += 1;
                    var customerWalletMaster = new CustomerWalletMasterEntity
                    {
                        Id = Guid.NewGuid(),
                        CustomerId = customerId,
                        Currency = item.Name,
                        CurrencyCode = item.Code,
                        Type = "Crypto",
                        Available = 0M,
                        Status = 1,
                        CreatedDate = DateTime.UtcNow,
                        AppName = appName,
                    };
                    customerWalletMasters.Add(customerWalletMaster);
                }
                if (customerWalletMasters.Count > 0)
                {
                    _walletContext.customerWalletMasters.AddRange(customerWalletMasters);
                    await _walletContext.SaveChangesAsync();
                }
                foreach (var item in products)
                {
                    var masterdata = _walletContext.customerWalletMasters.Where(c => c.CustomerId == customerId && c.Currency == item.Name && c.CurrencyCode == item.Code).FirstOrDefault();
                    if (masterdata == null)
                    {
                        throw new InvalidOperationException("Master data is not available.");
                    }
                    var memberWalletEntity = new CustomerWalletEntity
                    {
                        Id = Guid.NewGuid(),
                        CustomerId = customerId,
                        WalletId = masterdata.Id,
                        Network = item.Network,
                        AccNoOrCryptoAddress = item.Address,
                        CoinNetworkId = item.CoinNetworkId,
                        Amount = 0.0m,
                        ProductId = item.Id,
                        Currency = item.Code,
                        Type = appName,
                        Provider = item.Provider,
                        Status = 1,
                        State = "Approved",
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = "System",
                        CurrencyType = "Crypto",
                        Logo = "",
                        Recorder = recorder,
                        //MerchantId = id
                    };
                    customerWallets.Add(memberWalletEntity);
                }
                if (customerWallets.Count > 0)
                {
                    _walletContext.customerWalletEntities.AddRange(customerWallets);
                    await _walletContext.SaveChangesAsync();
                }
            }
        }

        private static void WithdrwaFiatValidations(Fiat model, CustomerWalletEntity customerWallet)
        {
            if (model.Amount <= 0)
            {
                throw new DomainException(WalletConstant.Thetransactionamountmustbegreaterthanzero);
            }
            if (customerWallet.Amount < model.Amount)
            {
                throw new DomainException(WalletConstant.AmountisgreaterthanyourExistingbalance);
            }
        }

        private void WithdrawaFiatAmountUpdate(Fiat transactionViewModel, CustomerWalletMasterEntity customerWalletMaster, CustomerWalletEntity customerWallet)
        {
            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available -= transactionViewModel.Amount;
                var originalVersion = customerWalletMaster.ConcurrencyStamp;
                customerWalletMaster.ConcurrencyStamp = Guid.NewGuid().ToString();
                _walletContext.Entry(customerWalletMaster).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;
                _walletContext.customerWalletMasters.Update(customerWalletMaster);
            }
            if (customerWallet != null)
            {

                customerWallet.Amount -= transactionViewModel.Amount;
                var originalVersion = customerWallet.ConcurrencyStamp;
                customerWallet.ConcurrencyStamp = Guid.NewGuid().ToString();
                _walletContext.Entry(customerWallet).Property(w => w.ConcurrencyStamp).OriginalValue = originalVersion;
                _walletContext.customerWalletEntities.Update(customerWallet);
            }
        }

        private TransactionEntity InsertWithdrawaFiatTransaction(Fiat transactionViewModel, CustomerWalletEntity customerWallet, ProductsEntity productsEntity, TransactionEntity transactionEntity, CustomerEntity customer, PayeeAccountEntity payeeDetails, Guid customerId, ExchangeFiatAccountsEntity exchangeFiat, string KYTProvider, string? ipaddress, CustomerWalletMasterEntity customerWalletMaster)
        {
            string txId = GenerateTransactionCode("W");
            decimal? rateInBase = _currencyConversion.CurrencyConverters(customerWallet.Currency ?? string.Empty, CommonConnection.BaseCurrency, 1, _cache);
            var commissions = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType ?? string.Empty, customer.ReferralValue ?? string.Empty, customer.Id, productsEntity.Id, customer.ReferralPercentage, transactionViewModel.Amount, customer.AccountType ?? string.Empty, customer.AffiliateReferralCode ?? string.Empty, customer.ReferralCode ?? string.Empty, WalletConstant.WITHDRAWFIAT, 0, null, null, false, rateInBase);

            ApprovalClass? approvaladminconfiguration = JsonConvert.DeserializeObject<ApprovalClass>(CommonConnection.AdminApprovals);
            // string status = approvaladminconfiguration?.IsFiatWithdrawAdminApprovalRequired == true ? WalletConstant.Pending : WalletConstant.Approved;
            string status = ((KYTProvider ?? string.Empty).ToLower() == "sumsub" || approvaladminconfiguration?.IsFiatWithdrawAdminApprovalRequired == true) ? WalletConstant.Pending : WalletConstant.Approved;


            transactionEntity.Id = Guid.NewGuid();
            transactionEntity.RateinBase = rateInBase;
            transactionEntity.Price = rateInBase;
            transactionEntity.Comission = commissions.CommissionValue ?? 0;

            transactionEntity.Volume = commissions.RequestedAmount;
            transactionEntity.Before = customerWallet.Amount;
            transactionEntity.Amount = commissions.ReceivedAmount;
            transactionEntity.After = customerWallet.Amount - commissions.RequestedAmount;
            transactionEntity.AffilateFee = commissions.AffilateFee;
            transactionEntity.AffilateFeePercentage = commissions.AffilateFeePercentage;
            transactionEntity.Fee = commissions.Fee;
            transactionEntity.FlatFee = commissions.FlatFee;
            transactionEntity.CommissionJson = commissions.CommissionJson;
            transactionEntity.Profit = commissions.Profit;
            transactionEntity.TotalComission = commissions.TotalComission;
            transactionEntity.NetProfit = commissions.NetProfit;
            transactionEntity.CompanyProfit = commissions.CompanyProfit;
            transactionEntity.AffilateFee = commissions.AffilateFee;
            //   transaction.AffilateFeePercentage = customerCommissionData.AffilateFeePercentage;
            transactionEntity.AccNoOrCryptoAddress = payeeDetails.AccNoorWalletAddress;
            transactionEntity.CustomerId = customerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = txId;
            transactionEntity.TxRef = "";
            transactionEntity.TxSource = "Wallets";
            transactionEntity.Action = "withdrawfiat";
            transactionEntity.TxSubType = productsEntity.CurrencyType;
            transactionEntity.TxType = WalletConstant.Withdraw;
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.Network = customerWallet.Network;

            transactionEntity.ProductId = productsEntity.Id;
            transactionEntity.ProductType = "withdrawfiat";
            transactionEntity.TXActionType = "Withdraw Fiat";

            transactionEntity.State = status;
            transactionEntity.AdminState = status;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.CreatedBy = customer.FullName;
            transactionEntity.PayReceiveABId = transactionViewModel.PayeeId;
            transactionEntity.Status = RecordStatus.Active;

            transactionEntity.SenderName = payeeDetails.FavouriteName;
            transactionEntity.SenderBankName = payeeDetails.BankName;
            //transactionEntity.SenderAccountNumber = payeeDetails.WalletCode == "EUR" ? payeeDetails.IBAN : payeeDetails.AccNoorWalletAddress;
            transactionEntity.SenderAccountNumber = exchangeFiat?.AccountOrIbanNumber ?? string.Empty;
            transactionEntity.IpAddress = ipaddress;
            transactionEntity.CompanyProfitInBase = commissions.CompanyProfitInBase;
            transactionEntity.NetProfitInBase = commissions.NetProfitInBase;
            transactionEntity.OurCost = commissions.OurCost;
            transactionEntity.TotalReferelAmount = commissions.TotalreferelAmount;
            transactionEntity.ReferenceLevels = commissions.RefLevels;
            transactionEntity.ReferenceType = commissions.RefType;
            transactionEntity.CommissionJson = commissions.CommissionJson;
            transactionEntity.CustomerWalletMasterId = customerWalletMaster.Id;
            if (KYTProvider != null && KYTProvider.ToLower() == "sumsub")
            {
                transactionEntity.AMLStatus = "Pending";
            }

            _walletContext.transactionEntities.Add(transactionEntity);
            _walletContext.customerEntities.Update(customer);

            return transactionEntity;
        }

        private static AuditlogModel FillAuditlogModel(Guid? customerId, Guid typeId, string feature, string action, string table, string description, bool isAdmin, string info)
        {
            AuditlogModel auditlogModel = new AuditlogModel
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                Product = feature,
                Action = action,
                Table = table,
                TypeId = typeId,
                Date = DateTime.UtcNow,
                Description = description,
                ActionState = "Completed",
                ActionType = isAdmin ? "Admin Action" : "User Action",
                Info = info
            };

            if (!string.IsNullOrEmpty(info))
            {
                IpLog? infoModel = JsonConvert.DeserializeObject<IpLog>(info);

                if (infoModel?.Location != null)
                {
                    auditlogModel.State = infoModel.Location.state;
                    auditlogModel.CountryName = infoModel.Location.countryName;
                    auditlogModel.IpAddress = infoModel.Ip;
                }
            }

            return auditlogModel;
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

        private KYCDto FillModelFireblocks2CardCreationModel(KYCDto kycDto, AddressEntity address, UserProfileEntity userProfile, string ProductId, CustomerIdTypesEntity customerIdTypes, CustomerEntity customerEntity, string kycState)
        {
            _logger.Information(CommonConstants.CustomerApplyCard_FillModelFireblocksResponse, customerEntity, address, userProfile, ProductId, kycState);

            CountryEntity countryDataEntity = new();
            TownEntity townEntity = new();
            if (address?.Email != null)
            {
                countryDataEntity = _walletContext.countryEntities.Where(a => a.Name.ToLower() == customerIdTypes.Country.ToLower()).FirstOrDefault();
                if (countryDataEntity != null)
                {
                    //townEntity = _walletContext.townEntities.Where(a => a.Town.ToLower() == address.Town.ToLower() && a.ProductId == ProductId).FirstOrDefault();
                    //if (townEntity == null)
                    //{
                    //    townEntity = _walletContext.townEntities.Where(a => a.Town.ToLower() == address.Town.ToLower()).FirstOrDefault();
                    //}
                }
            }
            List<string> errors = new List<string>();
            List<string> lstKycdata = kycState.Split(',').ToList();
            foreach (var kycData in lstKycdata)
            {
                switch (kycData.ToLower())
                {
                    case "fullname":
                        kycDto = FillFullNameData(customerEntity, customerIdTypes, kycDto, errors, userProfile);
                        break;
                    case "fullnameonly":
                        kycDto = FillFullNameOnlyData(customerEntity, customerIdTypes, kycDto, errors);
                        break;
                    case "comms":
                        kycDto = FillCommsData(customerEntity, customerIdTypes, kycDto, errors);
                        break;
                    case "basic":
                        kycDto = FillCommsData(customerEntity, customerIdTypes, kycDto, errors);
                        break;
                    case "emergencycontact":
                        kycDto = FillEmergencyContactData(userProfile, kycDto, errors);
                        break;
                    case "address":
                        if (address != null)
                        {
                            kycDto = FillAddressData(address, kycDto, errors);
                        }
                        break;
                    case "fulladdress":
                        kycDto = FillFullAddressData(address, kycDto, countryDataEntity, townEntity, errors);
                        break;
                    case "handedpassport":
                        kycDto = FillHandHoldidPhotoData(customerIdTypes, kycDto, errors);
                        break;
                    case "face":
                        kycDto = FillFaceData(customerIdTypes, kycDto, errors);
                        break;
                    case "sign":
                        kycDto = FillSignData(customerIdTypes, kycDto, errors);
                        break;
                    case "biomatric":
                        kycDto = FillBiomatricData(customerIdTypes, kycDto, errors);
                        break;
                    case "passportonly":
                        kycDto = FillPassportOnlyData(customerIdTypes, kycDto, errors);
                        break;
                    case "passport":
                        kycDto = FillPassportData(customerIdTypes, kycDto, errors);
                        break;
                    case "issuedate":
                        kycDto = FillDocIssueDate(customerIdTypes, kycDto, errors);
                        break;
                    case "ipaddress":
                        kycDto = FillIpAdress(customerIdTypes, kycDto, errors);
                        break;
                    case "financialprofile":
                        kycDto = FillFinancialproviderProfile(customerIdTypes, kycDto, errors);
                        break;
                    case "IdTypes":
                        kycDto = FillIdTypesData(customerIdTypes, kycDto, errors);
                        break;
                    default:
                        _auditLogInsertion.InsertAuditLog(customerEntity.Id, "Customer Card Creation", "Kyc Details", "", "", "", JsonConvert.SerializeObject(errors), "Customer Kyc Details Missing", Guid.Empty);
                        throw new DomainException(WalletConstant.PleaseTryAfterSomeTime);
                }
            }
            if (errors.Count > 0)
            {
                string errorMessage = string.Join("; ", errors);
                _auditLogInsertion.InsertAuditLog(customerEntity.Id, "Card Creation", "Kyc Details", "", "", "", JsonConvert.SerializeObject(errors), "Customer Kyc Not Completed", Guid.Empty);
            }
            _logger.Information(CommonConstants.CustomerApplyCard_FillModelFireblocksResponse, kycDto);

            return kycDto;
        }
        private KYCDto FillFinancialproviderProfile(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            var occupationsEntityData = _walletContext.occupationsEntities.Where(a => a.Name == "Marketing Managers").FirstOrDefault();
            if (occupationsEntityData != null)
            {
                kYC.occupation = occupationsEntityData.ProviderId;
                // kYC.occupation = "Marketing Manager";
                if (string.IsNullOrEmpty(kYC.occupation))
                {
                    errors.Add("Occupation Issue");
                }
            }
            //kYC.annualSalary = SetFiat(customerIdTypes.AnnualSalary ?? 0.0M).ToString();
            kYC.annualSalary = 100000.00M.ToString();
            if (string.IsNullOrEmpty(kYC.annualSalary))
            {
                errors.Add("Annual Salary Issue");
            }
            //kYC.accountPurpose = customerIdTypes.AccountPurpose;
            kYC.accountPurpose = "Marketing";
            if (string.IsNullOrEmpty(kYC.accountPurpose))
            {
                errors.Add("Account Purpose Issue");
            }
            //kYC.expectedMonthlyVolume = SetFiat(customerIdTypes.ExpectedMonthlyVolume ?? 0.0M).ToString();
            kYC.expectedMonthlyVolume = 25000.00M.ToString();
            if (string.IsNullOrEmpty(kYC.expectedMonthlyVolume))
            {
                errors.Add("expected Monthly Volume Issue");
            }

            return kYC;
        }
        private static KYCDto FillIdTypesData(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.docType = customerIdTypes?.IdType?.ToLower() == WalletConstant.passport.ToLower() ? 1 : customerIdTypes?.IdType?.ToLower() == WalletConstant.NationalID.ToLower() ? 2 : customerIdTypes?.IdType?.ToLower() == WalletConstant.HongKongID.ToLower() ? 4 : customerIdTypes?.IdType?.ToLower() == WalletConstant.DriversLicense.ToLower() ? 3 : 0;
            //kYC.docType = customerIdTypes?.IdType?.ToLower() == CardConstants.passport.ToLower() ? 1 : 2;
            kYC.docId = customerIdTypes?.IdNumber;
            if (string.IsNullOrEmpty(kYC.docId))
            {
                errors.Add("Document Number");
            }

            kYC.frontDoc = customerIdTypes?.ProfilePicFront;
            if (string.IsNullOrEmpty(kYC.frontDoc))
            {
                errors.Add("Front ID Photo");
            }

            kYC.backDoc = customerIdTypes?.BackDocImage;

            kYC.docExpireDate = customerIdTypes?.DocExpiryDate != null ? customerIdTypes.DocExpiryDate.Value.ToString("yyyy-MM-dd") : null;
            kYC.docNeverExpire = customerIdTypes?.DocExpiryDate != null ? 0 : 1;
            if (string.IsNullOrEmpty(kYC.docExpireDate))
            {
                errors.Add("Document Expiry Date");
            }

            return kYC;
        }
        private KYCDto FillIpAdress(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {

            kYC.ipAddress = customerIdTypes?.IpAdress != null ? customerIdTypes.IpAdress : null;
            if (string.IsNullOrEmpty(kYC.ipAddress))
            {
                errors.Add("IpAdress Issue");
            }


            return kYC;
        }
        private KYCDto FillDocIssueDate(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {

            kYC.issueDate = customerIdTypes?.DocIssueDate != null ? customerIdTypes.DocIssueDate.Value.ToString("yyyy-MM-dd") : null;
            if (string.IsNullOrEmpty(kYC.issueDate))
            {
                errors.Add("Document Issue Date");
            }


            return kYC;
        }

        private async Task TransactionNotification(TransactionEntity transactionEntity, decimal Amount, string Title, string appName)
        {
            string transactionAmount = transactionEntity.TxSubType != null && transactionEntity.TxSubType.ToLower() == WalletConstant.fiat.ToLower() ? SetFiat(Amount).ToString("N2", new CultureInfo("en-US")) : SetCrypto(Amount).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            MobileNotification notification = new MobileNotification
            {
                CustomerId = transactionEntity.CustomerId,
                Message = "Your " + transactionEntity.TxType + " of " + transactionAmount + " " + transactionEntity.TxWallet + " has been successfully processed",
                Title = Title,
                AppName = appName
            };

            _logger.Information(WalletLoggers.NotificationServiceBusExcutedSuccessfully, notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }

        private void UpdateStatus(CustomerWalletEntity customerWalletEntityFiat, string state)
        {
            CustomerCardsOperationsEntity cardsOperationsEntitypending = new CustomerCardsOperationsEntity();
            cardsOperationsEntitypending.Id = Guid.NewGuid();
            cardsOperationsEntitypending.CustomerId = customerWalletEntityFiat.CustomerId;
            cardsOperationsEntitypending.ResponseStatus = state;
            cardsOperationsEntitypending.CreatedDate = DateTime.UtcNow;
            cardsOperationsEntitypending.CreatedBy = "System";
            cardsOperationsEntitypending.DocId = customerWalletEntityFiat.Id;
            _walletContext.CustomerCardsOperationsEntities.Add(cardsOperationsEntitypending);
        }

        private void FirstTimeRechagreInsertion(CustomerWalletEntity customerWalletEntityFiat, CommissionValues comissionData, ResponseDto responseDto, TransactionEntity withdrawtransactionEntity, TransactionEntity deposittransactionEntity, ExchangeTicker exchangeTickertomerComissiodata)
        {
            deposittransactionEntity.CustomerId = customerWalletEntityFiat.CustomerId;
            deposittransactionEntity.CustomerWalletId = customerWalletEntityFiat.Id;
            deposittransactionEntity.TxDate = DateTime.UtcNow;
            string depositTrxid = GenerateTransactionCode("D");

            var depositrateinbase = _currencyConversion.CurrencyConverterSecondAPI(customerWalletEntityFiat.Currency, CommonConnection.BaseCurrency, 1, _cache);
            decimal? firstRechargeAmount = customerWalletEntityFiat.Currency.ToUpper() == "EUR" ? comissionData.FirstRechargeAmount * 0.96M : comissionData.FirstRechargeAmount;

            deposittransactionEntity.TxId = depositTrxid;
            deposittransactionEntity.RateinBase = depositrateinbase;
            deposittransactionEntity.TxRef = responseDto.cardId;
            deposittransactionEntity.TxSource = "Cards";
            deposittransactionEntity.TxType = "Deposit";
            deposittransactionEntity.TxSubType = "Fiat";
            deposittransactionEntity.TxWallet = customerWalletEntityFiat.Currency;
            deposittransactionEntity.AccNoOrCryptoAddress = "XXXX XXXX XXXX XXXXX";
            deposittransactionEntity.Network = customerWalletEntityFiat.Network;
            deposittransactionEntity.Price = 1;
            deposittransactionEntity.Volume = firstRechargeAmount;
            deposittransactionEntity.Before = customerWalletEntityFiat.Amount;
            deposittransactionEntity.Amount = firstRechargeAmount;
            deposittransactionEntity.After = customerWalletEntityFiat.Amount + firstRechargeAmount;
            deposittransactionEntity.Comission = 0.0M;
            deposittransactionEntity.Fee = 0.0M;
            deposittransactionEntity.Profit = 0.0M;
            deposittransactionEntity.CompanyProfit = 0.0M;
            deposittransactionEntity.AffilateFee = comissionData.AffilateFee;
            deposittransactionEntity.AffilateFeePercentage = comissionData.AffilateFeePercentage;
            deposittransactionEntity.Remarks = CommonConnection.IsCardProvider == true ? "First Recharge Pending" : "First Recharge Completed";
            deposittransactionEntity.State = CommonConnection.IsCardProvider == true ? "Pending" : "Approved";
            deposittransactionEntity.AdminState = CommonConnection.IsCardProvider == true ? "Pending" : "Approved";
            deposittransactionEntity.Status = RecordStatus.Active;
            deposittransactionEntity.CreatedDate = DateTime.UtcNow;
            deposittransactionEntity.CreatedBy = "System";
            deposittransactionEntity.TxActionFrom = "Recharge";
            deposittransactionEntity.Action = "First Recharge";
            deposittransactionEntity.SourceWallet = "Cards";
            deposittransactionEntity.ProductId = customerWalletEntityFiat.ProductId;
            deposittransactionEntity.ProductType = "cards";
            deposittransactionEntity.TotalComission = 0.0M;
            deposittransactionEntity.TXActionType = "First Recharge";
        }

        private async Task FillGasAtCardApplyTime(AdminSweepAddress collectionVault, string transactionId)
        {
            WithdrawalGas withdrawalGas = new WithdrawalGas();
            withdrawalGas.ValutId = collectionVault.VaultId;
            withdrawalGas.WalletAddress = collectionVault.Address;
            withdrawalGas.NetWork = collectionVault.NetWork;
            withdrawalGas.TransactionId = Guid.Parse(transactionId);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
            await sender.SendMessage(withdrawalGas);
        }

        private string GenerateTransactionCode(string txFormat)
        {
            var date = DateTime.UtcNow;
            bool i = true;
            string trxId = string.Empty;
            while (i)
            {
                trxId = GenerateTransactionId.GetTransactionId(txFormat, date);
                var transactionId = _walletContext.transactionEntities.Where(b => b.TxRef == trxId).FirstOrDefault();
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

        private CustomerWalletEntity InsertionCustomerWalletCard(ProductsEntity products, List<CustomerWalletMasterEntity> customerMasterWalletsList, Guid CustomerId)
        {
            CustomerWalletEntity customerWallet = new CustomerWalletEntity();

            customerWallet.Id = Guid.NewGuid();
            Guid? masterid = customerMasterWalletsList.Where(a => a.CurrencyCode == products.Code).Select(a => a.Id).FirstOrDefault();

            if (!masterid.HasValue || masterid == Guid.Empty)
            {
                CustomerWalletMasterEntity memberWalletMaster = new CustomerWalletMasterEntity()
                {
                    Id = Guid.NewGuid(),
                    CustomerId = CustomerId,
                    Currency = products.Code,
                    CurrencyCode = products.Code,
                    Type = products.CurrencyType,
                    Available = 0M,
                    Status = 1,
                    CreatedDate = DateTime.UtcNow,
                };

                masterid = memberWalletMaster.Id;

                _walletContext.customerWalletMasters.Add(memberWalletMaster);
            }

            customerWallet.WalletId = masterid.Value;
            customerWallet.CustomerId = CustomerId;
            customerWallet.ProductId = products.Id;
            customerWallet.Amount = 0;
            customerWallet.CardType = products.CardType;
            customerWallet.Provider = products.Provider;

            customerWallet.Type = products.Type;
            customerWallet.Currency = products.Code;

            customerWallet.Status = (int)products.Status;
            customerWallet.State = WalletConstant.Submitted;
            customerWallet.CreatedDate = DateTime.UtcNow;
            customerWallet.Network = products.Network;
            customerWallet.Logo = products.Logo;

            customerWallet.CurrencyType = products.CurrencyType;

            customerWallet.CreatedBy = WalletConstant.System;
            customerWallet.ProviderProgramId = products.ProviderId;
            customerWallet.ProductName = products.Name;

            return customerWallet;
        }

        private async Task<(ExchangeTicker, decimal?, decimal?)> MetafConvsertion(CustomerWalletEntity customerWalletEntity)
        {
            decimal? oneCoinValueMetaf = 0.0M;
            ExchangeTicker exchangeTickers = null;
            if (CommonConnection.ExchangeTicker != null)
            {
                ExchangeTicker exchangeTicker = JsonConvert.DeserializeObject<ExchangeTicker>(CommonConnection.ExchangeTicker);
                if (customerWalletEntity.Currency?.ToLower() == exchangeTicker.ExchangeCurrency.ToLower())
                {
                    var configurationData = EnvConfiguration.GetValueFromConfiguration(CommonConnection.DBConnection).FirstOrDefault();

                    ViewModel.MetafConfigurationclass metafConfigurationData = JsonConvert.DeserializeObject<ViewModel.MetafConfigurationclass>(configurationData.ValueorJson);
                    if (metafConfigurationData != null && metafConfigurationData.FetchFromExchange == true)
                    {
                        oneCoinValueMetaf = await MetfaOneCoinValue(customerWalletEntity.Currency);
                    }
                    else if (metafConfigurationData != null)
                    {
                        oneCoinValueMetaf = Convert.ToDecimal(metafConfigurationData.FixedValue);
                    }
                    decimal? OneCoinUSDTtoMetaf = 1 / oneCoinValueMetaf;
                    return (exchangeTicker, oneCoinValueMetaf, OneCoinUSDTtoMetaf);
                }
            }
            return (exchangeTickers, oneCoinValueMetaf, 0.0M);
        }

        private static decimal AmountTransactions(string type, string txsubtype, decimal? amount)
        {
            decimal Amount = 0.0m;

            if (type.ToLower() == WalletConstant.deposit && txsubtype.ToLower() == WalletConstant.fiat)
            {
                Amount = SetFiat(amount ?? 0.0M);//.ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else if (type.ToLower() == WalletConstant.deposit && txsubtype.ToLower() == WalletConstant.crypto)
            {
                Amount = SetCrypto(amount ?? 0.0M);//.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else if (type.ToLower() == WalletConstant.withdraw && txsubtype.ToLower() == WalletConstant.fiat)
            {
                Amount = SetFiat(amount ?? 0.0M);//.ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else if (type.ToLower() == WalletConstant.withdraw && txsubtype.ToLower() == WalletConstant.crypto)
            {
                Amount = SetCrypto(amount ?? 0.0M);//.ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }

            return Amount;
        }

        private LookupDetailsModel GetCustomerData(string reference)
        {
            if (string.IsNullOrEmpty(reference))
                throw new DomainException("Reference ID is required.");

            var customer = _walletContext.customerEntities
                .FirstOrDefault(a => a.Reference.ToLower() == reference.ToLower());

            if (customer == null)
                throw new DomainException(WalletConstant.Please_enter_correct_Reference_ID_to_proceed);

            if (!string.IsNullOrEmpty(customer.PooledAccount) &&
                customer.PooledAccount.Trim().ToLower() == "disabled")
            {
                throw new DomainException("Pooled Accounts are disabled for this customer. Fiat deposit cannot be created.");
            }

            var lookup = new LookupDetailsModel
            {
                Id = customer.Id,
                Email = customer.Email,
                Name = customer.FullName,
                UserName = customer.UserName
            };

            return lookup;
        }

        private TransactionEntity FillTransactionInsert(DepositFiat depositFiatModel, ProductsEntity? products, CustomerWalletEntity? customerWalletEntity, CommissionValues customerCommissionData, decimal? rateinBase, ExchangeFiatAccountsEntity banks, CustomerEntity customer, string KYTProvider, string? ipAddress)
        {
            TransactionEntity? transaction = new TransactionEntity();
            transaction.Id = Guid.NewGuid();
            transaction.CustomerId = depositFiatModel.CustomerId;
            transaction.CustomerWalletId = customerWalletEntity?.Id;
            transaction.TxDate = DateTime.UtcNow;
            transaction.TxId = GenerateTransactionCode("D");
            transaction.TxRef = Guid.NewGuid().ToString();
            transaction.TxSource = "Wallets";
            transaction.TxType = "Deposit";
            transaction.TxSubType = "Fiat";
            transaction.TxWallet = depositFiatModel.Currency;
            transaction.Network = customerWalletEntity?.Network;
            transaction.AccNoOrCryptoAddress = banks.AccountOrIbanNumber;

            transaction.RateinBase = rateinBase;
            transaction.Price = rateinBase;
            transaction.Volume = customerCommissionData.RequestedAmount;
            transaction.Before = customerWalletEntity?.Amount;
            transaction.Amount = customerCommissionData.ReceivedAmount;
            transaction.After = customerWalletEntity?.Amount + customerCommissionData.ReceivedAmount;
            transaction.Comission = customerCommissionData.CommissionValue;
            transaction.Profit = customerCommissionData.Profit;
            transaction.AffilateFee = customerCommissionData.AffilateFee;
            transaction.AffilateFeePercentage = customerCommissionData.AffilateFeePercentage;
            transaction.CommissionJson = customerCommissionData.CommissionJson;
            transaction.FlatFee = customerCommissionData.FlatFee;
            transaction.TotalComission = customerCommissionData.TotalComission;
            transaction.OurCost = customerCommissionData.OurCost;
            transaction.Fee = customerCommissionData.Fee;
            transaction.NetProfit = customerCommissionData.NetProfit;
            transaction.CompanyProfit = customerCommissionData.CompanyProfit;

            transaction.Remarks = depositFiatModel.Remarks;
            transaction.State = "Submitted";
            transaction.Status = RecordStatus.Active;
            transaction.CreatedDate = DateTime.UtcNow;
            transaction.CreatedBy = customer.FullName;
            transaction.TxActionFrom = "Deposit";
            transaction.Action = "depositfiat";
            transaction.AdminState = depositFiatModel.State;
            transaction.ProductId = products?.Id;
            transaction.ProductType = "depositfiat";
            transaction.TXActionType = "Deposit Fiat";
            transaction.TypeId = depositFiatModel.BankId;
            transaction.SenderName = depositFiatModel.SenderName;
            transaction.SenderBankName = depositFiatModel.SenderBankName;
            transaction.SenderAccountNumber = depositFiatModel.SenderAccountNumber;
            transaction.NetProfitInBase = customerCommissionData.NetProfitInBase;
            transaction.CompanyProfitInBase = customerCommissionData.CompanyProfitInBase;
            transaction.ReferenceLevels = customerCommissionData.RefLevels;
            transaction.TotalReferelAmount = customerCommissionData.TotalreferelAmount;
            transaction.ReferenceType = customerCommissionData.RefType;
            transaction.CustomerWalletMasterId = customerWalletEntity?.WalletId;
            if (KYTProvider != null && KYTProvider.ToLower() == "sumsub")
            {
                transaction.AMLStatus = "Pending";
            }
            _walletContext.transactionEntities.Add(transaction);
            return transaction;
        }

        private static void DepositFiatValidations(DepositFiat depositFiatModel, CustomerEntity? customer)
        {
            if (depositFiatModel.GrossAmount == 0.0M)
            {
                throw new DomainException("Amount should be greater than zero");
            }
            if (customer != null)
            {
                if (customer.State != null && customer.State.ToLower() != "approved")
                {
                    throw new DomainException("This user account state is not in approved");
                }
                if (customer.KYCState != null && customer.KYCState.ToLower() != "approved")
                {
                    throw new DomainException("Sumsub is not completed to this user");
                }
                if (customer.Reference != null && depositFiatModel.ReferenceId != null && customer.Reference.ToLower() != depositFiatModel.ReferenceId.ToLower())
                {
                    throw new DomainException("Please enter correct Customer/Contract ID to proceed");
                }
            }
        }

        private static decimal GetCryptoInCurrency(string coin, string currency, decimal cryptoAmount, ILogger _logger)
        {
            PollySharpService _pollySharpService = new PollySharpService(_logger);
            string rate = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "api/Ticker/Kraken.Public.GetCryptoToFiatTickerValue?price=" + cryptoAmount + "&from=" + coin + "&to=" + currency + "", null).Result;
            return Convert.ToDecimal(rate == string.Empty ? 0 : rate);
        }



        private void WithdrawCryptoValidations(Crypto transactionViewModel, CustomerWalletEntity? customerWallet, CustomerEntity? customer, PayeeAccountEntity? payeeEntity, CustomerWalletMasterEntity? customerWalletMaster)
        {
            //if (customer == null)
            //{
            //    throw new DomainException("There is no customer Record Found");
            //}

            if (payeeEntity == null)
            {
                throw new DomainException("There is no Payee Record Found");
            }

            if (customerWallet == null)
            {
                throw new DomainException("There is no wallet Record Found");
            }



            if (customerWalletMaster.Available < transactionViewModel.Amount)
            {
                throw new DomainException(TransactionConstants.Amount_is_greaterthan_your_Existing_balance);
            }
            if (customerWallet.AccNoOrCryptoAddress == payeeEntity.AccNoorWalletAddress)
            {
                throw new DomainException(TransactionConstants.You_cannot_withdrawal_to_self_Address);
            }

            var customerTransaction = _walletContext.transactionEntities.Where(a => a.CustomerId == customer.Id && a.CustomerWalletId == customerWallet.Id && a.Action != null && a.Action.ToLower() == "withdraw" && a.TxActionFrom != null && a.TxActionFrom.ToLower() == "aggregator").OrderByDescending(a => a.TxDate).FirstOrDefault();
            if (customerTransaction != null)
            {
                DateTime lastTransactionDate = customerTransaction.TxDate ?? DateTime.MinValue;
                if (customerTransaction.Volume == transactionViewModel.Amount && (DateTime.UtcNow - lastTransactionDate).TotalMinutes < 15)
                {
                    throw new DomainException("You already requested a withdrawal of this amount in the last 15 minutes. Please wait until the interval ends before making another request.");
                }
            }
        }


        private void Comissioncalculations(CryptoWithdrawSummary withdrawcryptoConfirm, CustomerEntity? customer, ProductsEntity? productsEntity, Crypto crypto)
        {
            CommissionValues commissions = _newCommissionCalculation.NewCalculateComission(
                customer?.IsCustomCommission,
                customer?.MemberShipType ?? string.Empty,
                customer?.ReferralValue ?? string.Empty,
                customer?.Id,
                productsEntity?.Id ?? Guid.Empty,
                customer?.ReferralPercentage,
                Convert.ToDecimal(crypto.Amount),
                customer?.AccountType ?? string.Empty,
                customer?.AffiliateReferralCode ?? string.Empty,
                customer?.ReferralCode ?? string.Empty,
                WalletConstant.WITHDRAWCRYPTO, 0, null, null, false, 0.0m
            );

            withdrawcryptoConfirm.Fee = commissions.TotalComission ?? 0.0M;
            withdrawcryptoConfirm.ReceivedAmount = commissions.ReceivedAmount;
        }

        private async Task<CustomerWalletEntity?> FillSellCryptoWalletAmountUpdations(TransactionEntity sellTransaction, CustomerEntity customer, CustomerWalletMasterEntity customermasterCryptoWallet)
        {
            if (customermasterCryptoWallet != null)
            {
                customermasterCryptoWallet.Available = (customermasterCryptoWallet.Available ?? 0) - (sellTransaction.Volume);
                _walletContext.customerWalletMasters.Update(customermasterCryptoWallet);
            }
            var customerCryptoWallet = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customer.Id && x.Currency == sellTransaction.TxWith && x.Type != null && x.Type.ToLower() == "web3exchange" && x.WalletId == customermasterCryptoWallet.Id).FirstOrDefaultAsync();
            if (customerCryptoWallet != null)
            {
                customerCryptoWallet.Amount = (customerCryptoWallet.Amount ?? 0) - (sellTransaction.Volume);
                _walletContext.customerWalletEntities.Update(customerCryptoWallet);
            }
            return customerCryptoWallet;
        }

        private async Task<CustomerWalletEntity?> FillBuyCryptoWalletAmountUpdation(TransactionEntity buyTransaction, CustomerEntity customer, CustomerWalletMasterEntity customermasterCryptoWallet)
        {
            if (customermasterCryptoWallet != null)
            {
                customermasterCryptoWallet.Available += buyTransaction.Volume;
                _walletContext.customerWalletMasters.Update(customermasterCryptoWallet);
            }

            var customerCryptoWallet = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customer.Id && x.Currency == buyTransaction.TxWith && x.Type != null && x.Type.ToLower() == "Web3Exchange").FirstOrDefaultAsync();
            if (customerCryptoWallet != null)
            {
                customerCryptoWallet.Amount += buyTransaction.Volume;
                _walletContext.customerWalletEntities.Update(customerCryptoWallet);
            }
            return customerCryptoWallet;
        }

        private void ArcanaDepositCryptoAmountUpdate(decimal amount, CustomerWalletMasterEntity customerWalletMaster, CustomerWalletEntity customerWallet, decimal? depositComission)
        {
            if (customerWalletMaster != null)
            {
                decimal? transactionAmount = amount;
                customerWalletMaster.Available = (customerWalletMaster.Available ?? 0);
                customerWalletMaster.Available += transactionAmount - depositComission;
                _walletContext.customerWalletMasters.Update(customerWalletMaster);
            }
            if (customerWallet != null)
            {
                decimal? transactionAmount = amount;
                customerWallet.Amount = (customerWallet.Amount ?? 0);
                customerWallet.Amount += transactionAmount - depositComission;
                _walletContext.customerWalletEntities.Update(customerWallet);
            }
        }

        private static KYCDto FillFullNameData(CustomerEntity customerEntity, CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors, UserProfileEntity userProfile)
        {
            kYC.firstName = customerIdTypes.FirstName;

            if (string.IsNullOrEmpty(kYC.firstName))
            {
                errors.Add("FirstName");
            }
            kYC.lastName = customerIdTypes.LastName;

            if (string.IsNullOrEmpty(kYC.lastName))
            {
                errors.Add("LastName");
            }

            if (!string.IsNullOrEmpty(customerEntity.Gender))
            {
                kYC.gender = customerEntity.Gender.ToLower() == WalletConstant.male ? 1 : 2;
            }
            else if (!string.IsNullOrEmpty(userProfile.Gender))
            {
                kYC.gender = userProfile.Gender.ToLower() == WalletConstant.male ? 1 : 2;
            }
            else
            {
                errors.Add("Gender");
            }

            kYC.dob = customerEntity.DOB != null ? customerEntity.DOB.Value.ToString("yyyy-MM-dd") : null;
            if (kYC.dob == null)
            {
                if (userProfile.DOB != null)
                {
                    kYC.dob = userProfile.DOB != null ? userProfile.DOB.Value.ToString("yyyy-MM-dd") : string.Empty;
                }
                else
                {
                    errors.Add("DateOfBirth");

                }
            }

            return kYC;
        }

        private static KYCDto FillFullNameOnlyData(CustomerEntity customerEntity, CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.firstName = customerIdTypes.FirstName;
            if (string.IsNullOrEmpty(kYC.firstName))
            {
                errors.Add("FirstName");
            }

            kYC.lastName = customerIdTypes.LastName;
            if (string.IsNullOrEmpty(kYC.lastName))
            {
                errors.Add("LastName");
            }

            return kYC;
        }

        private static KYCDto FillCommsData(CustomerEntity customerEntity, CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.email = customerIdTypes.Email ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.email))
            {
                errors.Add("Email");
            }

            kYC.mobileCode = customerIdTypes.MobileCode != null ? customerIdTypes.MobileCode.Replace("+", "") : string.Empty;
            if (string.IsNullOrEmpty(kYC.mobileCode))
            {
                errors.Add("Mobile Code");
            }

            kYC.mobile = customerIdTypes.MobileNumber ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.mobile))
            {
                errors.Add("Mobile Number");
            }

            return kYC;
        }

        private static KYCDto FillEmergencyContactData(UserProfileEntity userProfile, KYCDto kYC, List<string> errors)
        {
            kYC.emergencyContact = userProfile?.EmergencyContactPerson ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.emergencyContact))
            {
                errors.Add("Emergency Contact Name");
            }

            return kYC;
        }

        private static KYCDto FillAddressData(AddressEntity address, KYCDto kYC, List<string> errors)
        {
            kYC.address = address?.AddressLine1?.Replace(",", "") ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.address))
            {
                errors.Add("Address Line 1");
            }
            return kYC;
        }

        private static KYCDto FillFullAddressData(AddressEntity address, KYCDto kYC, CountryEntity countryEntity, TownEntity townEntity, List<string> errors)
        {
            kYC.address = address?.AddressLine1?.Replace(",", "") ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.address))
            {
                errors.Add("Address Line 1");
            }

            //kYC.town = townEntity?.TownRefId.ToString() ?? string.Empty;
            //if (string.IsNullOrEmpty(kYC.town))
            //{
            //    errors.Add("Town");
            //}

            kYC.city = address?.City ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.city))
            {
                errors.Add("City");
            }

            kYC.state = address?.State ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.state))
            {
                errors.Add("State");
            }

            kYC.zipCode = address?.PostalCode ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.zipCode))
            {
                errors.Add("Postal Code");
            }

            kYC.countryId = countryEntity?.CountryRefId.ToString() ?? string.Empty;
            kYC.nationalityId = kYC.countryId ?? string.Empty;
            kYC.countryIsoThree = countryEntity?.IsoThree ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.countryId) || string.IsNullOrEmpty(kYC.countryIsoThree))
            {
                errors.Add("Country");
            }

            return kYC;
        }

        private static KYCDto FillHandHoldidPhotoData(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.handHoldIdPhoto = customerIdTypes?.ProfilePicBack ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.handHoldIdPhoto))
            {
                errors.Add("Hand Holding ID Photo");
            }
            return kYC;
        }

        private static KYCDto FillFaceData(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.photo = customerIdTypes?.ProfileImage ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.photo))
            {
                errors.Add("Face Image");
            }
            return kYC;
        }

        private static KYCDto FillSignData(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.signImage = customerIdTypes?.Signature ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.signImage))
            {
                errors.Add("Sign Photo");
            }
            return kYC;
        }

        private static KYCDto FillBiomatricData(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.bioMatric = customerIdTypes?.Biometric ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.bioMatric))
            {
                errors.Add("Biometric");
            }
            return kYC;
        }

        private static KYCDto FillPassportOnlyData(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.docType = customerIdTypes?.IdType?.ToLower() == WalletConstant.passport.ToLower() ? 1 : 2;
            kYC.docId = customerIdTypes?.IdNumber ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.docId))
            {
                errors.Add("Document Number");
            }

            kYC.frontDoc = customerIdTypes?.ProfilePicFront ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.frontDoc))
            {
                errors.Add("Front ID Photo");
            }
            kYC.backDoc = customerIdTypes?.BackDocImage ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.backDoc))
            {
                errors.Add("Back ID Photo");
            }
            return kYC;
        }

        private static KYCDto FillPassportData(CustomerIdTypesEntity customerIdTypes, KYCDto kYC, List<string> errors)
        {
            kYC.docType = customerIdTypes?.IdType?.ToLower() == WalletConstant.passport.ToLower() ? 1 : customerIdTypes?.IdType?.ToLower() == WalletConstant.NationalID.ToLower() ? 2 : customerIdTypes?.IdType?.ToLower() == WalletConstant.HongKongID.ToLower() ? 4 : customerIdTypes?.IdType?.ToLower() == WalletConstant.DriversLicense.ToLower() ? 3 : 0;
            kYC.docId = customerIdTypes?.IdNumber ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.docId))
            {
                errors.Add("Document Number");
            }

            kYC.frontDoc = customerIdTypes?.ProfilePicFront ?? string.Empty;
            if (string.IsNullOrEmpty(kYC.frontDoc))
            {
                errors.Add("Front ID Photo");
            }

            kYC.backDoc = customerIdTypes?.BackDocImage ?? string.Empty;
            kYC.docExpireDate = customerIdTypes?.DocExpiryDate != null ? customerIdTypes.DocExpiryDate.Value.ToString("yyyy-MM-dd") : string.Empty;

            kYC.docNeverExpire = customerIdTypes?.DocExpiryDate != null ? 0 : 1;
            if (string.IsNullOrEmpty(kYC.docExpireDate))
            {
                errors.Add("Document Expiry Date");
            }

            return kYC;
        }

        public async Task<IQueryable<WalletTransaction>> GetWalletTransactions(Guid customerId)
        {
            _logger.Information(WalletLoggers.ExchangeFiatWalletsExecutionStartedInService, customerId);

            var data = (from transactions in _walletContext.transactionEntities
                        where transactions.CustomerId == customerId
                              && transactions.Status == RecordStatus.Active
                              && transactions.TxSubType == "Crypto"
                              && transactions.TxType != null && (transactions.TxType.ToLower() == "deposit" || transactions.TxType.ToLower() == "withdraw")
                        orderby transactions.TxDate descending
                        select new WalletTransaction
                        {
                            Id = transactions.Id,
                            Code = transactions.TxWallet,
                            Amount = AmountTransactions(transactions.TxType ?? string.Empty, transactions.TxSubType ?? string.Empty, transactions.Amount ?? 0.0M),
                            Fee = transactions.TotalComission,
                            Type = transactions.TxType,
                            Network = transactions.Network,
                            Date = transactions.TxDate,
                            State = transactions.State,
                            TxId = transactions.TxId
                        }).Take(5).AsQueryable();

            _logger.Information(WalletLoggers.ExchangeFiatWalletsExecutionCompleted);

            return await Task.FromResult(data);
        }

        #endregion Private Methods


        public async Task<RewardWallet> SaveLoyaltyRewardWallet(Guid customerId, RewardWallet rewardWallet)
        {
            _logger.Verbose(WalletLoggers.SaveLoyaltyRewardWallet_Execution_Started_In_service);
            _logger.Debug(WalletLoggers.SaveLoyaltyRewardWallet_Execution_Started_In_service);
            var conversionAmount = (rewardWallet.SourceWallet != null && rewardWallet.SourceWallet.ToLower() == "xp") ? rewardWallet.XpAmount * CommonConnection.XPConversionAmount : rewardWallet.XpAmount;
            var loyaltyAccount = await _walletContext.loyaltyAccountEntities.Where(a => a.CustomerId == customerId).FirstOrDefaultAsync();
            if (loyaltyAccount == null)
                throw new Exception(WalletLoggers.LoyaltyAccountNotFoundFortheCustomer);

            var loyaltyWallet = await _walletContext.loyaltyWallets.Where(x => x.AccountId == loyaltyAccount.Id && x.CurrencyCode.ToLower() == rewardWallet.SourceWallet.ToLower()).FirstOrDefaultAsync();

            if (loyaltyWallet != null)
            {
                if (loyaltyWallet.Balance < 0)
                    throw new DomainException(WalletLoggers.Invalid_Balance);

                if (loyaltyWallet.Balance < rewardWallet.XpAmount)
                    throw new DomainException(WalletLoggers.Insuffiecient_Balance);

                loyaltyWallet.Balance = loyaltyWallet.Balance - rewardWallet.XpAmount;
                _walletContext.loyaltyWallets.Update(loyaltyWallet);
                var customerWallet = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customerId && x.Currency.ToLower() == rewardWallet.Coin.ToLower() && x.Network.ToLower() == rewardWallet.Network.ToLower() && x.CurrencyType.ToLower() == "crypto" && x.IsDefault == true).FirstOrDefaultAsync();
                if (customerWallet != null)
                {
                    customerWallet.Amount = customerWallet.Amount + conversionAmount;
                    _walletContext.customerWalletEntities.Update(customerWallet);
                    var customerWalletMaster = await _walletContext.customerWalletMasters.Where(x => x.CustomerId == customerId && x.Id == customerWallet.WalletId).FirstOrDefaultAsync();
                    if (customerWalletMaster != null)
                    {
                        customerWalletMaster.Available = customerWalletMaster.Available + conversionAmount;
                        _walletContext.customerWalletMasters.Update(customerWalletMaster);
                    }
                }
                TransactionEntity txn = await TransactionInsertion(customerId, rewardWallet, conversionAmount, customerWallet);
                await LoyaltyInsertion(customerId, rewardWallet, conversionAmount, loyaltyAccount, txn);
            }
            _logger.Information(WalletLoggers.SaveLoyaltyRewardWallet_Execution_Completed_In_service);
            return rewardWallet;
        }

        private async Task LoyaltyInsertion(Guid customerId, RewardWallet rewardWallet, decimal? conversionAmount, LoyaltyAccountEntity loyaltyAccount, TransactionEntity txn)
        {
            var ledger = new LoyaltyLedgerEntity
            {
                Id = Guid.NewGuid(),
                AccountId = loyaltyAccount.Id,
                TransactionId = txn.Id,
                CurrencyCode = rewardWallet.Coin,
                Amount = conversionAmount,
                Source = rewardWallet.SourceWallet,
                SourceId = customerId,
                SourceType = rewardWallet.SourceType ?? "Reward",
                Status = "Approved",
                CreatedDate = DateTime.UtcNow
            };
            rewardWallet.SourceType = ledger.SourceType;
            _walletContext.loyaltyLedgerEntities.Add(ledger);
            _logger.Information(WalletLoggers.LoyaltyInsertion_Execution_Completed_In_service);
            await _walletContext.SaveChangesAsync();
        }

        private async Task<TransactionEntity> TransactionInsertion(Guid customerId, RewardWallet rewardWallet, decimal? conversionAmount, CustomerWalletEntity customerWallet)
        {
            var txn = new TransactionEntity
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                CustomerWalletId = customerWallet.Id,
                TxWallet = rewardWallet.SourceWallet,
                Amount = conversionAmount,
                CreatedDate = DateTime.UtcNow,
                Network = rewardWallet.Network,
                TxDate = DateTime.UtcNow,
                TxSource = "Rewards",
                TxType = "Redeem",
                Status = RecordStatus.Active,
                State = "Approved",
                AdminState = "Approved",
                TxId = GenerateTransactionCode("D"),
                TotalComission = 0,
            };
            _walletContext.transactionEntities.Add(txn);
            await _walletContext.SaveChangesAsync();
            _logger.Information(WalletLoggers.TransactionInsertion_Execution_Completed_In_service);
            return txn;
        }

        #region DashBoardGrphs
        public async Task<List<Dashboard>> Dashboardkpi()
        {
            _logger.Verbose(WalletLoggers.DashboardkpiCalledInService);
            _logger.Debug(WalletLoggers.DashboardkpiRetrievingInService);
            List<Dashboard> lstdashboardKPIVMs = new List<Dashboard>();
            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            {
                using (var command = new SqlCommand("[dbo].[GetTotalAmountAndCustomerCount]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Type", SqlDbType.VarChar) { Value = "Exchange" });
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            //    var krakenBalance = ExchangeBalance("fireblocks");//need change
                            //    var krakenGasBalance = await GasStationBalance("fireblocks");


                            //   var krakenBalance = DashboardFBTotalBalance();//need change
                            lstdashboardKPIVMs = new List<Dashboard>()
                                    {
                                        new Dashboard()
                                        {
                                            Name = "Total Crypto Balance",
                                            Value =SetFiat( reader["CryptoBalanceInUSD"] != DBNull.Value ? Convert.ToDecimal(reader["CryptoBalanceInUSD"]) : 0),
                                            IsCount = false
                                        },
                                        new Dashboard()
                                        {
                                            Name = "Total Fiat Balance",
                                           Value =SetFiat( reader["FiatBalanceInUSD"] != DBNull.Value ? Convert.ToDecimal(reader["FiatBalanceInUSD"]) : 0),
                                            IsCount = false
                                        },
                                        //new Dashboard()
                                        //{
                                        //    Name = "Custodian",
                                        //    Value =SetFiat(krakenBalance.Amount),
                                        //  IsCount = false
                                        //},
                                        //  new Dashboard()
                                        //{
                                        //    Name = "Gas Balance",
                                        //    Value =SetFiat(krakenGasBalance.Amount),
                                        //  IsCount = false
                                        //}
                                        //new Dashboard()
                                        //{
                                        //    Name = "Total Balance",
                                        //    Value = SetFiat( reader["TotalBalanceInUSD"] != DBNull.Value ? Convert.ToDecimal(reader["TotalBalanceInUSD"]) : 0),
                                        //    IsCount = false
                                        //}
                                    };
                        }
                    }
                }
            }

            _logger.Information(WalletLoggers.DashboardkpiMethodExecutionCompleted);
            return lstdashboardKPIVMs;
        }



        public async Task<List<FireblocksGasStation>> GasBalances()
        {

            List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration ?? "[]") ?? new List<AdminSweepAddress>();
            List<FireblocksGasStation> lstGastation = new List<FireblocksGasStation>();
            foreach (var config in adminSweepAddresses.Where(a => a.AddressType == "GasStation"))
            {
                FireblocksGasStation gasStation = new FireblocksGasStation();
                gasStation.Token = config.NetWork;
                var token = "Bearer ";
                var client = new RestClient(CommonConnection.IntegrationURL + $"Fireblocks/GetAccountBalance?vaultAccountId={(config.VaultId)}/*&wallet={config.NetworkId}*/");
                var request = new RestRequest();
                request.Method = Method.Get;
                request.AddHeader("authorization", token);
                RestResponse response = await client.ExecuteAsync(request);
                var afterslachremove = response.Content != null ? response.Content.Replace(@"\", "") : string.Empty;
                afterslachremove = afterslachremove.Substring(1, afterslachremove.Length - 2);
                JObject jsonObject = JObject.Parse(afterslachremove);
                // var fbEstimatedFee = JsonConvert.DeserializeObject<FireblocksGasStationResponse>(jsonObject.ToString());
                var jObject = JObject.Parse(jsonObject.ToString());

                decimal balance = 0m;
                string symbol = "";
                int decimals = 0;
                var assets = jObject["assets"];
                if (assets != null && assets is JArray assetArray && assetArray.Count > 0)
                {
                    var firstAsset = assetArray[0];
                    symbol = firstAsset["symbol"]?.ToString();
                    decimals = firstAsset["decimals"] != null ? Convert.ToInt32(firstAsset["decimals"]) : 0;

                    var rawBalance = firstAsset["balance"]?.ToString();
                    if (!string.IsNullOrEmpty(rawBalance))
                    {

                        balance = Convert.ToDecimal(rawBalance) / (decimal)Math.Pow(10, decimals);
                    }
                }
                else if (jObject["balance"] != null)
                {
                    balance = Convert.ToDecimal(jObject["balance"]);
                }
                else if (jObject["result"]?["balance"] != null)
                {
                    balance = Convert.ToDecimal(jObject["result"]["balance"]);
                }
                //   gasStation.GasBalance = fbEstimatedFee?.Balance != null ? SetCrypto(Convert.ToDecimal(fbEstimatedFee.Balance)) : 0m;
                gasStation.GasBalance = SetCrypto(balance);
                gasStation.Currency = config.Coin;
                lstGastation.Add(gasStation);
            }
            return lstGastation;
        }


        public KrakenModel ExchangeBalance(string provider)
        {
            try
            {
                _logger.Information(DashBoardLoggers.BuySellExchangeRequestMessageForExchangeBalance);

                KrakenModel krakenModel = new KrakenModel();
                PollySharpService _pollySharpService = new PollySharpService(_logger);

                List<AdminSweepAddress> adminSweepAddresses =
                    JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration ?? "[]")
                    ?? new List<AdminSweepAddress>();

                var gasStationConfig = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "CardCollectionVault");
                var data = _pollySharpService.GetMethod(CommonConnection.IntegrationURL,
                    CommonConnection.SubUrl + "Fireblocks/GetAccountBalance?vaultAccountId=" + gasStationConfig.VaultId).Result;

                if (!string.IsNullOrEmpty(data))
                {
                    JObject jObject = JObject.Parse(data);

                    // Deserialize assets
                    if (jObject["assets"] != null)
                    {
                        krakenModel.Assets = jObject["assets"].ToObject<List<FireblocksAsset>>();

                        // Compute total Amount in USD
                        foreach (var asset in krakenModel.Assets)
                        {
                            if (decimal.TryParse(asset.Balance, out decimal bal) && bal > 0)
                            {
                                // e.g., "USDT_ERC20" → "USDT"
                                string symbol = asset.Id.Contains("_") ? asset.Id.Split('_')[0] : asset.Id;
                                krakenModel.Amount += GetCryptoInCurrency(symbol, "USD", bal);
                            }
                        }
                        krakenModel.Amount = SetCrypto(krakenModel.Amount);
                    }

                    return krakenModel;
                }

                return new KrakenModel { Amount = 0, Assets = new List<FireblocksAsset>() };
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




        public async Task<KrakenModel> GasStationBalance(string provider)
        {
            KrakenModel krakenModel = new KrakenModel
            {
                Amount = 0,
                Assets = new List<FireblocksAsset>()
            };

            try
            {
                _logger.Information(DashBoardLoggers.BuySellExchangeRequestMessageForExchangeBalance);

                PollySharpService _pollySharpService = new PollySharpService(_logger);

                // Deserialize gas station configs dynamically
                List<AdminSweepAddress> gasStationConfigs = JsonConvert
                    .DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration ?? "[]")
                    ?.Where(a => a.AddressType == "GasStation")
                    .ToList() ?? new List<AdminSweepAddress>();

                if (!gasStationConfigs.Any())
                    return krakenModel; // No gas stations configured, return zero


                foreach (var config in gasStationConfigs)
                {
                    decimal balance = 0m;

                    FireblocksAsset asset = new FireblocksAsset
                    {
                        Id = config.Coin,
                        Balance = "0"
                    };

                    try
                    {
                        // Call Fireblocks API for this vault (all coins)
                        var response = await _pollySharpService.GetMethod(
                            CommonConnection.IntegrationURL,
                            CommonConnection.SubUrl + $"Fireblocks/GetAccountBalance?vaultAccountId={config.VaultId}");

                        if (!string.IsNullOrEmpty(response))
                        {
                            JObject jsonObject = JObject.Parse(response);
                            var assetsToken = jsonObject["assets"];

                            if (assetsToken != null && assetsToken is JArray assetArray && assetArray.Count > 0)
                            {
                                // Find the asset for this coin
                                var coinAsset = assetArray.FirstOrDefault(a => a["id"]?.ToString().Contains(config.Coin) == true);
                                if (coinAsset != null)
                                {
                                    asset = coinAsset.ToObject<FireblocksAsset>() ?? asset;

                                    // Safely parse balance
                                    if (!string.IsNullOrEmpty(asset.Balance))
                                    {
                                        if (!decimal.TryParse(asset.Balance, NumberStyles.Any, CultureInfo.InvariantCulture, out balance))
                                            balance = 0m;
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {

                        balance = 0m;
                    }

                    krakenModel.Assets.Add(asset);

                    // Convert coin balance to USD
                    try
                    {
                        var converted = await CurrencyConverters(config.Coin, "USD", balance);
                        krakenModel.Amount += converted ?? 0m;
                    }
                    catch
                    {
                        krakenModel.Amount += 0m;
                    }
                }

                krakenModel.Amount = SetCrypto(krakenModel.Amount);

                return krakenModel;
            }
            catch (Exception ex)
            {
                _logger.Error(DashBoardLoggers.ErrorOccurredInDashboardkpi, ex, new { ErrorCode = ErrorCode.Dashboard });

                return new KrakenModel
                {
                    Amount = 0,
                    Assets = new List<FireblocksAsset>()
                };
            }
        }

        private async Task<decimal?> CurrencyConverters(string fromCurrency, string toCurrency, decimal? amount)
        {
            try
            {
                if (fromCurrency.Equals(toCurrency, StringComparison.OrdinalIgnoreCase))
                    return amount;

                var rate = await _walletContext.ExchangeApiRatesEntities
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


        private decimal GetCryptoInCurrency(string coin, string currency, decimal cryptoAmount)
        {
            PollySharpService _pollySharpService = new PollySharpService(_logger);
            string rate = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "api/Ticker/Kraken.Public.GetCryptoToFiatTickerValue?price=" + cryptoAmount + "&from=" + coin + "&to=" + currency + "").Result;

            return Convert.ToDecimal(rate);
        }

        public async Task<FiatBarGraphBalance> FiatBalancesBarGraph()
        {
            _logger.Verbose(WalletLoggers.FiatBalancesBarGraphCalledInService);
            _logger.Debug(WalletLoggers.FiatBalancesBarGraphRetrievingInService);

            var fiatBarGraphBalanceModel = new FiatBarGraphBalance
            {
                Currencies = new List<Currencies>()
            };

            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand("[dbo].[GetBalancesByTypeAndYear]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@type", "wallets");
                    command.Parameters.AddWithValue("@network", "fiat");

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var currencyColors = new Dictionary<string, string>
                {
                    { "EUR", "#504E63" },
                    { "USD", "#D6F0FF" },
                    { "CHF", "#FFD8A9" },
                    { "GBP", "#E6BEFF" }
                    // Add more as needed
                };

                        var currencyDataList = new List<CurrenciesData>();

                        while (await reader.ReadAsync())
                        {
                            var currencyName = reader["currency"]?.ToString();
                            var totalBalanceInUSD = reader["TotalBalanceInUSD"] != DBNull.Value
                                ? Convert.ToDecimal(reader["TotalBalanceInUSD"])
                                : 0;

                            var color = currencyColors.ContainsKey(currencyName) ? currencyColors[currencyName] : "#000000";

                            currencyDataList.Add(new CurrenciesData
                            {
                                Name = currencyName,
                                Color = color,
                                Y = SetFiat(totalBalanceInUSD)
                            });
                        }

                        if (currencyDataList.Any())
                        {
                            fiatBarGraphBalanceModel.Currencies.Add(new Currencies
                            {
                                Name = "Fiat Currencies",
                                ColorByPoint = false,
                                Data = currencyDataList
                            });
                        }
                    }
                }
            }

            _logger.Information(WalletLoggers.FiatBalancesBarGraphMethodExecutionCompleted);
            return fiatBarGraphBalanceModel;
        }

        public async Task<PieChartBalances> CryptoBalancesPieChart()
        {
            _logger.Verbose(WalletLoggers.CryptoBalancesPieChartCalledInService);
            _logger.Debug(WalletLoggers.CryptoBalancesPieChartRetrievingInService);
            var pieChartBalancesModel = new PieChartBalances
            {
                Currencies = new List<Currencies>()
            };

            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand("[dbo].[GetBalancesByTypeAndYear]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@type", "exchange");
                    command.Parameters.AddWithValue("@network", "crypto");

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var dataModels = new List<CurrenciesData>();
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
                            if (currencyName == null)
                            {
                                _logger.Warning(WalletLoggers.InvalidcurrencyInCryptoBalancesPieChart);
                            }
                            // Retrieve the color from the dictionary, or use a default color if not found
                            var color = currencyColors.ContainsKey(currencyName) ? currencyColors[currencyName] : "#000000"; // default to black
                            dataModels.Add(new CurrenciesData
                            {
                                Name = currencyName,
                                Color = color,
                                Y = SetFiat(totalBalanceInUSD)
                            });
                        }

                        pieChartBalancesModel.Currencies.Add(new Currencies
                        {
                            Name = "Crypto Currencies",
                            ColorByPoint = false,
                            Data = dataModels
                        });
                    }
                }

                _logger.Information(WalletLoggers.CryptoBalancesPieChartMethodExecutionCompleted);
            }

            return pieChartBalancesModel;
        }

        public async Task<TransactionsGraph> ValutsTransactionsLineGraph(string year)
        {



            _logger.Verbose(WalletLoggers.TransactionsLineGraphCalledInService, year);
            _logger.Debug(WalletLoggers.TransactionsLineGraphRetrievingInService, year);
            var transactionsGraphModel = new TransactionsGraph
            {
                TransactionsModels = new List<TransactionType>()
            };

            using (var connection = new SqlConnection(CommonConnection.DBConnection))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("[dbo].[GetMonthlyTransactionSummaryWithUSDConversion]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TxSource", "Wallets");  // Should be consistent with SQL!
                    command.Parameters.AddWithValue("@Year", int.Parse(year));

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var results = new List<dynamic>();
                        while (await reader.ReadAsync())
                        {
                            results.Add(new
                            {
                                Month = reader.GetInt32(reader.GetOrdinal("Month")),
                                TxType = reader.IsDBNull(reader.GetOrdinal("TxType")) ? " " : reader.GetString(reader.GetOrdinal("TxType")),
                                TotalAmountInUSD = reader.GetDecimal(reader.GetOrdinal("TotalAmountInUSD"))
                            });
                        }

                        // Group data for charting logic:
                        var depositData = results
                            .Where(r => r.TxType == "Deposit")
                            .OrderBy(r => r.Month)
                            .Select(r => new WeeklyTransactions
                            {
                                Name = MonthName(r.Month),                   // Helper function to get month name
                                YAxis = (double)r.TotalAmountInUSD,
                                Color = "#71D875"                            // Use color mapping if desired
                            }).ToList();

                        var withdrawData = results
                            .Where(r => r.TxType == "Withdraw")
                            .OrderBy(r => r.Month)
                            .Select(r => new WeeklyTransactions
                            {
                                Name = MonthName(r.Month),
                                YAxis = (double)r.TotalAmountInUSD,
                                Color = "#E6BEFF"
                            }).ToList();

                        transactionsGraphModel.TransactionsModels = new List<TransactionType>
            {
                new TransactionType
                {
                    Name = "Deposit",
                    ColorByPoint = false,
                    Color = "#71D875",
                    Data = depositData
                },
                new TransactionType
                {
                    Name = "Withdraw",
                    ColorByPoint = false,
                    Color = "#E6BEFF",
                    Data = withdrawData
                }
            };
                    }
                }
            }

            _logger.Information(WalletLoggers.TransactionsLineGraphMethodExecutionCompleted);
            return transactionsGraphModel;

        }

        private string MonthName(int month)
        {
            // Ensure month is valid (1-12)
            if (month < 1 || month > 12)
                throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");

            return System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
        }

        public async Task<DepositFiatState?> PayOutFiat(DepositFiatState depositFiatStateChange, string action)
        {
            if (depositFiatStateChange == null)
                throw new ArgumentNullException(nameof(depositFiatStateChange));

            var transaction = await _walletContext.transactionEntities
                .FirstOrDefaultAsync(x => x.Id == depositFiatStateChange.Id);

            if (transaction == null)
                throw new DomainException("Transaction not found.");

            decimal amount = transaction.Volume ?? 0;
            var cases = await _walletContext.caseEntity.Where(c => c.TypeId == depositFiatStateChange.Id).ToListAsync();
            if (cases.Any(x => x.State != "Approved"))
            {
                throw new DomainException(WalletLoggers.Cases_Not_Approved);
            }
            var payee = await _walletContext.PayeeAccountEntities
                .FirstOrDefaultAsync(x => x.CustomerId == transaction.CustomerId && x.Id == transaction.PayReceiveABId);

            if (payee == null)
                throw new DomainException("Payee not found.");

            if (payee.WhiteListState != "Approved" && payee.IsCoolingPeriod == true)
            {
                throw new DomainException("Payee approval is pending, and the cooling period is not yet complete.");
            }

            if (depositFiatStateChange.State?.ToLower() == "approved")
            {
                var approvalConfig = JsonConvert.DeserializeObject<TransactionApprovalProcessConfig>(CommonConnection.AdminTransactionApprovals);

                if (action.ToLower() == "payout fiat")
                {

                    if (approvalConfig?.Payment_Payout_Fiat_Requires_Admin_Approval == true)
                    {
                        if (CommonConnection.IsSandbox == "false")
                        {

                            var payoutRequest = new PaymentState
                            {
                                Id = depositFiatStateChange.Id,
                                State = depositFiatStateChange.State,
                                ModifiedBy = depositFiatStateChange.ModifiedBy,
                                Metadata = depositFiatStateChange.Metadata
                            };
                            var apiUrl = $"{_configuration.GetSection("PaymentUrl").Value}/api/v1/admin/payout/fiat/state?action={action}&isadmin=false";
                            var client = new RestClient(apiUrl);
                            var request = new RestRequest { Method = Method.Put };

                            request.AddHeader("Content-Type", "application/json");
                            request.AddJsonBody(payoutRequest);

                            var response = await client.ExecuteAsync(request);

                            if (!response.IsSuccessful)
                            {
                                _logger.Error($"PayOutFiat API call failed: {response.StatusCode} - {response.Content}");
                                transaction.ModifiedDate = DateTime.UtcNow;
                                transaction.ModifiedBy = depositFiatStateChange.ModifiedBy;
                                transaction.AdminState = depositFiatStateChange.State;
                                _walletContext.transactionEntities.Update(transaction);
                                await _walletContext.SaveChangesAsync();

                                return null;
                            }

                            var payoutResult = JsonConvert.DeserializeObject<DepositFiatState>(response.Content);
                            if (payoutResult == null)
                                throw new DomainException("Invalid API response.");

                            _logger.Verbose(WalletLoggers.FiatWithdrawStatechangeExecutionCompleted);
                            UpdateWithdrawActivity(depositFiatStateChange.Id, depositFiatStateChange.State, "WithdrawFiat");

                            await _walletContext.SaveChangesAsync();


                        }
                        else
                        {
                            transaction.ModifiedBy = depositFiatStateChange.ModifiedBy;
                            transaction.State = depositFiatStateChange.State;
                            transaction.AdminState = depositFiatStateChange.State;
                            _walletContext.transactionEntities.Update(transaction);
                            await _walletContext.SaveChangesAsync();
                            var totalReferalAmount = transaction.TotalReferelAmount ?? 0;
                            if (transaction.ReferenceLevels != null && totalReferalAmount > 0 && transaction.State.ToLower() == "approved")
                            {
                                var json = string.Empty;
                                CustomerLevelBonusDto customerLevelBonus = new();
                                customerLevelBonus.TransactionId = transaction.Id;
                                customerLevelBonus.CustomerId = transaction.CustomerId.Value;

                                json = JsonConvert.SerializeObject(customerLevelBonus);

                                SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);

                                await senders.SendMessage(customerLevelBonus);
                            }
                        }
                    }
                }

                else if (action.ToLower() == "payout crypto")
                {
                    if (approvalConfig?.Payment_Payout_Crypto_Requires_Admin_Approval == true)
                    {
                        if (CommonConnection.IsSandbox == "false")
                        {
                            var payoutRequest = new PaymentState
                            {
                                Id = depositFiatStateChange.Id,
                                State = depositFiatStateChange.State,
                                ModifiedBy = depositFiatStateChange.ModifiedBy,
                                Metadata = depositFiatStateChange.Metadata
                            };
                            var apiUrl = $"{_configuration.GetSection("PaymentUrl").Value}/api/v1/admin/payout/fiat/state?action={action}";
                            var client = new RestClient(apiUrl);
                            var request = new RestRequest { Method = Method.Put };

                            request.AddHeader("Content-Type", "application/json");
                            request.AddJsonBody(payoutRequest);

                            var response = await client.ExecuteAsync(request);

                            if (!response.IsSuccessful)
                            {
                                _logger.Error($"PayOutFiat API call failed: {response.StatusCode} - {response.Content}");
                                transaction.ModifiedDate = DateTime.UtcNow;
                                transaction.ModifiedBy = depositFiatStateChange.ModifiedBy;
                                transaction.AdminState = depositFiatStateChange.State;
                                _walletContext.transactionEntities.Update(transaction);
                                await _walletContext.SaveChangesAsync();

                                return null;
                            }

                            var payoutResult = JsonConvert.DeserializeObject<DepositFiatState>(response.Content);
                            if (payoutResult == null)
                                throw new DomainException("Invalid API response.");

                            _logger.Verbose(WalletLoggers.FiatWithdrawStatechangeExecutionCompleted);
                            UpdateWithdrawActivity(depositFiatStateChange.Id, depositFiatStateChange.State, "WithdrawFiat");

                            await _walletContext.SaveChangesAsync();


                        }
                        else
                        {
                            transaction.ModifiedBy = depositFiatStateChange.ModifiedBy;
                            transaction.State = depositFiatStateChange.State;
                            transaction.AdminState = depositFiatStateChange.State;
                            _walletContext.transactionEntities.Update(transaction);
                            await _walletContext.SaveChangesAsync();

                            var totalReferalAmount = transaction.TotalReferelAmount ?? 0;
                            if (transaction.ReferenceLevels != null && totalReferalAmount > 0 && transaction.State.ToLower() == "approved")
                            {
                                var json = string.Empty;
                                CustomerLevelBonusDto customerLevelBonus = new();
                                customerLevelBonus.TransactionId = transaction.Id;
                                customerLevelBonus.CustomerId = transaction.CustomerId.Value;

                                json = JsonConvert.SerializeObject(customerLevelBonus);

                                SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);

                                await senders.SendMessage(customerLevelBonus);
                            }
                        }
                    }
                }
                string notificationMessage = string.Empty;
                string formattedAmount = string.Format("{0:N0}", transaction.Volume ?? 0);
                if (transaction.State.Equals("Approved", StringComparison.OrdinalIgnoreCase))
                {
                    notificationMessage = $"Your {action} of {formattedAmount} has been approved.";
                }
                else if (transaction.State.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    notificationMessage = $"Your {action} of {formattedAmount} has been rejected.";
                }

                if (!string.IsNullOrEmpty(notificationMessage))
                {
                    var formataction = (action.ToLower() == "payout fiat" ? "PayOut Fiat" : "PayOut Crypto");
                    Nofitications.SendNofitications(transaction.CustomerId!.Value, formataction, notificationMessage, WalletConstant.Payments, "");
                }
                if (!string.IsNullOrEmpty(notificationMessage))
                {
                    var formataction = (action.ToLower() == "payout fiat" ? "payoutfiat" : "payoutcrypto");
                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId!.Value, "payout", formataction, transaction.State, _configuration, _logger);
                }
            }
            else if (depositFiatStateChange.State?.ToLower() == "pending")
            {

                transaction.ModifiedDate = DateTime.UtcNow;
                transaction.ModifiedBy = depositFiatStateChange.ModifiedBy;
                transaction.AdminState = depositFiatStateChange.State;
                transaction.State = depositFiatStateChange.State;
                _walletContext.transactionEntities.Update(transaction);
            }
            else
            {
                await TransactionRejected(depositFiatStateChange, transaction);
                string formattedAmount = string.Format("{0:N0}", transaction.Volume ?? 0);
                var notificationMessage = $"Your {action} of {formattedAmount} has been rejected.";
                var formataction = (action.ToLower() == "payout fiat" ? "PayOut Fiat" : "PayOut Crypto");
                Nofitications.SendNofitications(transaction.CustomerId!.Value, formataction, notificationMessage, WalletConstant.Payments, "Customer");
                if (!string.IsNullOrEmpty(notificationMessage))
                {
                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId!.Value, "payout", formataction, transaction.State, _configuration, _logger);
                }
            }
            await _walletContext.SaveChangesAsync();
            return depositFiatStateChange;
        }


        public async Task<string> ChangeDepositFiatState(DepositFiatState depositFiatState)
        {
            var transaction = await _walletContext.transactionEntities
                .FirstOrDefaultAsync(x => x.Id == depositFiatState.Id);

            if (transaction == null)
                throw new DomainException($"Transaction with ID {depositFiatState.Id} not found.");

            if (!string.Equals(transaction.TxType, "deposit", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(transaction.TxSubType, "fiat", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(transaction.TxSource, "Wallets", StringComparison.OrdinalIgnoreCase))
                throw new DomainException(
                    $"Only 'Wallet' + 'deposit' + 'fiat' transactions can change state. Found TxSource='{transaction.TxSource}', TxType='{transaction.TxType}',TxSubType={transaction.TxSubType}.");

            if (string.Equals(transaction.State, WalletConstant.Approved, StringComparison.OrdinalIgnoreCase)
                || string.Equals(transaction.State, WalletConstant.Dismissed, StringComparison.OrdinalIgnoreCase))
                throw new DomainException("Only submitted or pending records have their state change");

            var inputState = depositFiatState.State?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(inputState))
                throw new DomainException("State is required.");

            switch (depositFiatState.State?.ToLower())
            {
                case "allocate":

                    if (transaction.CustomerId != null && transaction.CustomerId != Guid.Empty)
                        return $"Transaction {transaction.Id} is already allocated to CustomerId {transaction.CustomerId}.";

                    if (depositFiatState.CustomerId == null || depositFiatState.CustomerId == Guid.Empty)
                        throw new DomainException("CustomerId is required to allocate this transaction.");

                    var customer = await _walletContext.customerEntities.FirstOrDefaultAsync(x => x.Id == depositFiatState.CustomerId);

                    var customerWallet = await _walletContext.customerWalletEntities.FirstOrDefaultAsync(x => x.CustomerId == customer.Id && x.Currency == transaction.TxWallet && x.Provider == "Exchange");

                    if (customerWallet == null)
                        throw new DomainException($"Customer wallet (currency '{transaction.TxWallet}', provider 'Exchange') not found.");

                    var customerWalletMaster = await _walletContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == customerWallet.WalletId);

                    if (customerWalletMaster == null)
                        throw new DomainException($"Customer wallet master (currency '{transaction.TxWallet}', provider 'Exchange') not found.");

                    var commissions = _newCommissionCalculation.NewCalculateComission(customer.IsCustomCommission, customer.MemberShipType, customer.ReferralValue, customer.Id, customerWallet.ProductId.Value, customer.ReferralPercentage, Convert.ToDecimal(transaction.Volume), customer.AccountType, customer.AffiliateReferralCode, customer.ReferralCode, WalletConstant.WITHDRAWFIAT);

                    transaction.State = WalletConstant.Approved;
                    transaction.AdminState = WalletConstant.Approved;
                    transaction.CustomerId = depositFiatState.CustomerId;
                    transaction.CustomerWalletId = customerWallet.Id;
                    transaction.Before = customerWallet.Amount;
                    transaction.After = customerWallet.Amount + transaction.Amount;
                    transaction.CustomerId = depositFiatState.CustomerId;
                    transaction.Fee = commissions.CommissionValue;
                    transaction.TotalComission = commissions.TotalComission;
                    transaction.Comission = commissions.CommissionValue;
                    transaction.FlatFee = commissions.FlatFee;
                    transaction.Profit = commissions.Profit;
                    transaction.CompanyProfit = commissions.CompanyProfit;
                    transaction.CommissionJson = commissions.CommissionJson;

                    customerWallet.Amount += transaction.Amount;
                    customerWalletMaster.Available += transaction.Amount;
                    _walletContext.customerWalletEntities.Update(customerWallet);
                    _walletContext.customerWalletMasters.Update(customerWalletMaster);
                    Nofitications.SendNofitications(transaction.CustomerId ?? Guid.Empty, WalletConstant.DepositFiat, $"Your {transaction.TxType.ToLower()} of {transaction.Amount} {transaction.TxWallet} {WalletConstant.hasbeensuccessfullySubmitted}", WalletConstant.Exchange);

                    EmailNotifications.NotificationServiceBus(transaction.Id, transaction.CustomerId.Value, "Transaction", "DepositFiat", transaction.State, _configuration, _logger);
                    break;

                case "dismiss":
                    transaction.State = WalletConstant.Dismissed;
                    transaction.AdminState = WalletConstant.Dismissed;
                    break;

                default:
                    throw new DomainException($"Unsupported deposit fiat state: {depositFiatState.State}");
            }

            transaction.ModifiedBy = depositFiatState.ModifiedBy;
            transaction.ModifiedDate = DateTime.UtcNow;

            _walletContext.transactionEntities.Update(transaction);
            await _walletContext.SaveChangesAsync();

            return $"{depositFiatState.State} Succussfully!.";
        }
        #endregion


        public async Task<string> TwoFactorAuthenticationURL(Guid customerId, WithdrawTranscation transactionViewModel)
        {
            var customerData = await _walletContext.customerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
            if (customerData == null)
            {
                throw new DomainException("Customer was not found");
            }
            string formattedUserId = "auth0|" + customerData.UserId.ToString();
            var simulatedUser = GetSimulatedAuthenticatedUser(formattedUserId);
            string auth0URL = InitiateMfaChallenge_Console(simulatedUser, customerData.Id, transactionViewModel);
            return auth0URL;
        }

        private static ClaimsPrincipal GetSimulatedAuthenticatedUser(string Userid)
        {
            var claims = new List<Claim>
             {
                 new Claim(ClaimTypes.NameIdentifier,  Userid),
             };
            var identity = new ClaimsIdentity(claims, "simulatedAuth");
            return new ClaimsPrincipal(identity);
        }

        public string InitiateMfaChallenge_Console(ClaimsPrincipal user, Guid CustomerId, WithdrawTranscation transactionViewModel)
        {
            var auth0Domain = CommonConnection.Authority;
            var clientId = CommonConnection.Auth02FAclient_id;
            var backendCallbackUrl = CommonConnection.ExchangaAPIURL + "/api/TwoFactorAuthenticationCodeState";
            var state = Guid.NewGuid().ToString();
            var acrValues = "http://schemas.openid.net/pape/policies/2007/06/multi-factor";
            var authUrl = $"{auth0Domain}authorize?" +
                          $"response_type=code" +
                          $"&client_id={clientId}" +
                          $"&redirect_uri={Uri.EscapeDataString(backendCallbackUrl)}" +
                          $"&scope={Uri.EscapeDataString("openid profile email")}" +
                          $"&acr_values={Uri.EscapeDataString(acrValues)}" +
                          $"&state={state}";
            transactionViewModel.CreatedBy = transactionViewModel.CreatedBy != null ? AesEncryptDecrypt.DecryptString(transactionViewModel.CreatedBy) : null;
            WithdrawTransactions withdrawTransactionsEntity = new();
            withdrawTransactionsEntity.Id = Guid.NewGuid();
            withdrawTransactionsEntity.CustomerId = CustomerId;
            withdrawTransactionsEntity.TransactionId = Guid.Parse(state);
            withdrawTransactionsEntity.PayLoad = JsonConvert.SerializeObject(transactionViewModel);
            withdrawTransactionsEntity.CreatedDate = DateTime.UtcNow;
            withdrawTransactionsEntity.CreatedBy = transactionViewModel.CreatedBy;
            withdrawTransactionsEntity.Status = 2;
            _walletContext.WithdrawTransactions.Add(withdrawTransactionsEntity);
            _walletContext.SaveChanges();
            return authUrl;
        }


        public async Task<bool?> TwoFactorAuthenticationURLCode(string Code, string State)
        {
            var withdrawtransaction2faData = _walletContext.WithdrawTransactions.Where(a => a.TransactionId == Guid.Parse(State)).FirstOrDefault();
            if (withdrawtransaction2faData != null)
            {

                var customerData = await _walletContext.customerEntities.Where(a => a.Id == withdrawtransaction2faData.CustomerId).FirstOrDefaultAsync();
                if (customerData == null)
                {
                    throw new DomainException("Customer was not found");
                }
                string formattedUserId = "auth0|" + customerData.UserId.ToString();
                var simulatedUser = GetSimulatedAuthenticatedUser(formattedUserId);
                string codeFromRedirect = Code?.Trim();
                string stateFromRedirect = State?.Trim();
                var (mfaSuccess, mfaMessage, clientStateFromCallback) = await HandleAuth0MfaCallback_Console(codeFromRedirect, stateFromRedirect, simulatedUser, withdrawtransaction2faData);
                withdrawtransaction2faData.Status = 1;
                withdrawtransaction2faData.ModifiedBy = "System";
                withdrawtransaction2faData.ModifiedDate = DateTime.UtcNow;
                _walletContext.WithdrawTransactions.Update(withdrawtransaction2faData);
                await _walletContext.SaveChangesAsync();
                return mfaSuccess;
            }
            return false;
        }

        public async Task<(bool success, string message, string clientState)> HandleAuth0MfaCallback_Console(string code, string state, ClaimsPrincipal initialUser, WithdrawTransactions withdrawTransactions2faData)
        {

            var tokenEndpoint = $"{CommonConnection.Authority}oauth/token";
            var redirectUri = CommonConnection.ExchangaAPIURL + "/api/TwoFactorAuthenticationCodeState";

            var tokenRequestBody = new Dictionary<string, string>
             {
                 { "grant_type", "authorization_code" },
                 { "client_id", CommonConnection.Auth02FAclient_id },
                 { "client_secret", CommonConnection.Auth02FAclient_secret},
                 { "code", code },
                 { "redirect_uri", redirectUri }
             };

            var tokenResponse = await _httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(tokenRequestBody));

            if (!tokenResponse.IsSuccessStatusCode)
            {
                var errorContent = await tokenResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"Token exchange failed: {tokenResponse.StatusCode} - {errorContent}");

                _logger.Information(WalletLoggers.Tokenexchangefailed, errorContent);
                return (false, "Token exchange failed.", state);

            }

            var tokenResponseContent = await tokenResponse.Content.ReadAsStringAsync();
            var tokens = JObject.Parse(tokenResponseContent);
            var idToken = tokens["id_token"]?.ToString();

            var claimsFromIdToken = ParseIdTokenClaims(idToken);
            var amrClaims = claimsFromIdToken.Where(c => c.Type == "amr").Select(c => c.Value).ToList();


            bool mfaPerformed = amrClaims.Contains("mfa") || amrClaims.Any(claim => claim == "otp" || claim == "sms" || claim == "push" || claim == "webauthn"); // Added more common MFA AMR values

            string userIdFromIdToken = claimsFromIdToken.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "sub")?.Value;
            string initialUserId = initialUser.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdFromIdToken != null)
            {
                var customerData = await _walletContext.customerEntities.Where(a => a.Id == withdrawTransactions2faData.CustomerId).FirstOrDefaultAsync();
                if (customerData != null)
                {
                    string formattedUserId = "auth0|" + customerData.UserId.ToString();
                    if (formattedUserId != userIdFromIdToken)
                    {
                        throw new DomainException("Please log in using the authorized user credentials");
                    }
                }
            }
            if (userIdFromIdToken != initialUserId)
            {
                _logger.Information(WalletLoggers.UserIDmismatchafterMFA, state);
                return (false, "User ID mismatch after MFA.", state);
            }
            if (mfaPerformed && !string.IsNullOrEmpty(initialUserId))
            {
                string withdrawData = withdrawTransactions2faData?.PayLoad;
                Crypto withdrawlRequestModel = JsonConvert.DeserializeObject<Crypto>(withdrawData);
                var transactionId = await CryptoWithdraw(withdrawlRequestModel, "Exchange", withdrawTransactions2faData.CustomerId.Value, null);
                if (transactionId != null)
                {
                    _mfaVerifiedStore[$"{initialUserId}_{state}"] = true;
                    return (true, "MFA verification successful.", transactionId);
                }
                return (true, "MFA verification successful.", state);
            }
            else
            {
                if (!amrClaims.Any()) Console.WriteLine("Note: No AMR claims found in the ID token. Ensure your Auth0 rules or actions add AMR claims after MFA.");

                _logger.Information(WalletLoggers.MFAnotverifiedoruserIDmissing, state);
                return (false, "MFA not verified or user ID missing.", state);
            }
        }


        private static IEnumerable<Claim> ParseIdTokenClaims(string idToken)
        {
            var claims = new List<Claim>();
            var payload = idToken.Split('.')[1];
            var jsonBytes = Convert.FromBase64String(AddPadding(payload));
            var json = System.Text.Encoding.UTF8.GetString(jsonBytes);
            var keyValuePairs = JObject.Parse(json);

            foreach (var kvp in keyValuePairs)
            {
                if (kvp.Value.Type == JTokenType.Array)
                {
                    foreach (var item in kvp.Value.Children())
                    {
                        claims.Add(new Claim(kvp.Key, item.ToString()));
                    }
                }
                else
                {
                    claims.Add(new Claim(kvp.Key, kvp.Value.ToString()));
                }
            }
            if (claims.Any(c => c.Type == "sub") && !claims.Any(c => c.Type == ClaimTypes.NameIdentifier))
            {
                claims.Add(new Claim(ClaimTypes.NameIdentifier, claims.First(c => c.Type == "sub").Value));
            }
            return claims;
        }


        private static string AddPadding(string base64Url)
        {
            base64Url = base64Url.Replace('-', '+').Replace('_', '/');
            while (base64Url.Length % 4 != 0)
            {
                base64Url += "=";
            }
            return base64Url;
        }

        public async Task<WalletDetails> GetAdminWallets(Guid id)
        {
            var wallet = await (from cw in _walletContext.customerWalletEntities
                                join cwm in _walletContext.customerWalletMasters
                                    on cw.WalletId equals cwm.Id
                                join customer in _walletContext.customerEntities
                                on cw.CustomerId equals customer.Id
                                where cw.Id == id
                                select new WalletDetails
                                {
                                    WalletId = cw.Id,
                                    VaultId = cw.WalletId,
                                    WalletLabel = customer.VaultAccountId,
                                    Network = cw.Network,
                                    AssetType = cw.ProductName + " (" + cw.Currency + ")",
                                    Currency = cw.Currency,
                                    AccNoOrCryptoAddress = cw.AccNoOrCryptoAddress,
                                    Status = cw.State,
                                    TotalBalanceInUsd = cwm.CustomerWalletEntities!.Sum(w => w.Amount ?? 0),
                                    CreatedDate = cw.CreatedDate,
                                    ModifiedDate = cw.ModifiedDate
                                }).FirstOrDefaultAsync();

            if (wallet == null)
            {
                _logger.Information("No wallet found for Wallet ID: {WalletId}", id);
                return null;
            }

            return wallet;
        }


        public async Task<IQueryable<CryptoWallets>> CryptoWallets(Guid customerId, string currencyType)
        {
            _logger.Information(WalletConstant.CryptoWalletsMethodStartedInWalletsService, customerId, currencyType);
            var currencies = await _walletContext.customerWalletMasters
                .Where(x => x.CustomerId == customerId && x.Type.ToLower() == currencyType.ToLower())
                .Select(x => x.CurrencyCode)
                .Distinct()
                .ToListAsync();

            var exchangeRatesDict = await _exchangeRates.GeCryproRates(currencies);

            var walletData = await (from customer in _walletContext.customerEntities
                                    join customerWalletMaster in _walletContext.customerWalletMasters on customer.Id equals customerWalletMaster.CustomerId
                                    join customerWallet in _walletContext.customerWalletEntities on customerWalletMaster.Id equals customerWallet.WalletId
                                    where customer.Id == customerId && customerWalletMaster.Type.ToLower() == currencyType.ToLower() && customerWalletMaster.Status == 1
                                    select new { customer, customerWallet, customerWalletMaster }).GroupBy(x => x.customerWallet.Currency)
                                   .Select(g => g.OrderByDescending(x => x.customerWalletMaster.CreatedDate).FirstOrDefault()).ToListAsync();

            var wallets = walletData.Select(w =>
            {
                exchangeRatesDict.TryGetValue(w.customerWallet.Currency ?? "", out var rate);
                return new CryptoWallets
                {
                    Id = w.customerWalletMaster.Id,
                    Asset = w.customerWallet.Currency,
                    //Network = w.customerWallet.Network,
                    Address = w.customerWallet.AccNoOrCryptoAddress,
                    Amount = w.customerWalletMaster.Available ?? 0,
                    AmountInBase = SetFiat((w.customerWalletMaster.Available ?? 0) * rate),
                    ModifiedDate = w.customerWallet.ModifiedDate,
                    VaultId = w.customer.VaultAccountId,
                    Status = w.customerWallet.State,
                    CreatedDate = w.customerWalletMaster.CreatedDate,
                    Image = w.customerWalletMaster.Logo
                };
            }).OrderByDescending(a => a.CreatedDate).AsQueryable();
            _logger.Information(WalletConstant.CryptoWalletsMethodCompletedInWalletsServiuce, wallets);
            return wallets;
        }


        public async Task<DepositFiatState?> DepositCrypto(DepositFiatState depositCryptoStateChnage)
        {
            try
            {

                _logger.Information(WalletConstant.DepositCrypto_Execution_started, depositCryptoStateChnage);
                _logger.Debug(WalletConstant.DepositCrypto_Execution_started, depositCryptoStateChnage);
                var transcationdata = await _walletContext.transactionEntities.Where(x => x.Id == depositCryptoStateChnage.Id).FirstOrDefaultAsync();
                var customer = await _walletContext.customerEntities.Where(x => x.Id == transcationdata.CustomerId).FirstOrDefaultAsync();
                var amlStatus = transcationdata?.AMLStatus?.ToLower();
                var newState = depositCryptoStateChnage.State?.ToLower();

                // Block only when KYT is still pending AND admin tries to approve or reject
                if (amlStatus == "pending" &&
                    (newState == "approved" || newState == "rejected"))
                {
                    throw new DomainException("KYT is pending. Complete KYT review before approving or rejecting this transaction");
                }
                if (transcationdata != null)
                {
                    if (depositCryptoStateChnage?.State?.ToLower() == "approved")
                    {
                        var custwallet = await _walletContext.customerWalletEntities.FirstOrDefaultAsync(x => x.Id == transcationdata.CustomerWalletId);
                        if (custwallet != null)
                        {
                            custwallet.Amount += transcationdata.Amount;

                            _walletContext.customerWalletEntities.Update(custwallet);

                            var custwalletMaster = await _walletContext.customerWalletMasters.FirstOrDefaultAsync(x => x.Id == custwallet.WalletId);
                            if (custwalletMaster != null)
                            {
                                custwalletMaster.Available += custwallet.Amount;
                                _walletContext.customerWalletMasters.Update(custwalletMaster);
                            }
                            _logger.Information(WalletConstant.DepositCrypto_Amount_Update_Completed);
                        }
                        transcationdata.State = "Approved";
                        transcationdata.AdminState = "Approved";
                        transcationdata.Remarks = "Deposit Completed";
                        transcationdata.ModifiedBy = depositCryptoStateChnage.ModifiedBy;
                        transcationdata.ModifiedDate = DateTime.UtcNow;
                        _walletContext.transactionEntities.Update(transcationdata);

                        CryptoSweepingEntity cryptoSweepingEntity = new();
                        var IsNativeCoin = await _walletContext.walletConfigurationsEntities.Where(a => a.WalletCode == custwallet.Currency && a.Network == custwallet.Network).Select(a => a.IsNativeCoin).FirstOrDefaultAsync();

                        //  var merchantEntity = await _walletContext.MerchantEntities.Where(c => c.CustomerId == custwallet.CustomerId).FirstOrDefaultAsync();
                        if (transcationdata != null)
                        {
                            List<AdminSweepAddress> adminSweepAddresses =
       JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSweepAddress>();
                            var sweepAddress = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "CardCollectionVault" && a.Coin.ToUpper() == transcationdata.TxWallet.ToUpper() && a.NetWork == transcationdata.Network);
                            if (sweepAddress == null)
                                throw new DomainException(TransactionConstants.SweepAddress_not_found);

                            cryptoSweepingEntity.DestinationAddress = sweepAddress.Address;
                            cryptoSweepingEntity.Id = Guid.NewGuid();
                            cryptoSweepingEntity.CustomerId = transcationdata.CustomerId;
                            cryptoSweepingEntity.TransactionId = transcationdata.Id;
                            cryptoSweepingEntity.Amount = transcationdata.Volume;
                            cryptoSweepingEntity.SourceVaultAccountId = customer?.VaultAccountId;
                            cryptoSweepingEntity.SourceAddress = transcationdata.AccNoOrCryptoAddress;
                            cryptoSweepingEntity.DestinationAddress = sweepAddress.Address;
                            cryptoSweepingEntity.DestinationVaultId = sweepAddress.VaultId;
                            cryptoSweepingEntity.WalletCode = transcationdata.TxWallet;
                            cryptoSweepingEntity.Network = transcationdata.Network;
                            cryptoSweepingEntity.CoinNetworkId = sweepAddress.NetworkId;
                            cryptoSweepingEntity.State = "Submitted";
                            cryptoSweepingEntity.CreatedDate = DateTime.UtcNow;
                            cryptoSweepingEntity.CreatedBy = transcationdata.CreatedBy;
                            cryptoSweepingEntity.Remarks = "Sweeping from " + cryptoSweepingEntity.SourceVaultAccountId + " to " + cryptoSweepingEntity.DestinationAddress;
                            cryptoSweepingEntity.IsGasFilled = IsNativeCoin != null && IsNativeCoin == true ? true : false;
                            _walletContext.cryptoSweepingEntities.Add(cryptoSweepingEntity);
                            _logger.Information(WalletConstant.Fireblockspayload_CryptoDeposit_CryptoSweepData, cryptoSweepingEntity);
                        }

                        WithdrawalGas withdrawalGas = new WithdrawalGas
                        {
                            ValutId = customer.VaultAccountId,
                            WalletAddress = custwallet.AccNoOrCryptoAddress,
                            NetWork = transcationdata.Network,
                            TransactionId = transcationdata.Id
                        };
                        await FillFisrtTimeDepositGas(withdrawalGas);

                        Nofitications.SendNofitications(transcationdata.CustomerId ?? Guid.Empty, TransactionConstants.DepositCrypto, $"Your {transcationdata.TxType.ToLower()} of {SetCrypto(transcationdata.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transcationdata.TxWallet} {TransactionConstants.hasbeensuccessfullyprocessed}", TransactionConstants.Exchange, CommonConstants.Customer);

                        EmailNotifications.NotificationServiceBus(transcationdata.Id, transcationdata.CustomerId.Value, "DepositCrypto", "DepositCrypto", transcationdata.State, _configuration, _logger);

                    }
                    else if (depositCryptoStateChnage?.State?.ToLower() == "rejected")
                    {
                        transcationdata.State = "Rejected";
                        transcationdata.AdminState = "Rejected";
                        transcationdata.Remarks = depositCryptoStateChnage.Remarks;
                        transcationdata.ModifiedBy = depositCryptoStateChnage.ModifiedBy;
                        transcationdata.ModifiedDate = DateTime.UtcNow;
                        _walletContext.transactionEntities.Update(transcationdata);
                        _logger.Information(WalletConstant.DepositCrypto_Transcation_State_Rejected);
                        Nofitications.SendNofitications(transcationdata.CustomerId ?? Guid.Empty, TransactionConstants.DepositCrypto, $"Your {transcationdata.TxType.ToLower()} of {SetCrypto(transcationdata.Amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')} {transcationdata.TxWallet} {TransactionConstants.hasbeenTransactionRejected}", TransactionConstants.Exchange, CommonConstants.Customer);

                        EmailNotifications.NotificationServiceBus(transcationdata.Id, transcationdata.CustomerId.Value, "DepositCrypto", "DepositCrypto", transcationdata.State, _configuration, _logger);
                    }
                    await _walletContext.SaveChangesAsync();
                    await customerLevelBonusServiceBus(transcationdata);



                }
                else
                {
                    throw new DomainException("AML status is  not rejected .");

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return depositCryptoStateChnage;
        }
        private async Task FillFisrtTimeDepositGas(WithdrawalGas withdrawalGas)
        {

            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value, _configuration.GetSection("fillgasfee:ServiceBusTopic").Value);
            await sender.SendMessage(withdrawalGas);
        }
        public async Task<IQueryable<CryptoWallets>> FiatWallets(Guid customerId, string currencyType)
        {
            _logger.Information(WalletConstant.FiatWalletsMethodStartedInWalletsService, customerId, currencyType);
            var currencies = await _walletContext.customerWalletEntities
               .Where(x => x.CustomerId == customerId && x.CurrencyType.ToLower() == currencyType)
               .Select(x => x.Currency)
               .Distinct()
               .ToListAsync();

            var exchangeRatesDict = await _exchangeRates.GeCryproRates(currencies);

            var walletData = await (from customer in _walletContext.customerEntities
                                    join customerWalletMaster in _walletContext.customerWalletMasters on customer.Id equals customerWalletMaster.CustomerId
                                    join customerWallet in _walletContext.customerWalletEntities on customerWalletMaster.Id equals customerWallet.WalletId
                                    where customer.Id == customerId && customerWallet.CurrencyType.ToLower() == currencyType && customerWallet.Type.ToLower() == "exchange"
                                    select new { customer, customerWallet }).ToListAsync();

            var wallets = walletData.Select(w =>
            {
                exchangeRatesDict.TryGetValue(w.customerWallet.Currency ?? "", out var rate);
                return new CryptoWallets
                {
                    Id = w.customerWallet.Id,
                    Asset = w.customerWallet.Currency,
                    Network = w.customerWallet.Network,
                    Address = w.customerWallet.AccNoOrCryptoAddress,
                    Amount = w.customerWallet.Amount ?? 0,
                    AmountInBase = w.customerWallet.Currency.ToLower() != "usd" ? SetFiat((w.customerWallet.Amount ?? 0) * rate) : w.customerWallet.Amount,
                    ModifiedDate = w.customerWallet.ModifiedDate,
                    VaultId = w.customer.VaultAccountId,
                    Status = w.customerWallet.State,
                    CreatedDate = w.customerWallet.CreatedDate,
                    Image = w.customerWallet.Logo
                };
            }).OrderByDescending(a => a.CreatedDate).AsQueryable();
            _logger.Information(WalletConstant.FiatWalletsMethodCompletedInWalletsService, wallets);
            return wallets;
        }
        public async Task<List<WalletTransactions>> GetAdminWalletTransactions(Guid id)
        {
            var transactions = await (from wallet in _walletContext.customerWalletEntities
                                      join transaction in _walletContext.transactionEntities
                                      on wallet.Id equals transaction.CustomerWalletId
                                      where transaction.CustomerWalletId == id
                                      select new WalletTransactions
                                      {
                                          TransactionId = transaction.Id,
                                          TxRef = transaction.TxRef,
                                          CreatedDate = transaction.CreatedDate,
                                          Action = transaction.Action,
                                          Amount = transaction.Amount,
                                          TxWallet = transaction.TxWallet,
                                          State = transaction.State,
                                      }).ToListAsync();
            return transactions;
        }

        public async Task<DepositFiatState?> DepositCryptoStateChange(DepositFiatState depositFiatStateChnage)
        {
            return await DepositCrypto(depositFiatStateChnage);
        }

        public async Task<DepositFiatState?> WithdrawCryptoStateChange(DepositFiatState depositFiatStateChnage, Guid customerId)
        {

            var transaction = await _walletContext.transactionEntities.Where(a => a.Id == depositFiatStateChnage.Id).FirstOrDefaultAsync();
            var amlStatus = transaction?.AMLStatus?.ToLower();
            var newState = depositFiatStateChnage.State?.ToLower();

            // Block only when KYT is still pending AND admin tries to approve or reject
            if (amlStatus == "pending" &&
                (newState == "approved" || newState == "rejected"))
            {
                throw new DomainException("KYT is pending. Complete KYT review before approving or rejecting this transaction");
            }
            if (depositFiatStateChnage.State.ToLower() == "approved")
            {

                CustomerWalletEntity? customerWallet = await _walletContext.customerWalletEntities.Where(a => a.Id == transaction.CustomerWalletId).FirstOrDefaultAsync();

                CustomerWalletMasterEntity? customerWalletMaster = await _walletContext.customerWalletMasters.Where(a => a.Id == customerWallet.WalletId).FirstOrDefaultAsync();

                ProductsEntity? productsEntity = await _walletContext.productsEntities.Where(a => a.Code == customerWallet.Currency && a.Network == customerWallet.Network &&
                 a.Id == customerWallet.ProductId).FirstOrDefaultAsync();
                List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration);
                var collectionVault = adminSweepAddresses.FirstOrDefault(a => a.AddressType == "WithdrawVault" && a.Coin.ToUpper() == productsEntity.Code.ToUpper() && a.NetWork == productsEntity.Network);


                WithdrawalGas withdrawalGas = new WithdrawalGas();

                withdrawalGas.ValutId = collectionVault.VaultId;
                withdrawalGas.WalletAddress = collectionVault.Address;
                withdrawalGas.NetWork = collectionVault.NetWork;
                withdrawalGas.TransactionId = transaction.Id;

                await withdrawfillgas(withdrawalGas);
            }
            else
            {
                await TransactionRejected(depositFiatStateChnage, transaction);
                string msg = null;

                Nofitications.SendNofitications(customerId, "Withdraw Rejected", msg, TransactionConstants.cards, "");
            }

            return depositFiatStateChnage;
        }


        #region OpenpaydCallBackFillMethod
        private async Task OpenpayWithdrawFillMethod(Guid customerId, CustomerWalletEntity? customerWalletDetails, ProductsEntity? productsEntity, TransactionEntity transactions, PayeeAccountEntity? payeeDetails)
        {
            if (productsEntity.Provider.ToLower() == "openpayd")
            {
                var paymentTypes = transactions.TxWallet.ToLower() == productsEntity.Code.ToLower() ? transactions.TxWallet : null;
                var providercustomers = await _walletContext.providerCustomersEntities.Where(x => x.CustomerId == customerId).FirstOrDefaultAsync();
                OpenpaydTransferVM transferVM = new OpenpaydTransferVM
                {
                    AccountId = customerWalletDetails.BankVAId,
                    Amount = SetFiat(transactions.Amount.Value).ToString(),
                    Description = "Checking",
                    ContactId = Guid.NewGuid().ToString(),
                    BankType = productsEntity.Provider,
                    Currency = productsEntity.Code
                };
                transferVM.AccountHolderId = providercustomers.ReferenceId;
                OpenpaydBeneficiary beneficiary = new OpenpaydBeneficiary();
                beneficiary.customerType = payeeDetails.AccountType != null ? (payeeDetails.AccountType.ToLower() == "INDIVIDUAL".ToLower()) ? "INDIVIDUAL" : "BUSINESS" : null;

                beneficiary.companyName = beneficiary.customerType.ToUpper() == "BUSINESS".ToUpper() ? payeeDetails.BeneficiaryName.Trim() : null;
                beneficiary.firstName = beneficiary.customerType.ToUpper() == "INDIVIDUAL" ? payeeDetails.FirstName.Trim() : null;
                beneficiary.lastName = beneficiary.customerType.ToUpper() == "INDIVIDUAL" ? payeeDetails.LastName.Trim() : null;
                var counrycode = await _walletContext.countryEntities.Where(x => x.Name.ToLower() == payeeDetails.BankCountry.ToLower()).Select(x => x.IsoTwo).FirstOrDefaultAsync();
                beneficiary.beneficiaryCountry = counrycode ?? "UK";
                beneficiary.bankAccountCountry = counrycode ?? "GB";
                beneficiary.beneficiaryAddressLine = payeeDetails.BankAddress;
                beneficiary.beneficiaryState = payeeDetails.State;
                beneficiary.beneficiaryCity = payeeDetails.City;
                beneficiary.companyName = payeeDetails.BankName;
                beneficiary.beneficiaryPostalCode = payeeDetails.PostalCode;
                beneficiary.iban = payeeDetails.IBAN;
                beneficiary.bic = payeeDetails.BIC;
                beneficiary.accountNumber = payeeDetails.AccNoorWalletAddress;



                if (payeeDetails.WalletCode.ToLower() == "gbp".ToLower() && !string.IsNullOrEmpty(payeeDetails.SwiftRouteBICNumber))
                {
                    RoutingCodes routingCodes = new RoutingCodes();
                    routingCodes.SORT_CODE = payeeDetails.SwiftRouteBICNumber;
                    beneficiary.routingCodes = routingCodes;
                }
                transferVM.beneficiary = beneficiary;
                TransferRespModel transactionsData = new TransferRespModel();
                FillValidationsInTransfer(transferVM);
                var TransferPayload = JsonConvert.SerializeObject(transferVM);
                var individualResponse = IntegrationPostAync(TransferPayload, "bank/OpenpaydWithdrawal");

                if (individualResponse.IsSuccessStatusCode)
                {
                    string jsonString = individualResponse.Content;
                    var res = JsonConvert.DeserializeObject<KrakenResponse>(jsonString);

                    var model = JsonConvert.DeserializeObject<OpenpaidTransactionResponse>(res.ResponseJson);
                    if (model?.TransactionId != null)
                    {
                        transactions.TransactionReferenceId = model.TransactionId;

                    }
                }
                //var result = individualResponse.Content.ToString();
            }
        }
        private void FillValidationsInTransfer(OpenpaydTransferVM model)
        {
            if (decimal.Parse(model.Amount) == 0)
            {
                throw new DomainException("Amount must not be zero");
            }
        }


        #endregion

        #region fiatpaymentlinks
        public async Task<KendoGridResult<FiatPaymentLinks>> FiatPaymentLinks(Guid customerId, string search)
        {
            _logger.Verbose(WalletConstant.FiatPaymentLink_Execution_Started, search);

            var authHeader = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].FirstOrDefault();
            string? token = !string.IsNullOrWhiteSpace(authHeader) ? authHeader.Replace("Bearer", "", StringComparison.OrdinalIgnoreCase).Trim() : null;

            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.Warning("Authorization header is missing in the incoming request.");
                return new KendoGridResult<FiatPaymentLinks>();
            }

            RestResponse response = await FillPaymentFiatRestCall(search, token);

            if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Content))
            {
                _logger.Warning("FiatPaymentLinks API call failed: {StatusCode} - {Content}", response.StatusCode, response.Content);
                return new KendoGridResult<FiatPaymentLinks>();
            }

            var result = JsonConvert.DeserializeObject<FiatPaymentLinksResponse>(response.Content!);
            List<FiatPaymentLinks> links = result?.Data ?? new List<FiatPaymentLinks>();

            if (!links.Any())
            {
                _logger.Information("No fiat payment links found for customer {CustomerId}.", customerId);
                return new KendoGridResult<FiatPaymentLinks>();
            }

            _logger.Information(WalletConstant.FiatPaymentLink_Execution_Completed);

            return new KendoGridResult<FiatPaymentLinks>
            {
                Data = links,
                Total = links.Count,
                AggregateResults = null,
                Errors = null
            };
        }

        private static async Task<RestResponse> FillPaymentFiatRestCall(string search, string token)
        {
            var client = new RestClient(CommonConnection.PaymentLink);
            var request = new RestRequest($"/api/v1/payments/payin/fiat", Method.Get);
            request.AddHeader("Authorization", $"Bearer {token}");
            request.AddHeader("Accept", "application/json");

            if (!string.IsNullOrEmpty(search))
            {
                request.AddParameter("search", search);
            }

            var response = await client.ExecuteAsync(request);
            return response;
        }


        public async Task<List<Bank>> BankDeposits(Guid customerId, string currency, string actiontype)
        {
            _logger.Verbose(WalletLoggers.Get_Banks_Execution_Started_In_service);
            var normalizedAction = actiontype?.ToUpper()?.Trim() ?? string.Empty;
            var currencyLower = currency?.ToLower() ?? string.Empty;

            var customerWallets = await _walletContext.customerWalletEntities.Where(cw => cw.CustomerId == customerId && cw.Type == normalizedAction && cw.Currency == currencyLower).ToListAsync();

            var result = customerWallets.Select(wallet =>
            {
                BankApiResponse bankDetails = null;

                if (!string.IsNullOrWhiteSpace(wallet.BankDetails))
                {
                    try
                    {
                        bankDetails = JsonConvert.DeserializeObject<BankApiResponse>(wallet.BankDetails);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"Failed to deserialize BankDetails JSON for wallet {wallet.Id}: {ex.Message}");
                    }
                }
                return new Bank
                {
                    Id = wallet.Id,
                    Name = bankDetails?.BankName,
                    Address = bankDetails != null
                        ? $"{bankDetails.BankAddress?.Line1}, {bankDetails.BankAddress?.City}, {bankDetails.BankAddress?.Country}"
                        : null,
                    AccountOrIbanNumber = bankDetails?.AccountNumber != null ? AesEncryptDecrypt.EncryptString(bankDetails.AccountNumber) : null,
                    RoutingNumber = bankDetails?.RoutingCodes?.FirstOrDefault()?.Value,
                    SwiftOrBicCode = bankDetails?.Bic,
                    AccountName = bankDetails?.AccountHolderName,
                    BeneficiaryName = bankDetails?.AccountHolderName,
                    PostalCode = bankDetails?.BankAddress?.PostalCode,
                    AccountStatus = wallet.BankStatus,
                    // Remarks = wallet.Resonforcancelation,
                    Remarks = wallet.State.ToLower() == WalletConstant.rejected ? wallet.Resonforcancelation : FiatRepublicRemaks.GetBusinessErrorMessage(wallet.Resonforcancelation)

                };
            }).ToList();

            _logger.Verbose(WalletLoggers.ExchangeFiatWalletsExecutionCompleted);
            return result;
        }

        public async Task<WalletsData?> WalletDetails(Guid customerId, Guid productId)
        {
            _logger.Verbose(WalletLoggers.WalletDetailsExecutionStartedInService, customerId, productId);

            var walletData = await (from product in _walletContext.productsEntities
                                    join customerWallet in _walletContext.customerWalletEntities
                                        on product.Id equals customerWallet.ProductId
                                    where customerWallet.CustomerId == customerId
                                       && product.Id == productId
                                    select new WalletsData
                                    {
                                        Id = customerWallet.Id,
                                        Currency = customerWallet.Currency,
                                        CurrencyType = customerWallet.CurrencyType,
                                        AccNoorCryptoAddress = customerWallet.AccNoOrCryptoAddress,
                                        AccountStatus = customerWallet.BankStatus,
                                        Logo = customerWallet.Logo,
                                    })
                                    .FirstOrDefaultAsync();

            if (walletData == null)
            {
                _logger.Warning("No wallet found for CustomerId: {CustomerId}, ProductId: {ProductId}", customerId, productId);
                return new WalletsData();
            }

            _logger.Verbose(WalletLoggers.WalletDetailsExecutionCompleted);
            return walletData;
        }

        public async Task<ProviderBalancesMasterDto> GetProviderBalances()
        {
            var activeProviders = await _walletContext.productsEntities
                .Where(p => p.Status == RecordStatus.Active)
                .Select(p => p.Provider.ToLower())
                .Distinct()
                .ToListAsync();

            bool hasAvenia = activeProviders.Contains("avenia");
            bool hasEasylink = activeProviders.Contains("easylink");

            decimal totalUsd = 0m;
            var details = new List<ProviderBalanceDetailDto>();


            if (hasAvenia)
            {
                var brl = await GetBRLBalance();

                var brlRates = await _exchangeRates.GeCryproRates(new List<string> { "BRL" }, "USD");
                decimal brlToUsd = brlRates["BRL"];

                var brlInUsd = brl.Total * brlToUsd;
                totalUsd += brlInUsd;

                foreach (var kv in brl.Coins)
                {
                    details.Add(new ProviderBalanceDetailDto
                    {
                        Currency = kv.Key.ToUpper(),
                        Provider = "Avenia",
                        Amount = kv.Value,
                        ConvertedAmount = kv.Value * brlToUsd,
                        ConvertedCurrency = "USD"
                    });
                }
            }


            if (hasEasylink)
            {
                var idrAmount = await GetIDRBalance();

                var idrRates = await _exchangeRates.GeCryproRates(new List<string> { "IDR" }, "USD");
                decimal idrToUsd = idrRates["IDR"];

                var idrInUsd = idrAmount * idrToUsd;
                totalUsd += idrInUsd;

                details.Add(new ProviderBalanceDetailDto
                {
                    Currency = "IDR",
                    Provider = "Easylink",
                    Amount = idrAmount,
                    ConvertedAmount = idrInUsd,
                    ConvertedCurrency = "USD"
                });
            }

            // Final output
            return new ProviderBalancesMasterDto
            {
                TotalUsd = totalUsd,
                Details = details   // empty if no provider found
            };
        }



        private async Task<decimal> GetIDRBalance()
        {
            string url = "api/v1/accountbalances";

            RestResponse response = await Task.Run(() =>
                FillRestAPIExecution(string.Empty, url, Method.Post)
            );

            if (!response.IsSuccessful)
                throw new Exception("Avenia API error: " + response.Content);

            var result = JsonConvert.DeserializeObject<ProviderBalanceApiResponse>(response.Content);

            return result?.Data?.Balance ?? 0;
        }


        private async Task<BrlBalances> GetBRLBalance()
        {
            string url = "api/v1/Avenia/Account/Balance";

            RestResponse response = await FillRestAPIExecution(string.Empty, url, Method.Get);

            if (!response.IsSuccessful)
                throw new Exception("Avenia BRL API error: " + response.Content);

            var result = JsonConvert.DeserializeObject<AveniaBalanceResponse>(response.Content);

            var output = new BrlBalances();
            decimal total = 0m;

            if (result?.Balances != null)
            {
                foreach (var kv in result.Balances)
                {
                    if (decimal.TryParse(kv.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var amount))
                    {
                        output.Coins[kv.Key] = amount;
                        total += amount;
                    }
                    else
                    {
                        output.Coins[kv.Key] = 0m;
                    }
                }
            }

            output.Total = total;
            return output;
        }


        private async Task<RestResponse> FillRestAPIExecution(string req, string url, Method method)
        {
            // var client = new RestClient("https://localhost:44447/" + url);
            var client = new RestClient(CommonConnection.MestaProviderBaseUrl + url);
            var request = new RestRequest();
            request.Method = method;
            if (!string.IsNullOrEmpty(req))
            {
                request.AddParameter("application/json", req, ParameterType.RequestBody);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(req);
            }
            request.AddHeader("customerToken", Customer_Token);
            RestResponse response = await client.ExecuteAsync(request);

            return response;
        }

        public async Task<List<ProviderBalanceResponse>> WalletsProviderBalances()
        {

            List<ProviderBalanceResponse> lstProviderBalanceResponses = new List<ProviderBalanceResponse>();


            var now = DateTime.UtcNow;

            // Fetch provider balance entities in a single query
            var providerBalanceEntities = await _walletContext.providerBalanceEntities.Where(x => x.ModuleName == "Wallets").ToListAsync();
            var walletConfigaration = await _walletContext.walletConfigurationsEntities.Where(a => a.Status == 1 && a.CurrencyType != null && a.CurrencyType.ToLower() == "crypto").ToListAsync();
            var rateCoins = walletConfigaration.Select(c => c.WalletCode).Distinct().ToList();
            rateCoins.Add("ETH");
            rateCoins.Add("TRX");
            rateCoins.Add("POL");
            rateCoins.Add("SOL");
            rateCoins.Add("SGD");
            rateCoins.Add("MYR");
            rateCoins.Add("BNB");

            var exchangeRatesDict = await _exchangeRates.GeCryproRates(rateCoins, CommonConnection.BaseCurrency);


            var adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration ?? "[]") ?? new List<AdminSweepAddress>();


            var grouped = await _walletContext.customerWalletEntities.Where(c => c.CurrencyType == "Crypto").GroupBy(x => new { x.Currency, x.Network }).Select(g => new
            {
                g.Key.Currency,
                g.Key.Network,
                Balance = g.Sum(x => x.Amount)
            }).ToListAsync();

            var groupedDbBalances = grouped.Select(g =>
            {
                var rate = exchangeRatesDict.TryGetValue(g.Currency, out var value) ? value : 0m;
                return new DbCoinDetail
                {
                    Coin = $"{g.Currency}({g.Network})",
                    Balance = SetCrypto(g.Balance ?? 0),
                    InBaseCurrency = rate * g.Balance
                };
            }).ToList();


            foreach (var providerBalanceEntity in providerBalanceEntities)
            {
                if (providerBalanceEntity.ProviderName == "Fireblocks-CardCollectionVault")
                {
                    var data = await ProviderBalance(exchangeRatesDict, walletConfigaration, adminSweepAddresses.FirstOrDefault(a => a.AddressType == "CardCollectionVault")?.VaultId);

                    providerBalanceEntity.ProviderBalance = SetCrypto(data.Sum(c => c.InBaseCurrency) ?? 0.0m);
                    providerBalanceEntity.DBBalance = providerBalanceEntity.DBBalance == null ? null : SetCrypto(groupedDbBalances.Sum(c => c.InBaseCurrency) ?? 0.0m);
                    providerBalanceEntity.ProviderBalanceDetails = JsonConvert.SerializeObject(data);
                    providerBalanceEntity.DBBalanceDetails = JsonConvert.SerializeObject(groupedDbBalances);
                    providerBalanceEntity.LastFetchedAt = DateTime.UtcNow;

                    _walletContext.Update(providerBalanceEntity);


                    ProviderBalanceResponse providerBalanceResponse = new ProviderBalanceResponse();
                    providerBalanceResponse.Balance = providerBalanceEntity.ProviderBalance;
                    providerBalanceResponse.DatabaseBalance = providerBalanceEntity.DBBalance == null ? null : providerBalanceEntity.DBBalance;
                    providerBalanceResponse.Name = providerBalanceEntity.ProviderName;
                    providerBalanceResponse.DatabaseDetails = JsonConvert.DeserializeObject<List<DbCoinDetail>>(providerBalanceEntity.DBBalanceDetails);
                    providerBalanceResponse.ProviderDetails = JsonConvert.DeserializeObject<List<ProviderCoinDetail>>(providerBalanceEntity.ProviderBalanceDetails);
                    providerBalanceResponse.LastFetchedDate = providerBalanceEntity.LastFetchedAt;

                    lstProviderBalanceResponses.Add(providerBalanceResponse);
                }
                if (providerBalanceEntity.ProviderName == "Fireblocks-GasStation")
                {
                    var data = await ProviderBalance(exchangeRatesDict, walletConfigaration, adminSweepAddresses.FirstOrDefault(a => a.AddressType == "GasStation")?.VaultId, true);
                    providerBalanceEntity.ProviderBalance = SetCrypto(data.Sum(c => c.InBaseCurrency) ?? 0.0m);
                    providerBalanceEntity.ProviderBalanceDetails = JsonConvert.SerializeObject(data);
                    providerBalanceEntity.LastFetchedAt = DateTime.UtcNow;

                    _walletContext.Update(providerBalanceEntity);

                    ProviderBalanceResponse providerBalanceResponse = new ProviderBalanceResponse();
                    providerBalanceResponse.Balance = providerBalanceEntity.ProviderBalance;
                    providerBalanceResponse.Name = providerBalanceEntity.ProviderName;
                    providerBalanceResponse.ProviderDetails = JsonConvert.DeserializeObject<List<ProviderCoinDetail>>(providerBalanceEntity.ProviderBalanceDetails);
                    providerBalanceResponse.LastFetchedDate = providerBalanceEntity.LastFetchedAt;

                    lstProviderBalanceResponses.Add(providerBalanceResponse);
                }
                if (providerBalanceEntity.ProviderName == "Fireblocks-WithdrawVault")
                {
                    var data = await ProviderBalance(exchangeRatesDict, walletConfigaration, adminSweepAddresses.FirstOrDefault(a => a.AddressType == "WithdrawVault")?.VaultId);
                    providerBalanceEntity.ProviderBalance = SetCrypto(data.Sum(c => c.InBaseCurrency) ?? 0.0m);
                    providerBalanceEntity.ProviderBalanceDetails = JsonConvert.SerializeObject(data);
                    providerBalanceEntity.LastFetchedAt = DateTime.UtcNow;

                    _walletContext.Update(providerBalanceEntity);

                    ProviderBalanceResponse providerBalanceResponse = new ProviderBalanceResponse();
                    providerBalanceResponse.Balance = providerBalanceEntity.ProviderBalance;
                    providerBalanceResponse.Name = providerBalanceEntity.ProviderName;
                    providerBalanceResponse.ProviderDetails = JsonConvert.DeserializeObject<List<ProviderCoinDetail>>(providerBalanceEntity.ProviderBalanceDetails);
                    providerBalanceResponse.LastFetchedDate = providerBalanceEntity.LastFetchedAt;

                    lstProviderBalanceResponses.Add(providerBalanceResponse);

                }
                if (providerBalanceEntity.ProviderName == "Narvi" && (CommonConnection.Env.ToUpper() == "STG" || CommonConnection.Env.ToUpper() == "PRD"))
                {
                    var ProviderBalanceEntity = await PooledfiatBalances(providerBalanceEntity);

                    ProviderBalanceResponse providerBalanceResponse = new ProviderBalanceResponse();
                    providerBalanceResponse.Balance = providerBalanceEntity.ProviderBalance;
                    providerBalanceResponse.DatabaseBalance = providerBalanceEntity.DBBalance;
                    providerBalanceResponse.Name = providerBalanceEntity.ProviderName;
                    providerBalanceResponse.DatabaseDetails = JsonConvert.DeserializeObject<List<DbCoinDetail>>(providerBalanceEntity.DBBalanceDetails);
                    providerBalanceResponse.ProviderDetails = JsonConvert.DeserializeObject<List<ProviderCoinDetail>>(providerBalanceEntity.ProviderBalanceDetails);
                    providerBalanceResponse.LastFetchedDate = providerBalanceEntity.LastFetchedAt;

                    lstProviderBalanceResponses.Add(providerBalanceResponse);
                }
            }

            await _walletContext.SaveChangesAsync();




            return lstProviderBalanceResponses;
        }

        private ProviderBalanceResponse BuildProviderBalance(string name, KrakenModel model, (decimal Total, List<DbCoinDetail> Details) db, DateTime fetchedAt)
        {
            return new ProviderBalanceResponse
            {
                Name = name,
                Balance = model?.Amount ?? 0,
                DatabaseBalance = db.Total,
                LastFetchedDate = fetchedAt,
                ProviderDetails = model?.Assets?.Select(a => new ProviderCoinDetail
                {
                    Coin = a.Id,
                    Balance = decimal.TryParse(a.Balance, out var b) ? b : 0m
                }).ToList(),
                DatabaseDetails = db.Details
            };
        }

        private void UpdateProviderEntity(ProviderBalanceEntity entity, KrakenModel model, (decimal Total, List<DbCoinDetail> Details) db, DateTime now)
        {
            if (entity == null) return;

            entity.ProviderBalance = model?.Amount ?? 0;
            entity.DBBalance = db.Total;
            entity.ProviderBalanceDetails = JsonConvert.SerializeObject(model?.Assets);
            entity.DBBalanceDetails = JsonConvert.SerializeObject(db.Details);
            entity.LastFetchedAt = now;

            _walletContext.Update(entity);
        }

        public async Task<List<DbCoinDetail>> ProviderBalance(Dictionary<string, decimal> exchangeRatesDict, List<WalletConfigurationsEntity> walletConfigaration, string vaultId, bool isgasAccount = false)
        {
            _logger.Information(DashBoardLoggers.BuySellExchangeRequestMessageForExchangeBalance);


            List<DbCoinDetail> providerCoinDetails = new List<DbCoinDetail>();

            KrakenModel krakenModel = new KrakenModel();
            PollySharpService _pollySharpService = new PollySharpService(_logger);


            if (CommonConnection.Provider.ToLower() == "utila") { vaultId = vaultId.Split('/')?.Last(); }

            var data = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "Fireblocks/GetAccountBalance?vaultAccountId=" + vaultId).Result;

            if (!string.IsNullOrEmpty(data))
            {
                JObject jObject = JObject.Parse(data);

                if (jObject["assets"] != null)
                {
                    krakenModel.Assets = jObject["assets"].ToObject<List<FireblocksAsset>>();

                    foreach (var asset in krakenModel.Assets)
                    {
                        if (decimal.TryParse(asset.Balance, out decimal bal) && bal >= 0)
                        {
                            string walletCode = null;
                            string netWork = null;
                            if (isgasAccount && CommonConnection.Provider == "Fireblocks")
                            {
                                walletCode = walletConfigaration.Where(a => a.ProviderGasCoinId == asset.Id).Select(a => a.ProviderGasCoinId).FirstOrDefault();
                                GetAssetIds(asset, ref walletCode, ref netWork);
                            }
                            else
                            {
                                if (CommonConnection.Provider == "Utila")
                                {
                                    walletCode = walletConfigaration.Where(a => a.UtilaNetwork.Contains(asset.Id.Split('.')?.Last())).Select(a => a.WalletCode).FirstOrDefault();
                                    netWork = walletConfigaration.Where(a => a.UtilaNetwork.Contains(asset.Id.Split('.')?.Last())).Select(a => a.Network).FirstOrDefault();
                                }
                                else if (CommonConnection.Provider == "Fireblocks")
                                {
                                    walletCode = walletConfigaration.Where(a => a.CoinNetworkId == asset.Id).Select(a => a.WalletCode).FirstOrDefault();
                                    netWork = walletConfigaration.Where(a => a.CoinNetworkId == asset.Id).Select(a => a.Network).FirstOrDefault();

                                    GetAssetIds(asset, ref walletCode, ref netWork);

                                }
                            }
                            if (walletCode != null)
                            {

                                string copyCoin = walletCode == "ETH-AETH" ? "ETH" : walletCode;
                                copyCoin = walletCode == "XSGD" ? "SGD" : walletCode;
                                copyCoin = walletCode == "MYRC" ? "MYR" : walletCode;

                                exchangeRatesDict.TryGetValue(copyCoin, out var rater);

                                DbCoinDetail dbCoinDetail = new DbCoinDetail();

                                dbCoinDetail.Balance = SetCrypto(bal);
                                dbCoinDetail.Coin = walletCode + (netWork == null ? "" : " (" + netWork + ")");
                                dbCoinDetail.InBaseCurrency = rater * bal;

                                providerCoinDetails.Add(dbCoinDetail);

                            }
                        }
                    }


                }

            }





            return providerCoinDetails;

        }

        private static void GetAssetIds(FireblocksAsset asset, ref string walletCode, ref string netWork)
        {
            if (asset.Id == "TRX")
            {
                walletCode = "TRX";
                netWork = "TRC-20";
            }
            else if (asset.Id == "MATIC_POLYGON")
            {
                walletCode = "POL";
                netWork = "Matic Polygon";
            }
            else if (asset.Id == "BNB_BSC")
            {
                walletCode = "BNB";
                netWork = "BSC";
            }
            else if (asset.Id == "ETH")
            {
                walletCode = "ETH";
                netWork = "ERC-20";
            }
        }

        public async Task<ProviderBalanceEntity> PooledfiatBalances(ProviderBalanceEntity providerBalanceEntity)
        {
            _logger.Information(WalletLoggers.pooledfiatbalancesExecutionStarted);

            var fiatWallets = await (from cw in _walletContext.customerWalletEntities
                                     join pd in _walletContext.productsEntities
                                     on cw.ProductId equals pd.Id
                                     where pd.Type == "POOLEDFIAT" && pd.Provider.ToLower() == "narvi"
                                     && pd.Status == RecordStatus.Active
                                     select cw).ToListAsync();

            var cryptoRates = await _exchangeRates.GeCryproRates(fiatWallets.Select(c => c.Currency).Distinct().ToList(), CommonConnection.BaseCurrency);


            var result = new List<ProviderBalanceResponse>();
            using var httpClient = new HttpClient
            {
                BaseAddress = new Uri(CommonConnection.IntegrationURL)
            };
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var url = "/api/Transaction/getAccountBalance";
            using var httpResponse = await httpClient.GetAsync(url);
            var responseString = await httpResponse.Content.ReadAsStringAsync();
            var balances = JsonConvert.DeserializeObject<dynamic>(responseString);

            JsonDocument doc = JsonDocument.Parse(balances);
            JsonElement root = doc.RootElement;

            string currency = root.GetProperty("currency").GetString();
            decimal balance = root.GetProperty("balance").GetDecimal();


            var groupedDbBalances = fiatWallets.GroupBy(x => x.Currency).Select(g =>
                                     {
                                         var totalAmount = g.Sum(x => x.Amount);
                                         var rate = cryptoRates.TryGetValue(g.Key, out var value) ? value : 0m;
                                         return new DbCoinDetail
                                         {
                                             Coin = g.Key,
                                             Balance = totalAmount,
                                             InBaseCurrency = rate * totalAmount
                                         };
                                     }).ToList();


            var rate = cryptoRates.TryGetValue("EUR", out var value) ? value : 0m;

            ProviderCoinDetail dbCoinDetail = new ProviderCoinDetail();
            dbCoinDetail.Coin = currency;
            dbCoinDetail.Balance = balance / 100;

            List<ProviderCoinDetail> providerCoinDetails = new List<ProviderCoinDetail>();
            providerCoinDetails.Add(dbCoinDetail);

            providerBalanceEntity.ProviderBalance = (dbCoinDetail.Balance * rate) ?? 0.0m;
            providerBalanceEntity.DBBalance = groupedDbBalances.Sum(c => c.InBaseCurrency) ?? 0.0m;
            providerBalanceEntity.ProviderBalanceDetails = JsonConvert.SerializeObject(providerCoinDetails);
            providerBalanceEntity.DBBalanceDetails = JsonConvert.SerializeObject(groupedDbBalances);
            providerBalanceEntity.LastFetchedAt = DateTime.UtcNow;

            _walletContext.Update(providerBalanceEntity);

            return providerBalanceEntity;
        }


        public async Task<object> straitsxcallbackasync(string payload, Guid id, string provider)
        {
            _logger.Information("StraitsX callback received. Provider: {Provider}, Payload: {Payload}", provider, payload);

            try
            {
                // Deserialize incoming payload
                var dto = JsonConvert.DeserializeObject<AuthorizationRequest>(payload);
                if (dto == null)
                {
                    _logger.Warning("Payload deserialization failed.");
                    return BuildError("CARD0005", "Unauthorized", "Invalid payload");
                }
                // Fetch card entity
                var card = await _walletContext.customerWalletEntities.FirstOrDefaultAsync(c => c.CardTradeNo == dto.card_opaque_id && c.Type.ToLower() == "cards");
                if (card == null)
                {
                    _logger.Warning("Card not found. CardOpaqueId: {CardOpaqueId}", dto.card_opaque_id);
                    return BuildError("CARD0004", "Card not found", "No matching card record");
                }
                // Card state validation
                if (!string.Equals(card.State, "approved", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.Warning("Card is not approved. State: {State}", card.State);
                    return BuildError("CARD0006", "Card Restrictions", $"Card is in {card.State} state");
                }

                decimal authAmount = Convert.ToDecimal(dto.amount);
                bool isAmountAvailable;
                List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)> deductValues;
                var consumeRequestDto = new ConsumeRequestDto();
                string type = MapToConsumeOrRefund(dto?.transaction_type);
                switch (dto?.transaction_type?.ToLower())
                {
                    case "balance_inquiry":
                        _logger.Information("Processing balance inquiry.");
                        decimal totalAvailable = 0;
                        var wallets = await _walletContext.customerWalletMasters.Where(w => w.CustomerId == card.CustomerId && w.Type.ToLower() == "crypto" && (w.Available ?? 0) > 0).ToListAsync();
                        foreach (var w in wallets)
                        {
                            totalAvailable += GetCryptoInCurrency(w.CurrencyCode, card.Currency.ToUpper(), w.Available ?? 0);
                        }
                        return BuildBalanceResponse(dto, SetFiat(totalAvailable), "Balance inquiry successful");
                    case "hold":
                        _logger.Information("Processing hold transaction.");
                        // Duplicate transaction check
                        var existingTxn = await _walletContext.transactionEntities.FirstOrDefaultAsync(t => t.TxTradeNo == dto.transaction_id);
                        if (existingTxn != null)
                        {
                            _logger.Warning("Duplicate transaction detected. TransactionId: {TransactionId}", dto.transaction_id);
                            return BuildError("CARD0002", "Duplicate transaction", "Transaction ID already processed");
                        }
                        var updateWallets = await _walletContext.customerWalletMasters.Where(w => w.CustomerId == card.CustomerId && w.Type.ToLower() == "crypto" && (w.Available ?? 0) > 0).ToListAsync();

                        (isAmountAvailable, deductValues) = await CheckingAmount(authAmount, 0, 0, authAmount, (Guid)card.CustomerId, card.HoldAmount, card.Currency, card.ProductId, updateWallets);
                        if (!isAmountAvailable)
                        {
                            _logger.Warning("Insufficient balance for hold.");
                            return BuildError("CARD0001", "Insufficient balance", $"Insufficient balance for amount {authAmount}");
                        }
                        consumeRequestDto.Payload = payload;
                        consumeRequestDto.DeductAmountList = JsonConvert.SerializeObject(deductValues);
                        await ConsumeRequestInsertion(consumeRequestDto, provider, type, card, "Pending", "Withdraw");
                        decimal updatedBalances = 0;
                        foreach (var w in updateWallets)
                        {
                            updatedBalances += GetCryptoInCurrency(w.Currency, card.Currency.ToUpper(), w.Available ?? 0);
                        }
                        return BuildBalanceResponse(dto, SetFiat(updatedBalances), $"Authorization {dto.transaction_type} approved");

                    case "completion":
                        var transactions = await _walletContext.transactionEntities.Where(c => c.TxTradeNo == dto.transaction_id).ToListAsync();
                        if (transactions.Count > 0)
                        {
                            foreach (var item in transactions)
                            {
                                item.State = "Approved";
                                item.AdminState = "Approved";
                            }
                            _walletContext.transactionEntities.UpdateRange(transactions);
                            await _walletContext.SaveChangesAsync();
                        }
                        return BuildBalanceResponse(dto, dto.amount, "Authorization completion approved");
                    case "deduction":
                        var existingTxns = await _walletContext.transactionEntities.FirstOrDefaultAsync(t => t.TxTradeNo == dto.transaction_id);
                        if (existingTxns != null)
                        {
                            _logger.Warning("Duplicate transaction detected. TransactionId: {TransactionId}", dto.transaction_id);
                            return BuildError("CARD0002", "Duplicate transaction", "Transaction ID already processed");
                        }
                        _logger.Information("Processing deduction transaction.");
                        var updatedWallets = await _walletContext.customerWalletMasters.Where(w => w.CustomerId == card.CustomerId && w.Type.ToLower() == "crypto" && (w.Available ?? 0) > 0).ToListAsync();

                        (isAmountAvailable, deductValues) = await CheckingAmount(authAmount, 0, 0, authAmount, (Guid)card.CustomerId, card.HoldAmount, card.Currency, card.ProductId, updatedWallets);
                        if (!isAmountAvailable)
                        {
                            _logger.Warning("Insufficient balance for deduction.");
                            return BuildError("CARD0001", "Insufficient balance",
                                $"Insufficient balance for amount {authAmount}");
                        }
                        consumeRequestDto.Payload = payload;
                        consumeRequestDto.DeductAmountList = JsonConvert.SerializeObject(deductValues);

                        await ConsumeRequestInsertion(consumeRequestDto, provider, type, card, "Pending", "Withdraw");
                        decimal updatedBalance = 0;

                        foreach (var w in updatedWallets)
                        {
                            updatedBalance += GetCryptoInCurrency(w.Currency, card.Currency.ToUpper(), w.Available ?? 0);
                        }
                        return BuildBalanceResponse(dto, SetFiat(updatedBalance), $"Authorization {dto.transaction_type} approved");

                    case "refund":
                    case "oct":
                    case "reversal":
                        _logger.Information("Processing refund/reversal.");

                        var existingTxnas = await _walletContext.transactionEntities.FirstOrDefaultAsync(t => t.TxTradeNo == dto.transaction_id && t.Action == type);
                        if (existingTxnas != null)
                        {
                            _logger.Warning("Duplicate transaction detected. TransactionId: {TransactionId}", dto.transaction_id);
                            return BuildError("CARD0002", "Duplicate transaction", "Transaction ID already processed");
                        }
                        var walletMasterEntities = await _walletContext.customerWalletMasters.Where(w => w.CustomerId == card.CustomerId && w.Type.ToLower() == "crypto" && w.CurrencyCode.ToUpper() == "USDT").FirstOrDefaultAsync();
                        if (walletMasterEntities != null)
                        {
                            walletMasterEntities.Available += authAmount;
                            _walletContext.customerWalletMasters.Update(walletMasterEntities);
                        }
                        List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)> deductAmountList = new List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)>
                                                                 {
                                                                    (
                                                                        walletId: walletMasterEntities.Id.ToString(),
                                                                        amount: walletMasterEntities.Available??0,
                                                                        fee: 0m,
                                                                        type: "Master",
                                                                        beforeAmount: walletMasterEntities.Available??0,
                                                                        currency: "USDT"
                                                                    )
                                                                 };


                        consumeRequestDto.Payload = payload;
                        consumeRequestDto.DeductAmountList = JsonConvert.SerializeObject(deductAmountList);
                        await ConsumeRequestInsertion(consumeRequestDto, provider, type, card, "Approved", "Deposit");
                        return BuildBalanceResponse(dto, dto.amount, $"{type} approved");

                    //case "oct":
                    //    _logger.Information("Processing OCT credit.");
                    //    var octWallet = await _walletContext.customerWalletMasters .FirstOrDefaultAsync(w => w.CustomerId == card.CustomerId && w.Type.ToLower() == "crypto");
                    //    if (octWallet != null)
                    //    {
                    //        octWallet.Available += authAmount;
                    //        _walletContext.customerWalletMasters.Update(octWallet);
                    //        await _walletContext.SaveChangesAsync();
                    //    }
                    //    return BuildBalanceResponse(dto, dto.amount, "OCT credit approved");

                    default:
                        _logger.Warning("Unsupported transaction type: {Type}", dto?.transaction_type);
                        return BuildError("CARD0005", "Unauthorized", "Unsupported transaction type");
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unhandled exception in StraitsX callback.");
                return BuildError("CARD0000", "Internal Server Error", "Unexpected server error");
            }
        }


        private static string MapToConsumeOrRefund(string providerType)
        {
            if (string.IsNullOrWhiteSpace(providerType))
                return null;
            providerType = providerType.Trim().ToLowerInvariant();

            if (providerType == "deduction" || providerType == "hold")
            {
                return "Consume";
            }
            else if (providerType == "refund" || providerType == "oct")
            {
                return "Refund";
            }
            else if (providerType == "reversal")
            {
                return "Reversal";
            }

            else
            {
                return providerType;

            }
        }




        private object BuildError(string code, string message, string description)
        {
            return new
            {
                error = new StraitsXAuthErrorDto
                {
                    ErrorCode = code,
                    Message = message,
                    Description = description
                }
            };
        }
        private object BuildBalanceResponse(AuthorizationRequest dto, object ledgerBalance, string remarks, string availableBalance = null)
        {
            return new
            {
                balances = new
                {
                    currency_code = dto.currency,
                    ledger_balance = ledgerBalance.ToString(),
                    available_balance = availableBalance ?? ledgerBalance.ToString(),
                    transaction_id = dto.transaction_id,
                    remarks
                }
            };
        }

        private TransactionEntity InsertChildTransaction(Guid? customerId, Guid customerWalletId, Guid? productId, Guid? masterTransactionId, string? transactionId, string? merchantType, string? currency, string? action, string? state, string? txType, decimal? beforeAmount, decimal? amount, decimal? fee, decimal? providerFee)
        {
            var afterAmount = beforeAmount - amount;
            return new TransactionEntity
            {
                Id = Guid.NewGuid(),

                // Transaction classification
                TxType = txType,
                TxSubType = "Crypto",
                TxWallet = currency,
                SourceWallet = "Cards",
                TxSource = "Cards",
                Action = action,
                TxActionFrom = action,

                // State
                State = state,
                AdminState = state,
                IsCompleted = false,

                // Amounts
                Before = beforeAmount,
                Amount = amount,
                After = afterAmount,
                Volume = amount,
                Comission = fee,
                Fee = providerFee,

                // References
                TxTradeNo = transactionId,
                TxRef = masterTransactionId.ToString(),
                Remarks = merchantType,

                // Ownership
                CustomerId = customerId,
                CustomerWalletId = customerWalletId,
                ProductId = productId,

                // System-generated transaction id
                TxId = txType == "Withdraw" ? GenerateTransactionId.GetTransactionId("W", DateTime.UtcNow) : GenerateTransactionId.GetTransactionId("D", DateTime.UtcNow),

                // Status & dates
                Status = RecordStatus.Disable,
                TxDate = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow
            };
        }


        public async Task<string> ConsumeRequestInsertion(ConsumeRequestDto consumeRequestDto, string cregises, string type, CustomerWalletEntity customerWallet, string state, string txtype)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<AuthorizationRequest>(consumeRequestDto.Payload);
                decimal totalFee = 0m;
                decimal productFee = 0m;
                decimal TotalAmountwithproductFee = Convert.ToDecimal(data.amount) + totalFee;
                var deductAmountList = JsonConvert.DeserializeObject<List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)>>(consumeRequestDto.DeductAmountList) ?? throw new DomainException("Invalid DeductAmountList");

                var masterTransaction = CreateMasterTransaction(data, customerWallet, TotalAmountwithproductFee, totalFee, productFee, txtype, type, state);
                _walletContext.transactionEntities.Add(masterTransaction);

                var childlist = deductAmountList.Where(c => c.type.ToLower() == "master").ToList();
                foreach (var item in childlist)
                {
                    var childTransaction = InsertChildTransaction(customerWallet.CustomerId, Guid.Parse(item.walletId), customerWallet.ProductId, masterTransaction?.Id, data?.transaction_id, data?.metadata?.merchant_type, item.currency, type, state, txtype, item.beforeAmount, TotalAmountwithproductFee, totalFee, productFee);

                    _walletContext.transactionEntities.Add(childTransaction);
                    await TransactionNotification(childTransaction, item.amount, "Online Payment", "Cards");
                }
                await _walletContext.SaveChangesAsync();
                return "Success";
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred in ByberConsumeRequestInsertion");
                throw;
            }
        }



        private TransactionEntity CreateMasterTransaction(AuthorizationRequest data, CustomerWalletEntity customerWallet, decimal productFee, decimal totalFee, decimal providerFee, string txType, string action, string state)
        {
            return new TransactionEntity
            {
                Id = Guid.NewGuid(),
                TxType = txType,
                TxSubType = "Fiat",
                SourceWallet = "Cards",
                TxWallet = data?.currency,
                TxSource = "Cards",
                Action = action,
                TxActionFrom = action,
                State = state,
                AdminState = state,
                IsCompleted = false,
                Amount = productFee,
                Volume = productFee,
                Comission = totalFee,
                Fee = providerFee,
                Remarks = data?.metadata?.card_acceptor_name_location,
                TxTradeNo = data.transaction_id,
                CustomerId = customerWallet.CustomerId,
                CustomerWalletId = customerWallet.Id,
                TxId = txType == "Withdraw" ? GenerateTransactionId.GetTransactionId("W", DateTime.Now) : GenerateTransactionId.GetTransactionId("D", DateTime.Now),

                ProductId = customerWallet.ProductId,
                Status = RecordStatus.Active,
                TxDate = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow,
                //MccCategory = webhookMerchantData?.MccCategory,
                //MerchantName = webhookMerchantData?.MerchantName,
                //MerchantCity = webhookMerchantData?.MerchantCity,
                //MerchantCountry = webhookMerchantData?.MerchantCountry,
                //MccCode = webhookMerchantData?.MccCode,
                //MerchantId = webhookMerchantData?.MerchantId,
                TypeId = customerWallet?.Id,
                AccNoOrCryptoAddress = customerWallet?.AccNoOrCryptoAddress,
            };
        }



        public async Task<(bool isAvailable, List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)> deductAmountList)> CheckingAmount(decimal billingAmount, decimal fxFees, decimal programFees, decimal productFee, Guid customerId, decimal? holdAmount, string cardCurrency, Guid? productId, List<CustomerWalletMasterEntity> walletMasterEntities)
        {
            if (walletMasterEntities.Count > 0)
            {

                List<string> coins = new List<string> { "USDT", "USDC" };
                walletMasterEntities = walletMasterEntities.Where(c => coins.Contains(c.CurrencyCode, StringComparer.OrdinalIgnoreCase)).OrderBy(c => string.Equals(c.CurrencyCode, "USDT", StringComparison.OrdinalIgnoreCase) ? 0 : 1).ToList();
                decimal remainingAmount = billingAmount;
                List<(string CurrencyCode, decimal customerDeductAmount, decimal CustomerWorthUSDAmount, Guid CustomerwalletMasterId, decimal oneCoinCardCurrency)> currencyAmountList = await AmountValidationChecking(cardCurrency, remainingAmount, walletMasterEntities);

                //  var walletEntities = await _walletContext.customerWalletEntities.Where(c => c.CustomerId == customerId && c.CurrencyType.ToLower() == "crypto").ToListAsync();
                decimal? forCardApplyBalanceSufficentorNot = currencyAmountList.Select(a => a.CustomerWorthUSDAmount).Sum();
                if (forCardApplyBalanceSufficentorNot == null)
                {
                    return (false, new List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)>());
                }
                if (forCardApplyBalanceSufficentorNot == null || productFee > forCardApplyBalanceSufficentorNot)
                {
                    return (false, new List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)>());
                }
                bool paymentCompleted = false;
                walletMasterEntities = walletMasterEntities.OrderBy(c => string.Equals(c.CurrencyCode, "USDT", StringComparison.OrdinalIgnoreCase) ? 0 : 1).ToList();
                if (walletMasterEntities.Count > 0)
                {
                    foreach (var priority in walletMasterEntities)
                    {
                        decimal? beforeAmount = (priority.Available ?? 0);

                        var wallet = currencyAmountList.FirstOrDefault(a => a.CurrencyCode == priority.CurrencyCode);
                        if (wallet.CustomerwalletMasterId == Guid.Empty || string.IsNullOrEmpty(wallet.CurrencyCode))
                        {
                            continue;
                        }
                        decimal remainingAmountUSD = remainingAmount;
                        decimal DedcutwalletAmountinCardCurrency = (Math.Min(wallet.CustomerWorthUSDAmount, productFee));
                        var customerMasterBalanceCoin = walletMasterEntities.FirstOrDefault(a => a.Id == wallet.CustomerwalletMasterId);
                        if (customerMasterBalanceCoin != null)
                        {
                            decimal DedcutwalletAmountinCryptoCurrency = ((customerMasterBalanceCoin.Available ?? 0) / wallet.oneCoinCardCurrency);
                            decimal DedcutwalletAmountinCryptoCurrencys = ((remainingAmount) / wallet.oneCoinCardCurrency);
                            if (wallet.CustomerWorthUSDAmount > remainingAmount)
                            {
                                decimal beforechildsAmount = 0;
                                decimal beforemastersAmount = 0;
                                beforemastersAmount = customerMasterBalanceCoin.Available ?? 0;
                                customerMasterBalanceCoin.HoldAmount = (customerMasterBalanceCoin.HoldAmount ?? 0) + DedcutwalletAmountinCryptoCurrencys;
                                customerMasterBalanceCoin.Available -= DedcutwalletAmountinCryptoCurrencys;
                                _walletContext.customerWalletMasters.Update(customerMasterBalanceCoin);
                                decimal totalfee = await FeeCalculationMethod(DedcutwalletAmountinCryptoCurrencys, fxFees, programFees, productId);
                                DeductAmountList.Add((customerMasterBalanceCoin.Id.ToString(), DedcutwalletAmountinCryptoCurrencys, 0, "Master", beforemastersAmount, priority.CurrencyCode));


                                decimal amountdeductionindetails = DedcutwalletAmountinCryptoCurrencys;
                                // ---- CHILD WALLET DEDUCTION (IMPORTANT PART) ----
                                //decimal remainingDetailAmount = DedcutwalletAmountinCryptoCurrencys;
                                //var childWallets = walletEntities.Where(w => w.Currency == priority.CurrencyCode && (w.Amount ?? 0) > 0).ToList();

                                //foreach (var detail in childWallets)
                                //{
                                //    if (remainingDetailAmount <= 0)
                                //        break;

                                //    decimal detailAvailableCrypto = detail.Amount ?? 0;
                                //    decimal detailAvailableCard = detailAvailableCrypto * wallet.oneCoinCardCurrency;
                                //    if (detailAvailableCard >= remainingDetailAmount)
                                //    {
                                //        decimal cryptoDetailDeduct = remainingDetailAmount / wallet.oneCoinCardCurrency;
                                //        beforechildsAmount = (detail.Amount ?? 0);
                                //        detail.Amount -= cryptoDetailDeduct;
                                //        _walletContext.customerWalletEntities.Update(detail);
                                //        DeductAmountList.Add((detail.Id.ToString(), cryptoDetailDeduct, 0, "Child", beforechildsAmount, priority.CurrencyCode));
                                //        remainingDetailAmount = 0;
                                //        _logger.Information("Child wallet {WalletId} deducted {Crypto} {Currency}", detail.Id, cryptoDetailDeduct, detail.Currency);
                                //    }
                                //    else
                                //    {
                                //        beforechildsAmount = (detail.Amount ?? 0);
                                //        // Consume full child wallet
                                //        detail.Amount = detailAvailableCard;
                                //        _walletContext.customerWalletEntities.Update(detail);
                                //        DeductAmountList.Add((detail.Id.ToString(), detailAvailableCard, 0, "Child",beforechildsAmount, priority.CurrencyCode));
                                //        remainingDetailAmount -= detailAvailableCard;
                                //        _logger.Information("Child wallet {WalletId} fully consumed", detail.Id);
                                //    }
                                //}
                                // Safety check
                                //if (remainingDetailAmount > 0)
                                //{
                                //    _logger.Error("Child wallet deduction mismatch. Remaining card amount {Amount}", remainingDetailAmount);
                                //}

                                remainingAmount -= remainingAmount;
                            }
                            else if (remainingAmount > 0.0m && paymentCompleted == false)
                            {
                                decimal beforechildAmount = 0;
                                decimal beforemasterAmount = 0;
                                beforemasterAmount = customerMasterBalanceCoin.Available ?? 0;
                                customerMasterBalanceCoin.HoldAmount = (customerMasterBalanceCoin.HoldAmount ?? 0) + (DedcutwalletAmountinCryptoCurrency);
                                customerMasterBalanceCoin.Available -= DedcutwalletAmountinCryptoCurrency;
                                _walletContext.customerWalletMasters.Update(customerMasterBalanceCoin);
                                decimal amountdeductionindetails = DedcutwalletAmountinCardCurrency;
                                // ---- CHILD WALLET DEDUCTION (IMPORTANT PART) ----
                                // decimal remainingDetailAmount = DedcutwalletAmountinCryptoCurrency;
                                //var childWallets = walletEntities.Where(w =>w.Currency == priority.CurrencyCode && (w.Amount ?? 0) > 0).ToList();
                                //foreach (var detail in childWallets)
                                //{
                                //    if (remainingDetailAmount <= 0)
                                //        break;

                                //    decimal detailAvailableCrypto = detail.Amount ?? 0;
                                //    decimal detailAvailableCard = detailAvailableCrypto * wallet.oneCoinCardCurrency;
                                //    if (detailAvailableCard >= remainingDetailAmount)
                                //    {
                                //        decimal cryptoDetailDeduct =remainingDetailAmount / wallet.oneCoinCardCurrency;
                                //        beforechildAmount = (detail.Amount ?? 0);
                                //        detail.Amount -= cryptoDetailDeduct;
                                //        _walletContext.customerWalletEntities.Update(detail);
                                //        remainingDetailAmount = 0;
                                //        DeductAmountList.Add((detail.Id.ToString(), cryptoDetailDeduct, 0, "Child",beforechildAmount, priority.CurrencyCode));
                                //        _logger.Information("Child wallet {WalletId} deducted {Crypto} {Currency}",detail.Id, cryptoDetailDeduct, detail.Currency);
                                //    }
                                //    else
                                //    {
                                //        // Consume full child wallet
                                //        beforechildAmount = (detail.Amount ?? 0);
                                //        detail.Amount -= detailAvailableCard;
                                //        _walletContext.customerWalletEntities.Update(detail);
                                //        remainingDetailAmount -= detailAvailableCard;
                                //        DeductAmountList.Add((detail.Id.ToString(), detailAvailableCard, 0, "Child",beforechildAmount, priority.CurrencyCode));
                                //        _logger.Information( "Child wallet {WalletId} fully consumed", detail.Id);
                                //    }
                                //}
                                // Safety check
                                //if (remainingDetailAmount > 0)
                                //{
                                //    _logger.Error("Child wallet deduction mismatch. Remaining card amount {Amount}", remainingDetailAmount);
                                //}
                                remainingAmount -= DedcutwalletAmountinCardCurrency;
                                decimal totalfee = await FeeCalculationMethod(DedcutwalletAmountinCryptoCurrency, fxFees, programFees, productId);
                                DeductAmountList.Add((customerMasterBalanceCoin.Id.ToString(), DedcutwalletAmountinCryptoCurrency, 0, "Master", beforemasterAmount, priority.CurrencyCode));
                            }
                        }
                        if (remainingAmount > 0.0m)
                        {
                            _logger.Warning($"Network wallets could not fulfill the full amount. " + $"Missing: {remainingAmount:F8} {wallet.CurrencyCode}");
                        }
                        if (remainingAmount <= 0.0M)
                        {
                            await _walletContext.SaveChangesAsync();
                            _logger.Information("Payment completed successfully");
                            return (true, DeductAmountList);
                        }
                    }
                }
                return (false, new List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)>());
            }
            else
            {
                return (false, new List<(string walletId, decimal amount, decimal fee, string type, decimal beforeAmount, string currency)>());
            }
        }

        private async Task<decimal> FeeCalculationMethod(decimal billAmount, decimal fxFees, decimal programFees, Guid? productId)
        {
            (decimal totalfee, decimal providerfee) = await FeeCalculations(billAmount, fxFees, programFees, productId);
            return totalfee;
        }


        private async Task<(decimal totalfee, decimal providerfee)> FeeCalculations(decimal billAmount, decimal fxFees, decimal programFees, Guid? productId)
        {
            var productsData = await _walletContext.productsEntities.FirstOrDefaultAsync(c => c.Id == productId);

            //var result = _walletContext.programFeesEntities.FirstOrDefault(c => c.ProgramId == productId && c.TransactionType.ToLower() == "consume" && billAmount >= c.FromAmount && (c.ToAmount != null ? billAmount < c.ToAmount : c.ToAmount == null));  //need to check

            decimal fxFeePercentage = 0.5m;
            decimal fxFee = (billAmount * fxFeePercentage) / 100;
            decimal totalfee = 0;
            decimal providerfee = fxFees + programFees;
            //if (productsData.IsTransactionObserve == true)
            //{
            //    totalfee = fxFee;
            //}
            //else
            //{
            totalfee = fxFee + providerfee;
            //}

            return (totalfee, providerfee);
        }
        private async Task<List<(string CurrencyCode, decimal customerDeductAmount, decimal CustomerWorthUSDAmount, Guid CustomerwalletMasterId, decimal oneCoinCardCurrency)>> AmountValidationChecking(string cardcurrency, decimal productFee, List<CustomerWalletMasterEntity> customerWalletBalances)
        {
            List<(string CurrencyCode, decimal customerDeductAmount, decimal CustomerWorthUSDAmount, Guid CustomerwalletMasterId, decimal oneCoinCardCurrency)> currencyAmountList = new List<(string CurrencyCode, decimal customerDeductAmount, decimal CustomerWorthUSDAmount, Guid CustomerwalletMasterId, decimal oneCoinCardCurrency)>();

            if (customerWalletBalances.Count > 0)
            {
                var nonStableCoins = customerWalletBalances.Where(a => a.Available > 0).ToList();
                foreach (var custwallet in nonStableCoins)
                {
                    decimal oneCoinToUSDT = 1m;
                    if (!custwallet.CurrencyCode.Equals("USDT", StringComparison.OrdinalIgnoreCase) &&
                        !custwallet.CurrencyCode.Equals("USDC", StringComparison.OrdinalIgnoreCase))
                    {
                        decimal converted = GetCryptoInCurrency(custwallet.CurrencyCode, cardcurrency.ToUpper(), 1);
                        if (converted <= 0)
                        {
                            _logger.Warning($"Invalid conversion rate for {custwallet.CurrencyCode} → {cardcurrency}: {converted}");
                            continue;
                        }
                    }
                    decimal customerMasterDeductAmount = productFee / oneCoinToUSDT;
                    decimal totalCryptoAmountInFiat = (custwallet.Available ?? 0) * oneCoinToUSDT;
                    currencyAmountList.Add((custwallet.CurrencyCode, customerMasterDeductAmount, totalCryptoAmountInFiat, custwallet.Id, oneCoinToUSDT));
                }
            }
            return currencyAmountList;
        }



        #endregion fiatpaymentlinks

        public async Task<PayeeAccountEntity?> GetPayeeDetailsBySourceAddress(string? sourceAddress)
        {
            return await _walletContext.PayeeAccountEntities.Where(x => x.AccNoorWalletAddress != null && x.AccNoorWalletAddress == sourceAddress && x.WhiteListState != null && x.WhiteListState == "Approved").FirstOrDefaultAsync();
        }

        public async Task<List<CryptoWalletModel>> GetCustomerCryptWalletData(Guid walletId)
        {
            _logger.Information(WalletLoggers.GetCustomerCryptWalletDataExecutionStarted, walletId);
            var walttetsData = await (from customer in _walletContext.customerEntities
                                      join customerWallet in _walletContext.customerWalletEntities
                                      on customer.Id equals customerWallet.CustomerId
                                      where customerWallet.WalletId == walletId
                                      select new CryptoWalletModel
                                      {
                                          Id = customerWallet.Id,
                                          CustomerId = customerWallet.CustomerId,
                                          WalletCode = customerWallet.Currency,
                                          Network = customerWallet.Network,
                                          Address = customerWallet.AccNoOrCryptoAddress,
                                          CreatedDate = customerWallet.CreatedDate,
                                          CurrencyType = customerWallet.CurrencyType
                                      }).OrderByDescending(a => a.CreatedDate).ToListAsync();
            _logger.Information(WalletLoggers.GetCustomerCryptWalletDataExecutionCompleted);
            return walttetsData;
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
                    _logger.Information(WalletLoggers.CustomerLevelBonus_Request_Object, json);
                    SBPublisher senders = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomerLevelBonus:ServiceBusPublisher").Value, _configuration.GetSection("CustomerLevelBonus:ServiceBusTopic").Value);
                    await senders.SendMessage(customerLevelBonus);
                }
                catch
                {
                    _logger.Error(WalletLoggers.CustomerLevelBonusDto_Service_Bus_Failed, json);
                }
            }
        }
    }
}