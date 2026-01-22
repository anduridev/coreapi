namespace NeoBankContainers.Services.Core.API.Modules.Common.Infra
{
    public static class CommonLoggers
    {
        public const string KycKybList_Came_In_Service = "KycKybList Came In Service";
        public const string KycKybListCompleted = "KycKybList Completed In Service";


        public const string GetBranchesExecutionStarted = "GetBranches Execution Started";

        public const string MobileversionCalledinservice = "Mobileversion Called in service";
        public const string RetrievingMobileversioninservice = "Retrieving Mobile version in service";
        public const string MobileversionExecutionCompleted = "Mobileversion Execution Completed";
        public const string UpdateMobileversionCalledinservice = "Update Mobileversion Called in service with data:{@updateMobileVersion}";
        public const string ValidatingUpdateMobileversioninservice = "Validating Update Mobile version in service with data:{@updateMobileVersion}";
        public const string UpdateMobileversionExecutionCompleted = "Update Mobileversion Execution Completed";


        public const string PayeeCountryWithBanksExecutionStarted = "Payee CountryWithBanks Execution Started";
        public const string PayeeCountryWithBanksExecutionCompleted = "Payee CountryWithBanks Execution Completed";
        public const string PayeeCountryWithBanksExecutionStartedInService = "Payee CountryWithBanks Execution Started In Service";
        public const string InvalidCountryName = "Invalid CountryName.";



        public const string GetKYTScoreExecutionStarted = "Get KYT Score Execution Started ";
        public const string UpdateKYTScoreExecutionStarted = "Update KYT Score Execution Started ";

        public const string FiatCurrenciesCalledInService= "Fiat Currencies called in service";
        public const string RetrievingFiatCurrenciesInService = "Retrieving Fiat Currencies";
        public const string FiatCurrenciesExecutionCompleted = "Fiat Currencies retrieved successfully";

        public const string PayeetSaveExecutionStarted = "PayeetSave Called with data:{@payeeFiat}";
        public const string ValidatingPayeeFiatInController = "Validating Payee Fiat with data:{@payeeFiat}";
        public const string InvalidPayeeFiatInController= "Invalid Payee Fiat recieved:{@ModelState}";
        public const string CreateFiatPayeeExecutionStarted = "Create FiatPayee Execution Started";
        public const string CreateFiatPayeeCalledInService = "CreateFiatPayee Called with data:{@payeeFiat}, Id:{@customerId}";
        public const string ValidatingPayeeFiatInService = "Validating Payee Fiat with data:{@payeeFiat},Id:{@customerId}";
        public const string PayeeValdationsExecutionStarted = "Payee Validations Execution Started with data:{@payeeFiat},Id:{@customerId}";
        public const string FillPayeeStateCountryMobileCodesExecutionCompleted= "FillPayeeStateCountryMobileCodes Execution Completed with data:{@payeeFiat}";
        public const string PayeetSaveExecutionCompleted= "Payee Fiat saved successfully with data:{@payeeFiat},Id:{@customerId}";

        public const string GetPayeesFiatCalledInController = "Payees Fiat called in controller";
        public const string PayeesFiatCalledInService= "Payees Fiat called with Id:{@customerId}";
        public const string RetrievingPayeesFiatInService = "Retrieving Payees Fiat with Id:{@customerId}, currency:{@currency}";
        public const string GetPayeesFiatExecutionCompletedInService = "Payees Fiat retrieved successfully with Id:{@customerId}";

        public const string PayeeFiatDetailsCalledInController = "Payee Fiat Details called with Id:{@id}";
        public const string GetPayeesCalledInService = "Get Payees called with Id:{@id}";
        public const string RetrievingPayeesInService = "Retrieving Payees with Id:{@id}";
        public const string GetPayeesExecutionCompletedInService = "Payee retrieved successfully with Id:{@id}";

        public const string PayeetUpdateExecutionStarted= "Payee Update called with data:{@payeeFiat}";
        public const string ValidatingUpdateFiatPayee = "Validating update Payee Fiat with data:{@payeeFiat}";
        public const string InvalidUpdateFiatPayee = "Invalid update Payee Fiat recieved:{@ModelState}";
        public const string UpdateFiatPayeeExecutionStarted = "Update FiatPayee Execution Started";
        public const string UpdateFiatPayeeCalledInService = "Update FiatPayee called with data:{@payeeFiat}, Id:{@customerId}";
        public const string ValidatingUpdateFiatPayeeInService = "Validating update Payee Fiat with data:{@payeeFiat},Id:{@customerId}";
        public const string UpdatePayeeEntityExecutionStarted= "Update Payee Entity Execution Started with data:{@payeeFiat}";
        public const string InvalidFiatPayeeInService = "Invalid Payee Fiat recieved";
        public const string UpdateFiatPayeeExecutionCompleted = "FiatPayee updated successfully with data:{@payeeFiat},Id:{@customerId}";

        public const string PayeeCryptoCalledInController = "Payee Crypto called with data:{@payeeCrypto}";
        public const string ValidatingPayeeCryptoInController = "Validating Payee Crypto with data:{@payeeCrypto}";
        public const string InvalidPayeeCryptoInController = "Invalid Payee Crypto recieved:{@ModelState}";
        public const string PayeeCryptoExecutionStarted = "Create CryptoPayee Execution Started";
        public const string PayeeCryptoCalledInService= "Payee Crypto called with data:{@payeeCrypto}, Id:{@customerId}";
        public const string ValidatingPayeeCryptoInService = "Validating Payee Crypto with data:{@payeeCrypto},Id:{@customerId}";
        public const string PayeeCryptoExecutionCompleted= "CryptoPayee created successfully with data:{@payeeCrypto},Id:{@customerId}";

        public const string CryptoPayeesCalledInService= "Crypto Payees called with Id:{@customerId}";
        public const string RetrievingCryptoPayeesInService = "Retrieving Crypto Payees with Id:{@customerId}";
        public const string GetPayeesCryptoExecutionCompletedInService = "Crypto payees retrieved successfully with Id:{@customerId}";

        public const string PayeeCryptoDetailsCalledInController = "Payee Crypto Details called with Id:{@id}";
        public const string PayeeCryptoDetailsCalledInService= "Payee Crypto Details Called with Id:{@id}";
        public const string RetrievingPayeeCryptoDetails= "Retrieving Payee Crypto Details with Id:{@id}";
        public const string InvalidPayeeCryptoDetails = "Invalid Payee Crypto Details recieved with Id:{@id}";
        public const string PayeeCryptoDetailsExecutionCompleted = "Payee Crypto Details retrieved successfully with Id:{@id}";

        public const string PaymentFieldsCalledInController= "Payment Fields called with Name:{@name}";
        public const string PaymentFieldsCalledInService = "Payment Fields called with Name:{@name}";
        public const string RetrievingPaymentFieldsInService = "Retrieving Payment Fields with Name:{@name}";
        public const string PaymentFieldsExecutionCompleted = "Payment Fields retrieved successfully with Name:{@name}";

        public const string PayeeEnableCalledInController = "Payee Enable called with data:{@model}, Id:{@id}";
        public const string ValidatingPayeeEnableInController = "Validating Payee Enable with data:{@model}, Id:{@id}";
        public const string PayeeEnableExecutionStarted = "Payee Enable Execution Started";
        public const string ActiveInactiveCalledInService= "Active Inactive called with data:{@model}, Id:{@id}";
        public const string ValidatingActiveInactiveInService = "Validating Active Inactive with data:{@model}, Id:{@id}";
        public const string ActiveInactiveExecutionCompleted = "Payee Active Inactive status updated successfully with data:{@model}, Id:{@id}";

        public const string PayeeDisableCalledInController = "Payee Disable called with data:{@model}, Id:{@id}";
        public const string ValidatingPayeeDisableInController = "Validating Payee Disable with data:{@model}, Id:{@id}";
        public const string PayeeDisableExecutionStarted = "Payee Disable Execution Started";

        public const string IbanAccountDetailsCalledInController = "Iban Account Details called with Iban:{@iban}";
        public const string IbanAccountDetailsCalledInService = "Iban Account Details called with Iban:{@iban}";
        public const string RetrievingIbanAccountDetailsInService = "Retrieving Iban Account Details with Iban:{@iban}";
        public const string IbanAccountDetailsExecutionCompleted = "Iban Account Details retrieved successfully with Iban:{@iban}";

        public const string SathosiTestDepositCalledInController = "Sathosi Test Deposit called with data:{@sathosiTestDeposit}";
        public const string ValidatingSathosiTestDepositInController = "Validating Sathosi Test Deposit with data:{@sathosiTestDeposit}";
        public const string InvalidSathosiTestDepositInController = "Invalid Sathosi Test Deposit recieved:{@ModelState}";
        public const string SathosiTestDepositExecutionStarted = "Sathosi Test Deposit Execution Started";
        public const string SathosiTestDepositCalledInService = "Sathosi Test Deposit called with data:{@analyticsModel}";
        public const string ValidatingSathosiTestDepositInService = "Validating Sathosi Test Deposit with data:{@analyticsModel}";
        public const string Thistransactionalreadyexists = "This transaction already exists.";
        public const string TransactionHashisinvalidBlockChain = "Your transaction is either not yet confirmed on the blockchain or the transaction hash is invalid.";
        public const string TransactionHashisinvalid = "Transaction hash is invalid.";
        public const string InvalidAddress = "Invalid wallet address";
        public const string HashVerificationFailed = "Hash verification failed. Please provide a valid transaction hash.";
        public const string AmountIsNull = "Configured minimum amount is missing. Cannot proceed.";
        public const string InvalidSathosiTestDepositDetails = "Invalid Sathosi Test Deposit Details recieved";
        public const string SathosiTestDepositExecutionCompleted = "Sathosi Test Deposit saved successfully with data:{@analyticsModel}";

        public const string SelfSignedDepositCalledIncontroller = "Self Signed Deposit called with data:{@saveselfsigneddto}";
        public const string ValidatingSelfSignedDepositInController = "Validating Self Signed Deposit with data:{@saveselfsigneddto}";
        public const string InvalidSelfSignedDepositInController = "Invalid Self Signed Deposit recieved:{@ModelState}";
        public const string SelfSignedDepositExecutionStarted = "Self Signed Deposit Execution Started";

        public const string SelfSignedDetailsExecutionStarted = "Self Signed Details Execution Started";
        public const string SelfSignedDetailsCalledInService = "Self Signed Details called with Id:{@customerId},{@network},{@address}";
        public const string RetrievingSelfSignedDetailsInService = "Retrieving Self Signed Details with Id:{@customerId},{@network},{@address}";
        public const string SelfSignedDetailsExecutionCompleted = "Self Signed Details retrieved successfully with Id:{@customerId},{@network},{@address}";

        public const string PayeeKpisCalledInService= "Payee Kpis called with Id:{@customerId}";
        public const string RetrievingPayeeKpisInService = "Retrieving Payee Kpis with Id:{@customerId}";
        public const string GetPayeesKpisCompletedInService = "Payees Kpis retrieved successfully with Id:{@customerId}";

        public const string KYCInformationExecutionStarted = "KYCInformation execution started";
        public const string KYCInformationCalledInService = "KYCInformation called In Service";
        public const string RetrievingKYCInformationInService = "Retrieving KYCInformation In Service";
        public const string KYCInformationExecutionCompleted = "KYCInformation retrieved successfully";

        public const string CustomerPayeesExecutionStarted = "CustomerPayees execution started";
        public const string CustomerPayeesCalledInService= "CustomerPayees called with Id:{@customerId}";
        public const string RetrievingCustomerPayeesInService = "Retrieving CustomerPayees with Id:{@customerId}";
        public const string CustomerPayeesExecutionCompletedSucessFully = "CustomerPayees retrieved successfully with Id:{@customerId}";

        public const string AdminPayeesCalledIncontroller = "Admin Payees called with Id:{@customerId}";
        public const string AdminPayeesCalledInService = "Admin Payees called with Id:{@customerId}";
        public const string RetrievingAdminPayeesInService = "Retrieving Admin Payees with Id:{@customerId}";
        public const string PayeesExecutionCompletedSucessFully = "Admin Payees retrieved successfully with Id:{@customerId}";

        public const string PayeeDetailsExecutionStarted= "Payee Details called with Id:{@id}";

        public const string AddresstatusUpdateCalledInController = "AddresstatusUpdate called with data:{@addressStatus}";
        public const string ValidatingAddresstatusUpdateInController = "Validating AddresstatusUpdate with data:{@addressStatus}";
        public const string InvalidAddresstatusUpdateInController = "Invalid Addresstatus recieved:{@ModelState}";
        public const string AddresstatusUpdateExecutionStarted = "AddresstatusUpdate Execution Started";
        public const string AddresstatusUpdateCalledInService = "AddresstatusUpdate called with data:{@addressStatus},Id:{@id}";
        public const string ValidatingAddresstatusInService = "Validating Addresstatus with data:{@addressStatus},Id:{@id}";
        public const string InvalidAddresstatusInService = "Invalid Addresstatus recieved with Id:{@id}";
        public const string AddresstatusUpdateExecutionCompleted = "Addresstatus updated successfully with data:{@addressStatus},Id:{@id}";

        public const string PaymentTypes_Lookup_Execution_Started = "PaymentTypes Lookup Execution Started ";
        public const string PaymenttypeJsonCalledInService = "Payment type Json Execution Started ";
        public const string RetrievingPaymentTypesInService = "Retrieving Payment types";
        public const string PaymentTypeJsonExecutionCompleted = "Payment type Json retrieved successfully";

        public const string payees_Grid_execution_Started = "payees Grid execution Started";
        public const string payees_Grid_execution_Started_In_Service = "payees Grid execution Started In Service";
        public const string payees_Grid_execution_Completed_In_Service = "payees Grid execution Completed In Service";
        public const string Error_Occured_In_payees_Grid = "Errors Occured In payees Grid";
        public const string SaveKYCObject = "SaveKYC Object : {@kyc}";
        public const string SaveKYC = "SaveKYC execution Started";
        public const string SaveKYCCompleted = "SaveKYC execution Completed";
        public const string ErrorSaveKYC = "Errors Occured In SaveKYC execution";
        public const string UpdateKYCObject = "UpdateKYC Object : {@kyc}";
        public const string UpdateKYC = "UpdateKYC execution Started";
        public const string UpdateKYCCompleted = "UpdateKYC execution Completed";
        public const string ErrorUpdateKYC = "Errors Occured In UpdateKYC execution";
        public const string GetKYC = "GetKYC execution Started";
        public const string GetKYCCompleted = "GetKYC execution Completed";
        public const string ErrorGetKYC = "Errors Occured In GetKYC execution";
        public const string SaveKYCDocumentsObject = "SaveKYCDocuments Object : {@documents}";
        public const string SaveKYCDocuments = "SaveKYCDocuments execution Started";
        public const string SaveKYCDocumentsCompleted = "SaveKYCDocuments execution Completed";
        public const string ErrorSaveKYCDocuments = "Errors Occured In SaveKYCDocuments execution";
        public const string UpdateKYCDocumentsObject = "UpdateKYCDocuments Object : {@documents}";
        public const string UpdateKYCDocuments = "UpdateKYCDocuments execution Started";
        public const string UpdateKYCDocumentsCompleted = "UpdateKYCDocuments execution Completed";
        public const string ErrorUpdateKYCDocuments = "Errors Occured In UpdateKYCDocuments execution";
        public const string GetKycDocDetails = "GetKycDocDetails execution Started";
        public const string GetKycDocDetailsCompleted = "GetKycDocDetails execution Completed";
        public const string ErrorGetKycDocDetails = "Errors Occured In GetKycDocDetails execution";
        public const string CustomerKycKybDetails = "CustomerKycKybDetails execution Started";
        public const string CustomerKycKybDetailsCompleted = "CustomerKycKybDetails execution Completed";
        public const string ErrorCustomerKycKybDetails = "Errors Occured In CustomerKycKybDetails execution";
        public const string SaveKYBObject = "SaveKYB Object : {@kyb}";
        public const string SaveKYB = "SaveKYB execution Started";
        public const string SaveKYBCompleted = "SaveKYB execution Completed";
        public const string ErrorSaveKYB = "Errors Occured In SaveKYB execution";
        public const string UpdateKYBObject = "UpdateKYB Object : {@kyb}";
        public const string UpdateKYB = "UpdateKYB execution Started";
        public const string UpdateKYBCompleted = "UpdateKYB execution Completed";
        public const string ErrorUpdateKYB = "Errors Occured In UpdateKYB execution";
        public const string KybDetails = "KybDetails execution Started";
        public const string KybDetailsCompleted = "KybDetails execution Completed";
        public const string ErrorKybDetails = "Errors Occured In KybDetails execution";
        public const string UpdateKYCStatusObject = "UpdateKYCStatus object : {@kyc}";
        public const string UpdateKYCStatus = "UpdateKYCStatus execution Started";
        public const string UpdateKYCStatusCompleted = "UpdateKYCStatus execution Completed";
        public const string ErrorUpdateKYCStatus = "Errors Occured In UpdateKYCStatus execution";
        public const string SaveUboDetailsObject = "SaveUboDetails object : {@uboDetils}";
        public const string SaveUboDetails = "SaveUboDetails execution Started";
        public const string SaveUboDetailsCompleted = "SaveUboDetails execution Completed";
        public const string ErrorSaveUboDetails = "Errors Occured In SaveUboDetails execution";
        public const string UpdateUboDetailsObject = "SaveUboDetails object : {@uboDetils}";
        public const string UpdateUboDetails = "SaveUboDetails execution Started";
        public const string UpdateUboDetailsCompleted = "SaveUboDetails execution Completed";
        public const string ErrorUpdateUboDetails = "Errors Occured In SaveUboDetails execution";
        public const string SaveDirectorsDetailsObject = "SaveDirectorsDetails object : {@uboDetils}";
        public const string SaveDirectorsDetails = "SaveDirectorsDetails execution Started";
        public const string SaveDirectorsDetailsCompleted = "SaveDirectorsDetails execution Completed";
        public const string ErrorSaveDirectorsDetails = "Errors Occured In SaveDirectorsDetails execution";
        public const string UpdateDirectorDetailsObject = "UpdateDirectorDetails object : {@uboDetils}";
        public const string UpdateDirectorDetails = "UpdateDirectorDetails execution Started";
        public const string UpdateDirectorDetailsCompleted = "UpdateDirectorDetails execution Completed";
        public const string ErrorUpdateDirectorDetails = "Errors Occured In UpdateDirectorDetails execution"; public const string GetUboDetails = "GetUboDetails execution Started";
        public const string GetUboDetailsCompleted = "GetUboDetails execution Completed";
        public const string ErrorGetUboDetails = "Errors Occured In GetUboDetails execution";
        public const string GetCompanyUboDetails = "GetCompanyUboDetails execution Started";
        public const string GetCompanyUboDetailsCompleted = "GetCompanyUboDetails execution Completed";
        public const string ErrorGetCompanyUboDetails = "Errors Occured In GetCompanyUboDetails execution";
        public const string CompanyDirectors = "CompanyDirectors execution Started";
        public const string GetCompanyDirectors = "CompanyDirectors execution Completed";
        public const string ErrorCompanyDirectors = "Errors Occured In CompanyDirectors execution";
        public const string KycDetails = "KycDetails execution Started";
        public const string KycDetailsCompleted = "KycDetails execution Completed";
        public const string ErrorKycDetails = "Errors Occured In KycDetails execution";
        public const string ErrorDocumentTypesLuExecution = "Error occured in DocumentTypesLu execution";
        public const string DocumentTypesLuExecutionCompleted = "DocumentTypesLu execution completed";
        public const string DocumentTypesLuExecutionStarted = "DocumentTypesLu execution started";
        public const string KybDocumentTypesLuExecutionStarted = "KybDocumentTypesLu execution started";
        public const string KybDocumentTypesLuExecutionCompleted = "KybDocumentTypesLu execution completed";
        public const string ErrorKybDocumentTypesLuExecution = "Error occured in KybDocumentTypesLu execution";
        public const string UpdateBusinessStatusExecutionStarted = "UpdateBusinessStatus execution started";
        public const string ErrorUpdateBusinessStatus = "Error occured in UpdateBusinessStatus";
        public const string UpdateBusinessStatusObject = "UpdateBusinessStatus Object : {@businessStatus}";
        public const string UpdateBusinessStatusCompleted = "UpdateBusinessStatus execution completed";
        public const string Security_QuestionsLu_Execution_Started = "Security Questions Execution Started";
        public const string Validating_GetFaq_Execution = "Validating GetFaq Execution";
        public const string Security_QuestionsLu_Execution_Successful = "Security_QuestionsLu_Execution_Successful";

        public const string GetTeamDataExecutionStarted = "GetTeamData execution started";
        public const string ErrorGetTeamDataExecution = "Error occured in GetTeamData execution";
        public const string ErrorGetPayOutLimit = "Error occured in PayOutLimit execution";
        public const string GetTeamsKpisExecutionStarted = "GetTeamsKpis execution started";
        public const string ErrorGetTeamsKpisExecution = "Error occured in GetTeamsKpis execution";

        public const string ReferralsKendoExecutionStarted = "Referrals kendo execution Started";
        public const string ErrorReferralsKendoExecution = "Error occured in Referrals kendo execution";
        public const string ReferralsKendoExecutionCompleted = "Referrals kendo execution completed";

        public const string ErrorReferralsKpi = "Error occured in ReferralsKpi";
        public const string ReferralsKpi = "ReferralsKpi execution started";
        public const string ReferralFees = "ReferralFees execution started";
        public const string ErrorReferralFees = "Error occured in ReferralFees";
        public const string ReferralFeesCompleted = "ReferralFees execution completed";
        public const string FeesExecutionStarted = "Fees execution started";
        public const string ErrorFeesExecutionStarted = "Error occured in Fees execution";
        public const string FeesExecutionCompleted = "Fees execution completed";

        public const string GetTeamsEmployeesExecutionstrated = "Get_Teams_Employees_Execution_strated.";
        public const string GetTeamsEmployeesExecutioncompleted = "Get_Teams_Employees_Execution_completed.";
        public const string ErrorOccuredinGetTeamsEmployees = "Error_Occured_in_Get_Teams_Employees.";


        public const string ApplyTeamsEmployeesExecutionstrated = "Apply_Teams_Employees_Execution_strated.";
        public const string ApplyTeamsEmployeesExecutioncompleted = "Apply_Teams_Employees_Execution_completed.";
        public const string ErrorOccuredinApplyTeamsEmployees = "Error_Occured_in_Apply_Teams_Employees.";

        public const string GetPayeesKpisStartedInService = "GetPayeesKpis Started In Service";
        
        public const string GetPayeesKpisExecutionStarted = "GetPayeesKpis Completed In Service";


        public const string GetPayeesCryptoExecutionStarted = "GetPayeesKpis Completed In Service";
        public const string GetPayeesCryptoExecutionStartedInService = "GetPayeesCrypto Execution Started In Service";
        
        
        public const string GetPayeesFiatExecutionStartedInService = "GetPayeesFiat Execution Started In Service";
        public const string GetPayeesFiatExecutionStarted = "GetPayeesFiat Execution Started";
        public const string ReferrerKpisExecutionStarted = "ReferrerKpis execution started";
        public const string ErrorReferrerKpisExecution = "Error occured in ReferrerKpis execution";
        public const string ReferrerKpisExecutionCompleted = "ReferrerKpis execution completed";
        public const string ReferrerTransactionsStarted = "ReferrerTransactions execution started";
        public const string ErrorReferrerTransactions = "Error occured in ReferrerTransactions";
        public const string ReferrerTransactionsCompleted = "ReferrerTransactions execution completed";
        public const string UpdateFees = "UpdateFees object : {@fees}";
        public const string UpdateFeesStarted = "UpdateFees execution started";
        public const string ErrorUpdateFees = "Error occured in UpdateFees";
        public const string UpdateFeesCompleted = "UpdateFees execution completed";
        public const string GetReferrals = "GetReferrals execution started";
        public const string ErrorGetReferrals = "Error occured in GetReferrals";
        public const string GetReferralsCompleted = "GetReferrals execution completed";
        public const string ReferralsStatusLu = "ReferralsStatusLu execution started";
        public const string ErrorReferralsStatusLu = "Error occured in ReferralsStatusLu";
        public const string ReferralsStatusLuCompleted = "ReferralsStatusLu execution completed";


   

        public const string ErrorOccuredinAssignCards = "Error_Occured_in_Assign_Cards.";

        public const string BeneficiariesLuExecutionStarted = "BeneficiariesLu execution started";
        public const string BeneficiariesLuExecutionCompleted = "BeneficiariesLu execution completed";
        public const string ErrorOccuredInBeneficiariesLu = "Error occured in BeneficiariesLu execution";


        public const string Kyc_Status_ExecutionStarted = "Kyc_Status_execution_started";
        public const string Kyc_Status_ExecutionStarted_In_service = "Kyc_Status_execution_started_In_Service";
        public const string Kyc_Status_Execution_Completed = "Kyc_Status execution completed";
        public const string ErrorOccuredIn_Kyc_Status = "Error occured in Kyc_Status";

        public const string Get_Customer_Address_Execution_Started = "Get Customer Address Execution Started in Service";
        public const string Get_Customer_Address_Execution_Completed_In_Service = "Get Customer Address Execution Completed in Service";
        public const string Error_Occured_In_Cardsr_Address = "Error Occured in  Cards Address";


        public const string Statechange_Method_Request_Came_In_Service = "CasesTemplate Method Request Came In Application Service.";
        public const string Statechange_Method_Executed_Successfully = "CasesTemplate Method Executed Successfully.";
        public const string ErrorMessage = "An error occured. Exception : {ex}; {ErrorCode} ";
        public const string GetTemplateLuExecutionStartedInApplicationService = "GetTemplateLu Execution Started In ApplicationService";
        public const string GetTemplateLuExecutionCompletedInApplicationService = "GetTemplateLu Execution Completed In ApplicationService";
        public const string GetTemplateLuExecutionStarted = "Get TemplateLu Execution Started";
        public const string GetReportsExecutionStarted = "Get Reports Execution Started";
        public const string GetReportsExecutionCompleted = "Get Reports Execution Completed";
        public const string GetEmbdedReportsExecutionCompleted = "Get EmbdedReports Execution Completed";
        public const string GetEmbdedReportsExecutionStarted = "Get EmbdedReports Execution Started";
        public const string TransactionsLookupExecutionStarted = "Transaction LookUp Execution Started";
        public const string PaymentsLookupExecutionStarted = "Payments LookUp Execution Started";
        public const string CardsLookupExecutionStarted = "Cards LookUp Execution Started";
        public const string PayeesLookupExecutionStarted = "Payees LookUp Execution Started";
        public const string RegistrationLookupExecutionStarted = " Registration LookUp Execution Started";
        public const string TeamsLookupExecutionStarted = " Teams LookUp Execution Started";
        public const string AdminCardsLookupsExecutionStarted = " AdminCardsLookups Execution Started";
        public const string KycLookupExecutionStarted = " Kyc LookUp Execution Started";
        public const string All_CasesTransactions_Lookups_Execution_Started = " AllCasesTransactionsLookups Execution Started";
        public const string AddressesLookupExecutionStarted = " Addresses LookUp Execution Started";
        public const string ReferralsLookupExecutionStarted = " Referrals LookUp Execution Started";
        public const string Admin_Payees_Lookup_Execution_Started = "  Admin_Payees LookUp Execution Started";
        public const string AdminUser_Lookup_Execution_Started = "  AdminUser LookUp Execution Started";
        public const string Import_Lookup_Execution_Started = "  Import LookUp Execution Started";
        public const string AdminRegistration_Lookup_Execution_Started = "  AdminRegistration LookUp Execution Started";
        public const string Admin_teams_Lookup_Execution_Started = "  Admin_teams LookUp Execution Started";
        public const string AllExchange_Lookup_Execution_Started = "  AllExchange LookUp Execution Started";
        public const string AllBanks_Lookup_Execution_Started = "  AllBanks LookUp Execution Started";
        public const string AuditLogs_Lookup_Execution_Started = "  AuditLogs LookUp Execution Started";
        public const string StateChangeLU_Execution_Started = "  StateChangeLU LookUp Execution Started";
        public const string StateChangeLU_Execution_Completed = "  StateChangeLU LookUp Execution Completed";
        public const string Admin_Membership_Lookups_Execution_Started = " Admin_Membership LookUp Execution Started";
        public const string Customers_Dashboard_Lookup_Execution_Started = " Customers_Dashboard LookUp Execution Started";
        public const string Year_Dashboard_Lookup_Execution_Started = " Year_Dashboard LookUp Execution Started";
        public const string MembershipLookupExecutionStarted = " membership LookUp Execution Started";
        public const string AffiliateOrdersLookupExecutionStarted = " AffiliateOrders LookUp Execution Started";
        public const string AffiliatecouponsLookupExecutionStarted = " Affiliate Coupons LookUp Execution Started";
        public const string StudentLookupExecutionStarted = " Student Lookup Execution Started";
        public const string UniversityLookupsExecutionStarted = " UniversityLookups Execution Started";
        public const string UniversityLookupsExecutionCompleted = " UniversityLookups Execution Completed";
        public const string AllAdminTransactionsLookupsExecutionStarted = " AllAdmin Transactions Lookups Execution Started";
        public const string AffiliateTransactionsLookupExecutionStarted = " AffiliateTransactions LookUp Execution Started";
        public const string GetJsonListExecutionStartedInService = "Get JsonList Execution Started In Service";
        public const string GetJsonListExecutionCompletedInService = "Get JsonList Execution Completed In Service";
        public const string GetAddress_Grid_Execution_Started = "GetAddress Grid Execution Started";
        public const string GetAddress_Grid_Execution_Started_In_Service = "GetAddress Grid Execution Started In Service";
        public const string Validating_Address_Grid_ExecutionStarted = "Validating Address Grid Execution Started";
        public const string GetAddress_Grid_Execution_Completed_In_Service = "GetAddress Grid Execution Completed In Service";
        public const string Customer_AddressSave_Execution_Started = "GetAddress Grid Execution Started";
        public const string Update_CustomerAddress_Execution_Started = " Update_CustomerAddress_ Execution Started";
        public const string Customer_AddressSave_Execution_Started_In_Service = "GetAddress Grid Execution Started In Service";
        public const string Validating_Update_CustomerAddressSave_ForCustomerId = "Validating_Update_CustomerAddressSave for customerid";
        public const string SaveAddessIsDefault_Execution_Started  = "SaveAddessIsDefault Execution Started";
        public const string Validating_CustomerAddressSave_ForCustomerId = "Validating_SaveAddessIsDefault_ForCustomerId";
        public const string Customer_Address_Updated_Sucessfully = "Customer_Address_Updated_Sucessfully";
        public const string Get_CustomerAddresses_Execution_Started = "Get_CustomerAddresses_Execution_Started";
        public const string GetAddressGrid_Execution_Started = "GetAddressGrid_Execution_Started";
        public const string Validating_CustomerAddresses = "Validating_CustomerAddresses_For_Id";
        public const string Get_AddressGrid_Execution_Sucessfully = "Get AddressGrid Execution Sucessfully";
        public const string AddressView_Execution_Started = "AddressView_Execution_Started";
        public const string AddressDetailView_Execution_Started = "Addressdetails_View_Execution_Started";
        public const string AddressDetailView_Execution_Completed = "AddressDetailView_Execution_Completed";
        public const string Validatiing_Get_AddressDetails_View = "Validatiing_Get_AddressDetails_View";
        public const string UpdateBusinessStatus_Execution_Started = "UpdateBusinessStatus_Execution_Started";
        public const string UpdateBusinessStatus_Execution_Started_In_Service = "UpdateBusinessStatus_Execution_Started_In_Service";
        public const string Validate_UpdateBusinessStatus = "Validate_UpdateBusinessStatus_For_Id";

        public const string TransactionTypes_Execution_Started = "Transaction types execution started";

        public const string TransactionsLineGraphMethodExecutionStarted = "Transactions Line Graph Method Execution Started";
        public const string TransactionsLineGraphCalledInService = "Transactions LineGraph Called with year:{@year}";
        public const string TransactionsLineGraphRetrievingInService = "Attempting to retrieve TransactionsLineGraph with year:{@year}";
        public const string TransactionsLineGraphMethodExecutionCompleted = "Transactions Line Graph data retrieved successfully";
        public const string SathosiTestDepositAlreadyExists = "Transaction already exists with this hash";
        public const string SathosiTestDepositInvalidHash = "SathosiTest Deposit Invalid Hash";

        public const string Register_Method_Request_Came_In_Controller = "Register Method Request Came In Controller.";
        public const string Validate_Register_Method_Request_Came_In_Controller = "Validate Register Method Request Came In Controller.";
        public const string Register_Method_Request_Came_In_Service = "Register Method Request Came In Application Service.";
        public const string Email_Already_In_Use = "This email or username is already in use. Please login to use your account or contact support if you are unable to login.";
        public const string User_registered_successfully_with_userId = "User registered successfully with userId : {@userId}";
        public const string Register_Method_Executed_Successfully = "Register Method Executed Successfully.";

        public const string Token = "Token :{@model}";
        public const string TokenPayLoad = "TokenPayLoad :{@payload}";
        public const string TokenReponse = "TokenReponse :{@responseContent}";

        public const string mfaassociate = "mfaassociate :{@mfaassociate}";
        public const string TokenassocMfaPayLoad = "TokenassocMfaPayLoad :{@payload}";
        public const string TokenassocMfaReponse = "TokenassocMfaReponse :{@payload}";

        public const string mfaToken = "mfaToken :{@mfaToken}";
        public const string TokenMfaPayLoad = "TokenMfaPayLoad :{@payload}";
        public const string TokenMfaReponse = "TokenMfaReponse :{@payload}";

        public const string ForgotPassword = "ForgotPassword :{@forgotPassword}";
        public const string ForgotRequestPassword = "ForgotRequestPassword :{@output}";
        public const string ForgotResponsePassword = "ForgotResponsePassword";
        public const string PasswordResetRequestSuccessful = "ForgotRequestPassword";
        public const string PasswordResetRequestFailed = "PasswordResetRequestFailed :{@output}";
        public const string PaymentSchemesExecutionStarted = "Payment schemes execution started";


        public const string AveniaFiatBenificiaryCreationStartedInCommonApplicationService = "Avenia Fiat Benificiary Creation Started In Common Application Service:{@payee},{@customer}";
        public const string AveniaFiatBenificiaryCreationCompletedInCommonApplicationService = "Avenia Fiat Benificiary Creation Completed In Common Application Service";
        public const string AveniaFiatBenificiaryCreationStartedInHandleAveniaAsyncMethod = "Avenia Fiat Benificiary Creation Started In HandleAveniaAsync Method:{@payee},{@customer}";
        public const string AveniaFiatBenificiaryCreationStartedInAveniaProviderMethod = "Avenia Fiat Benificiary Creation Started In AveniaProvider Method:{@payeeFiat}";
        public const string AveniaFiatBenificiaryCreationCompletedInAveniaProviderMethod = "Avenia Fiat Benificiary Creation Completed In HandleAveniaAsync Method:{@response}";


    }
}
