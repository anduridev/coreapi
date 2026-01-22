using Core.API.Modules.Common.ViewModel;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using static Yellowblock.Utils.Securityquestions;
using Address = Core.API.Modules.Common.ViewModel.Address;
using JsonViewModel = NeoBankContainers.Services.Core.API.Modules.Common.ViewModel.JsonViewModel;
using PayeeFiat = NeoBankContainers.Services.Core.API.Modules.Common.ViewModel.PayeeFiat;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ApplicationService
{
    public interface ICommonApplicationService
    {
        #region Used Interface

        Task<IDictionary<string, List<JsonViewModel>>> GetJsonList(string ccNames);
        Task<IDictionary<string, List<JsonViewModel>>> GetAddressList(string ccNames);

        Task<IQueryable<Address>> Addresses(Guid customerId);

        Task<string> CustomerAddressSave(Guid customerId, Address addressVm);

        Task<string> UpdateCustomerAddress(Guid customerId, Address updateAddress);

        Task<IQueryable<Address>> CustomerAddresses(Guid id);

        Task<Address> AddressDetails(Guid id);

        Task<List<Notification>> Notifications(Guid customerId, int pageSize, int pageNo, string? search,string notificationType);

        Task SaveUserToken(Token token, Guid customerId);

        Task DeleteUserToken(Token token, Guid customerId);

        Task UpdateReadCount(Guid customerId, string notificationType);

        Task<string> CreateFiatPayee(PayeeFiat payeeFiat, Guid customerId);

        Task<string> UpdateFiatPayee(PayeeFiat payeeFiat, Guid customerId);

        Task<PayeeFiatDetails> PayeeFiatDetails(Guid payeeId, bool isadmin, string? appName = null);
        Task<PayeeFiat> PayeeFiatView(Guid payeeId, string? appName = null);
        Task<PayeeCryptoViewModel> CreateCryptoPayee(PayeeCrypto payeeCrypto, Guid customerId);
        Task<PayeeCryptoViewModel> UpdateCryptoPayee(PayeeCrypto payeeCrypto, Guid customerId);
        Task<PayeeCryptoDetails> PayeeCryptoDetails(Guid payeeId,bool isadmin);

        Task<IQueryable<PayeesList>> AdminPayees(Guid customerId, DateTime? fromDate, DateTime? toDate, string search);

        Task<List<StatusLookup<Guid>>> StateChangeLU(string screenName, string fromStatus);

        IQueryable<AuditLogs> GetAdminLogsK(DateTime? fDate, DateTime? tDate, Guid? userId, string type, string feature);

        DateTime? GeneratingDate(string timeSpan, DateTime? fDate);

        List<UsersLookup> UsersLookUp(string search);

        Yellowblock.Utils.ViewModel.InfoM? AuditlogInfo(Guid id);

        List<ReportDetails> Reports(string module);

        Task<PbiReportModel> EmbedReport_API(string reportName);

        IbanAccountDetails IbanAccountDetails(string iban);

        Task<IDictionary<string, List<PaymentLinkJson>>> PaymentFields(string name);

        Task<string> SathosiTestDeposit(SathosiSelfSigned saveselfsigneddto, string proofType);

        Task<SelfSignedModel> GetSelfSignedDetails(string coin, string network, string address, Guid customerId);
        Task<SelfSignedModel> GetSelfSignedDetailsData(string network, string address, Guid customerId);

        Task<IQueryable<PayeesList>> CustomerPayees(Guid customerId);

        IQueryable<NoticeSummary> Notices();
        Task<bool> UpdateBusinessStatus(Guid id);

        Task<Notice> SaveNotes(Notice notesModel, Guid customerId);
        Task<Notice> UpdateNotes(Notice notesModel, Guid customerId);
        Task<Notice> GetNoteDetails(Guid id);

        Task<string> UpdateNoticeStatus(Guid id, string action);

        Task<List<PayeesKpi>> GetPayeeKpis(Guid customerId);

        Task<IQueryable<PayeesSummary>> GetCryptoPayees(Guid customerId, string? netWork, string? search, bool? isCoolingPeriod, string? feature, string? action);


        Task<IQueryable<PayeesSummary>> GetFiatPayees(Guid customerId, string currency, string search, bool? isCoolingPeriod, string? feature);



        Task<string> ActiveInactive(EnableDisable model, Guid id);

        List<Statuses<Guid>> StatechangeLU(string screenName, string fromStatus);

        Task<KycImages> KYCInformation();

        byte[] FilePreview(Guid docId);

        Task<FAQList> GetFaq();

        Task<PayeeState> AddresstatusUpdate(PayeeState addressbookStatus, Guid id);
        Task<List<NotesModel>> GetNotes(Guid customerId);
        Task AuditlogLogin(string payload);
        void AuditlogLogout(Login login);
        Task<List<CountryWithBanks>> CountryWithBanks(string country);
        Task<ApiResponse<object>> GetBranches(string bankname);
        #endregion Used Interface

        #region
        Task<AddressVm> AddressView(Guid addressId);
        Task<IDictionary<string, List<PaymentTypes>>> PaymenttypeJson(string currency);
        Task<List<Currency>> FiatCurrencies(string type, Guid productId);
        Task<List<BankProvider>> GetBanks(string countryCode);

        //Task<List<Currency>> GetPayee(string country);
        Task<List<PayeeCurrency>> GetPayee();
        Task<List<Currency>> GetPayeeData(string country);

        Task<CustomerPayeeKPI> CustomerKPI(Guid? customerId = null);
        Task<TransactionsGraph> TransactionLineGraph(Guid customerId, int? days);
        Task<bool> AMLStateChange(AMLStatusSummary aMLStatusSummary);
        Task<IDictionary<string, List<JsonViewModel>>> ReKycLookups(string name);
        Task<bool> UpdatePayeeStatus(UpdatePayeeStatus updatePayeeStatus);
        Task<Dictionary<string, string>> PayeeStatusInfo(Guid id);
        Task<KYTScore> GetKYTScore();
        Task<bool> UpdateKYTScore(KYTScore score);
        Task<List<AddressLookUp>> GetAddress(Guid customerId);

        #endregion


        Task<MobileVersionsVM> MobileVersions();
        Task<UpdateMobileVersion> UpdateMobileVersion(Guid Id, UpdateMobileVersion updateMobileVersion);
        Task<TermsAndConditions> TermsAndConditions(string type);
        Task<int> UnReadCount(Guid customerId);
        Task<Dictionary<string, List<ProviderBalanceResponse>>> GetProviderBalanceAsync(string feature);
        Task<string> GetFiatPayeesRecipient(string ScreenName);
        Task<List<JsonViewModel>> UniversityLookups(string country);
    }
}