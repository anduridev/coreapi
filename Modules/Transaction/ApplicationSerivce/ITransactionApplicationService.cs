using Core.API.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Controllers.Common;
using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.ApplicationSerivce
{
    public interface ITransactionApplicationService
    {
        #region Used Interface

        Task<bool> SendOtp(string payload);

        Task<bool> cardPin(string payload);

        Task<string> HypertransactionStatus();

        Task<string> CustomerFillGas(Guid id);


        Task<DepositTransferModel> CryptoSweepTransactionHashUpdate(DepositTransferModel transactiondata);
        Task<DepositTransferModel> CryptoGasUpdate(DepositTransferModel transactiondata);
        Task<string> CustomerPendingTransactions(Guid? TranscationId);

        Task<bool> FiatPayOut(DepositTransferModel transactiondata);

        Task<bool> BatchPauoutTransactionHashUpdate(DepositTransferModel transactiondata);

        //Task<IQueryable<Transactions>> GetTransactions(Guid customerId, string screenName, string status, string search, DateTime? startDate, DateTime? endDate, string? bonusType, Guid? vaultId, string? action);
        IQueryable<Transactions> GetTransactionsNew(Guid customerId, string screenName, string status, string search, DateTime? startDate, DateTime? endDate, string? bonusType, Guid? vaultId, string? action);

        Task<string> WithdrawPendingTransactions(Guid? transactionId);

        Task<DepositTransferModel> MemberShipCryptoWithdrawTransactionHashUpdate(DepositTransferModel transactiondata, bool ischangemessage = false);

        Task<bool> ChangeBankStatus(string payload);
        Task<bool> BankDeposit(BankDepositViewmodel bankDeposit);
        Task<bool> WalletDeposit(WalletDepositViewModel walletDepositViewModel);

        Task<bool> BankWithdraw(BankDepositViewmodel bankWithdraw);
        Task<bool> UpdatePayeeStatus(string id, string status);

        Task<DepositTransferModel> BankAccountCreationCryptoWithdrawTransactionHashUpdate(DepositTransferModel transactiondata, bool ischangemessage = false);

        Task<List<KpisLookup<string>>> GetTransactionKpis(Guid customerId);

        Task<bool> UpdateDeposit(string payload);

        Task<bool> CardTransactionsDetils(string payload);

        Task<bool> CardTransactionsRefundDetils(string payload);

        Task<bool> CardTransactionsSettlementDetils(string payload);

        Task<bool> Auth3dsTransactionsDetils(string payload);

        Task<TransactionDetails?> TransactionDetails(Guid transactionId);

        Task<string?> TemplatesTranction(Guid id);

        Task<string> transactionStatus();

        Task<bool> CryptoDeposit(DepositTransferModel transactiondata);

        Task<IQueryable<AdminTransaction>> CustomerTransaction(string type, string txSource, Guid id,bool isUser);
        IQueryable<AdminTransaction> CustomerComplianceTransaction(string type, string txSource, Guid id);

        Task<IQueryable<RecentTransaction>> GetRecentTransactions(Guid customerId, int pageSize, int pageNo);

        Task<CallBackTransferModel> CryptoWithdrawTransactionHashUpdate(CallBackTransferModel transactiondata, bool ischangemessage = false);

        Task<DepositTransferModel> ComissionTransactionHashUpdate(DepositTransferModel transactiondata);

        Task<DepositTransferModel> FillAdminDepositSweepComission(DepositTransferModel transactiondata);
        Task<bool> DfnsDeposit(DfnsDepositTransfer transactiondata);
        Task DfnsWithdrawTransactionHashUpdate(DfnsWithdrawTransfer transactiondata, bool ischangemessage = false);
        Task DfnsWithdrawTransactionReject(DfnsWithdrawTransfer transactiondata);

        Task<List<CustomerWalletLu>> CustomerWalletLu(Guid customerid);
        Task<string> AMLRiskScoreUpdate(AmlServiceBusModelDto aMLServiceBusModelDto);
        Task<string> GetTransactionRiskScoreByTxId(Guid id, string provider, string screenName);
        Task<CustomerTransactionKPI> CustomerKPI(Guid? customerId = null);
        Task ActivityFillgas(WithdrawalGas withdrawalGas);
        Task EasylinkTransfer(EasyLinkResponse easyLinkResponse);

        #endregion Used Interface
        Task<bool> DepositFiat(string payload);

        Task<bool> AddNote(TransactionNote model);
        Task<string> AMLRecheck(Guid id);
        Task<bool> UpdateEnduserStatus(string id, string status);
        Task<bool> ExternalWallet(ExternalWalletModel externalWalletModel);
        Task FailedTransactionCountUpdate(DepositTransferModel transactiondata);
        Task<bool> RetryTransaction(RetryModel retryModel);
        Task<IQueryable<Transactions>> GetWalletTransactions(Guid customerId, string? currency, string? type,string? search);
        Task OpenpaydAccountStatus(OpenpaydAccountStatus? model);
        Task<bool> SavePendingDepositswithModel(OpenpaydPayIn? model);
        Task OpenpaydWithdraw(OpenpaydPayoutModel? model,string payload);
        Task UtilaDeposit(UtilaPayload transactionData);
        Task<bool> FundsReversal(FundsReversalModel fundsReversal);
        Task<string> RevertBackFunds(DepositTransferModel transactiondata); 
        Task<string> DepositTransactionStateChange(DepositStateChange depositStateChange);

        Task HandleRequested(RainBody? body, string? type);
        Task HandleCreated(RainBody? body, string? type);
        Task HandleUpdated(RainBody? body, string? type);
        Task HandleCompleted(RainBody? body, string? type);
        Task HandleReversal(RainBody? body, string? type);
        Task HandleRefundCreated(RainBody? body, string? type);
        Task HandleRefundCompleted(RainBody? body, string? type);
        Task createcard(Guid cardid,Guid customerid);
        Task UpdateUserStatus(UserStatusDto? updateUserStatus);

        Task<bool?> AveniaTransfer(string payload);
        Task<string> PatchFeeTransaction(string payload);
        Task UpdaterainuserStatusAndAddress(Guid cardid);
        Task UpdateAMLStatus(AMLCallbackResponse? amlData);
        Task<string?> TopUpPendingTransactions(Guid? transcationId);
        Task HandleCardTransaction(string payload, Guid id, string source);
        Task HandleAuthTransaction(string payload, Guid id, string source);
        Task HandleFeePatch(string payload, Guid id, string source);
        Task Handle3ds(string payload, Guid id, string source);
        Task HandleCardHolder(string payload, Guid id, string source);
        Task HandlePhysicalCardEvent(string payload, Guid id, string source);
        Task HandleWorkEvent(string payload, Guid id, string source);
        Task HandlewalletransactionEvent(string payload, Guid id, string source);


        Task SaveDepositSathoshiCryptoTransaction(DepositTransferModel transactiondata, Guid customerId, Guid payeeId);

        Task SaveDFNSDepositSathoshiCryptoTransaction(DfnsDepositTransfer transactiondatas, Guid customerId, Guid payeeId);
        Task SaveDepositUtilaSathoshiCryptoTransaction(UtilaTransactionModel transactiondatas, Guid customerId, Guid payeeId);
        Task<string> CardCreation(CardCreationModel cardCreation);
        Task StripeCallbackAsync(stripeCallbackResponse? stripeData);
    }
}