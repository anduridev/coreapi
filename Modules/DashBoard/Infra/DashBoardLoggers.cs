namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Infra
{
    public static class DashBoardLoggers
    {
        public const string BuySellExchangeInsertingSellTracePointExecutedStarted = "Exchange ApplicationService InsertingSell Trace Point Execution Started";
        public const string KPIMemberTracePointExecutionStarted = "KPI  Trace Point Execution Started :CustomerId={@CustomerId}";
        public const string MemberCryptoExecutionStarted = "Member Crypto Execution Started :CustomerId={@CustomerId}";
        public const string MemberCryptoExecutionInsideCheckingStarted = "Member Crypto Execution Started in the Insertion :CustomerId={@CustomerId}";
        public const string MemberCryptoExecutionAfterDone = "Member Crypto Execution After Done :CustomerId={@CustomerId}";
        public const string MemberFiatExecutionStarted = "Member Fiat Execution Started :CustomerId={@CustomerId}";
        public const string MemberGraphExecutionStarted = "Member Graph Execution Started :CustomerId={@CustomerId}";
        public const string MemberDashBaordTransactionExecutionStarted = "Member DashBaord Transaction Started :CustomerId={@CustomerId}";
        public const string BankDashboardSummaryExecutionStarted = "Bank Dashboard Summary Execution Started :CustomerId={@CustomerId}";
        public const string BankDashboardSummaryExecutionStartedInService = "Bank Dashboard Summary Execution Started In Service :CustomerId={@CustomerId}";
        public const string BankDashboardSummaryExecutionCompleted = "Bank Dashboard Summary Execution Completed";
        public const string BankDashBaordTransactionExecutionStarted = "Member DashBaord Transaction Started :CustomerId={@CustomerId}";
        public const string MemberDashBaordTransactioninServicesExecutionStarted = "Member DashBaord Transaction in Serices Started :CustomerId={@CustomerId}";        
        public const string BankDashBaordTransactioninServicesExecutionStarted = "Bank DashBaord Transaction Execution Started :CustomerId={@CustomerId}";        
        public const string BankDashBaordTransactioninExecutionCompleted = "Bank DashBaord Transaction Execution Completed";        
        public const string MemberCryptoWithdrawalCryptoBasedOnwalletCodeExecutionStarted = "Member Crypto Execution Started  withdrawal Crypto Based on walletsCode:CustomerId={@CustomerId}";
        public const string CustomerBankAccountsExecutionStarted = "Customer Bank Accounts Execution Started:CustomerId={@CustomerId}";        
        public const string CustomerBankAccountsExecutionCompleted = "Member Graph Execution Completed :CustomerId={@CustomerId}";

        public const string FetchingMemberTotalCryptoBalanceInCurrencyExeecutionStarted = "Fetching Member TotalCryptoBalance InCurrency Exeecution Started";
        public const string FetchingMemberTotalCryptoBalanceInCurrencyExeecutionSuccessfully = "Fetching Member TotalCryptoBalance InCurrency Exeecution Successfully";

        public const string ExecuteSqlConnectionStarted = "Execute Sql Connection Started";
        public const string ExecutetheSqlCommand = "Execute the SqlCommand";

        public const string DaysLuMethodExecutionStarted = "DaysLu Method Execution Started";
        
        public const string DaysLuExecutionStarted = "DaysLu Execution Started:name={@name}";
        public const string DaysLuExecutionCompleted = "DaysLu Execution Completed";
        public const string ErrorOccurredInDaysLu = "ErrorOccurred In DaysLu";

        public const string ExchangeDashBoardGraphMethodExecutionStarted = "ExchangeDashBoardGraph Method Execution Started";
        public const string PaymentsDashBoardGraphMethodExecutionStarted = "PaymentsDashBoardGraph Method Execution Started";
        public const string ErrorOccurredInExchangeDashBoardGraph = "ErrorOccurred In ExchangeDashBoardGraph";
        public const string ErrorOccurredInPaymentsDashBoardGraph = "ErrorOccurred In PaymentsDashBoardGraph";

        public const string BankDashBoardGraphMethodExecutionStarted = "BankDashBoardGraph Method Execution Started";
      
        public const string ErrorOccurredInBankDashBoardGraph = "ErrorOccurred In BankDashBoardGraph";

        public const string DashBoardGraphExecutionStarted = "DashBoardGraph Execution Started customerId:{@customerId},type:{@type},days:{@days}";
        public const string DashBoardGraphExecutionCompleted = "DashBoardGraph Execution Completed";
        public const string ErrorOccurredInDashBoardGraph = "ErrorOccurred In DashBoardGraph";
        public const string WalletDashBaordTransactionExecutionStarted = "Wallets dashboard transaction execution started :CustomerId={@CustomerId}";
        public const string WalletDashBaordTransactionExecutionCompleted = "Wallets dashboard transaction execution completed :CustomerId={@CustomerId}";
        public const string WalletDashBaordTransactionExecutionStartedInService = "Wallets dashboard transaction execution started in service:CustomerId={@CustomerId}";


        public const string MobileDashBoardTransactionsMethodExecutionStarted = "Mobile DashBoard Transactions Method Execution Started";
        public const string MobileDashBoardTransactionsMethodExecutionCompleted = "Mobile DashBoard Transactions Method Execution Completed";
        
        public const string DashboardkpiMethodExecutionStarted = "Dashboardkpi Method Execution Started";
        public const string DashboardkpiMethodExecutionCompleted = "Dashboardkpi Method Execution Completed";
        public const string ErrorOccurredInDashboardkpi = "ErrorOccurredIn Dashboardkpi";
        
        public const string BanksBalanceChartMethodExecutionStarted = "BanksBalanceChart Method Execution Started";
        public const string BanksBalanceChartMethodExecutionCompleted = "BanksBalanceChart Method Execution Completed";
        public const string ErrorOccurredInBanksBalanceChart = "ErrorOccurredIn BanksBalanceChart";
        
        public const string CardsBalanceChartMethodExecutionStarted = "CardsBalanceChart Method Execution Started";
        public const string CardsBalanceChartMethodExecutionCompleted = "CardsBalanceChart Method Execution Completed";
        public const string ErrorOccurredInCardsBalanceChart = "ErrorOccurredIn CardsBalanceChart";
        
        public const string RecentTransactionsMethodExecutionStarted = "RecentTransactions Method Execution Started";
        public const string RecentTransactionsMethodExecutionCompleted = "RecentTransactions Method Execution Completed";
        public const string ErrorOccurredInRecentTransactions = "ErrorOccurredIn RecentTransactions";

        public const string BuySellExchangeRequestMessageForExchangeBalance = "BuySell Exchange Request Message For ExchangeBalance ";

        public const string TransactionsLineGraphMethodExecutionStarted = "Exchange transactions line graph method execution started";
        public const string TransactionsLineGraphMethodExecutionStartedInService = "Exchange transactions line graph method execution started in service";
        public const string TransactionsLineGraphMethodExecutionCompleted = "Exchange transactions line graph method execution completed";
        public const string ErrorOccurredInTransactionsLineGraph = "ErrorOccurredIn exchange transactions line graph";
        public const string ErrorOccurredInTrendingCoins = "Error Occurred In TrendingCoins";
        public const string ErrorOccurredInTopGainers = "Error Occurred In TopGainers";

        public const string CryptoBalancesPieChartMethodExecutionStarted = "Exchange crypto balances piechart method execution started";
        public const string CryptoBalancesPieChartMethodExecutionStartedInService = "Exchange crypto balances piechart method execution started in service";
        public const string CryptoBalancesPieChartMethodExecutionCompleted = "Exchange crypto balances piechart method execution completed";
        public const string ErrorOccurredInCryptoBalancesPieChart = "ErrorOccurredIn exchange crypto balances piechart";

        public const string FiatBalancesBarGraphMethodExecutionStarted = "Exchange fiat balances bar graph method execution started";
        public const string FiatBalancesBarGraphMethodExecutionStartedInService = "Exchange fiat balances bar graph method execution started in service";
        public const string FiatBalancesBarGraphMethodExecutionCompleted = "Exchange fiat balances bar graph method execution completed";
        public const string ErrorOccurredInFiatBalancesBarGraph = "ErrorOccurredIn exchange fiat balances bar graph";

        public const string GasStationMethodExecutionStarted = "GasStation Method Execution Started";
        public const string GasStationMethodExecutionCompleted = "GasStation Method Execution Completed";
        public const string ErrorOccurredInGasStation = "ErrorOccurredIn GasStation";
        public const string CardsBalancesMethodExecutionStarted = "CardsBalances Method Execution Started";
        public const string CardsBalancesMethodExecutionCompleted = "CardsBalances Method Execution Completed";
        public const string ErrorOccurredInCardsBalances = "ErrorOccurredIn CardsBalances";

        public const string CryptoBalancesMethodExecutionStarted = "CryptoBalances Method Execution Started";
        public const string CryptoBalancesMethodExecutionCompleted = "CryptoBalances Method Execution Completed";
        public const string ErrorOccurredInCryptoBalances = "ErrorOccurredIn CryptoBalances";
        public const string PayInPayOutlookupExecutionStarted = "PayInPayOutlookup Execution Started";
        public const string PayInPayOutlookupExecutionCompleted = "PayInPayOutlookup Execution Completed";
        public const string ErrorOccuredInPayInPayOutlookup = "ErrorOccured In PayInPayOutlookup";

        public const string CardsPieChartExecutionStarted = "Cards piechart execution started";
        public const string CardsPieChartExecutionStartedInService = "Cards piechart execution started in service";
        public const string CardsPieChartExecutionCompleted = "Cards piechart execution completed";
        public const string ErrorOccurredInCardsPieChart = "An error occured while getting cards pie charts";

        public const string ErrorOccuredInCustomerExperienceBlades = "An error occurred while getting Customer Experience blades";

        public const string GetPaymentKpisExecutionStarted = "GetPaymentKpis execution started";
        public const string GetPaymentKpisExecutionStartedInService = "GetPaymentKpis execution started in service";
        public const string ErrorOccuredInGetPaymentKpis = "Error Occured In GetPaymentKpis";
        public const string GetPaymentKpisExecutionCompleted = "GetPaymentKpis execution completed";

        public const string GetCardKpisExecutionStarted = "Get CardKpis Details Execution Started";
        public const string ErrorOccuredInGetCardKpis = "Error Occured In Get CardKpis Details";
        public const string GetCardKpisExecutionStartedInService = "Get CardKpis Details Execution Started In service";
        public const string GetCardKpisExecutionCompletedInService = "Get CardKpis Details Execution Completed In service";

        public const string GetFiatWalletsExecutionStarted = "Get FiatWallet Details Execution Started";
        public const string ErrorOccuredInGetFiatWallets = "Error Occured In Get FiatWallet Details";
        public const string GetFiatWalletsExecutionStartedInService = "Get FiatWallet Details Execution Started In service";
        public const string GetFiatWalletsExecutionCompletedInService = "Get FiatWallet Details Execution Completed In service";

        public const string GetRecentTransactionsExecutionStarted = "Get RecentTransactions Details Execution Started";
        public const string ErrorOccuredInGetRecentTransactions = "Error Occured In Get RecentTransactions Details";
        public const string GetRecentTransactionsExecutionStartedInService = "Get RecentTransactions Details Execution Started In service";
        public const string GetRecentTransactionsExecutionCompletedInService = "Get RecentTransactions Details Execution Completed In service";

        public const string GetAllEmployeesExecutionStarted = "Get AllEmployees Execution Started";
        public const string GetReferralsExecutionStarted = "Get Referrals Execution Started";
        public const string GetAllEmployeesExecutionStartedInService = "Get AllEmployees Execution Started InService";
        public const string ErrorOccuredInGetAllEmployees = "Error Occured In GetAllEmployees";
        public const string ErrorOccuredInGetReferrals = "Error Occured In GetReferrals";
        public const string GetReferralsExecutionStartedInService = "GetReferrals Execution Started InService";

        public const string GetAllCardsExecutionStarted = "Get AllCards Details Execution Started";
        public const string ErrorOccuredInGetAllCards = "Error Occured In Get AllCards Details";
        public const string GetAllCardsExecutionStartedInService = "Get AllCards Details Execution Started In service";
        public const string GetAllCardsExecutionCompletedInService = "Get AllCards Details Execution Completed In service";
        public const string GetAdvertisementsExecutionStarted = "GetAdvertisement Execution Started";
        public const string GetAdvertisementsExecutionStartedInService = "GetAdvertisements Execution Started In Service";
        public const string GetAdvertisementsExecutionCompletedInService = "GetAdvertisements Execution Completed In Service";
        public const string GetCustomerBalancesExecutionStarted = "GetCustomerBalances Execution Started";
        public const string GetCustomerBalancesExecutionStartedInService = "GetCustomerBalances Execution Started In Service";
        public const string GetCustomerBalancesExecutionCompletedInService = "GetCustomerBalances Execution Completed In Service";
        public const string GetCustomerCardsExecutionStarted = "GetCustomerCards Execution Started";
        public const string GetCustomerCardsExecutionStartedInService = "GetCustomerCards Execution Started In Service";
        public const string GetCustomerCardsExecutionCompletedInService = "GetCustomerCards Execution Completed In Service";

        public const string GetExchangeKpisExecutionStarted = "GetExchangeKpis execution started";
        public const string GetExchangeKpisExecutionStartedInService = "GetExchangeKpis execution started in service";
        public const string ErrorOccuredInGetExchangeKpis = "Error Occured In GetExchangeKpis";
        public const string GetExchangeKpisExecutionCompleted = "GetExchangeKpis execution completed";
    }
}