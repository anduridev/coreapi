namespace NeoBankContainers.Services.Core.API.Modules.Common.Infra
{
    public static class CommonConstants
    {
        public const string AddNoteExecutionStarted = "AddNote Execution Started";
        public const string AddNoteCalledInService = "AddNote Called In Service";
        public const string AddNoteRetrievingInService = "AddNote Retrieving In Service";
        public const string AddNoteSavedInService = "AddNote Saved In Service";
        public const string PayeeAccountNotFound = "Payee account not found.";
        public const string PleaseSignWithProvidedWalletAddress = "Please sign with provided wallet address";
        public const string TransactionDetailsNotFound = "Transaction details not found";
        public const string CannotApprovePayeeBecauseTheRelatedCaseIsNotApproved = "Cannot approve Payee because the related case is not approved.";
        public const string ThePayeeRequestHasBeenApprovedInFiatRepublic = "The payee request has been approved.";
        public const string ThePayeeRequestHasBeenApprovedInMesta = "The payee request has been approved.";
        public const string PayeeSubmitted = "The payee request has been submitted.";
        public const string UnableToProcessPayeeRequest = "Unable to process payee request. Please verify the payee details and try again.";
        public const string ThisPayeeIsNotEligibleForFiatBankWithdrawalsBecauseYouDoNotHaveAnAccount = "This payee is not eligible for fiat bank withdrawals because you do not have an account.";
        public const string CurrencyNotSupport = "Currency not supported by payout provider.";

        public const string Statechange = "Statechange";
        public const string Notices = "Notices";
        public const string Settings = "Settings";
        public const string Payees = "Payees";
        public const string Address = "Address";
        public const string PayeeFiat = "Payee Fiat";
        public const string PayeeCrypto = "Payee Crypto";
        public const string Membership = "Membership";
        public const string PayoutFiat= "payoutfiat";
        public const string PaymentTypes = "PaymentTypes";
        public const string KycGrid = "Kyc Grid";
        public const string FastDelivery = "Fast Delivery";
        public const string CardCurrency = "Card Currency";
        public const string CardType = "Card Type";
        public const string Name = "Card Name";
        public const string PhoneNumber = "Phone Number";
        public const string Phone = "Phone";
        public const string Email = "Email";
        public const string ConsumptionMethod = "Consumption Method";
        public const string EEARegion = "Suitable for EEA Region";
        public const string Pending = "Pending";
        public const string Registered = "Registered";
        public const string Approved = "Approved";
        public const string Submitted = "Submitted";
        public const string KYCKYB = "KYC/KYB";
        public const string Admin = "Admin";
        public const string Customer = "Customer";
        public const string English = "English";
        public const string Completed = "Completed";
        public const string Cards = "Cards";
        public const string Business = "Business";
        public const string Bank = "Bank";
        public const string Banks = "Banks";
        public const string bank = "bank";
        public const string Personal = "Personal";
        public const string Yes = "Yes";
        public const string No = "No";
        public const string Jpg = ".jpg";
        public const string Pdf = ".pdf";
        public const string Png = ".png";
        public const string State = "State";
        public const string Poor = "Poor";
        public const string OnBoard = "OnBoard";
        public const string EUR = "EUR";
        public const string USD = "USD";
        public const string USDT = "USDT";
        public const string BTC = "BTC";
        public const string GBP = "GBP";
        public const string FaceResgEnabled = "FaceResgEnabled";
        public const string GoogleAuthEnabled = "GoogleAuthEnabled";
        public const string Buy = "Buy";
        public const string Sell = "Sell";
        public const string Swap = "Swap";
        public const string Wallets = "Wallets";
        public const string Rejected = "Rejected";
        public const string Init = "Init";

        public const string arcana = "arcana";
        public const string Arcana = "Arcana";
        public const string exchange = "exchange";
        public const string Exchange = "Exchange";
        public const string wallets = "exchange";
        public const string InvalidType = "Invalid Type";
        public const string ProductSavedSuccessfully = "product saved successfully!";
        public const string ProductUpdatedSuccessfully = "product updated successfully!";
        public const string AdminFeatures = "Admin Features";
        public const string UserFeatures = "User Features";
        public const string AdminScreens = "Admin Screens";
        public const string UserScreens = "User Screens";
        public const string AccountCreation = "Account Creation";
        public const string DepositTopUp = "Deposit Top Up";
        public const string CardCreation = "Cards Creation";
        public const string Web3Exchange = "Web3Exchange";
        public const string Input = "Input";
        public const string Output = "Output";
        public const string AddressBook = "AddressBook";
        public const string international = "international";
        public const string Approval_In_Progress = "Approval In Progress";


        //validation messages
        public const string Please_provide_the_valid_id = "Please provide the valid id.";
        public const string InvalidTypeProvided = "Invalid type provided.";
        public const string Invalid_file_format_Only_JPG_PDF_and_PNG_formats_are_allowed = "Invalid file format. Only JPG, PDF, and PNG formats are allowed.";
        public const string Expiry_date_mustbe_greaterthan_DateofBirth = "Expiry date must be greater than Date of Birth";
        public const string Atleast_one_address_mustbe_the_default_address = "At least one address must be the default address.";
        public const string Email_address_already_exists = "Email address already exists.";
        public const string Phone_number_already_exists = "Phone number already exists.";
        public const string Favorite_name__already_exists = "Favorite name already exists.";
        public const string Customer_data_not_found_Please_provide_valid_customer_information = "Customer data not found. Please provide valid customer information.";
        public const string Address_Doesnot_Exist = "Address Does not Exist";
        public const string buy = "buy";
        public const string sell = "sell";
        public const string Fiat = "Fiat";
        public const string Crypto = "Crypto";
        public const string depositfiat = "depositfiat";
        public const string withdrawfiat = "withdrawfiat";
        public const string WithdrawFiat = "Withdraw Fiat";
        public const string withdrawcrypto = "withdrawcrypto";
        public const string WithdrawCrypto = "Withdraw Crypto";
        public const string LogError = "An error occured. Exception : {ex}; {ErrorCode} - {CustomerId}";
        public const string swap = "swap";
        public const string PayeeSavedSucessFully = "Address Book Saved SucessFully";
        public const string WhiteListNamealreadyexists = "Whitelist Name already exists";
        public const string FavouriteNamealreadyexists = "Favourite Name already exists";
        public const string Invalidphonenumber = "Invalid phone number.";
        public const string AccountNumberandSortCodearerequired = "Account Number and Sort Code are required.";
        public const string AccountNumberrequired = "Account Number is required.";
        public const string SortCoderequired = "Sort Code is required.";
        public const string IBANandSwiftBICarerequired = "IBAN and Swift/BIC are required.";
        public const string IBANrequired = "IBAN is required.";
        public const string SwiftBICrequired = "Swift/BIC is required.";
        public const string AccountNumberisalreadyexists = "Account Number is already exists";
        public const string WithdrawPayeeCryptoLuMethodExecutionStated = "Withdraw PayeeCryptoLu Method Execution Stated";
        public const string PayeeCryptoLuExecutionStarted = "PayeeCryptoLu Method Execution Stated";
        public const string IbanNumberisalreadyexists = "IBAN Number is already exists";
        public const string PayeeUpdatedSucessFully = "Payee Updated SucessFully";
        public const string PayeeDoesNotExist = "Payee Does No tExist";
        public const string PleaseEnterValidCryptoAddress = "Please enter valid crypto address";
        public const string PayeeCryptoSavedSucessfully = "Payee Crypto Saved Sucessfully";
        public const string Cryptoaddressalreadyexists = "Crypto address already exists";
        public const string IBANisalreadyexists = "IBAN is already exists";
        public const string You_cannot_Add_to_self_Address = "You cannot Add to your own address";
        public const string PayeeCryptoUpdatedSucessfully = "Payee Crypto Updated Sucessfully";
        public const string Active = "Active";
        public const string InActive = "In Active";
        public const string Successfullycompleted = "Successfully completed";
        public const string UpdatedSuccessfully = "Updated Sucessfully";
        public const string ProfileUpdatedSuccessfully = "Profile updated successfully.";
        public const string InsertedSuccessfully = "Inserted Sucessfully!";
        public const string LiveVerification = "Live Verification";
        public const string TwoFactorVerification = "TwoFactor Verification";
        public const string PhoneVerification = "Phone Verification";
        public const string PhoneVerificationDone = "Phone verification done";
        public const string EmailVerification = "Email Verification";
        public const string EmailVerificationDone = "Email verification done";
        public const string KycKybVerificationDone = "KYC/KYB verification done";
        public const string RegistrationProcess = "Registration Process";
        public const string EmailNotifications = "EmailNotifications";
        public const string Unlimited = "Unlimited";
        public const string AddressInformationMissingForSecifiedCustomerID = "Address information is missing for the specified customer ID. Please provide the correct customer ID with a valid address";
        public const string ThereIsNoDataWithThisId = "There Is No Data With This Id";

        public const string MemberDetailsByUserId_Execution_Started = "Member details by user id execution started";
        public const string MemberDetailsByUserId_Execution_Completed = "Member details by user id execution completed";
        public const string MemberDetailsByUserId_Execution_Started_InService = "Member details by user id execution started in service";


        public const string All = "All";
        public const string all = "all";
        public const string Bin = "Bin";
        public const string Assoc = "Assoc";
        public const string ISOCountryName = "ISO Country Name";
        public const string ATMWithdrawalMinFee = "ATM Withdrawal Min Fee";
        public const string ATMWithdrawalMaxFee = "ATM Withdrawal Max Fee";
        public const string MaintenanceFee = "Maintenance Fee";
        public const string NonEEAConsumptionFee = "Non-EEA Consumption Fee";
        public const string AccountBalanceLimit = "Account Balance Limit";
        public const string MonthlyRechargeLimit = "Monthly Recharge Limit";
        public const string DailyRechargeLimit = "Daily Recharge Limit";
        public const string CommonCardIssuingFee = "Common Card Issuing Fee";
        public const string ExchangeIssuingFee = "Exchange Issuing Fee";
        public const string SpendingLimit = "Spending Limit";
        public const string ReviewTime = "Review Time";
        public const string CoinsLookUpExecutionStarted = "Coins look up execution started";
        public const string ErrorOccuredInCoinsLookUp = "Error Occured In coins loop up";
        public const string ErrorOccuredInWalletSourceLookUp = "Error Occured In coins loop up";
        public const string PeriodicTypesLookUpExecutionStarted = "PeriodicTypes look up execution started";
        public const string ErrorOccuredInPeriodicTypes = "Error Occured In periodic types loop up";
        public const string CryptoPieChartTypesLookUpExecutionStarted = "CryptoPieChartTypes look up execution started";
        public const string ErrorOccuredInCryptoPieChartTypes = "Error Occured In crypto piechart types";
        public const string FiatPieChartTypesLookUpExecutionStarted = "FiatPieChartTypes look up execution started";
        public const string ErrorOccuredInFiatPieChartTypes = "Error Occured In fiat piechart types";
        public const string PleaseProvideValidReferralCode = "Please provide a valid referral code.";
        public const string Whitelistnamealreadyexists = "Whitelist name already exists";
        public const string BuyAndSell = "Buy and Sell";
        public const string Buy_Sell = "Buy / Sell";
        public const string Custom = "Custom";
        public const string Web3 = "Web3";

        public const string ModuleNamesLookUpExecutionStarted = "ModuleNamesLookUp look up execution started";
        public const string ErrorOccuredInModuleNamesLookUp = "Error Occured while getting module names";
        public const string Null = "Null";


        public const string ErrorMessage = "An error occured. Exception : {ex}; {ErrorCode} ";
        public const string SaveNoteExecutionStartedInService = "SaveNote Method Execution Started In Service";
        public const string SaveNoteExecutionSuccessfullyInService = "SaveNote Method Execution Successfully In Service";
        public const string UpdateNoteExecutionStartedInService = "UpdateNote Method Execution Started In Service";
        public const string UpdateNoteExecutionSuccessfullyInService = "UpdateNote Method Execution Successfully In Service";
        public const string UpdateStatusNoteExecutionStartedInService = "UpdateStatusNote Method Execution Started In Service";
        public const string UpdateStatusNoteExecutionSuccessfullyInService = "UpdateStatusNote Method Execution Successfully In Service";
        public const string StatusUpdatedSucessFully = "Status UpdatedSucessfully.";
        public const string GetNoteDetailsExecutionStartedInService = "GetNoteDetails Method Execution Started In Service";
        public const string GetNoteDetailsExecutionSuccessfullyInService = "GetNoteDetails Method Execution Successfully In Service";
        public const string NoteUpdatedSuccessfully = "Note Updated Successfully.";


        public const string Deposit_Crypto_Fireblockcallbackasync_Method_Request_Came = "Deposit Crypto Fireblockcallbackasync Method Request Came.";
        public const string Fireblockspayload_Method_Request_Came = "Fireblockspayload Method Request Came : {@payload}";
        public const string Fireblockspayload_Method_Executed_Successfully = "Fireblockspayload Method Executed Successfully.";
        public const string Fireblockspayload_CryptoDeposit_Method_Request_Came = "Fireblockspayload CryptoDeposit Method Request Came : {@obj}";
        public const string Fireblockspayload_CryptoDeposit_TransactionHash = "Fireblockspayload CryptoDeposit TransactionHash : {@transactionHash}";
        public const string Fireblockspayload_CryptoDeposit_TransactionData = "Fireblockspayload CryptoDeposit TransactionData: {@transactionsData} ";
        public const string Fireblockspayload_CryptoDeposit_CryptoSweepData = "Fireblockspayload CryptoDeposit CryptoSweepData: {@cryptoSweepingEntity} ";
        public const string Fireblockspayload_CryptoDeposit_Method_Executed_Successfully = "Fireblockspayload CryptoDeposit Method Executed Sucessfully.";

        public const string Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Request_Came = "Fireblockspayload CryptoWithdrawTransactionHashUpdate Method Request Came : {@transactiondata} {@ischangemessage}";
        public const string Fireblockspayload_CryptoWithdrawTransactionHashUpdate_Method_Executed_Successfully = "Fireblockspayload CryptoWithdrawTransactionHashUpdate Method Executed Sucessfully.";
        public const string Fireblockspayload_CryptoWithdrawTransactionHashUpdate_EstimateAmount_Method_Request = "Fireblockspayload CryptoWithdrawTransactionHashUpdate EstimateAmount Method Request : {@estimateRequestModel}";
        public const string Fireblockspayload_CryptoWithdrawTransactionHashUpdate_EstimateAmount_Method_Response = "Fireblockspayload CryptoWithdrawTransactionHashUpdate EstimateAmount Method Response : {@exstimateRes}";
        public const string Fireblockspayload_SaveTopupCard_Method_Executed = "Fireblockspayload SaveTopupCard Method Executed.";
        public const string SaveTopupCardRequestDetails = "Executing SaveTopupCard request with details. Request Data: {@RequestData}, Timestamp: {TimeStamp}, Nonce: {Nonce}, Signature: {Sign}";
        public const string SaveTopupCardResponse = "SaveTopupCard response received. Response Data: {@ResponseData}";
        public const string CustomerApplyCard_Method_Request_Came = "CustomerApplyCard Method Request Came : {@transactiondata} {@ischangemessage}";
        public const string CustomerApplyCard_Method_Executed_Successfully = "CustomerApplyCard Method Executed Successfully.";
        public const string CustomerApplyCard_Method_TransactionHash = "CustomerApplyCard Method TransactionHash : {@transactionHash}";
        public const string CustomerApplyCard_FillModelFireblocksRequest = "Request received for FillModelFireblocks2CardCreationModel with parameters: Customer ID: {CustomerId}, Address: {@Address}, UserProfile: {@UserProfile}, CardTypeId: {CardTypeId}, KYC State: {KycState}";
        public const string CustomerApplyCard_FillModelFireblocksResponse = "Response for FillModelFireblocks2CardCreationModel: KYC Data: {@KYCDto}";


        public const string CardPin_Method_Request_Came = "CardPin Method Request Came : {@payload}";
        public const string CardPin_Method_Executed_Successfully = "CardPin Method Executed Successfully.";

        public const string SendOtp_Method_Request_Came = "SendOtp Method Request Came : {@payload}";
        public const string SendOtp_Method_Executed_Successfully = "SendOtp Method Executed Successfully.";


        public const string Auth3dsTransactionsDetils_Method_Request_Came = "Auth3dsTransactionsDetils Method Request Came : {@payload}";
        public const string Auth3dsTransactionsDetils_Method_Executed_Successfully = "Auth3dsTransactionsDetils Method Executed Successfully.";

        public const string CardTransactionsDetils_Method_Request_Came = "CardTransactionsDetils Method Request Came : {@payload}";
        public const string CardTransactionsDetils_Method_Executed_Successfully = "CardTransactionsDetils Method Executed Successfully.";
        public const string CardTransactionsDetils_Method_TransactionEntity_Data = "CardTransactionsDetils Method TransactionEntity Data : {@transactionEntity}";

        public const string CardTransactionsRefundDetils_Method_Request_Came = "CardTransactionsRefundDetils Method Request Came: {@payload}";
        public const string CardTransactionsRefundDetils_Method_Executed_Successfully = "CardTransactionsRefundDetils Method Executed Successfully.";
        public const string CardTransactionsRefundDetils_Method_TransactionEntity_Data = "CardTransactionsRefundDetils Method TransactionEntity Data : {@transactionEntity}";

        public const string UpdateCardStatus_Method_Request_Came = "UpdateCardStatus Method Request Came : {@payload}";
        public const string UpdateCardStatus_Method_Executed_Successfully = "UpdateCardStatus Method Executed Successfully.";

        public const string UpdateDeposit_Method_Request_Came = "UpdateDeposit Method Request Came: {@payload}";
        public const string UpdateDeposit_Method_Executed_Successfully = "UpdateDeposit Method Executed Successfully.";

        public const string UpdatekyCstatusCardDetails_Method_Request_Came = "UpdatekyCstatusCardDetails Method Request Came :{@payload}";
        public const string UpdatekyCstatusCardDetails_Method_Executed_Successfully = "UpdatekyCstatusCardDetails Method Executed Successfully.";
        public const string UpdatekyCstatusCardDetails_Method_CardsOperationsEntity_Data = "UpdatekyCstatusCardDetails Method CardsOperationsEntity Data : {@cardsOperationsEntity}";

        public const string UpdateCardDetails_Method_Request_Came = "UpdateCardDetails Method Request Came: {@payload}";
        public const string UpdateCardDetails_Method_Executed_Successfully = "UpdateCardDetails Method Executed Successfully.";
        public const string UpdateCardDetails_Method_CardsOperationsEntity_Data = "UpdateCardDetails Method CardsOperationsEntity Data:{@cardsOperationsEntity}";
        public const string Payments = "Payments";
        public const string Draft = "Draft";
        public const string Passport = "Passport";
        public const string Others = "Others";
        public const string Added = "Added";
        public const string Deleted = "Deleted";
        public const string Modified = "Modified";
        public const string Identity = "Identity";
        public const string Applicant = "Applicant";
        public const string Ubo = "Ubo";
        public const string Director = "Director";
        public const string Affiliate = "Affiliate";
        public const string Employee = "Employee";



        public const string Invited = "Invited";
        public const string Invalid_customerId = "Invalid customerId";
        public const string Invalid_Id = "Invalid Id";
        public const string CommissionDetailsInvalid = "You are passing invalid commission details";
        public const string Deposit = "Deposit";
        public const string Withdraw = "Withdraw";
        public const string ReferralAmount = "Referral Amount";
        public const string Percentage = "Percentage";
        public const string ReferralCode = "Referral Code";
        public const string TotalReferrals = "Total Referrals";
        public const string ReferralPercentage = "Referral Percentage";
        public const string Email_already_invited = "Email address already invited.";
        public const string Standard = "Standard";
        public const string Company = "Company";
        public const string This_Email_address_already_exists = "With this email customer is already exist.";
        public const string This_Email_already_invited = "With this email member already invited.";
        public const string KYC = "KYC";
        public const string KYB = "KYB";


        public const string Product_Not_Found = "Produt not found.";
        public const string Customer_Not_Found = "customer not found.";
        public const string CustomerWallet_Not_Found = "customer wallet not found.";
        public const string Card_Already_Assigned = "This card is already assigned to the specified employee.";
        public const string Card_Successfully_Assigned = "Card successfully assigned.";


        public const string Deposit_Crypto_Inabitcallbackasync_Method_Request_Came = "Deposit Crypto Inabitcallbackasync Method Request Came.";
        public const string Mesta_callBack_request_came = "Mesta callbackasync Method Request Came.";
        public const string DarkThemeLogo = "DarkThemeLogo";
        public const string LightThemeLogo = "LightThemeLogo";
        public const string System = "System";
        public const string Affiliate_Status_Activated = "Affiliate Status Activated";
        public const string You_have_been_upgraded_to_an_affiliate = "You''ve been upgraded to an affiliate!";
        public const string KycStateUpdatedSuccessfully = "KycState Updated Successfully!";
        public const string UpdateAccountStateUpdatedSuccessfully = "AccountState Updated Successfully!";
        public const string UpdateBusinessLogoUpdatedSuccessfully = "BusinessLogo Updated Successfully!";

        public const string BankAccount = "Bank Account";
        public const string AccountNumber = "AccountNumber";
        public const string IBAN = "IbanNumber";
        public const string RecipientAccountNumber = "RecipientAccountNumber";

        public const string Transaction_LookUp_Execution_Started = "Transaction look up execution started";
        public const string Transaction_LookUp_Execution_Started_In_service = "Transaction look up execution started in service";
        public const string Transaction_LookUp_Execution_Completed_In_service = "Transaction look up execution completed in service";
        public const string Error_Occured_In_Transaction_LookUp = "Error Occured In Transaction look up ";
        public const string DocumentTypesLuExecutionStarted = "DocumentTypesLu Execution Started";
        public const string DocumentTypesLuExecutionCompleted = "DocumentTypesLu Execution Completed";
        public const string ErrorDocumentTypesLuExecution = "Error occured in DocumentTypesLu execution";
        public const string IsAffiliateNetworkEnable = "IsAffiliateNetworkEnable";

        public const string? CustomerReferrals_Execution_Started = "CustomerReferrals execution started";
        public const string? CustomerReferrals_Execution_Started_In_Service = "CustomerReferrals execution started in service";
        public const string? CustomerReferrals_Execution_Completed = "CustomerReferrals execution completed";
        public const string? ErrorOccurred_In_CustomerReferrals = "Error occured in CustomerReferrals";
        public const string? Mlm = "Mlm";
        public const string? Blaze = "Blaze";
        public const string? NpsAccount = "Nps Account";
        public const string OutOfStock = "Products are out of stock.";
        public const string? Shopper = "Shopper";
        public const string? MLM = "MLM";
        public const string Login = "Login";
        public const string Logout = "Logout";
        public const string ActionBehaviors = "ActionBehaviors";


        public const string sumsub_callbackasync_Method_Request_Came = "sumsub callbackasync Method Request Came.";
        public const string sumsub_callbackasync_Method_Request_Completed = "sumsub callbackasync Method Request Completed.";

        public const string FillBussinessesAccount_Execution_Started = "FillBussinessesAccount execution started";
        public const string FillBussinessesAccount_Execution_Completed = "FillBussinessesAccount execution Completed";

        public const string FillPersonalsUserProfile_Execution_Started = "FillPersonalsUserProfile execution started";
        public const string FillPersonalsUserProfile_Execution_Completed = "FillPersonalsUserProfile execution Completed";

        public const string FillCompanyInfomation_Execution_Started = "FillCompanyInfomation execution started";
        public const string FillCompanyInfomation_Execution_Completed = "FillCompanyInfomation execution Completed";


        public const string AddCompanyBenificarys_Execution_Started = "AddCompanyBenificarys execution started";
        public const string AddCompanyBenificarys_Execution_Completed = "AddCompanyBenificarys execution Completed";

        public const string BenificariesPersonalIdTypes_Execution_Started = "BenificariesPersonalIdTypes execution started";
        public const string BenificariesPersonalIdTypes_Execution_Completed = "BenificariesPersonalIdTypes execution Completed";

        public const string FillPersonalsAccount_Execution_Started = "FillPersonalsAccount execution started";
        public const string FillPersonalsAccount_Execution_Completed = "FillPersonalsAccount execution Completed";

        public const string PersonalIdTypes_Execution_Started = "PersonalIdTypes execution started";
        public const string PersonalIdTypes_Execution_Completed = "PersonalIdTypes execution Completed";

        public const string BussinessIdTypes_Execution_Started = "BussinessIdTypes execution started";
        public const string BussinessIdTypes_Execution_Completed = "BussinessIdTypes execution Completed";

        public const string GetUserDetailsByUserId_Execution_Started = "GetUserDetailsByUserId execution started";
        public const string GetUserDetailsByUserId_Execution_Completed = "GetUserDetailsByUserId execution Completed";


        //Openpayd
        public const string OpenpaydAccountStatuspayload_Method_Request_Came = "Openpayd Account Status payload Method Request Came";
        public const string Suspended = "Suspended";
        public const string Freeze = "Freeze";
        public const string Closed = "Closed";
        public const string OpenpaydDepositPayload_Method_Request_Came = "Openpayd Deposit Payload Method Request Came";
        public const string FeeTransfer = "Fee transfer";
        public const string BankAccountStateChangeThirdpartyIntigrationExecutionStartedInService = "BankAccountStateChange Thirdparty Intigration ExecutionStarted In Service";
        public const string Openpayd = "Openpayd";


        public const string SumsubSubmitTransaction_Execution_Started = "SumsubSubmitTransaction execution started";
        public const string SumsubSubmitTransaction_Execution_Completed = "SumsubSubmitTransaction execution Completed";

        public const string depositTransaction_Execution_Started = "depositTransaction execution started";
        public const string depositTransaction_Execution_Completed = "depositTransaction execution Completed";

        public const string WithdrawTransaction_Execution_Started = "WithdrawTransaction execution started";
        public const string WithdrawTransaction_Execution_Completed = "WithdrawTransaction execution Completed";

        public const string PayeeTransaction_Execution_Started = "PayeeTransaction execution started";
        public const string PayeeTransaction_Execution_Completed = "PayeeTransaction execution Completed";

        public const string PatchFeeTransaction_Method_Request_Came = "PatchFeeTransaction Method Request Came : {@payload}";
        public const string PatchFeeTransaction_Method_Executed_Successfully = "PatchFeeTransaction Method Executed Successfully.";


        public const string InvalidAccountnumber = "Invalid Account number.";

        public const string CreateBankAccount = "Bank Account Creation";
        public const string AppName = "Rapidz Money";
        public const string BankWithdrawFiat = "BankWithdrawFiat";
        public const string BankDepositFiat = "BankDepositFiat";
        public const string? ArthaPay = "ArthaPay";
        public const string UniversityDetailsExecutionStarted = "UniversityDetails Execution Started:{@universityDetails}";
        public const string UniversityDetailsExecutionStartedInCommonApplicationService = "University Details Execution Started In CommonApplicationService :{@universityDetails}";
        public const string UniversityDetailsValidationStartedInCommonApplicationService = "University Details Validation Started In CommonApplicationService";
        public const string UniversityDetailsValidationCompletedInCommonApplicationService = "University Details Validation Completed In CommonApplicationService";
        public const string SaveUniversityDetailsStartedInCommonApplicationService = "Save University Details Started In CommonApplicationService";
        public const string SaveUniversityDetailsCompletedInCommonApplicationService = "Save University Details Completed In CommonApplicationService";
        public const string UniversityDetailsSavedSuccessfully = "University details saved successfully.";
        public const string UniversityDetailsSavingStarted = "University Details Saving Started";
        public const string UniversityDetailsSavingCompleted = "University Details Saving Completed";

        public const string UpdateUniversityDeatilsStarted = "University Details Update Started";
        public const string UpdateUniversityDeatilsCompleted = "University Details Update Completed";
        public const string AgentDocumentsStartedInRegisterController = "Agent Documents Started In Register Controller";


        public const string GetAgentDocumentsStartedInRegisterController = "Get Agent Documents Started In Register Controller";
        public const string UpdateAgentDocumentsStatedInCustomerApplicationService = "Update Agent Documents Stated In CustomerApplicationService:{@agentDocuments},{@customerId}";
        public const string UpdateAgentDocumentsCompletedInCustomerApplicationService = "Update Agent Documents Completed In CustomerApplicationService";
        public const string UniversityDetailsNotFound = "University details not found.";
        public const string DocumentsNotFound = "Documents not found.";
        public const string DocumentsUploadedSuccessfully = "Documents uploaded successfully.";
        public const string GetAgentDocumentsCompletedInCustomerApplicationService = "Get Agent Documents Completed In CustomerApplicationService";
        public const string GetAgentDocumentsStatedInCustomerApplicationService = "Get Agent Documents Stated In CustomerApplicationService:{@id}";
        public const string StudentNotFound = "Student not found.";
        public const string DocumentApprovedSuccessfully = "Document approved successfully.";
        public const string DocumentApproveStartedInRegisterController = "Document Approve Started In RegisterController: {@approveDocuments}";
        public const string DocumentApproveStartedInCustomerApplicationService = "Document Approve Started In CustomerApplicationService: {@approveDocuments}";
        public const string DocumentApproveCompletedInCustomerApplicationService = "Document Approve Completed In CustomerApplicationService: {@approveDocuments}";

        public const string StudentDocuments = "Student Documents";
        public const string Student = "Student";
    }
}


