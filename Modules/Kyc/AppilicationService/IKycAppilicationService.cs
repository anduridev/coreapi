using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Kyc.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Kyc.ViewModel;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.AppilicationService
{
    public interface IKycAppilicationService
    {
        #region Using Interfce

        Task<KycDetails> UpdateKYC(KycDetails kyc);

        Task<CustomerKyc> KycDetails(Guid customerId);

        Task<List<CustomerKycDocument>> SaveKYCDocuments(List<CustomerKycDocument> documents, Guid customerId);

        Task<List<KycDocument>> GetKycDocDetails(Guid customerId);

        Task<List<KycDocument>> UpdateKYCDocumentsAsync(List<KycDocument> documents, Guid customerId);

        Task<CompanyKyb> KybDetails(Guid customerId);

        Task<bool> UpdateKYCDetails(Guid customerId);

        IQueryable<Ubo> GetCompanyUboDetails(Guid customerId, string type);

        Task<string> SaveKYC(KycDetails kyc, Guid customerId);

        Task<KybDetails> SaveKYB(KybDetails kyb, Guid customerId);

        Task<string> UpdateKYB(KybDetails kyb, Guid customerId);

        Task<List<CompanyOfficial>> SaveUboDetails(List<CompanyOfficial> ubos, string type, Guid customerId);

        Task<List<CompanyOfficial>> UpdateUboDetails(List<CompanyOfficial> uboDetils, string type, Guid customerId);

        Task<string> UpdateKYCState(KycStateUpdate kYCState, Guid customerId);

        Task<bool> CustomerType(Guid customerId);

        Task<ViewModel.Kyc> CustomerKycInfomation(Guid customerId);

        Task<Kyb> CompanyKybDetails(Guid customerId);
        Task<string> createsender(Sender sender);


        #endregion Using Interfce

        #region SumSub
        Task MemberKycVerification(SumsubViewModel sumsub);
        Task<string> ActivitySumsub(ActivitiesDtos activitiesDto);
        #endregion

        #region Sumsun Transaction
        Task<IQueryable<KycSummary>> KycorKybDetails(Guid customerId);
        Task<List<BeneficiariesLu>> BeneficiariesLu(Guid customerId, string beneficiaryType);
        Task<UboInfo> GetUboDetails(Guid id);
        SumsubAddress SumsubAdderssChange(SumsubAddress address, string applicantId);
        Task<double?> sumsubWalletAddressScore(SumsubWalletAddressScore sumsubWalletAddress);
        Task<string> SumsubSubmitTransaction(SubmitSumsubScrore SumsubsubmitScrore);
        Task<string> SumsubTransactionStateChange(SubmitSumsubScrore Sumsubstatechange);
        Task<List<ReScoreSumsubTransaction>> ReScoreTransactions(ReScoreSumsubTransaction reScoreSumsub);
        Task<string> GetSumsubScore(string kytTxnId);
        Task<string?> SumSubScore(string type);
        Task<string> TravelRuleTransaction(SubmitSumsubScrore sumsubsubmitScrore);
        #endregion

    }
}