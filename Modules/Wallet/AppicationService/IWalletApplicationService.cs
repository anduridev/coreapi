using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Wallet.ViewModel;
using NeoBankContainers.Services.Core.API.Controllers.Common;
using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;
using NeoBankContainers.Services.Core.API.Modules.Wallet.ViewModel;
using Yellowblock.OtherParties.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;
using static Yellowblock.Utils.NewCommissionCalculation;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.AppicationService
{
    public interface IWalletApplicationService
    {
        #region Used

        Task<DepositFiatCommission> CalculateCommission(Guid customerId, Guid bankId, decimal grossAmount);

        Task<bool> SaveBuyOrSell(WebhookData webhookData);

        Task<bool> SaveArcanaDepositCrypto(ArcanaDepositCryptoDto webhookData);

        Task<VaultSummary> Wallets(Guid customerId, string action);

        Task<List<AssetDetails>> CryproDetails(string currency, Guid customerId, Guid? cardId = null, string? action = null);

      //  Task<string> SaveMerchant(Vault saveMerchant, string appName, Guid customerId);

        Task<CryptoWithdrawSummary> cryptoConfirm(Crypto cryptoConfirm, Guid customerId);

        Task<string> CryptoWithdraw(Crypto cryptoViewModel, string type, Guid customerId,string? ipAddress);

        Task<IQueryable<WalletTransaction>> GetTransactions(Guid customerId, /*Guid assetId,*/ string action, string type, string currency);

        Task<FiatAssets> GetDepositFiatVaults(Guid customerId, string actiontype);

        Task<List<Bank>> DepositCurrencyBanks(Guid customerId, string currency, string actiontype);

        Task<AssetDetails> WithdrawCurrency(Guid customerId, Guid id, string actiontype);

        Task<FiatWithdrawSummary> FiatSummary(Fiat withdrawalModel, Guid customerId);

        Task<string> WithdrawFiatData(Fiat model, Guid customerId,string? ipAddress);

        Task<IQueryable<AssetDetails>> CustomerWallets(Guid customerId);

        Task<DepositFiat> SaveDepositFiat(DepositFiat depositFiatModel,string? ipAddress);

        Task<DepositFiat> UpdateDepositFiat(DepositFiat depositFiatModel);

        Task<DepositFiatState> DepositFiat(DepositFiatState depositFiatStateChnage, string action);

        Task<DepositFiatState> WithdrawFiat(DepositFiatState depositFiatStateChnage, string action);

        Task<List<Kpis>> GetCustomerBalances(Guid customerId);
        Task<List<Kpis>> GetCustomerWalletBalances(Guid customerId);

        Task<bool> UpdateCardDetails(string payload);

        Task<bool> UpdateCardStatus(string payload);

        HyperPayCardApplicationResult CardStatusUpdate(string cardTradeNo);

        Task<Guid> CustomerApplyCard(CallBackTransferModel transactiondata, bool ischangemessage = false);

        Task<Guid> CustomerApplyCardFirstRechangre(DepositTransferModel transactiondata, bool ischangemessage = false);

        HyperPayMerchantAmountResult MerchantBalance(string coin);

        Task<string> UpdateCardDetailsforCustomer();
        Task<List<ProviderBalance>> MerchantBalanceWasabi();

        Task<bool> UpdatekyCstatusCardDetails(string payload);

        Task<bool> UpdateMestaBeneficiaryStatus(MestaCommonCallbackRes res);

        Task<bool> UpdateMestaSenderStatus(MestaCommonCallbackRes res);

        Task<bool> UpdateMestaOrderStatus(MestaCommonCallbackRes res);

        LookupDetailsModel GetCustomerDetailsByRefrence(string reference);

        List<BanksLookup> GetBanksByCurrency(string bankName, Guid customerId);

        Task<DepositFiat> GetDepositssById(Guid id);
        Task<IQueryable<WalletTransaction>> GetWalletTransactions(Guid customerId);
        Task<TransactionsGraph> TransactionsLineGraph(Guid customerId, int? days);

        Task<RewardWallet> SaveLoyaltyRewardWallet(Guid customerId, RewardWallet rewardWallet);
        Task<List<Dashboard>> Dashboardkpi();
        Task<FiatBarGraphBalance> FiatBalancesBarGraph();
        Task<PieChartBalances> CryptoBalancesPieChart();
        Task<TransactionsGraph> ValutsTransactionsLineGraph(string year);
        Task<DepositFiatState?> PayOutFiat(DepositFiatState depositFiatStateChnage, string v);
        Task<string> ChangeDepositFiatState(DepositFiatState depositFiatState);
        Task<string> TwoFactorAuthenticationURL(Guid customerId, WithdrawTranscation transactionViewModel);
        //Task<bool?> TwoFactorAuthenticationURLCode(string Code, string State, Guid CustomerId);
        Task<IQueryable<CryptoWallets>> CryptoWallets(Guid customerId, string currencyType);
        Task<IQueryable<CryptoWallets>> FiatWallets(Guid customerId, string v);
        Task<WalletDetails> GetAdminWallets(Guid id);
        Task<List<WalletTransactions>> GetAdminWalletTransactions(Guid id);
        Task<bool?> TwoFactorAuthenticationURLCode(string Code, string State);
        Task<DepositFiatState?> DepositCrypto(DepositFiatState depositCryptoStateChnage);
        Task<DepositFiatState?> DepositCryptoStateChange(DepositFiatState depositFiatStateChnage);
        Task<DepositFiatState?> WithdrawCryptoStateChange(DepositFiatState depositFiatStateChnage,Guid customerId);
        #endregion Used

        #region fiatpaymentlinks
        Task<KendoGridResult<FiatPaymentLinks>?> FiatPaymentLinks(Guid customerId, string search);
        Task<List<Bank>> BankDeposits(Guid customerId, string currency, string actiontype);
        Task<WalletsData> WalletDetails(Guid customerId, Guid productId);

        #endregion fiatpaymentlinks

        Task<ProviderBalancesMasterDto> GetProviderBalances();
        Task<List<ProviderBalanceResponse>> WalletsProviderBalances();
        Task<PayeeAccountEntity?> GetPayeeDetailsBySourceAddress(string? sourceAddress);


        Task<object> straitsxcallbackasync(string payload, Guid id, string source);
        Task<List<CryptoWalletModel>> GetCustomerCryptWalletData(Guid walletId);
    }
}