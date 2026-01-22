using Core.API.Modules.CaseManagements.ViewModel;
using Core.API.Modules.Common.ViewModel;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using System.Text.Json;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ApplicationService
{
    public interface ICaseApplicationService
    {
        #region Used

        IQueryable<Template> GetCaseTemplates();

        Task<Template> SaveCaseTemplate(Template casesTemplateVM);

        Task<bool> DeleteTemplate(Guid id);

        IQueryable<CaseSummary> GetMyCaseK(Guid customerId);

        //IQueryable<CaseSummary> GetCaseK();
        Task<IQueryable<CaseSummary>> GetCaseK();
        IQueryable<CaseSummary> Customercase(Guid? customerId);

        Task<bool> SaveCases(Case cases);

        Task<bool> CaseStatusUpdate(CaseStatus caseAlertsStatus, Guid id);

        public List<Message> GetMessages(Guid docDetailId);

        Task<Case> GetCase(Guid id);

        Task<Case> CreateCase(Guid id, string ScreenName);

        Task<Case> UpdateCases(Case cases);

        Task<bool> DeleteCaseAssigners(Guid id);

        Task<bool> SaveMessages(UserMessage model, Guid customerId, Guid caseId);

        Task<IQueryable<CaseResponse>> GetCasesK(Guid customerId);

        Task<List<CaseAlert>> GetDashboardNotices(Guid customerId);
        Task<List<CasesKPI>> CaseKPI(Guid customerId, string? tabName = null);
        //Task<JsonDocument> CreateTicket(TicketRequest req);

        #endregion Used

        Task<string> CreateTicketAsync(TicketRequest req, string requesterEmail, List<string> uploadTokens,Guid? customerId);

        Task<IQueryable<TicketSummary>> GetAllTicketsAsync(string email,Guid? cutomerId);
        Task<string> GetTicketByIdAsync(int id,string email,Guid? cutomerId);
        Task<string> AddCommentAsync(int id, ReplyRequest message, string email, List<string> uploadTokens,Guid? cutomerId);
        Task<string> UploadFileAsync(string fileUrl, string fileName);
        Task<ZendeskAttachmentDto> DownloadAttachmentAsync(string contentUrl);
    }
}