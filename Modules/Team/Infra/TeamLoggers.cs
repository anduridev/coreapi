namespace NeoBankContainers.Services.Core.API.Modules.Team.Infra
{
    public static class TeamLoggers
    {
        public const string InviteToTeamExecutionStartedInController = " Invite To Team Execution Started In Controller : {@inviteVM}";
        public const string ValidatingInviteToTeam = " Validating Invite To Team: {@inviteVM}";
        public const string InviteToTeamExecutionStartedInService = " Invite To Team Execution Started In Service: {@inviteVM}";
        public const string InviteToTeamValidationFailed = " Invite To Team Validation Failed: {@ModelState}";
        public const string InviteToTeamExecutionStarted = "Invite To Team Execution Started";
        public const string InviteToTeamExecutionCompleted = "Invite To Team Execution Completed";

        public const string TeamsExecutionStartedInController = "Teams Execution Started In Controller:{@status},{@search}";
        public const string RetriveTeamData = "Retrive TeamData:{@customerId},{@status},{@search}";
        public const string GetTeamDataExecutionCompleted = "Get Team Data Execution Completed";
        public const string GetTeamDataExecutionStarted = "GetTeamData execution started:{@customerId},{@status},{@search}";
        public const string AdminTeamsExecutionStartedInController = "AdminTeams Execution Started In Controller: {@customerId},{@status},{@search}";


        public const string TeamEnableExecutionStartedInController = "Team Enable Execution Started In Controller: {@id}";
        public const string ValidatingTeamEnable = "Validating Team Enable: {@id}";
        public const string TeamEnableValidationFailed = "Team Enable Validation Failed: {@ModelState}";
        public const string TeamEnableExecutionStarted = "Team Enable Execution Started";
        public const string UpdateMemberStatusExecutionStartedInservice = "Update Member Status Execution Started In service: {@id},{@customerId},{@status}";
        public const string ValidateUpdateMemberStatusWithId = "Validate Update Member Status With Id: {@id},{@customerId},{@status}";
        public const string InvalidmemberToUpdateReceived = "Invalid member To Update Received";
        public const string InvalidmodifierCustomerReceived = "Invalid modifier Customer Received";
        public const string UpdateMemberStatusExecutionCompletedInservice = "Update Member Status Execution Completed In service";


        public const string TeamDisableExecutionStartedInController = "Team Disable Execution Started In Controller: {@id}";
        public const string ValidatingTeamDisable = "Validating Team Disable: {@id}";
        public const string TeamDisableValidationFailed = "Team Disable Validation Failed: {@ModelState}";
        public const string TeamDisableExecutionStarted = "Team Disable Execution Started";


        public const string TeamDetailsExecutionStartedInController = "Team Details Execution Started In Controller: {@id}";
        public const string GetReferralsExecutionStartedInService = "Get Referrals Execution Started In Service: {@customerId}";
        public const string RetriveReferralDetailsWithCustomerId = "Retrive Referral Details With CustomerId: {@customerId}";
        public const string ValidatingTeamDetails = "Validating Team Details: {@id}";
        public const string GetReferralsCompletedInService = "GetReferrals execution completed In Service";
        public const string AdminTeamDetailsExecutionStartedInController = "AdminTeamDetails Execution Started In Controller: {@id}";
        public const string GetReferralsExecutionStartedInController = "Get Referrals Execution Started In Controller:{@id}";


        public const string CardsExecutionStartedInController = "Cards Execution Started In Controller: {@id}, {@search}";
        public const string CardsExecutionStartedInService = "CardsExecution Started In Service: {@customerId}, {@search}";
        public const string RetriveCards = "Retrive Cards: {@customerId}, {@search}";
        public const string CardsExecutionCompleted = "Cards Execution Completed";
        public const string AdminCardsExecutionStartedInController = "AdminCards Execution Started In Controller: {@id},{@search}";


        public const string TransactionsExecutionStartedInController = "Transactions Execution Started In Controller: {@id},{@type}, {@search}, {@fromdate}, {@todate}";
        public const string TransactionsExecutionStartedInService = "Transactions Execution Started In Service: {@id},{@type}, {@search}, {@fromdate}, {@todate}";
        public const string RetriveTransactionsWithCustomerId = "Retrive Transactions With CustomerId: {@id},{@type}, {@search}, {@fromdate}, {@todate}";
        public const string TransactionsExecutionCompletedInService = "Transactions Execution Completed In Service";
        public const string AdminMemberTransactionsExecutionStartedInController = "AdminMember Transactions Execution Started In Controller: {@id},{@type}, {@search}, {@fromdate}, {@todate}";


        public const string CardHistoryExecutionStartedInController = "CardHistory Execution Started In Controller:{@type}";
        public const string CardHistoryExecutionStartedInService = "CardHistory Execution Started In Service:{@customerId},{@type}";
        public const string RetriveCardHistoryWithCustomerId = "Retrive Card History With CustomerId:{@customerId},{@type}";
        public const string CardHistoryExecutionCompletedInService = "CardHistory Execution Completed In Service";
        public const string AdminTeamGetCardHistoryExecutionStartedInController = "Admin Team GetCard History Execution Started In Controller:{@type}";


        public const string CardTransactionsExecutionStartedInController = "Card Transactions Execution Started In Controller: {@id}";
        public const string CardTransactionsExecutionStartedInService = "CardTransactions Execution Started In Service: {@customerId},{@customerWalletId}";
        public const string RetriveCardTransactionsWithCustomerId = "Retrive CardTransactions With CustomerId: {@customerId},{@customerWalletId}";
        public const string CardTransactionsExecutionCompletedInService = "CardTransactions Execution Completed In Service";
        public const string AdminCardsTransactionsExecutionStartedInController = "AdminCards Transactions Execution Started In Controller:{@customerWalletId}";


        public const string TransactionDetailsExecutionStartedInController = "TransactionDetails Execution Started In Controller: {@id}";
        public const string TransactionsDetailExecutionStartedInService = "TransactionDetails Execution Started In Service: {@transactionId}";
        public const string RetriveTransactionDetailsWithTransactionId = "Retrive TransactionDetails With TransactionId: {@transactionId}";
        public const string TransactionDetailExecutionCompleted = "TransactionDetail Execution Completed";


        public const string GetTeamsKpiExecutionStartedInController = " GetTeamsKpi Execution Started In Controller";
        public const string GetTeamsKpiExecutionStartedInService = "GetTeamsKpi Execution Started In Service: {@customerId}";
        public const string GetTeamsKpisExecutionStarted = "GetTeamsKpis execution started: {@customerId}";
        public const string RetriveTeamsKpis = "Retrive TeamsKpis: {@customerId}";
        public const string GetTeamsKpisExecutionCompleted = "GetTeams Kpis Execution Completed";


        public const string CardKpiExecutionStartedInController = "CardKpi Execution Started In Controller: {@id}";
        public const string CardKpisExecutionStarted = "CardKpis Execution Started: {@customerId}";
        public const string RetriveCardKpis = "Retrive CardKpis: {@customerId}";
        public const string CardKpisExecutionCompleted = "CardKpis Execution Completed";
        public const string AdminCardKpiExecutionStartedInController = "AdminCard Kpi Execution Started In Controller: {@id}";



        public const string EmployeesExecutionStartedInController = "Employees Execution Started In Controller: {@search}";
        public const string GetEmployeesExecutionStartedInService = "GetEmployees Execution Started In Service:{@customerId}, {@search}";
        public const string RetriveEmployeesWithCustomerId = "Retrive Employees With CustomerId:{@customerId}, {@search}";
        public const string GetEmployeesExecutionCompletedInService = "GetEmployees Execution Completed In Service";


        public const string ReferralsKendoExecutionStarted = "Referrals kendo execution Started:{@status}, {@search}, {@startDate}, {@endDate}";
        public const string ReferralsKendoExecutionStartedInService = "Referrals Kendo Execution Started In Service:{@customerId}, {@status}, {@search}, {@startDate}, {@endDate}";
        public const string RetriveReferralsWithCustomerId = "Retrive Referrals With CustomerId:{@customerId}, {@status}, {@search}, {@startDate}, {@endDate}";
        public const string ReferralsKendoExecutionCompleted = "Referrals kendo execution completed";


        public const string ReferralsKpi = "ReferralsKpi execution started";
        public const string ReferralsKpiExecutedInSevice = "Referrals Kpi Executed In Sevice:{@customerId}";
        public const string RetriveReferralsKpiWithCustomerId = "Retrive Referrals Kpi With CustomerId:{@customerId}";
        public const string ReferralsKpiExecutionCompleted = "Referrals Kpi Execution Completed";


        public const string ReferrerTransactionsStarted = "ReferrerTransactions execution started";
        public const string ReferrerTransactionsStartedInService = "Referrer Transactions Started In Service:{@customerId}";
        public const string RetriveReferrerTransactionsWithCustomerId = "Retrive Referrer Transactions With CustomerId:{@customerId}";
        public const string ReferrerTransactionsCompleted = "ReferrerTransactions execution completed";


        public const string ReferrerKpisExecutionStarted = "ReferrerKpis execution started:{@id}";
        public const string ReferrerKpisExecutionStartedInService = "ReferrerKpis Execution Started In Service:{@customerId}";
        public const string RetriveReferrerKpisWithCustomerId = "Retrive ReferrerKpis With CustomerId:{@customerId}";
        public const string ReferrerKpisExecutionCompleted = "ReferrerKpis execution completed";


        public const string ProfileViewExecutionStartedInController = "ProfileView Execution Started In Controller:{@id}";
        public const string ProfileViewExecutionStartedInService = "ProfileView Execution Started In Service :{@customerId}";
        public const string RetriveReferralProfileWithCustomerId = "Retrive Referral Profile With CustomerId:{@customerId}";
        public const string ProfileViewExecutionCompletedInService = "ProfileView Execution Completed In Service";


        public const string CustomerReferralExecutionStarted = "Customer Referral Execution Started:{@id}";
        public const string ReferralsExecutionStartedInService = "Referrals Execution Started In Service:{@customerId}";
        public const string RetriveReferralsDataWithCustomerId = "Retrive Referrals Data With CustomerId:{@customerId}";
        public const string ReferralsQueryExecutionCompletedInService = "Referrals Query Execution Completed In Service";
        public const string ReferralsExecutionCompletedInService = "Referrals Execution Completed In Service";


        public const string CustomerReferralUpdate_Execution_Started = "Customer Referral Update Execution Started:{@customerReferral}, {@id}";
        public const string ValidateCustomerReferralUpdate = "Validate Customer Referral Update:{@customerReferral}, {@id}";
        public const string CustomerReferralUpdateValidationFailed = "Customer Referral Update Validation Failed:{@ModelState}";
        public const string CustomerReferralUpdateExecutionStartedInController = "Customer Referral Update Execution Started In Controller";
        public const string CustomerReferralExecutionStartedInService = "Customer Referral Execution Started In Service:{@customerReferral}, {@id}";
        public const string ValidateCustomerReferralWithCustomerId = "Validate Customer Referral With CustomerId:{@customerReferral}, {@id}";
        public const string CustomerReferralExecutionCompletedInService = "Customer Referral Execution Completed In Service";

        public const string Referralcommissions_Execution_Started = "Referral commissions_Execution_Started:{@referralCommissions}, {@id}";
        public const string ValidateReferralcommissions = "Validate Referral commissions:{@referralCommissions}, {@id}";
        public const string ReferralcommissionsValidationFailed = "Referral commissions Validation Failed:{@ModelState}";
        public const string ReferralcommissionsExecutionStartedInController = "Referral commissions Execution Started In Controller";
        public const string ReferralCommissionsExecutionStartedInService = "Referral Commissions Execution Started In Service:{@referralCommissions}, {@id}";
        public const string ValidateReferralCommissionsWithCustomerId = " Validate Referral Commissions With CustomerId:{@referralCommissions}, {@id}";
        public const string ReferralCommissionsExecutionCompletedInService = "Referral Commissions Execution Completed In Service";






        public const string ErrorGetTeamDataExecution = "Error occured in GetTeamData execution";
        public const string ErrorGetPayOutLimit = "Error occured in PayOutLimit execution";
        public const string ErrorGetTeamsKpisExecution = "Error occured in GetTeamsKpis execution";

        public const string ErrorReferralsKendoExecution = "Error occured in Referrals kendo execution";

        public const string ErrorReferralsKpi = "Error occured in ReferralsKpi";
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
        public const string ErrorMessage = "An error occured. Exception : {ex}; {ErrorCode} ";

        public const string UserActiveInactiveObject = "UserActive Inactive Object";
        public const string ErrorOccuredatUserActiveInactive = "Error Occuredat User ActiveInactive";
        public const string ErrorOccuredatActiveInactive = "ErrorOccuredatActiveInactive";
        public const string GetReferrals = "GetReferrals execution started";
        public const string ErrorGetReferrals = "Error occured in GetReferrals";
        public const string ReferralsStatusLu = "ReferralsStatusLu execution started";
        public const string ErrorReferralsStatusLu = "Error occured in ReferralsStatusLu";
        public const string ReferralsStatusLuCompleted = "ReferralsStatusLu execution completed";

        public const string ErrorReferrerKpisExecution = "Error occured in ReferrerKpis execution";
        public const string ErrorReferrerTransactions = "Error occured in ReferrerTransactions";
        public const string UpdateFees = "UpdateFees object : {@fees}";
        public const string UpdateFeesStarted = "UpdateFees execution started";
        public const string ErrorUpdateFees = "Error occured in UpdateFees";
        public const string UpdateFeesCompleted = "UpdateFees execution completed";
        public const string ErrorOccuredinAssignCards = "Error_Occured_in_Assign_Cards.";
        public const string ErrorOccurredInUpdateAdminEmail = "ErrorOccurredInUpdateAdminEmail";
        public const string GetJsonListExecutionStarted = "GetJsonList Execution Started";
        public const string GetJsonListExecutionCompleted = "GetJsonList Execution Completed";
        public const string GetJsonListExecutionStartedInService = "GetJsonList Execution Started In Service:{@ccNames}";
        public const string GetJsonListExecutionCompletedInService = "GetJsonList Execution Started In Completed";
        public const string ErrorOccurredInGetJsonList = "ErrorOccurred In GetJsonList";

        public const string SetFiatTracePointExecutionStarted = "SetFiat Trace Point Execution Started";
        public const string SetFiatTracePointExecutedSucessfully = "SetFiat Trace Point Executed Sucessfully";

        public const string Apply_Card_Method_Execution_Started = "Apply Card Method Excecution Started.";
        public const string Product_Not_Found = "Produt not found.";
        public const string Customer_Not_Found = "customer not found.";
        public const string Card_Successfully_Assigned = "Card successfully assigned.";
        public const string Card_Already_Assigned = "This card is already assigned to the specified employee.";


        public const string ProfileViewExecutionStarted = "ProfileView Execution Started :{@customerId}";
        public const string ErrorOccurredInProfileView = "ErrorOccurred In ProfileView";
        public const string ErrorOccurredInCustomerProfile = "Error Occurred In Customer Profile";
        public const string ErrorOccurredInCustomerReferrals = "Error Occurred In Customer Referrals";


        public const string EmployeeUpdateKYCStateExecutionStarted = "Employee UpdateKYCState Execution Started :{@customerId}";
        public const string ErrorOccurredInEmployeeUpdateKYCState = "ErrorOccurred In Employee UpdateKYCState";
        public const string ErrorOccurredInCEmployeeUpdateKYCState = "Error Occurred In Employee UpdateKYCState";
        public const string EmployeeUpdateKYCStateExecutionCompletedInService = "Employee UpdateKYCState Execution Started In Completed";

        public const string AgentProfileStarted = "Agent Profile Started";
        public const string GetAgentKpiExecutionStartedInController = "GetAgentKpi Execution Started In Controller";
        public const string ErrorOccuredInAgentKpi = "Error Occured In AgentKpi";
        public const string GetAgentKpisExecutionStartedInService = "Get Agent Kpis Execution Started In Service";
        public const string StudentPaymentStateChangeExecutionStartedInController = "Student Payment StateChange Execution Started In Controller";
        public const string CreatePaymentIntentExecutionStartedInService = "Create PaymentIntent Execution Started In Service :{@request}, {@customerId}";
        public const string CreateStudentPaymentIntentExecutionStartedInController = "Create PaymentIntent Execution StartedInController :{@request}, {@customerId}";
        public const string PaymentStateChangeExecutionStartedInService = "Payment StateChange Execution Started In Service : {@request}";
        public const string GetAgentKpisExecutionCompletedInService = "Get Agent Kpis Execution Completed In Service";
        public const string PaymentStateChangeExecutionCompletedInService = "Student PaymentStateChangeExecutionCompletedInService";
        public const string CreatePaymentIntentCallingStripe = "CreatePaymentIntent Calling Stripe";
        public const string CreatePaymentIntentSucceeded = "Create Payment Intent Succeeded";
        public const string GetAgentKpisData = "Get Agent Kpis Data :{@totalStudents},{@invites},{@registered},{@totalPaidAmount},{@pendingAmount}";
    }
}
