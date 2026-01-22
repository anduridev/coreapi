using crypto;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Infra
{
    public static class LoggerMessages
    {
        public const string ErrorMessage = "An error occured. Exception : {ex}; {ErrorCode} ";
        public const string KycExecutionStarted = "Kyc Execution Started:{@appname},{@Id}";

        public const string KycExecutionStartedInService = "Kyc Execution Started In Service:{@appname},{@Id}";
        public const string KycExecutionCompleted = "Kyc Execution Completed";
        public const string CustomerskycDetails = "Customers kyc Details  ";

        public const string ListOfEmployeeCardsKExecutionStarted = "ListOfEmployeeCardsKExecution Started:{@customerType},{@employeeId},{@state}";
        public const string ListOfEmployeeCardsKExecutionStartedInService = "ListOfEmployeeCardsKExecution Started In Service:{@EmployeeId},{@customerType} ";
        public const string ErrorOccurredInListOfEmployeeCardsK = "Error Occurred InListOfEmployeeCardsK ";
        public const string GetCustomerDetails = "Get Customer Details";
        public const string AdminCustomerWalletsGrid = "Admin Customer Wallets Grid:{@customerId}";
        public const string statechangeExecutionStarted = "state change Execution Started :{@screenName},{@fromStatus},{@perviousstatus?}";
        public const string ErrorOccurredInstatechange = "ErrorOccurred In statechange";
        public const string statechangeLuExecutionStartedInService = "statechangeLu Execution Started In Service :{@screenName},{@fromStatus},{@perviousstatus?}";
        public const string statechangeLuExecutionCompletedInService = "statechangeLu Execution Completed In Service";
        public const string VerificationExecutionStarted = "Verification Execution Started";
        public const string ErrorOccurredInCustomerProfile = "Error Occurred In Customer Profile";
        public const string ErrorOccurredIncustomerThemeUpdate = "Error Occurred In customer Theme Update";
        public const string CustomerProfileStarted = "Customer Profile Started";
        public const string CustomerProfileExecutionStartedInService = "Customer Profile execution started in service";
        public const string CustomerProfileExecutionCompleted = "Customer Profile execution completed";
        public const string ErrorOccuredInCustomerProfile = "Customer Profile Started";
        public const string SaveImageExecutionStartedInService = "Save image execution started in service:{@updateImage}";
        public const string ErrorOccuredatProfileVerification = "Error Occured at Profile Verification";
        public const string VerificationExecutionStartedInService = "Verification Execution Started In Service:{@verification}";
        public const string VerificationExecutionCompletedInService = "Verification Execution Completed In Service";
        public const string ErrorOccurredInVerification = "ErrorOccurred In Verification";


        public const string GetCustomerskycExecutionStarted = "GetCustomerskyc Execution Started";
        public const string GetCustomerskycExecutionStartedinService = "GetCustomerskyc Execution Started in Service";
        public const string GetCustomerskycExecutionCompletedinService = "GetCustomerskyc Execution Completed in Service";
        public const string ErrorOccurredInGetCustomerskyc = "ErrorOccurred In GetCustomerskyc";

        public const string CreateAccountsExecutionStarted = "CreateAccounts Execution Started:{@id}";
        public const string ErrorOccurredInCreateAccounts = "ErrorOccurred In CreateAccounts";

        public const string CreateMemberShipExecutionStartedInService = "CreateMemberShip Execution Started In Service:{@customerId}";
        public const string CreateMemberShipExecutionCompletedInService = "CreateMemberShip Execution Completed In Service";
        public const string ErrorOccurredInCreateMemberShip = "ErrorOccurred In CreateMemberShip";

        public const string GetCustomerKExecutionStarted = "GetCustomerK Execution Started:{@customerId}";
        public const string GetAdminWalletsExecutionStarted = "GetAdminWallets ExecutionStarted Execution Started:{@customerId}";
        public const string ErrorOccurredInGetCustomerK = "ErrorOccurred In GetCustomerK";
        public const string ErrorOccurredInAdminWallets = "ErrorOccurred In AdminWallets";
        public const string CustomerWalletsExecutionStartedInService = "CustomerWallets Execution Started In Service:{@customerId}";
        public const string CustomerWalletsExecutionStartedInApplicationService = "CustomerWallets Execution Started In Application Service:{@customerId}";
        public const string CustomerWalletsExecutionCompletedInService = "CustomerWallets Execution Completed In Service";
        public const string CustomerWalletsExecutionCompletedInApplicationService = "CustomerWallets Execution Completed In Application Service";
        public const string ErrorOccurredInCustomerWallets = "ErrorOccurred In CustomerWallets";

        public const string AdminAppsExecutionStarted = "AdminApps Execution Started";
        public const string AdminAppsExecutionCompleted = "AdminApps Execution Completed";
        public const string ErrorOccurredInAdminApps = "ErrorOccurred In AdminApps";

        public const string PaidCurrencyLuExecutionStarted = "PaidCurrencyLu Execution Started";
        public const string PaidCurrencyLuExecutionStartedInService = "PaidCurrencyLu Execution Started In Service";
        public const string PaidCurrencyLuExecutionCompletedInService = "PaidCurrencyLu Execution Completed In Service";
        public const string ErrorOccurredInPaidCurrencyLu = "ErrorOccurred In PaidCurrencyLu";

        public const string GetuserNameExecutionStarted = "GetuserName Execution Started :{@email},{@name}";
        public const string GetuserNameExecutionStartedInService = "GetuserName Execution Started In Service :{@email},{@name}";
        public const string GetuserNameExecutionCompletedInService = "GetuserName Execution Completed In Service ";
        public const string ErrorOccurredInGetuserName = "ErrorOccurred In GetuserName";

        public const string StateUpdateExecutionStarted = "StateUpdate Execution Started :{@customerStatusVm}";
        public const string pooledAccountStateUpdateExecutionStarted = "pooledAccountStateUpdate Execution Started :{@pooledAccountState}";
        public const string customerThemeExecutionStarted = "customerTheme Execution Started :{@customerTheme}";
        public const string StateUpdateExecutionStartedInService = "StateUpdate Execution Started In Service :{@customerStatusVm}";
        public const string StateUpdateExecutionCompletedInService = "StateUpdate Execution Completed In Service ";
        public const string ErrorOccurredInStateUpdate = "ErrorOccurred In StateUpdate";
        public const string Kyc_Execution_Started = "Kyc Execution Started";

        public const string StatesLuExecutionStarted = "StatesLu Execution Started ";
        public const string StatesLuExecutionStartedInService = "StatesLu Execution Started In Service country:{@country}";
        public const string StatesLuExecutionCompletedInService = "StatesLu Execution Completed In Service ";
        public const string ErrorOccurredInStatesLu = "ErrorOccurred In StatesLu";

        public const string cardTransactionsKExecutionStarted = "cardTransactionsK Execution Started :{@customerId},{@type}";
        public const string cardTransactionsKExecutionStartedInService = "cardTransactionsK Execution Started In Service :{@customerId},{@type}";
        public const string cardTransactionsKExecutionCompletedInService = "cardTransactionsK Execution Completed In Service";
        public const string ErrorOccurredIncardTransactionsK = "ErrorOccurred In cardTransactionsK";



        //CommonController 
        public const string SecurityQuestionsLuExecutionStarted = "SecurityQuestionsLu Execution Started";
        public const string SecurityQuestionsLuExecutionStartedInService = "SecurityQuestionsLu Execution Started In Service";
        public const string SecurityQuestionsLuExecutionCompletedInService = "SecurityQuestionsLu Execution Completed In Service";
        public const string ErrorOccurredInSecurityQuestionsLu = "ErrorOccurred In SecurityQuestionsLu";

        public const string GetJsonListExecutionStarted = "GetJsonList Execution Started";
        public const string GetJsonListExecutionCompleted = "GetJsonList Execution Completed";
        public const string GetJsonListExecutionStartedInService = "GetJsonList Execution Started In Service:{@ccNames}";
        public const string GetJsonListExecutionCompletedInService = "GetJsonList Execution Started In Completed";
        public const string ErrorOccurredInGetJsonList = "ErrorOccurred In GetJsonList";

        public const string CountryLuExecutionStarted = "CountryLu Execution Started";
        public const string CountryLuExecutionCompleted = "CountryLu Execution Completed";
        public const string ErrorOccurredInCountryLu = "ErrorOccurred In CountryLu";

        public const string ExchangeTransactionTypesExecutionStarted = "Exchange Transaction Types Execution Started";
        public const string ExchangeTransactionTypesExecutionCompleted = "Exchange Transaction Types Execution Completed";
        public const string ErrorOccurredInExchangeTransactionTypes = "ErrorOccurred In Exchange Transaction Types";

        public const string BankTransactionTypesExecutionStarted = "Bank Transaction Types Execution Started";
        public const string BankTransactionTypesExecutionCompleted = "Bank Transaction Types Execution Completed";
        public const string ErrorOccurredInBankTransactionTypes = "ErrorOccurred In Bank Transaction Types";

        public const string ReadNotificationsError = "ReadNotifications";

        public const string CardCreationLuExecutionStarted = "CardCreationLu Execution Started";
        public const string CardCreationLuExecutionCompleted = "CardCreationLu Execution Completed";
        public const string ErrorOccurredInCardCreationLu = "ErrorOccurred In CardCreationLu";

        public const string FiatCurrenciesExecutionStarted = "FiatCurrencies Execution Started";
        public const string FiatCurrenciesExecutionCompleted = "FiatCurrencies Execution Completed";
        public const string ErrorOccurredInFiatCurrencies = "ErrorOccurred In FiatCurrencies";

        public const string TransactionLookUpExecutionStarted = "TransactionLookUp Execution Started";
        public const string TransactionLookUpExecutionCompleted = "TransactionLookUp Execution Completed";
        public const string ErrorOccurredInTransactionLookUp = "ErrorOccurred In TransactionLookUp";


        public const string CardTypeLookupExecutionStarted = "CardTypeLookup Execution Started";
        public const string CardTypeLookupExecutionCompleted = "CardTypeLookup Execution Completed";
        public const string ErrorOccurredInCardTypeLookup = "ErrorOccurred In CardTypeLookup";



        public const string ProfileViewExecutionStarted = "ProfileView Execution Started :{@customerId}";
        public const string CustomerKycDetailsExecutionStarted = "CustomerKycDetails Execution Started :{@customerId}";
        public const string ProfileViewExecutionStartedInService = "ProfileView Execution Started In Service :{@customerId}";
        public const string CustomerKycDetailsExecutionStartedInApplicationService = "CustomerKycDetails Execution Started In Application Service :{@customerId}";
        public const string ProfileViewExecutionCompletedInService = "ProfileView Execution Completed In Service";
        public const string CustomerKycDetailsExecutionCompletedInApplicationService = "CustomerKycDetails Execution Completed In Application Service";
        public const string ErrorOccurredInProfileView = "ErrorOccurred In ProfileView";
        public const string ErrorOccurredInCustomerKycDetails = "ErrorOccurred In CustomerKycDetails";

        public const string CustomerProfileKExecutionStarted = "CustomerProfileK Execution Started :{@customerId}";
        public const string CustomerProfileKExecutionStartedInService = "CustomerProfileK Execution Started In Service :{@customerId}";
        public const string CustomerProfileKExecutionCompletedInService = "CustomerProfileK Execution Completed In Service";
        public const string ErrorOccurredInCustomerProfileK = "ErrorOccurred In CustomerProfileK";

        public const string UpdateProfileExecutionStarted = "UpdateProfile Execution Started :{@customerId},{@editProfile}";
        public const string LogoutExecutionStarted = "Logout Execution Started :{@customerId},{@editProfile}";
        public const string LoginExecutionStarted = "Login Execution Started :{@customerId},{@editProfile}";
        public const string LogoutExecutionCompleted = "Logout Execution Completed :{@customerId},{@editProfile}";
        public const string UpdateProfileExecutionStartedInService = "UpdateProfile Execution Started In Service:{@customerId},{@editProfile}";
        public const string UpdateProfileExecutionCompletedInService = "UpdateProfile Execution Completed In Service";
        public const string ProfileUpdatedSuccessfully = "Profile Updated Successfully";
        public const string ErrorOccurredInUpdateProfile = "ErrorOccurred In UpdateProfile";

        public const string GetUserProfileExecutionStarted = "GetUserProfile Execution Started :{@customerId}";
        public const string GetUserProfileExecutionStartedInService = "GetUserProfile Execution Started In Service:{@customerId}";
        public const string GetUserProfileExecutionCompletedInService = "GetUserProfile Execution Completed In Service :{@customerId}";
        public const string ErrorOccurredInGetUserProfile = "ErrorOccurred In  GetUserProfile";
        public const string GetAddressGridExecutionStarted = "Get Address Grid Execution Started";
        public const string ErrorOccurredInAddressGrid = "Error Occurred In Address Grid";
        public const string AddressLuExecutionStarted = "AddressLu Execution Started";
        public const string ErrorOccurredInAddressLu = "Error Occurred In AddressLu";
        public const string GetAddressGridExecutionSucessfully = "Get Address Grid Execution Sucessfully";
        public const string GetCustomerAddressExecutionStarted = "Get Customer Address Execution Started :{@customerId}";
        public const string ErrorOccurredGetCustomerAddressList = "Error Occurred Get Customer AddressList :{@customerId}";
        public const string AddressViewExecutionStarted = "Address View Execution Started :{@id}";
        public const string ErrorOccurredAddressView = "Error Occurred Address View:{@addressId}";
        public const string AddressSaveExecutionStarted = "Address Save Execution Started:{@saveAddress}";
        public const string AddressSaveSucessfully = "Address Save Sucessfully:{@saveAddress}";
        public const string ErrorOccuredAddressSave = "Error Occured in Address Save:{@saveAddress}";
        public const string CustomerAddressUpdateExecutionStarted = "Customer Address Update Execution Started:{@updateAddress}";
        public const string CustomerAddressUpdatedSucessfully = "CustomerAddressUpdatedSucessfully";
        public const string ErrorOccuredCustomerAddressUpdate = "Error Occured Customer Address Update:{@updateAddress}";
        public const string CustomerDepositCarddetailsExecutionStarted = "Customer Deposit Card details Execution Started:{@customerId},{@cardId},{@amount}";
        public const string ErrorOccuredDepositCarddetails = "Error Occured in  Deposit Card details";
        public const string CustomerWalletdetailsExecutionStarted = "Customer Wallet details Execution Started :{@customerId}";
        public const string ErrorOccuredCustomerWalletdetails = "Error Occured in  Customer Wallet details";
        public const string CustomerNewCardsExecutionStarted = "Customer New Cards Execution Started :{@customerId}";
        public const string ErrorOccuredCustomerNewCards = "Error Occured in Customer New Cards";
        public const string CustomerApplyCardsExecutionStarted = "Customer Apply Cards Execution Started :{@CardId}";
        public const string CustomerApplyCardsExecutionSucessfully = "Customer Apply Cards Execution Sucessfully :{@CardId}";
        public const string ErrorOccuredCustomerApplyCards = "Error Occured in Customer Apply Cards";
        public const string CustomerCardsDeatilsInfoExecutionStarted = "Customer Cards Deatils Info Execution Started :{@customerId},{@cardId}";
        public const string ErrorOccuredCustomerCardsDeatilsInfo = "Error Occured in Customer Cards Deatils Info";
        public const string CustomerCardsDeatilsFeeInfoExecutionStarted = "Customer Cards Deatils Fee Info Execution Started :{@customerid},{CardId}";
        public const string ErrorOccuredCustomerCardsDeatilsFeeInfo = "Error Occured in Customer Cards Deatils Fee Info";
        public const string WalletsNetWorkLUExecutionStarted = "Wallets NetWorkLU Execution Started :{@coinCode}";
        public const string WalletsNetWorkLUByCustomerExecutionStarted = "Wallets NetWorkLU Execution Started :{@coinCode} customerId:{@customerId}";
        public const string ErrorOccuredWalletsNetWorkLU = "Error Occured in Wallets NetWorkLU";
        public const string SaveImageModelObject = "Save Image Model Object";
        public const string SaveImageExecutionStarted = "Save Image Execution Started:{@updateImage}";
        public const string SaveImageExecutionCompleted = "Save Image Execution Completed";
        public const string ErrorOccurredInCustomerProfileUpdate = "Error Occurred In Customer Profile Update";
        public const string ErrorOccuredInUpdateAddress = "An error occured while updating the address";
        public const string GetNetworkLookUpExecutionStarted = "Get Network LookUp Execution Started";

        //Notification Controller
        public const string GetNotoificationsExecutionStarted = "GetNotoifications Execution Started :{@customerId}";
        public const string GetNotoificationsExecutionStartedInService = "GetNotoifications Execution Started In Service:{@customerId}";
        public const string GetNotoificationsExecutionCompletedInService = "GetNotoifications Execution Completed";
        public const string ErrorOccurredInGetNotoifications = "ErrorOccurred In  GetNotoifications";

        public const string SaveUserTokenExecutionStarted = "SaveUserToken Execution Started :{@token}";
        public const string SaveUserTokenExecutionStartedInService = "SaveUserToken Execution Started In Service :{@token}";
        public const string SaveUserTokenExecutionCompleted = "SaveUserToken Execution Completed In Service ";
        public const string ErrorOccurredInSaveUserToken = "ErrorOccurred In SaveUserToken";

        public const string DeleteUserTokenExecutionStarted = "DeleteUserToken Execution Started :{@token}";
        public const string DeleteUserTokenExecutionStartedInService = "DeleteUserToken Execution Started In Service:{@token}";
        public const string DeleteUserTokenExecutionCompleted = "DeleteUserToken Execution Completed";
        public const string ErrorOccurredInDeleteUserToken = "ErrorOccurred In  DeleteUserToken";

        public const string UpdateReadCountExecutionStarted = "UpdateReadCount Execution Started :{@notifications}";
        public const string UpdateReadCountExecutionStartedInService = "UpdateReadCount Execution Started In Service:{@notifications}";
        public const string UpdateReadCountExecutionCompleted = "UpdateReadCount Execution Completed";
        public const string ErrorOccurredInUpdateReadCount = "ErrorOccurred In  UpdateReadCount";

        public const string UnReadCountExecutionStarted = "UnReadCount Execution Started :{@customerId}";
        public const string UnReadCountExecutionStartedInService = "UnReadCount Execution Started In Service:{@customerId}";
        public const string UnReadCountExecutionCompleted = "UnReadCount Execution Completed";
        public const string ErrorOccurredInUnReadCount = "ErrorOccurred In  UnReadCount";


        public const string Get2faExecutionStarted = "Get 2fa Execution Started";
        public const string CryptoToFiatTracePointExecutionStarted = "Exchange ApplicationService CryptoToFiat Trace Point Execution Started";
        public const string SetCryptoTracePointExecutionStarted = "SetCrypto Trace Point Execution Started";
        public const string SetCryptoTracePointExecutedSucessfully = "SetCrypto Trace Point Executed Sucessfully";
        public const string SetFiatTracePointExecutionStarted = "SetFiat Trace Point Execution Started";
        public const string SetFiatTracePointExecutedSucessfully = "SetFiat Trace Point Executed Sucessfully";
        public const string ErrorOccuredatCrypFiatConverter = "Error occured at Get CrypFiatConverter";
        public const string CryptoToCryptoTracePointExecutionStarted = "Exchange ApplicationService CryptoToCrypto Trace Point Execution Started";
        public const string GetCryptoToCryptoExecutionStarted = "CryptoToCrypto exceution started";
        public const string ErrorOccuredInGetCryptoToCrypto = "An error occured while getting CryptoToCrypto";
        public const string GetCryptoToCryptoExecutionCompleted = "CryptoToCrypto exceution completed";
        public const string GetCryptoToFiatExecutionStarted = "CryptoToFiat exceution started";
        public const string GetCryptoToFiatExecutionCompleted = "CryptoToFiat exceution completed";
        public const string ErrorOccuredInGetCryptoToFiat = "An error occured while getting  CryptoToFiat";
        public const string ListOfCustomerCardsKExecutionStartedInService = "List Of Customer CardsK Execution Started In Service";



        //Products
        public const string ProductsGridMethodExecutionStarted = "ProductsGrid Method Execution Started";
        public const string ProductsGridMethodExecutionCompleted = "ProductsGrid Method Execution Completed";
        public const string ProductsGridExecutionStartedInService = "ProductsGrid Execution Started InService";
        public const string ErrorOccuredInProductsGrid = "An error occured while getting the products";

        public const string ProductsActiveInActiveMethodExecutionStarted = "ProductsActiveInActive Method Execution Started";
        public const string ProductsActiveInActiveExecutionStartedInService = "ProductsActiveInActive Execution Started InService productsActiveInActiveDto:{@productsActiveInActiveDto},id:{@id}";
        public const string ProductsActiveInActiveExecutionCompletedInService = "ProductsActiveInActive Execution Completed InService";


        //AddressBook

        public const string PayeetSaveExecutionStarted = "payee Fiat Save Execution Started";
        public const string PayeetSaveExecutionCompleted= "payee Fiat Save Execution Completed";
        public const string ErrorOccurredInPayeeFiatSave = "Error Occurred In Payee Fiat Save";
        public const string ErrorOccurredInFavouriteName = "Error Occurred In FavouriteName";
        public const string ErrorOccurredInaccountnumberValidations = "Error Occurred In accountnumber Validations";
        public const string ErrorOccurredInibannumberValidation = "Error Occurred In ibannumber Validation";


        public const string PayeesExecutionStarted = "Payee Execution Started";
        public const string ErrorOccurredInPayees = "Error Occurred In Payee";
        public const string PayeesExecutionSucessFully = "Payee  Execution SucessFully";

        public const string PayeetUpdateExecutionStarted = "Payee Fiat Update Execution Started";
        public const string ErrorOccurredInPayeeFiatUpdate = "Error Occurred In Payee Fiat Update";
        public const string PayeeFiatUpdateExecutionSucessFully = "Payee Fiat Update Execution SucessFully";
        public const string PayeesViewExecutionStarted = "Payees View Execution Started";

        public const string PayeeCryptoModelValidationsExecutionStarted = "payee Crypto ModelValidations Execution Started";
        public const string PayeeCryptoModelValidationsExecutionCompleted = "payee Crypto ModelValidations Execution Completed";


        public const string PayeeCryptoSaveExecutionStarted = "payee Crypto Save Execution Started";
        public const string ErrorOccurredInPayeeCryptoSave = "Error Occurred In Payee Crypto Save";
        public const string PayeeCryptoSaveExecutionSucessFully = "Payee Crypto Save Execution SucessFully";
        public const string PayeeCryptoSaveExecutionSucessfully = "Payee Crypto Save Execution Sucessfully";
        public const string PayeeCryptoUpdateExecutionStarted = "Payee Crypto Update Execution Started";
        public const string PayeeCryptoUpdatedExecutionSucessfully = "Payee Crypto Updated Execution  Sucessfully";
        public const string ErrorOccurredInPayeeCryptoUpdate = "Error Occurred In Payee CryptoUpdate";
        public const string PayeeCryptoViewExecutionStarted = "Payee Crypto View Execution Started";
        public const string ErrorOccurredInPayeeCryptoView = "Error Occurred In Payee Crypto View";
        public const string UserActiveInactiveObject = "UserActive Inactive Object";
        public const string WalletUserActiveInactiveObject = "Wallet UserActive Inactive Object";
        public const string ErrorOccuredatUserActiveInactive = "Error Occuredat User ActiveInactive";
        public const string ErrorOccuredatActiveInactive = "ErrorOccuredatActiveInactive";

        public const string FeedBackExecutionStarted = "FeedBackExecutionStarted";
        public const string ErrorOccurredInFeedBack = "ErrorOccurredInFeedBack";
        public const string CoinsExecutionStarted = "Coins Execution Started";
        public const string GetCoinsExecutionStarted = "Get Coins Execution Started";
        public const string ErrorOccuredInGetCoins = "Error Occured In GetCoins";
        public const string BuySellMemberCoinDetailCallExecutionStarted = "BuySell Member CoinDetail Call Execution Started";
        public const string Verificationfields = "Verification fields";
        public const string ErrorOccuredatVerificationfields = "Error Occured at Verification fields";
        public const string UpdateSecurityTracePointExecutionStarted = "Update Security Trace Point Execution Started";
        public const string UpdateSecurityObject = "Update Security Object";
        public const string ErrorOccuredatUpdateSecurity = "Error Occured at UpdateSecurity";
        public const string Fetching_The_Referrral_Details = "Fetching_The_Referrral_Details";
        public const string Error_Occured_In_the_Referral_Details = "Error_Occured_In_the_Referral_Details";
        public const string Referral_Details_Fetching_Started = "Referral_Details_Fetching_Started";
        public const string Referral_Details_Fetching_Completed_Successfully = "Referral_Details_Fetching_Completed_Successfully";
        public const string Error_Occured_In_Referral_Details = "Error_Occured_In_Referral_Details";
        public const string FiatLUExecutionStarted = "FiatLUExecutionStarted";
        public const string BanksLUExecutionStarted = "BanksLUExecutionStarted";
        public const string AccountDetailsExecutionStarted = "AccountDetails Execution Started";
        public const string AccountDetailsExecutionStartedInService = "AccountDetailsExecutionStartedInService currency:{@currency},customerId:{@customerId}";
        public const string AccountDetailsExecutionCompletedInService = "AccountDetailsExecutionCompletedInService";
        public const string BanksLUExecutionStartedInService = "BanksLUExecutionStarted InService";
        public const string BankAccountDetailsExecutionStarted = "BankAccountDetails Execution Started ";
        public const string BanksWithCurrencyExecutionStarted = "BanksWithCurrency Execution Started";
        public const string BanksWithCurrencyExecutionStartedInService = "BanksWithCurrency Execution Started InService customerId:{@customerId},currency:{@currecny}";
        public const string BanksWithCurrencyExecutionCompletedInService = "BanksWithCurrency Execution Completed InService";


        //validation messages
        public const string User_verifications_are_not_yet_verified = "User verifications are not yet verified ";

        public const string VerficationsNotVerfied = "Verifications are still pending. Please complete all verifications before account approval.";


        public const string CurrencyLUExecutionStarted = "CurrencyLU Execution Started";
        public const string CurrencyLUExecutionStartedInService = "CurrencyLU Execution Started InService customerId:{@customerId}, currency:{@currency}";
        public const string CurrencyLUExecutionCompletedInService = "CurrencyLU Execution Completed InService";
        public const string ErrorOccurredInCurrencyLU = "Error Occurred In CurrencyLU";
        public const string CurrencyLUExecutionSucessFully = "CurrencyLU Execution SucessFully";

        public const string ManageAccountRefferalsMethodExecutionStarted = "ManageAccountRefferals Method Execution Started";
        public const string ManageAccountRefferalsExecutionStarted = "ManageAccountRefferals Execution Started customerId:{@customerId},refferalCode:{@refferalCode}";
        public const string ErrorOccurredInManageAccountRefferals = "Error Occurred In ManageAccountRefferals";


        public const string SecurityApplicationServiceGetVerificationFieldsMethodExecutionStarted = "SecurityApplicationService GetVerificationFields Method Execution Started customerId:{@customerId}";
        public const string SecurityApplicationServiceGetVerificationFieldsMethodExecutioncompleted = "SecurityApplicationService GetVerificationFields Method Execution completed customerId:{@customerId}";

        public const string Customersecuritydatanotfound = "Customer security data not found";
        public const string Invalidsecurityaspect = "Invalid security aspect";
        public const string GetAuthorizationToken_Execution_Started = "GetAuthorizationToken Execution Started";
        public const string AuthorizationToken_Execution_Completed = "GetAuthorizationToken Execution Completed";

        #region Products

        public const string SaveProductsExecutionStarted = "product save execution started obj:{@productsSaveVm}";
        public const string SaveProductsExecutionStartedInService = "product save execution started in service obj:{@productsSaveVm}";
        public const string SaveProductsExecutionCompleted = "product save execution completed";
        public const string ErrorOccuredInProductSave = "Error occured in product save";

        public const string UpdateProductsExecutionStarted = "product update execution started obj:{@productsSaveVm}";
        public const string UpdateProductsExecutionStartedInService = "product update execution started in service obj:{@productsSaveVm}";
        public const string UpdateProductsExecutionCompleted = "product update execution completed";
        public const string ErrorOccuredInProductUpdate = "Error occured in product update";

        public const string ProductDetailExecutionStarted = "product details execution started";
        public const string ProductDetailExecutionStartedInService = "product details execution started in service";
        public const string ProductDetailExecutionCompleted = "product detail execution completed";
        public const string ErrorOccuredInProductDetail = "Error occured in product detail";

        public const string ErrorOccuredInCustomerSummary = "Error occured in Customer Summary";

        public const string CustomerSummaryExecutionStartedInService = "Customer Summary Execution Started InService";
        public const string CustomerSummaryExecutionStarted = "Customer Summary Execution Started ";
        public const string CustomerCardsSummaryExecutionStarted = "Customer Cards Summary Execution Started ";
        public const string CustomerCardsSummaryExecutionStartedInService = "Customer Cards Summary Execution Started InService";
        public const string ErrorOccuredInCustomerCardsSummary = "Error occured in Customer Cards Summary";



        public const string GetProductsJsonListMethodExecutionStarted = "GetProductsJsonList Method Execution Started";
        public const string GetProductsJsonListMethodExecutionCompleted = "GetProductsJsonList Method Execution Completed";
        public const string GetProductsJsonListExecutionStartedInservice = "GetProductsJsonList Execution Started Inserice ccNames:{@ccNames}";
        public const string GetProductsJsonListExecutionCompletedInservice = "GetProductsJsonList Execution Completed Inserice";
        public const string ErrorOccurredInGetProductsJsonList = "ErrorOccurred In GetProductsJsonList";

        public const string ErrorOccurredInRegistrationAuditlog = "ErrorOccurred In RegistrationAuditlog";






        public const string MetafNetworkLuExecutionStarted = "MetafNetworkLu Execution Started";
        public const string MetafNetworkLuExecutionStartedInService = "MetafNetworkLu Execution Started InService}";
        public const string MetafNetworkLuExecutionCompletedInService = "MetafNetworkLu Execution Completed InService";
        public const string ErrorOccurredInMetafNetworkLu = "Error Occurred In MetafNetworkLu";
        public const string MetafNetworkLuExecutionSucessFully = "MetafNetworkLu Execution SucessFully";

        public const string Metafnetworknotfound = "Metaf network not found.";

        #endregion


        public const string MobileVersionExecutionStarted = "Mobile Version Execution Started";
        public const string ErrorOccuredMobileVersions = "ErrorOccuredMobileVersions";

        public const string SaveMobileVersionExecutionStarted = "Save Mobile Version Execution Started";
        public const string ErrorOccuredInSaveMobileVersions = "Error Occured In Save MobileVersions";

        public const string TemplateContentExecutionStarted = "Template Content Execution Started";
        public const string ErrorOccuredTemplateContent = "Error Occured Template Content";

        public const string SelfSignedExecutionStarted = "SelfSigned Execution Started";
        public const string ErrorOccuredSelfSigned = "Error Occured in SelfSigned";

        public const string FeedbackSaveExecutionStarted = "Feedback Save Execution Started:{@saveFeedback}";
        public const string ErrorOccuredFeedbackSave = "Error Occured in Feedback Save:{@saveFeedback}";

        public const string KycNotesLuExecutionStarted = "KycNotesLu Execution Started";
        public const string ErrorOccurredInKycNotesLu = "ErrorOccurred In KycNotesLu";
        public const string KycNotesLuExecutionStartedInService = "KycNotesLu Execution Started In Service Types:{@types}";
        public const string KycNotesLuExecutionCompletedInService = "KycNotesLu Execution Completed In Service ";


        public const string KYCRequirementsLuExecutionStarted = "KYCRequirementsLu Execution Started";
        public const string ErrorOccurredInKYCRequirementsLu = "ErrorOccurred In KYCRequirementsLu";
        public const string KYCRequirementsLuExecutionStartedInService = "KYCRequirementsLu Execution Started In Service Requirements:{@requirements}";
        public const string KYCRequirementsLuExecutionCompletedInService = "KYCRequirementsLu Execution Completed In Service ";


        public const string CountryTownLuExecutionStarted = "CountryTownLu Execution Started";
        public const string ErrorOccurredInCountryTownLu = "ErrorOccurred In CountryTownLu";
        public const string CountryTownLuExecutionStartedInService = "CountryTownLu Execution Started In Service";
        public const string CountryTownLuExecutionCompletedInService = "CountryTownLu Execution Completed In Service ";

        public const string SelfSignedSaveExecutionStartedInService = "Self Signed Save Execution Started In Service";
        public const string SelfSignedSaveExecutionCompleted = "Self Signed Save Execution Completed";
        public const string SelfSignedSaveExecutionStarted = "Self signed execution started";
        public const string ErrorOccuredInSelfSignedSave = "Error occured while saving the self signed";



        public const string Error_Occurred_In_AdminMenu_Lu = "Error Occurred In AdminMenu Lu";
        public const string AdminMenu_Lu_Execution_Started = "AdminMenu LookUp Execution Started";
        public const string AdminMenu_Lu_Execution_Started_In_Service = "AdminMenu LookUp Execution Started In Service";
        public const string AdminMenu_Lu_Execution_Completed_In_Service = "AdminMenu LookUp Execution Completed In Service";
        public const string AdminMenu_Lu_Execution_Completed= "AdminMenu LookUp Execution Completed";

        public const string ErrorOccurred_In_MenuLinks = "Error Occurred In MenuLinks";
        public const string ErrorOccurred_In_Permissions = "Error Occurred In Permissions";


   
        public const string KYCInformationExecutionStarted = "KYCInformation Method Execution Started";
        public const string ErrorOccurredInKYCInformation = "ErrorOccurred In KYCInformation Method"; 
        public const string KYCInformationExecutionStartedInService = "KYCInformation Execution Started In Service";


        public const string StateChangeLUExecutionStarted = "StateChangeLU Execution Started";
        public const string StateChangeLUExecutionStartedInService = "StateChangeLU Execution Started InService customerId:{@customerId}, currency:{@currency}";
        public const string StateChangeLUExecutionCompletedInService = "StateChangeLU Execution Completed InService";
        public const string ErrorOccurredInStateChangeLU = "Error Occurred In CurrencyLU";



        public const string GetReportsExecutionStarted = "GetReports execution started";
        public const string ErrorGetReportsExecution = "Error occurred in GetReports execution";
        public const string GetReportsExecutionCompleted = "GetReports execution completed";
        
        public const string VerifyWalletAddressStarted = "VerifyWalletAddress execution started";
        public const string ErrorVerifyWalletAddressExecution = "Error occurred in VerifyWalletAddress execution";
        public const string VerifyWalletAddressExecutionCompleted = "VerifyWalletAddress execution completed";

        public const string ProductsFiatCurrencyLookUpExecutionStarted = "ProductsFiatCurrencyLookUp Execution Started";
        public const string ProductsFiatCurrencyLookUpExecutionCompleted = "ProductsFiatCurrencyLookUp Execution Completed";
        public const string ErrorOccurredInProductsFiatCurrencyLookUp = "ErrorOccurred In ProductsFiatCurrencyLookUp";

        public const string UsersLookUpExecutionStarted = "UsersLookUp execution started";
        public const string ErrorOccurredInUsersLookUp = "Error occurred in UsersLookUp";
        public const string CustomerCommissionsSaveExecutionStarted = "CustomerCommissions Save Execution Started:{@saveCustomerCommissions}";
        public const string ErrorOccuredCustomerCommissionsSave = "Error Occured in CustomerCommissions Save:{@saveCustomerCommissions}";

        public const string AuditlogInfoStarted = "AuditlogInfo execution started";
        public const string ErrorOccuredatAuditlogInfo = "Error occurred in AuditlogInfo";
        public const string AuditlogInfoCompleted = "AuditlogInfo execution completed";
        public const string AuditlogexecutionStarted = "Auditlog execution started ,payload :{@payload}";

        public const string TrasactionTypeLuExecutionStarted = "TrasactionTypeLu execution started";
        public const string ErrorTrasactionTypeLuExecution = "Error occurred in TrasactionTypeLu execution";
        public const string TrasactionTypeLuExecutionCompleted = "TrasactionTypeLu execution completed";

        public const string CustomerPayeesExecutionStarted = "CustomerPayees Execution Started";
        public const string ErrorOccurredInCustomerPayees = "Error Occurred In CustomerPayees";
        public const string CustomerPayeesExecutionSucessFully = "CustomerPayees  Execution SucessFully";



        public const string ErrorOccurredInTokenActiveInActive = "Error Occurred In TokenActiveInActive";
        public const string ErrorOccurredInTokensK = "Error Occurred In TokensK";
        public const string ErrorOccurredInUpdateAdminEmail = "Error Occurred In UpdateAdminEmail";
        public const string TokensGridExecutionStarted = "Tokens Grid Execution Started";
        public const string UpdateAdminEmailExecutionStarted = "UpdateAdminEmail Execution Started";
        public const string TokenActiveInActiveMethodExecutionStarted = "TokenActiveInActive Method Execution Started";
        public const string BankProvidersLuMethodExecutionStarted = "BankProvidersLu Method Execution Started";
        public const string BankProvidersLuMethodExecutionStartedInService = "BankProvidersLu Method Execution Started In Service";
        public const string BankProvidersLuMethodExecutionCompletedInService = "BankProvidersLu Method Execution Completed In Service";
        public const string SaveKYCDetailsMethodExecutionStarted = "SaveKYCDetails Method Execution Started";
        public const string SaveKYCDetailsMethodExecutionStartedInService = "SaveKYCDetails Method Execution Started In Service";
        public const string SaveKYCDetailsMethodExecutionCompletedInService = "SaveKYCDetails Method Execution Completed In Service";
        public const string GetKycDetailsMethodExecutionStarted = "GetKycDetails Method Execution Started";
        public const string GetKycDetailsMethodExecutionStartedInService = "GetKycDetails Method Execution Started In Service";
        public const string GetKycDetailsMethodExecutionCompletedInService = "GetKycDetails Method Execution Completed In Service";
        public const string UpdateKYCDetailsMethodExecutionStarted = "UpdateKYCDetails Method Execution Started";
        public const string UpdateKYCDetailsMethodExecutionStartedInService = "UpdateKYCDetails Method Execution Started In Service";
        public const string UpdateKYCDetailsMethodExecutionCompletedInService = "UpdateKYCDetails Method Execution Completed In Service";
        public const string ErrorOccurredIncustomerLogoUpdate = "Error occured in Customer Logo Update ";
        public const string UpdateLogoExecutionStartedInService = "UpdateLogo Execution Started In Service ";
        public const string UpdateLogoExecutionCompletedInService = "UpdateLogo Execution Completed In Service ";
        public const string UpdateAccountStateExecutionCompletedInService = "UpdateAccountState Execution Completed In Service ";
        public const string UpdateAccountStateExecutionStartedInService = "UpdateAccountState Execution Startedted In Service ";
        public const string ErrorOccurredIncustomerUpdateAccountState = "ErrorOccurred In customer UpdateAccountState ";
        public const string UpdateKYCStateExecutionStartedInService = "UpdateKYCState Execution Started In Service ";
        public const string UpdateKYCStateExecutionCompletedInService = "UpdateKYCState Execution Completed In Service ";
        public const string ErrorOccurredIncustomerUpdateKYCState = "Error Occurred In customer UpdateKYCState ";
        public const string SaveGridMetaData_Execution_Started_In_SecurityApplicationservice = "SaveGridMetaData_Execution_Started_In_SecurityApplicationservice ";
        public const string SaveGridMetaData_Execution_Completed_In_SecurityApplicationservice = "SaveGridMetaData_Execution_Completed_In_SecurityApplicationservice ";
        public const string SaveGridMetadataExecutionStarted = "SaveGridMetadata Execution Started";
        public const string DeleteGridMetadataExecutionStarted = "Delete GridMetadata Execution Started";
        public const string SaveGridMetadataExecutionCompleted = "SaveGridMetadata Execution Completed";
        public const string DeleteGridMetadataExecutionCompleted = "Delete GridMetadata Execution Completed";


        public const string Error_Occurred_In_Save_LayOut = "Error_Occurred_In_Save_LayOut";
        public const string Error_Occurred_In_Reset_LayOut = "Error_Occurred_In_Reset_LayOut";

        public const string ErrorOccurredInInabitAPI = "ErrorOccurred In InabitAPI";

        public const string PayeeAccountLuExecutionStarted = "PayeeAccountLu Execution Started";
        public const string PayeeAccountLuExecutionCompleted = "PayeeAccountLu Execution Completed";
        public const string ErrorOccurredInPayeeAccountLu = "ErrorOccurred In PayeeAccountLu";
        public const string FilePreviewExecutionStartedInApplicationService = "File Preview Execution Started In ApplicationService";
        public const string FilePreview_Method_Executed_Successfully = "File Preview Method Executed Successfully";
        public const string FilePreviewExecutionStarted = "File Preview Execution Started";

        public const string CreateMembership = "CreateMembership execution started";
        public const string ErrorOccurred_In_CreateMembership = "Error occured in CreateMembership";
        public const string CreateMembershipCompleted = "CreateMembership execution completed";
        public const string AccountNameAlredyExists = "Account name alredy exists";
        public const string NameAlredyExists = "Name alredy exists with this combination.";

        public const string SaveMembership = "SaveMembership:{@saveMembershipVM}";
        public const string SaveMembershipExecutionStarted = "SaveMembership execution started";
        public const string CustomerEntity = "Customer saving  execution started";
        public const string CustomerEntityCompleted = "Customer saving  execution completed";
        public const string UserExistWithThisName = "User already exist with this name.";
        public const string InvalidaReferrlCode = "Please enter valid referral id";
        public const string ShippingAddress = "Shipping address is required.";
        public const string Youdonthavesufficientbalance = "You don't have sufficient balance.";

        public const string FullNameAlredyExists = "Full name alredy exists";
        public const string EmailNameAlredyExists = "Email alredy exists";
        public const string UserNameAlredyExists = "User name alredy exists";

        public const string SponsorDetails_Execution_Started = "SponsorDetails execution started";
        public const string SponsorDetails_Execution_Started_In_Service = "SponsorDetails execution started in service";
        public const string SponsorDetails_Execution_Completed = "SponsorDetails execution completed";
        public const string ErrorOccurred_In_SponsorDetails = "Error occured in SponsorDetails";
        public const string ProductNotThereWithCountry = "Products not available in the selected country.";
        public const string CasesNotApproved = "Cannot approve customer: one or more related cases are not approved.";
        public const string Employeeaccountcannotchangestate = "Employee account cannot change state.";


    }
}

