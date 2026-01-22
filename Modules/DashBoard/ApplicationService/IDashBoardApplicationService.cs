using NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ApplicationService
{
    public interface IDashBoardApplicationService
    {
        Task<List<DashBoardModel>> DashBoardCryptoWallets(Guid customerId, string appName, string currencyType);
        Task<List<DashBoardModel>> DashBoardFiatWallets(Guid customerId, string appName, string currencyType);
        Task<List<Graph>> DashBoardGraph(Guid customerId, string type, string days);
        Task<KpiModel> KPIWallet(Guid? customerId);
        //Task<IQueryable<WalletTransaction>> Transactions(string txSource, Guid customerId);
        Task<IQueryable<WalletTransaction>> WalletDashBoardTransactions(string txSource, Guid customerId);
        Task<CustomerDashBoardWallets> DashboardCustomerWallets(Guid customerId);
        IQueryable<DashboardTransactions> CustomerDashboardTransactions(Guid customerId);
        Task<CustomerCryptoWallets> CryptoDashBaordWallets(Guid customerId);
        IQueryable<CryptoTransactions> CustomerCryptoTransactions(Guid customerId, string TxSubType, string type, string search);
        Task<UserAccountSummery> BankDashboardSummary(Guid customerId);
        Task<IQueryable<BankTransactions>> BankDashBoardTransactions(Guid customerId);

        Task<IDictionary<string, List<JsonDto>>> DaysLu(string name);
        Task<KpiModel> WalletsKPI(Guid? customerId);
        Task<TransactionsGraphModel> TransactionsLineGraph(string type, string year);
        Task<PieChartBalancesModel> CryptoBalancesPieChart(string app, string currency);
        Task<PieChartBalancesModel> CardsDashboardPieChart(string appName);
        Task<FiatBarGraphBalanceModel> FiatBalancesBarGraph(string app, string currency);
        Task<List<DashboardKPIVM>> Dashboardkpi(string appName);
        Task<List<DashboardKPIVM>> BankDashboardkpi();
        Task<IQueryable<RecentTransactionsVM>> RecentTransactions(string type);
        Task<List<FireblocksGasStation>> FireblocksGasStation();

        Task<ExperienceBlade> CustomerExperience(string year);
        Task<MovementBlade> CustomerMovement(string year);
        Task<ExperienceBlade> CardsExperience(string year);
        Task<MovementBlade> CardsMovement(string year);
        List<YearsLookup> CustomerYearsLu();
        List<YearsLookup> CardsYearsLu();
        Task<List<CustomerConverstionBalance>> CardsBalances();
        Task<List<CustomerCryptoBalance>> CryptoBalances();
        Task<TransactionsGraphViewModel> CryptoTransactionsGraph(string year = null);
        Task<List<ProviderBalances>> ProviderBalance();
        Task<IQueryable<DashBoardKpisVm>> GetPaymentKpis(Guid customerId);
        Task<IQueryable<FiatWalletsVm>> GetFiatWallets(Guid customerId, string actiontype);
        Task<IQueryable<DashBoardCardsKpisVm>> GetCardKpis(Guid customerId);
        Task<IQueryable<RecentTransactionsVm>> GetRecentTransactions(Guid customerId);
        Task<IQueryable<DashBoardKpisVm>> GetEmployeeKpis(Guid customerId);
        Task<IQueryable<DashBoardKpisVm>> GetReferralKpis(Guid customerId);
        Task<TransactionsGraphModel> TransactionGraph(Guid customerId, string year);
        Task<IQueryable<AdvertisementVM>> GetAdvertisements(string screenName);
        Task<IQueryable<TotalCardsVm>> GetAllCards(Guid customerId, string search);
        Task<List<VaultsVm>> GetCustomerBalances(Guid customerId);
        Task<TransactionsGraphModel> PaymentsDashboardGraph();
        Task<TransactionsGraphModel> PaymentsDashboardGraph(Guid customerId, string days);
        Task<TransactionsGraphModel> CardsDashboardGraph();
        Task<TransactionsGraphModel> CardsDashboardGraph(Guid customerId, string days);
        Task<ClientLogo> ClientLogo();

        Task<TransactionsGraphModel> MainDashboardGraph(Guid customerId, string days);


        Task<TransactionsGraphModel> VaultsDashboardGraph(Guid customerId, string days);
        Task<List<TrendingCoinsModel>> TrendingCoins();
        Task<List<TopGainersModel>> TopGainers();
        Task<GlobalMarketDataModel> GlobalMarkerData();
         Task<List<DashBoardCardsGraphModel>> DashBoardCardsTransactionsGraph(Guid id);
        Task<IQueryable<DashBoardKpisVm>> GetExchangeKpis(Guid customerId);
        Task<dynamic> TopGainersDetails(string coin);
    }
}