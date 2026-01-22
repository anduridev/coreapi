using Core.API.Modules.Kyc.ViewModel;
using Core.API.Modules.Team.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Team.ViewModels;

namespace NeoBankContainers.Services.Core.API.Modules.Team.ApplicationService
{
    public interface ITeamApplicationService
    {
        #region Used

        Task<string> InviteToTeam(Invite inviteVM, Guid customerId,bool isStudent);

        Task<List<AssignableMembers>> Employees(Guid customerId, string search);

        Task<string> UpdateMemberStatus(Guid id, Guid customerId, string status);

        Task<IQueryable<Transactions>> Transactions(Guid customerId, string type, /*string status,*/ string search, DateTime? fromdate, DateTime? todate);

        IQueryable<CardHistory> CardHistory(Guid customerId, string type, Guid? CardId = null);

        Task<TransactionDetails?> TransactionDetails(Guid transactionId);

        Task<IQueryable<Card>> Cards(Guid customerId, string search);

        IQueryable<Transactions> CardTransactions(Guid customerId, Guid customerWalletId);

        Task<IQueryable<Kpis>> CardKpis(Guid customerId);

        Task<Member> ReferralDetails(Guid customerId);

        Task<List<ReferralKpi>> ReferralsKpi(Guid customerId);

        Task<List<ReferralKpi>> ReferrerKpis(Guid id, Guid customerId);

        Task<IQueryable<ReferrerTransaction>> ReferralTransactions(Guid customerId);
        Task<IQueryable<ReferrelsTransaction>> ReferralsTransactions(Guid id, Guid customerId);



        Task<IQueryable<Member>> Teams(Guid customerId, string status, string search);

        Task<List<Kpis>> GetTeamsKpis(Guid customerId);

        Task<ReferralProfile> ProfileView(Guid customerId);

        Task<IQueryable<ReferralResponse>> Referrals(Guid? customerId/*, Guid? referralId = null*/);
        IQueryable<Referral> Referrals(Guid customerId, string? status, string? search, DateTime? startDate, DateTime? endDate);
        Task<string> CustomerReferral(CustomerReferral customerReferral, Guid id);
        Task<string> Referralcommissions(CustomerReferralCommissions referralCommissions, Guid id);
        Task<string> KycState(KycStateUpdate kYCState, Guid id);
        Task<List<AgentKpiResponse>> GetAgentKpis(Guid customerId);
       
        Task<CreatePaymentIntentResponse> CreatePaymentIntent(CreatePaymentIntentRequest request,Guid customerId);
        Task<Student> GetStudentProfile(Guid id);
        Task<string> PaymentStateChange(StudentPaymentStateChange request);
        #endregion Used

    }
}