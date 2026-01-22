
using Core.API.Modules.Memberships.ViewModel;
using Microsoft.Azure.Amqp.Framing;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Infra
{
    public static class WalletLoggers
    {

        public const string TransactionNotFound = "Transaction not found";



        public const string LoyaltyAccountNotFoundFortheCustomer = "Loyalty account not found for the customer.";
        public const string Insuffiecient_Balance = "Insuffiecient Balance.";
        public const string Invalid_Balance = "Invalid Balance.";
        public const string CustomerWalletNotFoundForGivenCoinAndNetwork = "Customer wallet not found for given coin and network.";
        public const string TransactionInsertion_Execution_Completed_In_service = "TransactionInsertion Execution Completed In service";
        public const string LoyaltyInsertion_Execution_Completed_In_service = "LoyaltyInsertion Execution Completed In service";

        public const string SaveRewardExecutionStarted = "Save Reward Conversion Execution Started:{@rewardWallet}";
        public const string SaveLoyaltyRewardWallet_Execution_Started_In_service = "SaveLoyaltyRewardWalletExecutionStartedInservice";
        public const string SaveLoyaltyRewardWallet_Execution_Completed_In_service = "SaveLoyaltyRewardWalletExecutionCompletedInservice";
        public const string SaveRewardConversionModelValidationFailed = "Save Reward Conversion Model Validation Failed:{@ModelState}";


        public const string AccountsLuExecutionStarted = "Accounts Look Up Execution Started:CustomerId={@CustomerId}";
        public const string AccountsLuExecutionCompleted = "Accounts Look Up Execution Completed :CustomerId={@CustomerId}";

        public const string PayeeLuExecutionStarted = "Payee Look Up Execution Started";
        public const string PayeeLuExecutionCompleted = "Payee Look Up Execution Completed";

        public const string CustomerBankAccountsExecutionStarted = "Customer Bank Accounts Execution Started:CustomerId={@CustomerId}";
        public const string CustomerBankAccountsExecutionCompleted = "Customer Bank Accounts Execution Completed :CustomerId={@CustomerId}";

        public const string SummaryDetailsExecutionStarted = "SummaryDetails Execution Started";
        public const string SummaryDetailsExecutionCompleted = "SummaryDetails Execution Completed";

        public const string CurrencyLuExecutionStarted = "Currency Look Up Execution Started";
        public const string CurrencyLuExecutionCompleted = "Currency Look Up Execution Completed";

        public const string TransactionsExecutionStarted = "Transactions Execution Started";
        public const string AdminExchangeStartedInApplicationService = "AdminExchange Started In Application Service";
        public const string AdminExchangeCompletedInApplicationService = "AdminExchange Completed In Application Service";
        public const string TransactionsExecutionCompleted = "Transactions Execution Completed";

        public const string WalletTransferSummaryExecutionStarted = "WalletTransferSummary Execution Started";
        public const string WalletTransferSummaryExecutionCompleted = "WalletTransferSummary Execution Completed";


        public const string CustomerCardsInfo = "Customer CardsInfo";
        public const string MyCardsThreeCardsInDashBaordCustomer = "MyCards Three Cards in DashBaord Customer";
        public const string MyCardsInAllCardsGiveingCustomer = "MyCards in all Cards Giveing Customer";
        public const string GetCustomerCardsBasedCardDetails = "Get Customer Cards Based Card details";
        public const string SaveCardDetails = "Save Card details";
        public const string CustomerDoingCardFreezeUnfreeze = "Customer doing Card FreezeUnfreeze";
        public const string CustomerDoingCardReportLoss = "Customer doing Card ReportLoss";
        public const string CustomerDoingCardReplacecard = "Customer doing Card Replacecard";
        public const string CustomerDoingCardResendpin = "Customer doing Card Resendpin";
        public const string CustomerDoingCardTerminate = "Customer doing Card Terminate";
        public const string CustomerDoingCardSetPin = "Customer doing Card setPin";
        public const string GetDepositCustomerFeeDetails = "Get Deposit customer Fee Details";
        public const string GetDepositFeeComissionCustomerFeeDetails = "Get DepositFeeComission customer Fee Details";
        public const string CustomerPhysicalCardsTheCrads = "Customer Physical Cards  the Crads";
        public const string GetTheCradDetailsUsingCardId = "Get the Crad Details using CardId";
        public const string GetCardTypeIdDetailss = "Get Card Type Id Detailss";
        public const string CardSuspenseDetailss = "Card suspense Detailss";
        public const string NotificationServiceBusExcutedSuccessfully = "Notification Service Bus Excuted Successfully";
        public const string NotificationServiceBusFailed = "Notification Service Bus failed";

        public const string SwapTransactionExcutionStarted = "Swap Transaction Excution Started";
        public const string ErrorOcuuredInSwapTransaction = "Error Ocuured In Swap Transaction";
        public const string SwapTransactionExcutionStartedInService = "Error Ocuured In Swap Transaction In Service";



        public const string WithdrawTransactionsMethodExecutionStarted = "WithdrawTransactions Method Execution Started customerId:{@customerId}";


        public const string Apply_Card_Method_Execution_Started = "Apply Card Method Excecution Started.";
        public const string In_WalletApplicationService_Apply_Card_Method_Execution_Started = "Apply Card Method Excecution Started in WalletApplicationService :{@applycard}";
        public const string ApplyCard_CustomerAmountsValidations_Method_Execution_Completed = "Apply Card CustomerAmountsValidations Method Execution Completed.";
        public const string ApplyCard_FillModel2CardCreationModel_Method_Execution_Completed = "Apply Card FillModel2CardCreationModel Method Execution Completed : {@kycDtoResponse}";
        public const string ApplyCard_fireblocks_TransferPost_RestCall_Execution_Started = "Apply Card fireblocks TransferPost Method Execution Started. Request : {@inputObj}";
        public const string ApplyCard_fireblocks_TransferPost_RestCall_Execution_Completed = "Apply Card fireblocks TransferPost Method Execution Completed. Responce: {@txId}";
        public const string ApplyCard_FbtoCardCreation_Method_Execution_Completed = "Apply Card FbtoCardCreation Method Execution Completed.";

        public const string ApplyCard_Deposit_Crypto_Execution_Started = "Apply Card /api/v1/Deposit/Crypto/fireblockcallbackasync Method Execution Started. Request : {@inputObj}";
        public const string ApplyCard_Deposit_Crypto_Execution_Completed = "Apply Card /api/v1/Deposit/Crypto/fireblockcallbackasync Method Execution Completed. Response : {@res}";
        public const string In_WalletApplicationService_Apply_Card_Method_Executed_Successfully = "Apply Card Method Excecuted Successfully in WalletApplicationService.";
        public const string WithdrawTransactionsMethodExecutionStartedInService = "WithdrawTransactionsMethod execution started in service";
        public const string ErrorOccuredInWithdrawTransactionsMethod = "Error Occured In WithdrawTransactionsMethod";
        public const string WithdrawTransactionsMethodExecutionCompleted = "WithdrawTransactionsMethod execution completed";

        public const string ExchangeFiatWalletsExecutionStarted = "ExchangeFiatWallets ExecutionStarted:{@customerId}";
        public const string ExchangeFiatWalletsExecutionStartedInService = "ExchangeFiatWallets ExecutionStarted InService";
        public const string ErrorOccuredInExchangeFiatWallets = "Error Occured In ExchangeFiatWallets";

        public const string ErrorOccuredInGetPayoutFiatWallets = "Error Occured In GetPayoutFiatWallets";
        public const string GetPayoutFiatWalletsExecutionCompleted = "Get PayoutFiatWallets Execution Completed";
        public const string GetPayoutFiatWalletsExecutionStarted = "Get PayoutFiatWallets Execution Completed :{@customerId} ,{@walletcode} , {@actiontype}";



        public const string ExchangeFiatWalletsExecutionCompleted = "ExchangeFiatWallets execution completed";

        public const string WithdrawFiatCustomerBanksExecutionStarted = "WithdrawFiatCustomerBanks ExecutionStarted:{@customerId}";
        public const string WithdrawFiatCustomerBanksExecutionStartedInService = "WithdrawFiatCustomerBanks ExecutionStarted InService";
        public const string ErrorOccuredInWithdrawFiatCustomerBanks = "Error Occured In WithdrawFiatCustomerBanks";
        public const string WithdrawFiatCustomerBanksExecutionCompleted = "WithdrawFiatCustomerBanks execution completed";

        public const string VerificationsExecutionStarted = "Verifications Execution Started : @{customerid},{currency},{amount}";
        public const string VerificationsExecutionStartedInService = "VerificationsExecution ExecutionStarted InService";
        public const string ErrorOccuredInVerificationsExecution = "Error Occured In VerificationsExecution";
        public const string VerificationsExecutionCompleted = "VerificationsExecution execution completed";

        public const string GetPayeeLuExecutionStarted = "GetPayeeLu Execution Started : @{customerid},{currency}";
        public const string GetPayeeLuExecutionStartedInService = "GetPayeeLuExecution ExecutionStarted InService";
        public const string ErrorOccuredInGetPayeeLuExecution = "Error Occured In GetPayeeLuExecution";
        public const string GetPayeeLuExecutionCompleted = "GetPayeeLu execution completed";

        public const string WithdrawFiatSummaryExecutionStarted = "WithdrawFiatSummary Execution Started : @{withdrawalModel}";
        public const string WithdrawFiatSummaryExecutionStartedInService = "WithdrawFiatSummary ExecutionStarted InService";
        public const string ErrorOccuredInWithdrawFiatSummary = "Error Occured In WithdrawFiatSummary";
        public const string WithdrawFiatSummaryExecutionCompleted = "WithdrawFiatSummary execution completed";


        public const string BuySellNotificationServiceBusfailed = "BuySell Notification Service Bus failed";
        public const string ErrorOccuredwhileFillingAuditlogSaveSwap = "Error Occured while Filling Auditlog SaveSwap";



        public const string Error_Occured_while_Assign_Cards = "Error Occured while Assign Cards";
        public const string Assign_Cards_Execution_Started = "Assign Cards Execution Started";
        public const string Assign_Cards_Execution_Completed = "Assign Cards Execution Completed";
        public const string AdminFreezeUnFreeze_Execution_Started = "AdminFreezeUnFreeze_Execution_Started";


        public const string Deposit_Fiat_AccountByRefrence_Execution_Started = "Deposit Fiat Account By Refrence Execution Started";
        public const string Deposit_Fiat_AccountByRefrence_Execution_Completed_Sucessfully = "Deposit Fiat Account By Refrence Execution Completed Sucessfully";
        public const string GetBanksDetailsByCustomerId_Execution_Started = "Get Banks Details By CustomerId Execution Started : {@customerId}";
        public const string GetBanksDetailsByCustomerId_Execution_Completed_Successfully = "Get Banks Details By CustomerId Execution Completed Successfully : {@customerId}";



        public const string Error_Occured_WithdrawFiat_StateChange = "Error Occured WithdrawFiat StateChange";
        public const string WithdrawFiat_StateChange_Execution_Started = "WithdrawFiat StateChange Execution Started";
        public const string WithdrawFiat_StateChange_Execution_Completed = "WithdrawFiat StateChange Execution Completed";
        public const string WithdrawFiat_StateChange_Execution_Started_In_service = "WithdrawFiat StateChange Execution Started In Service";



        public const string Error_Occured_CustomerTotalCardsAmount = "Error Occured CustomerTotalCardsAmount";
        public const string CustomerTotalCardsAmount_Execution_Started = "CustomerTotalCardsAmount Execution Started";
        public const string CustomerTotalCardsAmount_Execution_Completed = "CustomerTotalCardsAmount Execution Completed";
        public const string CustomerTotalCardsAmount_Execution_Started_In_service = "CustomerTotalCardsAmount Execution Started In Service";

        public const string GetMerchantDepositandWithdrawDetails_Execution_Started = "GetMerchantDepositandWithdrawDetails_Execution_Started";
        public const string GetMerchantDepositandWithdrawDetails_Execution_Started_In_Service = "GetMerchantDepositandWithdrawDetails_Execution_Started_In_Service";



        public const string ErrorOccuredInGetMerchantDepositandWithdrawDetails = "ErrorOccured In GetMerchantDepositandWithdrawDetails";
        public const string GetMerchantDepositandWithdrawDetails_Execution_Completed_In_Service = "GetMerchantDepositandWithdrawDetails_Execution_Completed_In_Service";
        public const string AvailableBalanceExecutionStarted = "Available balance execution started";
        public const string Error_Occured_In_Get_Available_Balance = "Error Occured InGet AvailableBalance";
        public const string AvailableBalanceExecutionStartedInService = "Available balance execution started in service";
        public const string Get_Available_Balance_Execution_Completed = "Get Available Balance Execution Completed";
        public const string Fiat_Vaults_Execution_Started_In_service = "Fiat_Vaults_Execution_Started_In_Service.";
        public const string Fiat_Vaults_Execution_Completed_In_service = "Fiat_Vaults_Execution_Completed_In_Service.";
        public const string Error_Occured_In_Get_Banks = "Error Occured In Get Banks";


        public const string Error_Occured_In_Fiat_Transactions = "Error Occured In Fiat Transactions";
        public const string Get_Banks_Execution_Started_In_service = "Get_Banks_Execution_Started_In_Service.";
        public const string ErrorMessage = "An error occured. Exception : {ex}; {ErrorCode} ";
        public const string PayeeLookupExecutionStarted = "Payee Lookup Execution Started :CustomerId";
        public const string TransferPayeeLookupExecutionStarted = "Transfer Payee Lookup Execution Started :CustomerId";
        public const string LogError = "An error occured. Exception : {ex}; {ErrorCode} - {CustomerId}";
        public const string Approved = "Approved";

        public const string WithdrawalFiatExecutionStarted = "Withdrawal Fiat Execution Started";
        public const string Withdraw_Fiat_Summary_Execution_Started_In_service = "Withdraw Fiat Summary call Execution Started In Service";
        public const string Withdraw_Fiat_Summary_Execution_Completed_In_service = "Withdraw Fiat Summary call Execution Completed In Service";


        public const string SaveMerchantExecutionStarted = "Save Merchant Execution Started:{@saveMerchant}";
        public const string SaveMerchantExecutionStartedInService = "Save Merchant Execution Started In service";
        public const string ErrorOccuredInSaveMerchant = "Error Occured In Save Merchant";
        public const string MerchantAlreadyExists = "Vault already exists";
        public const string Merchantsavedsuccessfully = "Merchant saved successfully";
        public const string SaveMerchantExecutionCompletedInService = "Save Merchant Execution Completed InService";
        public const string WalletslimitreachedYoucantcreatemorethan3wallets = "Wallets limit reached. You can't create more than 3 wallets";
        public const string InvoiceCreatedSuccessFully = "Invoice Created SuccessFully";


        public const string WalletsNetWorkLUExecutionStarted = "Wallets NetWorkLU Execution Started :{@coinCode}";
        public const string WalletsNetWorkLUByCustomerExecutionStarted = "Wallets NetWorkLU Execution Started :{@coinCode} customerId:{@customerId}";
        public const string ErrorOccuredWalletsNetWorkLU = "Error Occured in Wallets NetWorkLU";
        public const string ErrorOccured_crypto_Payee_lookup = "Error Occured in Wallets Crypto Payee Lookup";

        public const string PayeeCryptoLu_Execution_Started = "PayeeCrypto Lu Execution Started";


        public const string VaultsCryptoExectionStarted = "VaultsCrypto execution started";
        public const string VaultsCryptoExecuting = "VaultsCrypto executing";
        public const string VaultsCryptoExecutionCompleted = "VaultsCrypto execution completed";

        public const string CryptoWalletsByAssetCodeExecutionStarted = "Crypto Wallets Execution Started :{@coinCode} customerId:{@customerId}";
        public const string CryptoWalletsByAssetCodeExecuting = "Crypto Wallets Executing in service";
        public const string CryptoWalletsByAssetCodeExecutioncompleted = "Crypto Wallets Execution completed";


        public const string DepositCryptoTransactionsExectionStarted = "Deposit Crypto Transactions execution started, assetId: {@assetId}";
        public const string DepositFiatTransactionsExectionStarted = "Deposit Fiat Transactions execution started, assetId: {@assetId}";
        public const string WithdrawCryptoTransactionsExectionStarted = "Withdraw Crypto Transactions execution started, assetId: {@assetId}";
        public const string WithdrawFiatTransactionsExectionStarted = "Withdraw Fiat Transactions execution started, assetId: {@assetId}";

        public const string DepositCryptoTransactionsExecting = "DepositCryptoTransactions executing, assetId: {@assetId}";
        public const string DepositCryptoTransactionsExectionCompleted = "DepositCryptoTransactions execution completed";
        public const string DepositFiatVaultsExectionstarted = "Deposit fiat wallets execution started";
        public const string DepositFiatVaultsExecuting = "Deposit fiat wallets executing";
        public const string DepositFiatVaultsExectionCompleted = "Deposit fiat wallets execution completed";

        public const string SaveVaultModelValidations = "Save Vault Model Validations";
        public const string SaveVaultsExecutionStarted = "Save Merchant Execution Started:{@saveMerchant}";
        public const string SaveVaultsExecutionStartedInService = "Save Merchant Execution Started In service:{@saveMerchant}";


        public const string GetCryptoNetworksByassetCodeExecutionStarted = "Get Crypto Networks Execution Started assetCode : {assetCode} customerId {@customerId}";

        public const string WithdrawCryptoConfirmexecutionstarted = "Withdraw Crypto Confirm method execution started, model : {cryptoConfirm}";

        public const string CryptoWithdrawExecutionstarted = "Withdraw Crypto save method execution started, model : {cryptoViewModel}";
        public const string CryptoWithdrawModelErrors = "Crypto Withdraw Model Errors";

        public const string AdminDepositFiatCommissionCalculationStated = "Admin Deposit Fiat Commission Calculation Stated bankid : {bankid}, amount : {grossAmount}";
        public const string AdminDepositFiatCommissionCalculationexecuting = "Admin Deposit Fiat Commission Calculation executing";
        public const string AdminDepositFiatCommissionCalculationcompleted = "Admin Deposit Fiat Commission Calculation execution completed";

        public const string GetFiatDepositByIdExecutionStarted = "Get Fiat Deposit By Id Execution Started : {id}";
        public const string GetFiatDepositByIdExecuting = "Get Fiat Deposit By Id Executing : {id}";
        public const string GetFiatDepositExecutionCompleted = "Get Fiat Deposit Execution completed";

        public const string AdminDepositBanksByCurrencyExecutionStarted = "Admin Deposit Banks By Currency Execution Started id : {id}, bankname : {bankName}";
        public const string UpdateDepositFiatExecutionStarted = "Update Deposit Fiat Execution Started: {adminDepositFiat}";
        public const string AdminDepositfiatExecutionStarted = "Save admin Deposit Fiat Execution Started: {adminDepositFiat}";

        public const string FiatDepositStatechangeExecutionStarted = "Fiat Deposit Statechange Execution Started";
        public const string CryptoDepositStatechangeExecutionStarted = "Crypto Deposit Statechange Execution Started:{depositCryptoStateChnage}";
        public const string FiatDepositStatechangeExecuting = "Fiat Deposit Statechange Executing";
        public const string FiatDepositStatechangeExecutionCompleted = "Fiat Deposit Statechange Execution completed";

        public const string FiatWithdrawStatechangeExecuting = "Fiat Withdraw Statechange Executing";
        public const string FiatWithdrawStatechangeExecutionCompleted = "Fiat Withdraw Statechange Execution completed";

        public const string TransactionsLineGraphMethodExecutionStarted = "Transactions Line Graph Method Execution Started";
        public const string TransactionsLineGraphCalledInService = "Transactions LineGraph Called ";
        public const string TransactionsLineGraphRetrievingInService = "Attempting to retrieve TransactionsLineGraph ";
        public const string TransactionsLineGraphMethodExecutionCompleted = "Transactions Line Graph data retrieved successfully";



        public const string FiatBalancesBarGraphMethodExecutionStarted = "Fiat Balances BarGraph Method Execution Started";
        public const string FiatBalancesBarGraphCalledInService = "Fiat Balances BarGraph Called ";
        public const string FiatBalancesBarGraphRetrievingInService = "Attempting to retrieve FiatBalancesBarGraph with data";
        public const string FiatBalancesBarGraphMethodExecutionCompleted = "Fiat Balances BarGraph data retrieved successfully";

        public const string CryptoBalancesPieChartMethodExecutionStarted = "Crypto Balances PieChart Method Execution Started";
        public const string CryptoBalancesPieChartCalledInService = "Crypto Balances PieChart Called with data";
        public const string CryptoBalancesPieChartRetrievingInService = "Attempting to retrieve CryptoBalancesPieChart with data";
        public const string InvalidcurrencyInCryptoBalancesPieChart = "Invalid Currency recieved In CryptoBalancesPieChart";
        public const string CryptoBalancesPieChartMethodExecutionCompleted = "Crypto Balances Pie Chart data retrieved successfully";

        public const string DashboardkpiMethodExecutionStarted = "Dashboard kpi Method Execution Started";
        public const string DashboardkpiCalledInService = "Dashboard kpi called with data";
        public const string DashboardkpiRetrievingInService = "Attempting to retrieve Dashboardkpi with data";
        public const string DashboardkpiMethodExecutionCompleted = "Dashboard kpi data retrieved successfully";


        public const string Cases_Not_Approved = "Please close the open case before approving this transaction";
        public const string Tokenexchangefailed = "Token exchange failed : {@errorContent}";
        public const string UserIDmismatchafterMFA = "User ID mismatch after MFA : {@state}";
        public const string MFAnotverifiedoruserIDmissing = "MFA not verified or user IDmissingS : {@state}";

        public const string RevertBackFunds_Method_Request_Came = "RevertBackfunds Method Request Came";

        public const string RevertBackFunds_Method_Executed_Successfully = "RevertBackFunds Method Exceuted successfull";




        public const string raincreatecardexecutionstarted = "rain createcard execution started :{@cardid}";
         


        public const string WalletDetailsExecutionStartedInService = "WalletDetailsExecutionStartedInService";
        public const string WalletDetailsExecutionCompleted = "WalletDetails execution completed";

        public const string pooledfiatbalancesExecutionCompleted = "pooled_fiat_balances_Execution_Completed";
        public const string pooledfiatbalancesExecutionStarted = "pooled_fiat_balances_Execution_Started";
        public const string CustomerCryptoWalletDataStarted = "Customer Crypto Wallet Data Started :{@WalletId}";
        public const string GetCustomerCryptWalletDataExecutionStarted = "Get Customer Crypto Wallet Data Execution Started :{@WalletId}";
        public const string GetCustomerCryptWalletDataExecutionCompleted = "Get Customer Crypto Wallet Data Execution Completed";
        public const string CustomerLevelBonus_Request_Object = "CustomerLevelBonus Service Bus Request Object :{@json}";
        public const string CustomerLevelBonusDto_Service_Bus_Failed = "CustomerLevelBonusDto Service Bus Failed. :{@json}";
    }

}


