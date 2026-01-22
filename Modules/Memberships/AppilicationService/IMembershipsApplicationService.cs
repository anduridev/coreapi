using Core.API.Modules.Memberships.ViewModel;
using Yellowblock.Utils;

namespace Core.API.Modules.Memberships.AppilicationService
{
    public interface IMembershipsApplicationService
    {
        #region Ravi

        Task<IQueryable<MembershipSummary>> MembershipK(Guid customerId);

        Task<string> SaveMembership(Membership memberShip, Guid customerId);

        Task<MembershipSummary> GetMembership(Guid id);

        Task<string> UpdateMembership(Membership updateMembership, Guid customerId);

        Task<string> MemberShipActiveInactive(RecordStatus recordStatus, Guid id);

        Task<string> SaveSetAsDefault(Guid id, Guid customerId);

        Task<List<Commissions>> FeeDetails(Guid id, Guid customerId, string appName);
        Task<string> SaveVaults(AdminMembership saveVaults, string? appName, Guid customerId);

        #endregion Ravi

        #region Fee

        Task<Fees> GetFees(Guid customerId); 
        Task<Fees> GetFees(Guid customerId, Guid? id);

        Task<List<FeeDetails>> GetFeeDetails(Guid customerId, string appname);   
        Task<List<FeeDetails>> GetFeeDetails(Guid customerId, string appname, Guid? id);

        Task<List<UpgradeDetails>> Memberships(Guid customerId);

        Task<List<Vaults>> GetVaults(Guid customerId);

        Task<Confirm> Confirm(Upgrade upgradeMembership, Guid customerId);

        Task<string> UpgradeMembership(Upgrade transactionViewModel, Guid customerId);

        decimal ExchangeRate(string fromAsset, string toAsset, decimal amount);

        #endregion Fee

        #region Admin

        Task<IQueryable<MembershipSummary>> AdminMemberships();

        Task<Membership?> GetAdminMembership(Guid id);

        Task<string> MembershipUpdate(Membership membershipDetail, Guid id,Guid CustomerId);

        Task<string> CommissionsActiveInactive(RecordStatus recordStatus, Guid id);

        Task<string> SetAsDefault(Guid id);

        Task<List<Commissions>> CommissionsDetails(Guid id, string appName,Guid? customerId);
        Task<string> SaveVaults(AdminMembership saveVaults, string AppName,Guid? customerId);

        #endregion Admin
    }
}