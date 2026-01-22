using Azure.Storage.Blobs;
using Core.API.Modules.CaseManagements.ViewModel;
using Kendo.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Context;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Infra;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using static Azure.Core.HttpHeader;
using ILogger = Serilog.ILogger;
using Lookup = NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel.Lookup;
using System.Text;
using Core.API.Modules.Common.ViewModel;
using Microsoft.AspNetCore.Http.HttpResults;
using static Yellowblock.Utils.EmailClient;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ApplicationService
{
    public class CaseApplicationService : ICaseApplicationService
    {
        private readonly CaseContext _context;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;

        public CaseApplicationService(CaseContext caseContext, ILogger logger, IConfiguration configuration)
        {
            _context = caseContext;
            _logger = logger;
            _configuration = configuration;

        }       

        private readonly AuditlogInfo _auditlogInfo = new();
        private readonly AuditLogInsertion _auditLogInsertion = new();

        #region Used

        public async Task<bool> SaveMessages(UserMessage model, Guid customerId, Guid caseId)
        {
            try
            {

                _logger.Verbose(LoggerMessages.SaveMessagesCalledInService, model, customerId, caseId);
                _logger.Debug(LoggerMessages.ValidatingSaveMessagesInService, model, customerId, caseId);
                if (!string.Equals(model.Status, "Approved", StringComparison.OrdinalIgnoreCase) &&
                   !string.Equals(model.Status, "Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(model.Reply))
                    {
                        throw new ValidationException(LoggerMessages.MessageIsRequired);
                    }
                }

                var existingMessage = await _context.CaseReplies.FirstOrDefaultAsync(x => x.Id == caseId);

                if (existingMessage != null)
                {
                    existingMessage.Path = model.Path;
                    existingMessage.Reply = model.Reply;

                    SavecaseDocuments(model, existingMessage);
                    _context.CaseReplies.Update(existingMessage);
                    await _context.SaveChangesAsync();
                    await UpdateDocuments(model, customerId);

                    await _auditLogInsertion.InsertAuditLog(customerId, CasesConstants.Case, CasesConstants.State, "", "", model.Metadata, JsonConvert.SerializeObject(model), "Case Messages", existingMessage.Id, _logger, _configuration);

                    EmailNotifications.NotificationServiceBus(existingMessage.Id, customerId, CasesConstants.Support, "Case Replies", "case", _configuration, _logger);
                }
                else
                {
                    var newMessage = new CaseRepliesEntity
                    {
                        Id = Guid.NewGuid(),
                        DocumentDetailId = model.DocunetDetailId,
                        Path = model.Path,
                        RepliedBy = model.RepliedBy,
                        Reply = model.Reply,
                        RepliedDate = model.RepliedDate,
                        IsCustomer = model.IsCustomer
                    };

                    SavecaseDocuments(model, newMessage);
                    await _context.CaseReplies.AddAsync(newMessage);
                    await _context.SaveChangesAsync();
                    await UpdateDocuments(model, customerId);

                    await _auditLogInsertion.InsertAuditLog(customerId, CasesConstants.Case, CasesConstants.State, "", "", model.Metadata, JsonConvert.SerializeObject(model), "Case Messages", newMessage.Id, _logger, _configuration);
                    var casesEntity = await _context.caseEntity.AsNoTracking().FirstOrDefaultAsync(x => x.Id == model.CaseId);
                    var customerEntity = await _context.customerEntities.FirstOrDefaultAsync(c => c.Id == casesEntity.CustomerId);
                    if (model.IsCustomer && !string.IsNullOrEmpty(model.Reply))
                    {
                        var assignedUsers = await _context.caseAssignaersEntities
                            .Where(k => k.TypeId == casesEntity.Id)
                            .ToListAsync();

                        var roles = await _context.RolesEntities.ToListAsync();

                        string adminNotificationMessage =
                            $"{customerEntity.UserName} has replied to case {casesEntity.CaseNumber}. Please verify.";

                        foreach (var assignee in assignedUsers)
                        {
                            if (string.IsNullOrWhiteSpace(assignee.UserId))
                                continue;

                            var userIds = assignee.UserId
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(u => u.Trim())
                                .Distinct();

                            foreach (var userIdStr in userIds)
                            {
                                if (!Guid.TryParse(userIdStr, out var userGuid))
                                    continue;

                                var admin = await _context.customerEntities
        .FirstOrDefaultAsync(c => c.Id == userGuid &&
                                  c.Role.ToLower() == "admin");

                                var role = roles.FirstOrDefault(r => r.Role == admin.Role);


                                EmailNotifications.NotificationServiceBus(
                                    newMessage.Id,
                                    admin.Id,
                                    CasesConstants.Support,
                                    "Case Replies",
                                    "case",
                                    _configuration,
                                    _logger
                                );
                            }
                        }
                    }


                    if (model.IsCustomer)
                    {
                        var caseDetails = await _context.caseDetailsEntity.FirstOrDefaultAsync(a => a.Id == model.DocunetDetailId);
                        if (caseDetails != null)
                        {
                            caseDetails.State = model.Status;
                            _context.caseDetailsEntity.Update(caseDetails);
                        }

                        if (!string.IsNullOrEmpty(model.Reply))
                        {
                            var casesEntites = await _context.caseEntity.FirstOrDefaultAsync(x => x.Id == caseDetails.CaseId);
                            var customerEntities = await _context.customerEntities.FirstOrDefaultAsync(c => c.Id == casesEntites.CustomerId);
                            var adminNotificationMessage = $"{customerEntities.UserName} has a reply for case {casesEntites.CaseNumber}. Please verify.";

                            var adminUsers = await _context.customerEntities.Where(c => c.Role == "Admin").ToListAsync();

                            var roles = await _context.RolesEntities.ToListAsync();

                            foreach (var admin in adminUsers)
                            {
                                var role = roles.FirstOrDefault(r => r.Role == admin.Role);

                                Nofitications.SendNofitications(admin.Id, "Cases", adminNotificationMessage, role?.AppName ?? string.Empty, "Admin");
                                EmailNotifications.NotificationServiceBus(newMessage.Id, customerId, CasesConstants.Cases, "Case Replies", "Cases", _configuration, _logger);
                            }
                        }
                    }
                    else
                    {
                        switch (model.Status)
                        {
                            case "Rejected":
                                await DocumentsRejected(model);
                                break;

                            case "Approved":
                                DocumentsApproved(model, customerId, caseId);
                                break;
                        }
                        string notificationMessage = string.Empty;

                        if (!string.IsNullOrEmpty(model.Reply))
                        {
                            notificationMessage = $"Your Case {casesEntity.CaseNumber} has received. Please verify.";
                        }
                        else if (string.Equals(model.Status, "Approved", StringComparison.OrdinalIgnoreCase))
                        {
                            notificationMessage = $"Your Case {casesEntity.CaseNumber} document has been approved successfully.";
                        }
                        else if (string.Equals(model.Status, "Rejected", StringComparison.OrdinalIgnoreCase))
                        {
                            notificationMessage = $"Your Case {casesEntity.CaseNumber} document request has been rejected.";
                        }

                        if (!string.IsNullOrEmpty(notificationMessage))
                        {
                            Nofitications.SendNofitications(customerId, "Cases", notificationMessage, casesEntity.AppName ?? string.Empty, "Customer");
                        }
                        EmailNotifications.NotificationServiceBus(newMessage.Id, customerId, CasesConstants.Support, "Case Replies", "case", _configuration, _logger);
                    }
                    //string notificationMessage = string.Empty;

                    //if (!string.IsNullOrEmpty(model.Reply) && !model.IsCustomer)
                    //{
                    //    var replyMessage = existingMessage?.Reply ?? model.Reply;
                    //    notificationMessage = $"Your Case {casesEntity.CaseNumber} has received.Please verify.";
                    //}
                    //if (string.Equals(model.Status, "Approved", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    notificationMessage = $"Your Case {casesEntity.CaseNumber} document has been Approved successfully.";
                    //}
                    //else if (string.Equals(model.Status, "Rejected", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    notificationMessage = $"Your Case {casesEntity.CaseNumber} document request has been rejected.";
                    //}

                    //if (!string.IsNullOrEmpty(notificationMessage))
                    //{
                    //    Nofitications.SendNofitications(customerId, "Cases", notificationMessage, casesEntity.AppName ??string.Empty,"Customer");
                    //}
                    //EmailNotifications.NotificationServiceBus(newMessage.Id, customerId, CasesConstants.Support, "Case Replies", _configuration, _logger);
                }


                await _context.SaveChangesAsync();

                _logger.Information(LoggerMessages.SaveMessagesMethodExecutedSuccessfully, model, customerId, caseId);
                return true;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void SavecaseDocuments(UserMessage model, CaseRepliesEntity caseDetails)
        {
            _logger.Information(LoggerMessages.SavecaseDocumentsExecutionStarted, model);
            List<DocRepository> docRepositories = new List<DocRepository>();
            if (model.repositories != null)
            {
                foreach (var item in model.repositories.Where(x => x.State?.ToLower() != "Deleted").OrderBy(x => x.FileName).ToList())
                {
                    DocRepository docRepositoryListVm = new DocRepository();
                    docRepositoryListVm.Id = item.Id;
                    docRepositoryListVm.FileName = item.FileName;
                    docRepositoryListVm.FileSize = item.FileSize;
                    docRepositories.Add(docRepositoryListVm);
                }
            }
            if (docRepositories.Count > 0)
            {
                caseDetails.Documents = JsonConvert.SerializeObject(docRepositories);
            }
        }

        public async Task<Case> CreateCase(Guid id, string screenName)
        {
            _logger.Verbose(LoggerMessages.CreateCaseCalledInService, id);
            _logger.Debug(LoggerMessages.CreateCaseRetrievingInService, id);

            var cases = new Case
            {
                Id = Guid.Empty
            };

            await FillDocuments1(cases);
            FillCaseAutoNumber(cases);
            AssignedEmptyModel(cases);
            CaseStateandSubStateLU(cases);
            FillCommonModel1(id, screenName, cases);

            _logger.Information(LoggerMessages.CreateCase_Method_Executed_Successfully, id);
            return cases;
        }

        public void FillCaseAssigners(Case cases)
        {
            _logger.Information(LoggerMessages.FillCaseAssignersExecutionStarted, cases);
            if (cases.AssignedTo != null)
            {
                foreach (var assinedto in cases.AssignedTo)
                {
                    if (assinedto.RecordStatus == "Added")
                    {
                        InsertAssigners(assinedto, cases.Id);
                    }
                    else if (assinedto.RecordStatus == "Deleted")
                    {
                        DeleteCaseAssigners(cases.Id, assinedto.Id);
                    }
                    else
                    {
                        updateAssigners(assinedto);
                    }
                }
            }
        }

        public void InsertAssigners(AssignedTo assignedTo, Guid caseId)
        {
            if (assignedTo == null || assignedTo.AssignedToIds == null)
            {
                _logger.Warning("InsertAssigners skipped due to null assignedTo or missing AssignedToIds for caseId: {CaseId}", caseId);
                return;
            }

            var caseAssigner = new CaseAssignaersEntity
            {
                Id = Guid.NewGuid(),
                TypeId = caseId,
                UserId = assignedTo.AssignedToIds,
                AssignedRemarks = assignedTo.AssignedRemarks,
                CaseSubState = assignedTo.CaseSubState,
                Type = "Cases",
                CreatedDate = DateTime.UtcNow
            };

            _context.caseAssignaersEntities.Add(caseAssigner);
        }

        public void updateAssigners(AssignedTo assignedTo)
        {

            var caseAssigner = _context.caseAssignaersEntities.FirstOrDefault(k => k.Id == assignedTo.Id);
            if (caseAssigner == null)
            {
                _logger.Warning("UpdateAssigners failed: No CaseAssignaersEntity found with Id: {AssignerId}", assignedTo.Id);
                return;
            }

            caseAssigner.UserId = assignedTo.AssignedToIds;
            caseAssigner.AssignedRemarks = assignedTo.AssignedRemarks;
            caseAssigner.CaseSubState = assignedTo.CaseSubState;

            _context.caseAssignaersEntities.Update(caseAssigner);
        }

        public async Task<bool> DeleteCaseAssigners(Guid id)
        {
            _logger.Information(LoggerMessages.DeleteCaseAssignersExecutionStartedInApplicationService);
            CaseAssignaersEntity? caseAssignaersEntity = await _context.caseAssignaersEntities.Where(c => c.Id == id).FirstOrDefaultAsync();
            if (caseAssignaersEntity != null)
            {
                _context.caseAssignaersEntities.Remove(caseAssignaersEntity);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new DomainException(LoggerMessages.This_record_already_deleted);
            }
            _logger.Information(LoggerMessages.DeleteCaseAssignersExecutionCompletedInApplicationService);
            return true;
        }

        public void DeleteCaseAssigners(Guid caseid, Guid? id)
        {
            var caseassigners = _context.caseAssignaersEntities.Where(k => k.TypeId == caseid && k.Id == id).FirstOrDefault();
            if (caseassigners != null)
            {
                _context.Entry(caseassigners).State = Microsoft.EntityFrameworkCore.EntityState.Deleted;
                _context.caseAssignaersEntities.Remove(caseassigners);
            }
        }

        #endregion Used

        #region Templates

        public IQueryable<Template> GetCaseTemplates()
        {
            _logger.Verbose(LoggerMessages.CaseTemplatesCalledInService);
            _logger.Debug(LoggerMessages.RetrievingCaseTemplatesInService);
            var result = _context.CasesTemplateEntities.Select(x => new Template()
            {
                Id = x.Id,
                TemplateName = x.TemplateName,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                Remarks = x.Remarks,
                ModifiedBy = x.ModifiedBy,
            }).OrderByDescending(a => a.CreatedDate).AsQueryable();
            _logger.Information(LoggerMessages.CasesTemplate_Method_Executed_Successfully);
            return result;
        }

        public async Task<Template> SaveCaseTemplate(Template casesTemplateVM)
        {
            _logger.Verbose(LoggerMessages.SaveCaseTemplateCalledInService, casesTemplateVM);
            _logger.Debug(LoggerMessages.ValidatingSaveCaseTemplateInService, casesTemplateVM);
            ValidationsCasesTemplate(casesTemplateVM);
            var casesTemplate = await _context.CasesTemplateEntities.Where(x => x.Id == casesTemplateVM.Id).FirstOrDefaultAsync();
            if (casesTemplate == null)
            {
                CasesTemplateEntities casesTemplateEntity = new CasesTemplateEntities();
                FillNewCaseTemplate(casesTemplateVM, casesTemplateEntity);
                _context.CasesTemplateEntities.Add(casesTemplateEntity);
                await _auditLogInsertion.InsertAuditLog(casesTemplateEntity.Id, CasesConstants.Case, CasesConstants.Template, "", "", casesTemplateVM.Metadata, JsonConvert.SerializeObject(casesTemplateVM), "Case Template", casesTemplateEntity.Id, _logger, _configuration);
            }
            else
            {
                UpdateCasesTemplate(casesTemplateVM, casesTemplate);
                _context.CasesTemplateEntities.Update(casesTemplate);
            }
            await _context.SaveChangesAsync();
            _logger.Information(LoggerMessages.SaveCaseTemplate_Method_Executed_Successfully, casesTemplateVM);
            return casesTemplateVM;
        }

        public async Task<bool> DeleteTemplate(Guid id)
        {
            _logger.Information(LoggerMessages.DeleteTemplateExecutionStartedInApplicationService);
            var casestemplate = await _context.CasesTemplateEntities.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (casestemplate != null)
            {
                _context.CasesTemplateEntities.Remove(casestemplate);
                _context.SaveChanges();
                return true;
            }
            _logger.Information(LoggerMessages.DeleteTemplateExecutionCompletedInApplicationService);
            return false;
        }

        #endregion Templates

        #region Cases



        public async Task<IQueryable<CaseSummary>> GetCaseK()
        {
            _logger.Verbose(LoggerMessages.GetCasesCalledInService);
            _logger.Debug(LoggerMessages.GetCasesRetrievingInService);
            var cases = await (from casess in _context.caseEntity
                               join member in _context.customerEntities
                               on casess.CustomerId equals member.Id
                               orderby casess.CreatedDate descending
                               select new CaseSummary
                               {
                                   Id = casess.Id,
                                   CustomerId = member.Id,
                                   Number = casess.CaseNumber,
                                   Title = casess.CaseTitle,
                                   State = casess.State,
                                   CreatedDate = casess.CreatedDate,
                                   CreatedBy = casess.CreatedBy,
                                   ModifiedDate = casess.ModifiedDate,
                                   ModifiedBy = casess.ModifiedBy,
                                   Status = casess.Status,
                                   Email = member.Email,
                                   Name = member.FullName
                               })
                       .ToListAsync();

            _logger.Information(LoggerMessages.GetMyCasesKMethodExecutionCompletedInApplicationService);
            return cases.AsQueryable();
        }



        private void DecryptFilters(IList<IFilterDescriptor> filters)
        {
            if (filters == null) return;

            foreach (var filter in filters)
            {
                if (filter is FilterDescriptor descriptor)
                {
                    string field = descriptor.Member?.ToLower();
                    if (field == "email" && descriptor.Value is string encrypted)
                    {
                        try
                        {
                            descriptor.Value = AesEncryptDecrypt.DecryptString(encrypted);
                        }
                        catch (Exception ex)
                        {
                            _logger.Warning($"Failed to decrypt email filter: {ex.Message}");
                        }
                    }
                }
                else if (filter is CompositeFilterDescriptor composite)
                {
                    DecryptFilters(composite.FilterDescriptors);
                }
            }
        }


        public IQueryable<CaseSummary> Customercase(Guid? customerId)
        {
            _logger.Verbose(LoggerMessages.GetCasesCalledInService);
            _logger.Debug(LoggerMessages.GetCasesRetrievingInService);
            IQueryable<CaseSummary> cases = (from casess in _context.caseEntity.AsQueryable()
                                             join member in _context.customerEntities.AsQueryable()
                                             on casess.CustomerId equals member.Id
                                             where member.Id == customerId
                                             select new CaseSummary()
                                             {
                                                 Id = casess.Id,
                                                 CustomerId = member.Id,
                                                 Number = casess.CaseNumber,
                                                 Title = casess.CaseTitle,
                                                 State = casess.State,
                                                 CreatedDate = casess.CreatedDate,
                                                 CreatedBy = casess.CreatedBy,
                                                 ModifiedDate = casess.ModifiedDate,
                                                 ModifiedBy = casess.ModifiedBy,
                                                 Status = casess.Status,
                                                 Email = string.IsNullOrEmpty(member.Email) ? member.Email : AesEncryptDecrypt.EncryptString(member.Email),
                                                 Name = member.FullName,
                                             }).OrderByDescending(x => x.CreatedDate).AsQueryable();
            _logger.Information(LoggerMessages.GetMyCasesKMethodExecutionCompletedInApplicationService);
            return cases;
        }
        public async Task<bool> CaseStatusUpdate(CaseStatus caseAlertsStatus, Guid id)
        {
            _logger.Verbose(LoggerMessages.CaseStatusUpdateCalledInService, caseAlertsStatus, id);
            _logger.Debug(LoggerMessages.ValidatingCaseStatusUpdateInService, caseAlertsStatus, id);

            CasesEntity? casesEntity = await _context.caseEntity.Where(x => x.Id == id).FirstOrDefaultAsync();
            bool isstatechanged = false;
            if (casesEntity != null && caseAlertsStatus.Status != null)
            {
                if (caseAlertsStatus.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
                {
                    var caseState = await _context.caseDetailsEntity.AnyAsync(x => x.CaseId == id && x.State.ToLower() != "approved" && x.IsChecked == true);
                    if (caseState)
                    {
                        throw new DomainException(LoggerMessages.Cannotapprovecaserequireddocumentsarenotapprovedyet);
                    }
                }
                if (caseAlertsStatus.Laststatus == null)
                    caseAlertsStatus.Laststatus = casesEntity.State;
                casesEntity.State = GetUpdatedState(caseAlertsStatus.Status);
                casesEntity.ModifiedDate = DateTime.UtcNow;
                casesEntity.ModifiedBy = caseAlertsStatus.Modifiedby;
                casesEntity.Reason = caseAlertsStatus.Reason;
                _context.Entry(casesEntity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.caseEntity.Update(casesEntity);
                CasesApprovedorReopened(casesEntity, caseAlertsStatus, id);
            }
            isstatechanged = (caseAlertsStatus.Status?.ToLower() ?? string.Empty) != (caseAlertsStatus.Laststatus?.ToLower() ?? string.Empty);

            //if (isstatechanged && casesEntity?.CustomerId.HasValue == true && casesEntity.State != null && casesEntity.AppName != null)
            //{
            //    Nofitications.SendNofitications(casesEntity.CustomerId.Value, "Cases", (!string.IsNullOrEmpty(casesEntity.CaseTitle)) ? casesEntity.CaseTitle + " case has been " + casesEntity.State.ToLower() : " Case has been " + casesEntity.State.ToLower(), casesEntity.AppName);
            //}
            if (casesEntity?.CustomerId.HasValue == true && casesEntity.State != null && casesEntity.AppName != null || casesEntity.AppName == null)
            {
                // Send notification if state changed OR state is approved
                if (isstatechanged || casesEntity.State.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
        casesEntity.State.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    if (casesEntity.IsReqforDoc == true)
                    {
                        Nofitications.SendNofitications(
                        casesEntity.CustomerId.Value,
                        "Cases",
                        !string.IsNullOrEmpty(casesEntity.CaseTitle)
        ? $"Your case {casesEntity.CaseTitle} has been {casesEntity.State?.ToLowerInvariant()}."
        : $"Case has been {casesEntity.State?.ToLowerInvariant()}.",
    casesEntity.AppName ?? string.Empty,
    "Customer");
                    }
                }
            }

            await _context.SaveChangesAsync();
            _auditLogInsertion.InsertAuditLog(casesEntity.CustomerId, CasesConstants.Case, "Statechange", "", "", caseAlertsStatus.Metadata, JsonConvert.SerializeObject(caseAlertsStatus), "Case State", casesEntity.Id, _logger, _configuration);
            if (casesEntity.IsReqforDoc == true)
            {
                var state = casesEntity.State?.ToLower();
                if (state == "reopened")
                {
                    EmailNotifications.NotificationServiceBus(casesEntity.Id, casesEntity.CustomerId.Value, CasesConstants.Cases, CasesConstants.Cases, "Reopened", _configuration, _logger);
                }
                else if (state == "approved")
                {
                    EmailNotifications.NotificationServiceBus(casesEntity.Id, casesEntity.CustomerId.Value, CasesConstants.Cases, CasesConstants.Cases, "Approved", _configuration, _logger);
                }
                else
                {
                    EmailNotifications.NotificationServiceBus(casesEntity.Id, casesEntity.CustomerId.Value, CasesConstants.Cases, CasesConstants.Cases, "Rejected", _configuration, _logger);
                }
            }
            _logger.Information(LoggerMessages.CaseStatusUpdate_Method_Execution_Completed, caseAlertsStatus, id);
            return true;
        }

        public List<Message> GetMessages(Guid docDetailId)
        {
            _logger.Verbose(LoggerMessages.GetMessagesCalledInservice, docDetailId);
            _logger.Debug(LoggerMessages.RetrievingGetMessagesInService, docDetailId);

            var result = (from caseReply in _context.CaseReplies.AsQueryable()
                          join caseDetail in _context.caseDetailsEntity.AsQueryable()
                              on caseReply.DocumentDetailId equals caseDetail.Id into caseDetailJoin
                          from caseDetail in caseDetailJoin.DefaultIfEmpty()
                          where caseReply.DocumentDetailId == docDetailId
                          select new Message
                          {
                              Id = caseReply.Id,
                              DocunetDetailId = caseReply.DocumentDetailId,
                              Path = caseReply.Path,
                              Reply = caseReply.Reply,
                              RepliedBy = caseReply.RepliedBy,
                              Status = caseDetail.State ?? "Submitted",
                              RepliedDate = caseReply.RepliedDate,
                              IsCustomer = caseReply.IsCustomer,
                              repositories = !string.IsNullOrWhiteSpace(caseReply.Documents)
                                  ? JsonConvert.DeserializeObject<List<DocRepository>>(caseReply.Documents) ?? new List<DocRepository>()
                                  : new List<DocRepository>()
                          })
                          .OrderBy(x => x.RepliedDate)
                          .ToList();

            _logger.Information(LoggerMessages.GetMessages_Method_Executed_Successfully, docDetailId);
            return result;
        }

        #region SaveCases

        public async Task<bool> SaveCases(Case cases)
        {
            _logger.Verbose(LoggerMessages.SaveCasesCalledInService, cases);
            _logger.Debug(LoggerMessages.ValidatingCasesInService, cases);
            var customer = await _context.customerEntities.Where(x => x.Id == cases.TypeId).Select(x => x.State).FirstOrDefaultAsync();
            if (customer != null)
            {
                if (customer == CasesConstants.Registered)
                {
                    throw new DomainException("Cases cannot be created for customers in 'Registered' state");
                }
            }
            CaseValidations(cases);
            CasesEntity casesEntity = FillCaseEntity(cases);
            List<string> lstNames = new();
            SaveCaseDetails(cases, casesEntity.Id, lstNames);
            CaseNotification(cases, casesEntity, lstNames);
            AutoNumberBinding(cases, casesEntity);
            NewCaseAutoNumber();
            InsertCaseNumber(cases);
            FillCaseAssigners(cases);
            await _context.SaveChangesAsync();
            await _auditLogInsertion.InsertAuditLog(casesEntity.CustomerId, CasesConstants.Case, "CreateCase", "", "", cases.Metadata, JsonConvert.SerializeObject(cases), "Transaction case", casesEntity.Id, _logger, _configuration);

            if (casesEntity.IsReqforDoc == true && casesEntity.State.ToLower() == "submitted")
            {
                EmailNotifications.NotificationServiceBus(casesEntity.Id, casesEntity.CustomerId.Value, CasesConstants.Cases, CasesConstants.Cases, "Submitted", _configuration, _logger);
            }
            _logger.Information(LoggerMessages.SaveCasesMethodExecutionCompletedInService, cases);
            return true;
        }

        #endregion SaveCases

        #region UpdateCases

        public async Task<Case> UpdateCases(Case cases)
        {
            _logger.Verbose(LoggerMessages.UpdateCasesCalledInService, cases);
            _logger.Debug(LoggerMessages.UpdateCasesValidatingInService, cases);

            cases.State = (cases.State ?? string.Empty).ToLower() switch
            {
                "approve" => "Approved",
                "reject" => "Rejected",
                "reopen" => "Reopened",
                _ => cases.State
            };

            var casesEntity = await _context.caseEntity.FirstOrDefaultAsync(x => x.Id == cases.Id);
            if (casesEntity == null)
            {
                _logger.Warning("Update failed. Case with ID {CaseId} not found.", cases.Id);
                return cases;
            }

            string lastStatus = casesEntity.State ?? string.Empty;

            List<string> documentNames = new();
            List<ExistDocuments> documentDetails = new();
            if (cases.IsReqforDoc == true && cases.Details != null && cases.Details.All(x => x.IsChecked != true))
            {
                throw new DomainException(LoggerMessages.CaseDocumentsarerequired);
            }
            FillEditCase(cases, casesEntity);
            SaveCaseDetails(cases, casesEntity.Id, documentNames);
            FillCaseAssigners(cases);
            UpdateDashBoardTitle(cases);
            if (cases.Details != null)
            {
                foreach (var detail in cases.Details)
                {
                    if (detail.IsChecked)
                        documentNames.Add(detail.DocumentName);
                }
            }
            documentNames = documentNames.Distinct().ToList();
            await _context.SaveChangesAsync();
            SendCaseNotifications(cases, documentNames, documentDetails);

            if (cases.State == "Approved" || cases.State == "Rejected" || cases.State == "Reopened")
            {
                var caseStatus = new CaseStatus
                {
                    Status = cases.State,
                    Reason = cases.Reason,
                    Laststatus = lastStatus,
                    Modifiedby = cases.ModifiedBy
                };
                await CaseStatusUpdate(caseStatus, cases.Id);
            }
            _auditLogInsertion.InsertAuditLog(casesEntity.CustomerId, CasesConstants.Case, "Update Cases", "", "", cases.Metadata, JsonConvert.SerializeObject(cases), "Case Update", casesEntity.Id, _logger, _configuration);
            string? appName = cases.AppName == "Crypto Wallet" ? "Wallets" : cases.AppName;
            var lstdocumntNames = string.Join(", ", documentNames);
            if (casesEntity.IsReqforDoc == true &&
     !(cases.State == "Approved" || cases.State == "Rejected" || cases.State == "Reopened"))
            {
                var documentList = string.Join(", ", documentNames);
                Nofitications.SendNofitications(
                    casesEntity.CustomerId.Value,
                    "Cases",
                    $"Your Case {documentList} has requested.",
                    appName ?? string.Empty,
                    "Customer");
            }
            if (casesEntity.IsReqforDoc == true)
            {
                var state = casesEntity.State?.ToLower();
                if (state == "submitted")
                {
                    EmailNotifications.NotificationServiceBus(casesEntity.Id, casesEntity.CustomerId.Value, CasesConstants.Cases, CasesConstants.Cases, "Submitted", _configuration, _logger);
                }
            }
            _logger.Information(LoggerMessages.UpdateCasesMethodExecutionCompletedInApplicationService, cases);
            return cases;
        }

        public bool DocumentsEventGrid(Case cases)
        {
            var dashboardNotifications = _context.caseNotificationsEntities.Where(i => i.CustomerId == cases.CustomerId && i.DocumentId == cases.TypeId).FirstOrDefault();
            var documentDetailss = _context.caseDetailsEntity.Where(k => k.CaseId == cases.Id && k.IsChecked == true).ToList();
            if (dashboardNotifications == null)
            {
                SaveDashboardNotification(cases.Id, cases.TypeId);
            }
            if (dashboardNotifications != null && documentDetailss.AsEnumerable().Any() && documentDetailss.Any(k => k.State != null && k.State.ToLower() != "Approved".ToLower()))
            {
                dashboardNotifications.Status = "Active";
                _context.caseNotificationsEntities.Update(dashboardNotifications);
            }
            else if (dashboardNotifications != null)
            {
                dashboardNotifications.Status = "Inactive";
                _context.caseNotificationsEntities.Update(dashboardNotifications);
            }
            _context.SaveChanges();

            return true;
        }

        public void UpdateDashBoardTitle(Case cases)
        {
            _logger.Information(LoggerMessages.UpdateDashBoardTitleExecutionStarted, cases);

            var dashboardNotification = _context.caseNotificationsEntities.FirstOrDefault(i => i.CustomerId == cases.CustomerId);

            if (dashboardNotification != null)
            {
                _context.Entry(dashboardNotification).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.caseNotificationsEntities.Update(dashboardNotification);
            }
        }

        //public void UpdateDashBoardTitle(Case cases)
        //{
        //    _logger.Information(LoggerMessages.UpdateDashBoardTitleExecutionStarted, cases);

        //    var customerId = cases.CustomerId.GetValueOrDefault();
        //    var dashboardNotification = _context.caseNotificationsEntities.FirstOrDefault(i => i.CustomerId == customerId && i.DocumentId == cases.Id);
        //    if (dashboardNotification == null)
        //    {
        //        dashboardNotification = new CaseNotificationsEntity
        //        {
        //            Id = Guid.NewGuid(),
        //            CustomerId = cases.CustomerId.Value,
        //            DocumentId = cases.Id,
        //            Status = "Active",
        //            Date = DateTime.UtcNow
        //        };
        //        _context.caseNotificationsEntities.Add(dashboardNotification);
        //    }
        //    else
        //    {
        //        _context.Entry(dashboardNotification).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        //        _context.caseNotificationsEntities.Update(dashboardNotification);
        //    }
        //}

        private void FillEditCase(Case cases, CasesEntity casesEntity)
        {
            _logger.Information(LoggerMessages.FillEditCaseExecutionStarted, cases);
            if (casesEntity != null)
            {
                FillCaseNew(casesEntity, cases);
                casesEntity.ModifiedDate = DateTime.UtcNow;
                _context.Entry(casesEntity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.caseEntity.Update(casesEntity);
            }
        }

        public void FillCaseNew(CasesEntity casesEntity, Case cases)
        {
            casesEntity.CaseTitle = cases.Title;
            casesEntity.CaseNumber = cases.Number;
            casesEntity.CustomerCaseTitle = cases.CustomerCaseTitle;
            casesEntity.CustomerId = cases.CustomerId;
            casesEntity.Remarks = cases.Remarks;
            casesEntity.Status = true;
            //casesEntity.State = cases.State;
            casesEntity.CreatedBy = cases.CreatedBy;
            casesEntity.Type = cases.Type;
            casesEntity.TypeId = cases.TypeId;
            casesEntity.IsReqforDoc = cases.IsReqforDoc;
            casesEntity.IsCrypto = cases.IsCrypto;
            casesEntity.ModifiedBy = cases.ModifiedBy;
            casesEntity.AppName = cases.AppName;
        }

        #endregion UpdateCases

        #region GetCase

        public async Task<Case> GetCase(Guid id)
        {
            _logger.Verbose(LoggerMessages.GetAdminCasesCalledInService, id);
            _logger.Debug(LoggerMessages.GetAdminCasesRetrievingInService, id);

            var casesEntity = await _context.caseEntity.FirstOrDefaultAsync(x => x.Id == id);
            if (casesEntity == null)
            {
                _logger.Warning("No case found for Id: {CaseId}", id);
                return new Case();
            }

            var caseModel = await FillCaseModel(casesEntity);
            await FillDocuments(caseModel, casesEntity);

            _logger.Information(LoggerMessages.GetAdminCase_Method_Executed_Successfully, id);
            return caseModel;
        }

        public async Task<Case> FillCaseModel(CasesEntity casesEntity)
        {
            _logger.Information("Filling Case Model for CaseId: {CaseId}", casesEntity.Id);

            var caseModel = FillCaseNew(casesEntity);
            await FillCaseDetails(casesEntity, caseModel);
            FillCaseAssignedTO(casesEntity, caseModel);
            FillCommonModel(casesEntity, caseModel);
            CaseStateandSubStateLU(caseModel);

            _logger.Information("Case Model filled successfully for CaseId: {CaseId}", casesEntity.Id);
            return caseModel;
        }

        public void FillCustomerCommonModel(Case cases, CustomerEntity customer)
        {

            cases.TypeId = customer.Id;
            cases.Type = "Customer";
            cases.CustomerId = customer.Id;

            var commonModel = new Dictionary<string, string>
            {
                ["Type"] = "Customers",
                ["Customer/Contract ID"] = customer.Reference ?? string.Empty,
                ["Name"] = customer.FullName ?? string.Empty,
                ["Email"] = !string.IsNullOrEmpty(customer.Email) ? AesEncryptDecrypt.EncryptString(customer.Email) : string.Empty,
                ["Account Type"] = customer.AccountType == CasesConstants.Business ? CasesConstants.Business : CasesConstants.Personal,
                ["Reg Date"] = customer.CreatedDate?.ToString("dd/MM/yyyy") ?? string.Empty
            };
            if (customer.AccountType == CasesConstants.Business)
            {
                commonModel["Country of Business"] = customer.Country ?? string.Empty;
            }
            else if (customer.AccountType == CasesConstants.Personal)
            {
                commonModel["Country of Residence"] = customer.Country ?? string.Empty;
            }

            cases.CommonModel = commonModel;
        }


        public void FillPayeeCommonModel(Case cases, PayeeAccountsEntity payee, CustomerEntity? customer)
        {
            cases.TypeId = payee.Id;
            cases.Type = "Payee";
            cases.CustomerId = payee.CustomerId;
            Dictionary<string, string> commonModel = new Dictionary<string, string>();
            bool isFiat = payee.CurrencyType != null && payee.CurrencyType.ToLower() == "fiat";
            commonModel.Add("Type", isFiat ? "Payee Fiat" : "Payee Crypto");
            commonModel.Add("Favorite Name", payee.FavouriteName ?? string.Empty);
            commonModel.Add("Name", customer?.FullName ?? string.Empty);
            commonModel.Add("Email", customer?.Email != null ? AesEncryptDecrypt.EncryptString(customer.Email) : string.Empty);
            if (payee.CreatedDate.HasValue)
            {
                commonModel.Add("Date", payee.CreatedDate.Value.ToString("dd/MM/yyyy"));
            }
            if (!isFiat)
            {
                commonModel.Add("Wallet Address", payee.AccNoorWalletAddress ?? string.Empty);
                commonModel.Add("Asset", payee.WalletCode ?? string.Empty);
                commonModel.Add("Network", payee.Network ?? string.Empty);
            }
            if (isFiat)
            {
                commonModel.Add("Account Number/IBAN", !string.IsNullOrEmpty(payee.AccNoorWalletAddress) ? AesEncryptDecrypt.EncryptString(payee.AccNoorWalletAddress) : (!string.IsNullOrEmpty(payee.BankName)
                            ? payee.BankName
                            : (!string.IsNullOrEmpty(payee.IBAN)
                                ? AesEncryptDecrypt.EncryptString(payee.IBAN)
                                : string.Empty)));
                var accountInfo = payee.BankName ?? payee.IBAN;
                //commonModel.Add("Encrypted Account Number/IBAN",
                //    !string.IsNullOrEmpty(accountInfo) ? AesEncryptDecrypt.EncryptString(accountInfo) : string.Empty);
                commonModel.Add("Currency", payee.WalletCode ?? string.Empty);
            }
            commonModel.Add("State", payee.WhiteListState ?? string.Empty);
            cases.CommonModel = commonModel;
        }

        public void FillTransactionCommonModel(Case cases, TransactionEntity transaction, CustomerEntity? customer)
        {
            cases.TypeId = transaction.Id;
            cases.Type = "Transaction";
            cases.CustomerId = transaction.CustomerId;
            var txType = transaction.TxType?.ToLower() ?? string.Empty;
            var commonModel = new Dictionary<string, string>
            {
                ["Type"] = transaction.TxType ?? string.Empty,
                ["Amount"] = $"{SetCrypto(transaction.Volume ?? 0.0M)}/{SetCrypto(transaction.Amount ?? 0.0M)}",
                ["Date"] = transaction.TxDate?.ToString("dd/MM/yyyy") ?? string.Empty,
                ["State"] = transaction.State ?? string.Empty
            };
            if (txType != "payment")
            {
                commonModel["Name"] = customer?.FullName ?? string.Empty;
                commonModel["Email"] = !string.IsNullOrEmpty(customer?.Email)
                    ? AesEncryptDecrypt.EncryptString(customer.Email)
                    : string.Empty;
            }
            if (txType == "buy" || txType == "sell" || txType == "swap")
            {
                commonModel["Wallet"] = $"{transaction.TxWallet}/{transaction.TxWith}";
            }
            else if (txType == "withdraw" || txType == "deposit")
            {
                commonModel["Wallet"] = transaction.TxWallet ?? string.Empty;
            }
            cases.CommonModel = commonModel;
        }

        public async Task<IDictionary<string, List<JsonViewModel>>> GetJsonsList(string ccNames)
        {
            var result = new Dictionary<string, List<JsonViewModel>>();

            if (string.IsNullOrWhiteSpace(ccNames))
                return result;

            var screenNames = ccNames.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                      .Select(name => name.Trim())
                                      .ToList();

            if (screenNames.Count == 0)
                return result;

            var data = await _context.jsonListEntities
                .Where(c => screenNames.Contains(c.Name ?? string.Empty))
                .OrderBy(c => c.Name)
                .ToListAsync();

            foreach (var item in data)
            {
                if (!string.IsNullOrWhiteSpace(item.JsonData))
                {
                    try
                    {
                        var lookupData = JsonConvert.DeserializeObject<Dictionary<string, List<JsonViewModel>>>(item.JsonData);
                        if (lookupData != null)
                        {
                            MergeLookupData(result, lookupData);
                        }
                    }
                    catch (System.Text.Json.JsonException ex)
                    {
                        _logger.Warning("Failed to deserialize JsonData for item: {ItemName}. Error: {Error}", item.Name, ex.Message);
                        continue;
                    }
                }
            }

            return result;
        }

        private static void MergeLookupData(Dictionary<string, List<JsonViewModel>> keyValuePairs, Dictionary<string, List<JsonViewModel>> lookUpData)
        {
            foreach (var kvp in lookUpData)
            {
                if (keyValuePairs.TryGetValue(kvp.Key, out var existingList))
                {
                    existingList.AddRange(kvp.Value);
                }
                else
                {
                    keyValuePairs[kvp.Key] = new List<JsonViewModel>(kvp.Value);
                }
            }
        }

        public async Task FillCaseDetails(CasesEntity casesEntity, Case cases)
        {

            var type = cases.IsCrypto == true ? "Crypto Documents" : "Documents";
            var details = await GetJsonsList(type);
            var existingDetails = await _context.caseDetailsEntity.Where(k => k.CaseId == casesEntity.Id && k.IsChecked == true)
                .OrderBy(x => x.DocumentName)
                .Select(x => new CaseDetailsModel
                {
                    Id = x.Id,
                    CaseId = x.CaseId,
                    IsChecked = x.IsChecked,
                    DocumentName = x.DocumentName,
                    State = x.State ?? "Submitted"
                }).ToListAsync();

            var existingNames = existingDetails
                .Select(x => x.DocumentName?.ToLower())
                .Where(name => !string.IsNullOrEmpty(name))
                .ToList();

            var allNewNames = details.SelectMany(x => x.Value).Select(x => x.Code).Where(name => !string.IsNullOrEmpty(name)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            var missingNames = allNewNames.Where(name => !existingNames.Any(existing => string.Equals(existing, name, StringComparison.OrdinalIgnoreCase))).ToList();

            var newDetails = missingNames
                .Select(name => new CaseDetailsModel
                {
                    Id = Guid.NewGuid(),
                    CaseId = Guid.Empty,
                    IsChecked = false,
                    DocumentName = name,
                    State = null
                });

            existingDetails.AddRange(newDetails);

            cases.Details = existingDetails.OrderByDescending(x => x.DocumentName).ToList();
        }


        #endregion GetCase

        #endregion Cases

        #region MyCase

        public IQueryable<CaseSummary> GetMyCaseK(Guid customerId)
        {
            _logger.Verbose(LoggerMessages.GetMyCasesCalledInService, customerId);
            _logger.Debug(LoggerMessages.GetMyCasesRetrievingInService, customerId);

            var calsesList = (from member in _context.customerEntities.AsQueryable()
                              join cass in _context.caseEntity.AsQueryable()
                              on (member.UserName ?? string.Empty).ToLower() equals (cass.CreatedBy ?? string.Empty).ToLower()
                              where member.Role == "Admin" && member.Id == customerId
                              select cass.Id).Distinct().ToList();

            var caseAssigners = (from assigners in _context.caseAssignaersEntities.AsEnumerable()
                                 where assigners.UserId != null && assigners.UserId != "" && assigners.UserId.Split(',').ToList().Contains(customerId.ToString())
                                 select assigners?.TypeId ?? Guid.Empty).Distinct().ToList();

            var caseids = calsesList.Union(caseAssigners).Distinct().ToList();

            IQueryable<CaseSummary> cases = (from casess in _context.caseEntity.AsQueryable()
                                             join member in _context.customerEntities.AsQueryable()
                                             on casess.CustomerId equals member.Id
                                             where caseids.Contains(casess.Id)
                                             select new CaseSummary()
                                             {
                                                 Id = casess.Id,
                                                 Number = casess.CaseNumber,
                                                 Title = casess.CaseTitle,
                                                 CreatedDate = casess.CreatedDate,
                                                 CreatedBy = casess.CreatedBy,
                                                 ModifiedDate = casess.ModifiedDate,
                                                 ModifiedBy = casess.ModifiedBy,
                                                 Status = casess.Status,
                                                 Email = member.Email,
                                                 Name = member.FullName,
                                             }).Distinct().OrderByDescending(x => x.CreatedDate).AsQueryable();
            _logger.Information(LoggerMessages.GetMyCaseKMethodExecutionCompletedInApplicationSerivce);

            return cases;
        }

        #endregion MyCase

        #region PrivateMethods

        private static void FillNewCaseTemplate(Template casesTemplateVM, CasesTemplateEntities casesTemplateEntity)
        {
            casesTemplateEntity.Id = casesTemplateVM.Id = Guid.NewGuid();
            casesTemplateEntity.TemplateName = (casesTemplateVM.TemplateName ?? string.Empty).Trim();
            casesTemplateEntity.CreatedBy = casesTemplateVM.CreatedBy;
            casesTemplateEntity.CreatedDate = DateTime.UtcNow;
            casesTemplateEntity.Remarks = casesTemplateVM.Remarks;
        }

        private static void UpdateCasesTemplate(Template casesTemplateVM, CasesTemplateEntities casesTemplate)
        {
            casesTemplate.TemplateName = (casesTemplateVM.TemplateName ?? string.Empty).Trim();
            casesTemplate.ModifiedBy = casesTemplateVM.ModifiedBy;
            casesTemplate.ModifiedDate = DateTime.UtcNow;
            casesTemplate.Remarks = casesTemplateVM.Remarks;
        }

        private async Task FillDocuments(Case cases, CasesEntity casesEntity)
        {
            _logger.Information(LoggerMessages.FillDocuments_Method_Request_Came_In_Service, cases, casesEntity);
            var type = cases.IsCrypto == true ? "Crypto Documents" : "Documents";
            await GetJsonsList(type);
            DocRepositoryVM docRepository = new DocRepositoryVM();
            DocRepositoryEntity? doc = await _context.DocRepositoryEntities.Where(a => a.DocTypeId == casesEntity.Id).FirstOrDefaultAsync();

            if (doc != null)
            {
                docRepository.Id = doc.Id;
                docRepository.ScreenName = doc.ScreenName;
                docRepository.BlobFileName = doc.BlobFileName;
                docRepository.TableName = doc.TableName;
                docRepository.State = doc.State;
                docRepository.Status = doc.Status;
                docRepository.Remarks = doc.Remarks;
                docRepository.Url = doc.Url;
                docRepository.Remarks = doc.Remarks;
                docRepository.DocType = doc.DocType;
                docRepository.DocTypeId = doc.DocTypeId;
                docRepository.FileName = doc.FileName;
                docRepository.CreatedDate = doc.CreatedDate;
            }
            _logger.Information(LoggerMessages.FillDocuments_Method_Executed_Successfully);
        }
        private void CaseStateandSubStateLU(Case cases)
        {
            _logger.Information(LoggerMessages.CaseStateandSubStateLU);

            var state = (cases.State ?? string.Empty).Trim().ToLower();

            if (state == "submitted" || state == "reopened")
            {
                cases.StateLu = new List<string> { "Approved", "Cancelled" };
            }
            else
            {
                cases.StateLu = new List<string> { "Reopened" };
            }

            cases.SubStateLu = new List<string> { "Assigned", "Re-assigned" };
        }

        private void FillCommonModel(CasesEntity casesEntity, Case cases)
        {
            var type = casesEntity.Type?.Trim().ToLowerInvariant();

            switch (type)
            {
                case "customer":
                    FillCustomer(casesEntity, cases);
                    break;

                case "payee":
                    FillPayee(casesEntity, cases);
                    break;

                case "transaction":
                    FillTransaction(casesEntity, cases);
                    break;

                default:
                    _logger.Warning("FillCommonModel: Unrecognized case type '{Type}' for CaseId {CaseId}", type, casesEntity.Id);
                    break;
            }
        }

        private void FillTransaction(CasesEntity casesEntity, Case cases)
        {
            var transaction = _context.transactionEntities.Where(k => k.Id == casesEntity.TypeId).FirstOrDefault();
            if (transaction != null)
            {
                var customer = _context.customerEntities.Where(k => k.Id == transaction.CustomerId).FirstOrDefault();
                FillTransactionCommonModel(cases, transaction, customer);
            }
        }

        private void FillPayee(CasesEntity casesEntity, Case cases)
        {
            var payee = _context.payeeAccountsEntities.Where(k => k.Id == casesEntity.TypeId).FirstOrDefault();
            if (payee != null)
            {
                var customer = _context.customerEntities.Where(K => K.Id == payee.CustomerId).FirstOrDefault();
                FillPayeeCommonModel(cases, payee, customer);
            }
        }

        private void FillCustomer(CasesEntity casesEntity, Case cases)
        {
            var customer = _context.customerEntities.Where(k => k.Id == casesEntity.TypeId).FirstOrDefault();
            if (customer != null)
            {
                FillCustomerCommonModel(cases, customer);
            }
        }

        private void FillCaseAssignedTO(CasesEntity casesEntity, Case cases)
        {
            var assigners = _context.caseAssignaersEntities.Where(k => k.TypeId == casesEntity.Id).ToList();
            var assignedToList = assigners.Select(k => new AssignedTo
            {
                Id = k.Id,
                AssignedToIds = k.UserId,
                AssignedRemarks = k.AssignedRemarks,
                CaseSubState = k.CaseSubState,
                CreatedDate = k.CreatedDate
            }).OrderBy(k => k.CreatedDate).GroupBy(k => k.Id).Select(g => g.First()).ToList();

            cases.AssignedTo = assignedToList;
        }

        private static Case FillCaseNew(CasesEntity casesEntity)
        {
            return new Case
            {
                Id = casesEntity.Id,
                Number = casesEntity.CaseNumber,
                Title = casesEntity.CaseTitle,
                CustomerCaseTitle = casesEntity.CustomerCaseTitle,
                CustomerId = casesEntity.CustomerId,
                Remarks = casesEntity.Remarks,
                State = casesEntity.State,
                CreatedDate = casesEntity.CreatedDate,
                CreatedBy = casesEntity.CreatedBy,
                ModifiedDate = casesEntity.ModifiedDate,
                ModifiedBy = casesEntity.ModifiedBy,
                Type = casesEntity.Type,
                TypeId = casesEntity.TypeId,
                IsCustomerDocument = casesEntity.IsReqforDoc,
                IsCrypto = casesEntity.IsCrypto,
                IsReqforDoc = casesEntity.IsReqforDoc,
                AppName = casesEntity.AppName,
                Reason = casesEntity.Reason
            };
        }
        private void DocumentsApproved(UserMessage model, Guid customerId, Guid caseId)
        {
            List<CaseDetailsEntity> lstdocDetailsstates = _context.caseDetailsEntity.Where(a => a.CaseId == caseId).ToList();
            List<CaseDetailsEntity> lstdocDetailsstatess = lstdocDetailsstates.Where(a => a.CaseId == caseId && a.IsChecked == true).ToList();

            CaseDetailsEntity? caseDetails = lstdocDetailsstates.Where(a => a.Id == model.DocunetDetailId).Select(a => a).FirstOrDefault();
            List<CaseDetailsEntity> approvedStates = lstdocDetailsstates.Where(a => a.State == "Approved").ToList();
            if (caseDetails != null)
            {
                caseDetails.State = model.Status;
                _context.Entry(caseDetails).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.caseDetailsEntity.Update(caseDetails);
            }

            int idcount = lstdocDetailsstatess.Count > approvedStates.Count ? lstdocDetailsstatess.Count - approvedStates.Count : 0;
            if (idcount == 1)
            {
                UpdateDocumentDetails(caseDetails, customerId, caseId);
            }
        }

        private void UpdateDocumentDetails(CaseDetailsEntity? caseDetails, Guid? customerId, Guid caseId)
        {
            if (caseDetails != null)
            {
                caseDetails.State = "Approved";
                _context.Entry(caseDetails).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.caseDetailsEntity.Update(caseDetails);
                var memberDocCount = _context.caseDetailsEntity.Where(i => i.CaseId == caseId && i.State == "Requested").Count();

                if (memberDocCount == 1 || memberDocCount == 0)
                {
                    Nofitications.DocApproved(customerId.ToString() ?? string.Empty, "Approved", "Documents");
                }
            }
        }

        private async Task DocumentsRejected(UserMessage model)
        {
            var caseDetails = await _context.caseDetailsEntity.FirstOrDefaultAsync(a => a.Id == model.DocunetDetailId);

            var documentDetails = await _context.DocRepositoryEntities.FirstOrDefaultAsync(a => a.DocTypeId == model.DocunetDetailId);

            if (string.Equals(model.Status, "Rejected", StringComparison.OrdinalIgnoreCase))
            {
                if (documentDetails != null)
                {
                    documentDetails.State = model.Status;
                    _context.DocRepositoryEntities.Update(documentDetails);
                }
                if (caseDetails != null)
                {
                    caseDetails.State = model.Status;
                    _context.caseDetailsEntity.Update(caseDetails);
                }
            }
        }

        private async Task UpdateDocuments(UserMessage model, Guid customerId)
        {
            _logger.Information(LoggerMessages.UpdateDocumentsExecutionStarted, model, customerId);

            if (model.repositories == null || !model.repositories.Any())
                return;

            foreach (var item in model.repositories)
            {
                if (item?.Id == null)
                    continue;

                var documentDetails = await _context.DocRepositoryEntities.FirstOrDefaultAsync(a => a.Id == item.Id);

                if (documentDetails == null)
                    continue;

                if (string.Equals(item.State, "submitted", StringComparison.OrdinalIgnoreCase))
                {
                    documentDetails.State = model.Status;
                    documentDetails.Status = true;
                    documentDetails.CustomerId = customerId;
                    documentDetails.DocTypeId = model.DocunetDetailId;

                    _context.DocRepositoryEntities.Update(documentDetails);
                }
                else if (string.Equals(item.State, "deleted", StringComparison.OrdinalIgnoreCase))
                {
                    _context.DocRepositoryEntities.Remove(documentDetails);
                }
            }
        }
        private void SendCaseNotifications(Case cases, List<string> lstNmaes, List<ExistDocuments> documentDetails)
        {
            _logger.Information(LoggerMessages.SendCaseNotificationsExecutionStarted, cases);
            cases.DocumentNames = string.Join(", ", lstNmaes);
            cases.documentDetails = documentDetails;
            var isDocumentsEventGrid = CommonConnection.DBConnection;
            if (isDocumentsEventGrid != "true")
            {
                DocumentsEventGrid(cases);
            }
        }

        private void AssignedEmptyModel(Case cases)
        {
            _logger.Information(LoggerMessages.CaseAssignedBinding);

            cases.AssignedTo = new List<AssignedTo>
                                    {
                                        new AssignedTo
                                        {
                                            Id = Guid.Empty,
                                            AssignedToIds = null,
                                            CaseSubState = "Submitted",
                                            AssignedRemarks = null,
                                            RecordStatus = null
                                        }
                                    };
        }

        private void InsertCaseNumber(Case cases)
        {
            _logger.Information(LoggerMessages.InsertCaseNumberExecutionStarted, cases);
            switch ((cases.Type ?? string.Empty).ToLower())
            {
                case "customers":
                    UpdateCustomerCaseNumber(cases);
                    break;
            }
        }

        private void UpdateCustomerCaseNumber(Case cases)
        {
            CustomerEntity? customer = _context.customerEntities.FirstOrDefault(x => x.Id == cases.TypeId);

            if (customer == null)
            {
                _logger.Error($"Customer with TypeId {cases.TypeId} not found.");
                return;
            }

            var caseIds = new CaseIds
            {
                CaseId = cases.Id.ToString(),
                CaseNumber = cases.Number
            };

            List<CaseIds> caseIdsList;
            caseIdsList = new List<CaseIds> { caseIds };
            _context.customerEntities.Update(customer);
        }

        private void AutoNumberBinding(Case cases, CasesEntity casesEntity)
        {
            _logger.Information(LoggerMessages.AutoNumberBindingExecutionStarted, cases);
            var data = _context.caseEntity.Where(k => k.CaseNumber == cases.Number).ToList();
            if (data.Count > 0)
            {
                FillCaseAutoNumber(cases);
            }
            else
            {
                casesEntity.CaseNumber = cases.Number;
            }
            _context.caseEntity.Add(casesEntity);
        }

        private void NewCaseAutoNumber()
        {
            _logger.Information(LoggerMessages.NewCaseAutoNumberExecutionStarted);
            var autonumber = _context.autoNumberEntities.Where(k => k.ScreenName == "Cases").FirstOrDefault();
            if (autonumber != null)
            {
                var date = DateTime.UtcNow;
                var year = date.ToString("yy");
                var month = date.ToString("MM");
                var day = date.ToString("dd");
                autonumber.GenerateNumber = (Convert.ToInt32(autonumber.GenerateNumber) + 1).ToString("000");
                autonumber.Year = Convert.ToInt32(year);
                autonumber.Month = Convert.ToInt32(month);
                autonumber.Day = Convert.ToInt32(day);
                _context.Entry(autonumber).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.autoNumberEntities.Update(autonumber);
            }
        }

        private void FillCaseAutoNumber(Case cases)
        {
            _logger.Information(LoggerMessages.FillCaseAutoNumberExecutionStarted, cases);

            var autoNumberEntity = _context.autoNumberEntities
                .FirstOrDefault(k => k.ScreenName == "Cases");

            if (autoNumberEntity == null)
            {
                _logger.Warning("AutoNumber configuration not found for screen 'Cases'. Case number will not be set.");
                cases.Number = null;
                return;
            }

            var datePart = DateTime.UtcNow.ToString("yyMMdd");
            cases.Number = autoNumberEntity != null ? autoNumberEntity.Format + datePart + "-" + autoNumberEntity.GenerateNumber : null;
        }

        private void CaseNotification(Case cases, CasesEntity casesEntity, List<string> names)
        {
            _logger.Information(LoggerMessages.CaseNotificationExecutionStarted, cases);
            if (cases.Details != null && cases.Details.Any(k => k.IsChecked == true) && cases.IsCustomerDocument == true)
            {
                var lstdocumntNames = string.Join(", ", names);
                SaveDashboardNotification(casesEntity.Id, casesEntity.CustomerId);
                string? appName = cases.AppName == "Crypto Wallet" ? "Wallets" : cases.AppName;
                if (casesEntity.CustomerId.HasValue)
                {
                    Nofitications.SendNofitications(casesEntity.CustomerId.Value, "Cases", $"Your Case {lstdocumntNames} has requested.", appName ?? string.Empty, "Customer");
                }
                Nofitications.DocApproved(cases.CustomerId.ToString() ?? string.Empty, "Requested", "Documents");
            }
        }

        private void SaveDashboardNotification(Guid documentId, Guid? customerId)
        {
            CaseNotificationsEntity dnotifications = new()
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId ?? Guid.Empty,
                DocumentId = documentId,
                Status = "Active",
                Date = DateTime.Now,
                IsShow = true,
            };

            _context.Entry(dnotifications).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _context.caseNotificationsEntities.Add(dnotifications);
        }

        private void SaveCaseDetails(Case Cases, Guid caseId, List<string> lstNames)
        {
            _logger.Information(LoggerMessages.SaveCaseDetailsMethodExecutionStarted, caseId);
            List<CaseDetailsModel>? lstCaseDetailModels = Cases.Details.ToList();
            List<CaseDetailsEntity> caseDetails = _context.caseDetailsEntity.Where(x => x.CaseId == caseId).ToList();

            if (lstCaseDetailModels.Count > 0)
            {
                foreach (CaseDetailsModel caseDetailsModel in lstCaseDetailModels)
                {
                    CaseDetailsEntity? caseDetailsEntity = caseDetails.FirstOrDefault(x => (x.DocumentName ?? string.Empty).ToLower() == (caseDetailsModel.DocumentName ?? string.Empty).ToLower());

                    if (caseDetailsEntity != null)
                    {
                        DocRepositoryEntity? docRepositoryEntity = _context.DocRepositoryEntities
                            .Where(a => a.Id == caseDetailsEntity.Id)
                            .Select(a => a)
                            .FirstOrDefault();
                        UpdateCaseDetails(lstNames, caseDetailsModel, caseDetailsEntity, docRepositoryEntity, Cases.IsReqforDoc);
                    }

                    if (caseDetailsEntity == null)
                    {
                        InsertCaseDetails(caseId, lstNames, caseDetailsModel);
                    }
                }
            }
        }

        private void InsertCaseDetails(Guid caseId, List<string> lstNames, CaseDetailsModel caseDetailsMode)
        {
            CaseDetailsEntity caseDetails = new()
            {
                Id = Guid.NewGuid(),
                CaseId = caseId,
                DocumentName = caseDetailsMode.DocumentName,
                State = "Requested",
                IsChecked = caseDetailsMode.IsChecked,
            };

            if (caseDetailsMode.IsChecked == true && !string.IsNullOrEmpty(caseDetailsMode.DocumentName))
            {
                lstNames.Add(caseDetailsMode.DocumentName);
            }

            _context.Entry(caseDetails).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _context.caseDetailsEntity.Add(caseDetails);
        }

        private void UpdateCaseDetails(List<string> lstNames, CaseDetailsModel caseDetails, CaseDetailsEntity caseDetailsEntity, DocRepositoryEntity? docRepositoryEntity, bool? isReqforDoc)
        {
            if (caseDetailsEntity.IsChecked == false && caseDetails.IsChecked == true && !string.IsNullOrEmpty(caseDetails.DocumentName))
            {
                lstNames.Add(caseDetails.DocumentName);
            }
            if ((caseDetailsEntity.IsChecked == true && caseDetails.IsChecked == false) || (caseDetailsEntity.IsChecked == false && caseDetails.IsChecked == false))
            {
                _context.Entry(caseDetailsEntity).State = EntityState.Deleted;
                _context.caseDetailsEntity.Remove(caseDetailsEntity);

                if (docRepositoryEntity != null)
                {
                    _context.Entry(docRepositoryEntity).State = EntityState.Deleted;
                    _context.DocRepositoryEntities.Remove(docRepositoryEntity);
                }
            }
            else
            {
                caseDetailsEntity.IsChecked = caseDetails.IsChecked;
                //caseDetailsEntity.State = "Requested";
                if (isReqforDoc == false)
                {
                    caseDetailsEntity.IsChecked = false;
                }
                _context.Entry(caseDetailsEntity).State = EntityState.Modified;
                _context.caseDetailsEntity.Update(caseDetailsEntity);
            }
        }

        private CasesEntity FillCaseEntity(Case cases)
        {
            CasesEntity casesEntity = new();
            casesEntity.Id = Guid.NewGuid();
            cases.Id = casesEntity.Id;
            casesEntity.CreatedDate = DateTime.UtcNow;
            casesEntity.CreatedBy = cases.CreatedBy;
            casesEntity.State = cases.State;
            casesEntity.IsReqforDoc = cases.IsReqforDoc == true;
            FillCase(casesEntity, cases);
            _context.caseEntity.Add(casesEntity);
            return casesEntity;
        }

        public void FillCase(CasesEntity casesEntity, Case cases)
        {
            FillCutomerId(casesEntity, cases);
            casesEntity.CaseTitle = cases.Title;
            casesEntity.CustomerCaseTitle = cases.CustomerCaseTitle;
            casesEntity.Remarks = cases.Remarks;
            casesEntity.Status = true;
            casesEntity.ModifiedBy = cases.ModifiedBy;
            casesEntity.AppName = cases.AppName == "Crypto Wallet" ? "Wallets" : cases.AppName;
        }

        private void FillCutomerId(CasesEntity casesEntity, Case cases)
        {
            casesEntity.Type = cases.Type;
            if ((cases.Type ?? string.Empty).ToLower() == "payee")
            {
                var payee = _context.payeeAccountsEntities.Where(x => x.Id == cases.TypeId).Select(x => new { x.Id, x.CustomerId }).FirstOrDefault();
                if (payee != null)
                {
                    casesEntity.CustomerId = payee.CustomerId.HasValue ? payee.CustomerId.Value : Guid.Empty;
                    casesEntity.TypeId = payee.Id;
                }
            }
            else if ((cases.Type ?? string.Empty).ToLower() == "transaction")
            {
                var transaction = _context.transactionEntities.Where(x => x.Id == cases.TypeId).Select(x => new { x.Id, x.CustomerId }).FirstOrDefault();
                if (transaction != null)
                {
                    casesEntity.CustomerId = transaction.CustomerId.HasValue ? transaction.CustomerId : Guid.Empty;
                    casesEntity.TypeId = transaction.Id;
                }
            }
            else if ((cases.Type ?? string.Empty).ToLower() == "customer")
            {
                var customerId = _context.customerEntities.Where(x => x.Id == cases.TypeId).Select(x => x.Id).FirstOrDefault();
                casesEntity.CustomerId = customerId;
                casesEntity.TypeId = customerId;
            }
        }

        private void CaseValidations(Case cases)
        {
            _logger.Information(LoggerMessages.CaseValidationsExecutionStarted, cases);
            if (_context.caseEntity.Where(k => k.CustomerId == cases.TypeId && (k.CaseTitle ?? string.Empty).ToLower() == (cases.Title ?? string.Empty).ToLower()).Any())
            {
                throw new DomainException(LoggerMessages.AlreadyCaseTitleCreatedForThisRecord);
            }
            if (!string.IsNullOrEmpty(cases.Number) && _context.caseEntity.Any(a => (a.CaseNumber ?? string.Empty).Contains(cases.Number)))
            {
                throw new DomainException(LoggerMessages.CaseNumberAlreadyExist);
            }
            if (cases.IsReqforDoc == true && cases.Details != null && cases.Details.All(x => x.IsChecked != true))
            {
                throw new DomainException(LoggerMessages.CaseDocumentsarerequired);
            }
        }

        private void CasesApprovedorReopened(CasesEntity casesEntity, CaseStatus caseAlertsStatus, Guid id)
        {
            _logger.Information(LoggerMessages.CasesApprovedorReopenedExecutionStarted, caseAlertsStatus, id);
            var dashboardNotification = _context.caseNotificationsEntities
                                                .Where(i => i.CustomerId == casesEntity.CustomerId && i.DocumentId == id)
                                                .FirstOrDefault();

            if (dashboardNotification != null)
            {
                string? newStatus = dashboardNotification.Status;

                if (casesEntity.State == "Approved" || casesEntity.State == "Rejected")
                {
                    newStatus = "Inactive";
                }
                else if (casesEntity.State == "Reopened")
                {
                    newStatus = "Active";
                }

                if (newStatus != dashboardNotification.Status)
                {
                    dashboardNotification.Status = newStatus;
                    _context.caseNotificationsEntities.Update(dashboardNotification);
                }
            }
        }

        private void ValidationsCasesTemplate(Template casesTemplateVM)
        {
            _logger.Information(LoggerMessages.ValidationsCasesTemplateExecutionStarted, casesTemplateVM);
            if (_context.CasesTemplateEntities.Any(x => (x.TemplateName ?? string.Empty).Trim().ToLower() == (casesTemplateVM.TemplateName ?? string.Empty).Trim().ToLower() && x.Id != casesTemplateVM.Id))
            {
                throw new DomainException(LoggerMessages.Template_Name_Alredy_Exists);
            }
        }

        private static string GetUpdatedState(string status)
        {
            return status switch
            {
                "Approve" => "Approved",
                "Reject" => "Rejected",
                _ when status.Equals("Reopen", StringComparison.OrdinalIgnoreCase) => "Reopened",
                _ => status
            };
        }

        #endregion PrivateMethods

        #region Fill

        private void FillCommonModel1(Guid screenId, string screenName, Case cases)
        {
            _logger.Information(LoggerMessages.FillCommonModel1_Method_Request_Came_In_Service, screenId, screenName);

            switch (screenName?.Trim().ToLower())
            {
                case "customer":
                    FillCustomerModel(screenId, cases);
                    break;

                case "payees":
                    FillPayeeModel(screenId, cases);
                    break;

                case "transaction":
                    FillTransactionModel(screenId, cases);
                    break;

                default:
                    _logger.Warning("FillCommonModel1: Unrecognized screen name '{ScreenName}'", screenName);
                    break;
            }

            _logger.Information(LoggerMessages.FillCommonModel1_Method_Executed_Successfully, screenId, screenName);
        }
        private void FillCustomerModel(Guid ScreenId, Case cases)
        {
            var customer = _context.customerEntities.Where(k => k.Id == ScreenId).FirstOrDefault();
            if (customer != null)
            {
                FillCustomerCommonModel(cases, customer);
            }
        }

        private void FillPayeeModel(Guid ScreenId, Case cases)
        {
            var payee = _context.payeeAccountsEntities.Where(k => k.Id == ScreenId).FirstOrDefault();
            if (payee != null)
            {
                var customer = _context.customerEntities.Where(K => K.Id == payee.CustomerId).FirstOrDefault();
                FillPayeeCommonModel(cases, payee, customer);
            }
        }

        private void FillTransactionModel(Guid ScreenId, Case cases)
        {
            var transaction = _context.transactionEntities.Where(k => k.Id == ScreenId).FirstOrDefault();
            if (transaction != null)
            {
                var customer = _context.customerEntities.Where(k => k.Id == transaction.CustomerId).FirstOrDefault();
                FillTransactionCommonModel(cases, transaction, customer);
            }
        }

        public async Task<List<Lookup>> DocumnetsList(string type)
        {
            return await (
                from category in _context.controlCodeCategoryEntities
                join cc in _context.ControlCodes
                    on category.Id equals cc.ControlCodeCategoryId
                where category.Code == type && cc.Status == RecordStatus.Active
                select new Lookup
                {
                    Id = cc.Id,
                    Name = cc.CodeKey,
                    Code = cc.CodeValue
                }
            ).OrderByDescending(a => a.Name).ToListAsync();
        }

        private async Task FillDocuments1(Case cases)
        {
            _logger.Information(LoggerMessages.FillDocuments1ExecutionStarted, cases);

            cases.State = "Submitted";

            string documentType = cases.IsCrypto == true ? "Crypto Documents" : "Documents";

            var documentsList = await DocumnetsList(documentType);

            cases.Details = documentsList
                .Select(doc => new CaseDetailsModel
                {
                    Id = Guid.NewGuid(),
                    DocumentName = doc.Code,
                    IsChecked = false
                })
                .OrderByDescending(doc => doc.DocumentName).ToList();
        }

        public static decimal SetCrypto(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 8 ? v2.Remove(8).TrimEnd('0') : v2.TrimEnd('0');
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            return value;
        }



        public byte[]? FilePreview(Guid docId)
        {
            _logger.Information(LoggerMessages.FilePreviewExecutionStartedInApplicationService);
            byte[]? bytes = null;
            string? document = _context.DocRepositoryEntities.Where(x => x.Id == docId).Select(x => x.BlobFileName).FirstOrDefault();
            BlobServiceClient blobServiceClient = new BlobServiceClient(CommonConnection.StorageAccount);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(CommonConnection.ContainerName);
            BlobClient blobClient = containerClient.GetBlobClient(document);
            if (blobClient.ExistsAsync().Result)
            {
                using (var ms = new MemoryStream())
                {
                    blobClient.DownloadTo(ms);
                    bytes = ms.ToArray();
                }
            }
            _logger.Information(LoggerMessages.FilePreview_Method_Executed_Successfully);
            return bytes;
        }

        #endregion Fill

        #region Case/User

        public async Task<IQueryable<CaseResponse>> GetCasesK(Guid customerId)
        {
            _logger.Verbose(LoggerMessages.GetCasesKCalledInService, customerId);
            _logger.Debug(LoggerMessages.RetrievingGetCasesKInService, customerId);

            var query = (from cases in _context.caseEntity
                         join member in _context.customerEntities on cases.CustomerId equals member.Id
                         where member.Id == customerId && cases.IsReqforDoc == true
                         orderby cases.CreatedDate descending
                         select new CaseResponse
                         {
                             Id = cases.Id,
                             Number = cases.CaseNumber,
                             CustomerId = member.Id,
                             Title = cases.CaseTitle,
                             CustomerCaseTitle = cases.CustomerCaseTitle,
                             Remarks = cases.Remarks,
                             State = cases.State,
                             CreatedDate = cases.CreatedDate,
                             CreatedBy = cases.CreatedBy,
                             ModifiedDate = cases.ModifiedDate,
                             ModifiedBy = cases.ModifiedBy,
                             Status = cases.Status,
                             Email = member.Email,
                             Name = member.FullName
                         }).AsQueryable();

            _logger.Information(LoggerMessages.GetCasesKMethodExecutionCompletedInApplicationService, customerId);

            return query;
        }

        //public async Task<List<CaseAlert>> GetDashboardNotices(Guid customerId)
        //{
        //    _logger.Verbose(LoggerMessages.GetDashboardNoticesCalledInService, customerId);
        //    _logger.Debug(LoggerMessages.RetrievingDashboardNoticesInService, customerId);
        //    var dashboardNotice = await (from cc in _context.caseNotificationsEntities.AsQueryable()
        //                                 join cases in _context.caseEntity.AsQueryable()
        //                                 on cc.DocumentId equals cases.Id
        //                                 into casedetails
        //                                 from cases in casedetails.DefaultIfEmpty()
        //                                 where cc.CustomerId == customerId && cc.Status == "Active"
        //                                 && (cases == null || (cases.State != "Approved" && cases.State != "Rejected"))
        //                                 select new CaseAlert()
        //                                 {
        //                                     Id = cc.Id,
        //                                     Title = cases.CustomerCaseTitle,
        //                                     TypeId = cc.DocumentId,
        //                                     Date = cc.Date,
        //                                     IsCrypto = cases.IsCrypto,
        //                                     IsReqforDoc = cases.IsReqforDoc,
        //                                     Message = cases.Remarks
        //                                 }).OrderByDescending(c => c.Date).ToListAsync();
        //    _logger.Information(LoggerMessages.GetDashboardNoticesExecutionCompleted, customerId);
        //    return dashboardNotice;
        //}


        public async Task<List<CaseAlert>> GetDashboardNotices(Guid customerId)
        {
            _logger.Verbose(LoggerMessages.GetDashboardNoticesCalledInService, customerId);
            _logger.Debug(LoggerMessages.RetrievingDashboardNoticesInService, customerId);
            var rawData = await (from cc in _context.caseNotificationsEntities.AsQueryable()
                                 join cases in _context.caseEntity.AsQueryable()
                                     on cc.DocumentId equals cases.Id into casedetails
                                 from cases in casedetails.DefaultIfEmpty()
                                 where cc.CustomerId == customerId
                                       && cc.Status == "Active" && cases.IsReqforDoc == true
                                       && (cases == null || (cases.State != "Approved" && cases.State != "Rejected"))
                                 select new
                                 {
                                     cc,
                                     cases
                                 })
                                 .ToListAsync();

            var dashboardNotice = rawData
                .GroupBy(x => x.cc.DocumentId)
                .Select(g =>
                {
                    var latest = g.OrderByDescending(x => x.cc.Date).First();
                    return new CaseAlert
                    {
                        Id = latest.cc.Id,
                        Title = latest.cases?.CustomerCaseTitle,
                        TypeId = latest.cc.DocumentId,
                        Date = latest.cc.Date,
                        IsCrypto = latest.cases?.IsCrypto,
                        IsReqforDoc = latest.cases?.IsReqforDoc,
                        Message = latest.cases?.Remarks
                    };
                })
                .OrderByDescending(c => c.Date)
                .ToList();

            _logger.Information(LoggerMessages.GetDashboardNoticesExecutionCompleted, customerId);
            return dashboardNotice;
        }


        //public async Task<List<CaseAlert>> GetDashboardNotices(Guid customerId)
        //{
        //    _logger.Verbose(LoggerMessages.GetDashboardNoticesCalledInService, customerId);
        //    _logger.Debug(LoggerMessages.RetrievingDashboardNoticesInService, customerId);
        //    var dashboardNotice = await (from cc in _context.caseNotificationsEntities.AsQueryable()
        //                                 join cases in _context.caseEntity.AsQueryable()
        //                                 on cc.DocumentId equals cases.Id
        //                                 into casedetails
        //                                 from cases in casedetails.DefaultIfEmpty()
        //                                 where cc.CustomerId == customerId && cc.Status == "Active"
        //                                 && (cases == null || (cases.State != "Approved" && cases.State != "Rejected"))
        //                                 select new CaseAlert()
        //                                 {
        //                                     Id = cc.Id,
        //                                     Title = cases.CustomerCaseTitle,
        //                                     TypeId = cc.DocumentId,
        //                                     Date = cc.Date,
        //                                     IsCrypto = cases.IsCrypto,
        //                                     IsReqforDoc = cases.IsReqforDoc,
        //                                     Message = cases.Remarks
        //                                 }).OrderByDescending(c => c.Date).ToListAsync();
        //    _logger.Information(LoggerMessages.GetDashboardNoticesExecutionCompleted, customerId);
        //    return dashboardNotice;
        //}

        public async Task<List<CasesKPI>> CaseKPI(Guid customerId, string? tabName = null)
        {
            List<CasesEntity> cases;

            if (customerId == Guid.Empty)
            {
                cases = await _context.caseEntity.ToListAsync();
            }
            else if (tabName?.ToLower() == "complainace")
            {
                cases = await _context.caseEntity.Where(c => c.CustomerId == customerId).ToListAsync();
            }
            else
            {
                cases = await _context.caseEntity
                    .Where(c => c.CustomerId == customerId && c.IsReqforDoc == true)
                    .ToListAsync();
            }

            var submitted = cases.Count(a => a.State?.ToLower() == "submitted");
            var reopened = cases.Count(a => a.State?.ToLower() == "reopened");
            var approved = cases.Count(a => a.State?.ToLower() == "approved");
            var rejected = cases.Count(a => a.State?.ToLower() == "rejected");
            var total = cases.Count;

            var result = new List<CasesKPI>
            {
                new CasesKPI { Name = "Total", Value = total, IsCount = true },
                new CasesKPI { Name = "Submitted", Value = submitted, IsCount = true },
                new CasesKPI { Name = "Reopened", Value = reopened, IsCount = true },
                new CasesKPI { Name = "Approved", Value = approved, IsCount = true },
                new CasesKPI { Name = "Rejected", Value = rejected, IsCount = true }
            };

            return result;
        }



        #endregion Case/User

        #region zendesk


        public async Task<IQueryable<TicketSummary>> GetAllTicketsAsync(string email,Guid? customerId)
        {
            _logger.Information("GetAllTicketsAsync execution started for email: {Email}", email);
            try
            {
                var customer = await _context.customerEntities.Where(x => x.Email.ToLower() == email.ToLower() && x.Id == customerId).FirstOrDefaultAsync();
                if (customer == null)
                {
                    _logger.Warning("Customer not found for email: {Email}", email);
                    return Enumerable.Empty<TicketSummary>().AsQueryable();
                }
                var userId = await GetOrCreateZendeskUserIdAsync(customer.UserName, email);
                if(userId != null && userId == 0)
                {
                    return Enumerable.Empty<TicketSummary>().AsQueryable();
                }
                using var client = CreateZendeskHttpClient();

                var response = await client.GetAsync($"{CommonConnection.ZendeskUrl}/users/{userId}/tickets/requested.json");

                var jsonString = await HandleResponse(response);
                var json = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(jsonString);
                var tickets = json.GetProperty("tickets");
                if(tickets.GetArrayLength() == 0)
                {
                    return Enumerable.Empty<TicketSummary>().AsQueryable();
                }
                var list = new List<TicketSummary>();
                foreach (var t in tickets.EnumerateArray())
                {
                    var priorityRaw = t.TryGetProperty("priority", out var p) ? p.GetString() : "normal";
                    var statusRaw = t.GetProperty("status").GetString();
                    list.Add(new TicketSummary
                    {
                        Id = t.GetProperty("id").GetInt64(),
                        Subject = t.GetProperty("subject").GetString(),
                        Description = t.GetProperty("description").GetString(),
                        Status = CapitalizeFirst(statusRaw),
                        Priority = CapitalizeFirst(priorityRaw),
                        CreatedAt = t.GetProperty("created_at").GetDateTime()
                    });
                }

                _logger.Information("Successfully mapped {Count} tickets for {Email}", list.Count, email);

                return list.OrderByDescending(x => x.CreatedAt).AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to fetch Zendesk tickets for {Email}", email);
                return Enumerable.Empty<TicketSummary>().AsQueryable();
            }
        }

        private static string CapitalizeFirst(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value ?? string.Empty;

            return char.ToUpper(value[0]) + value.Substring(1).ToLower();
        }
        public async Task<long> GetOrCreateZendeskUserIdAsync(string name, string email)
        {
            try
            {
                using var client = CreateZendeskHttpClient();

                // Search existing user
                var response = await client.GetAsync($"users/search.json?query={email}");
                var result = await HandleResponse(response);

                var json = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(result);

                if (json.TryGetProperty("users", out var users) && users.GetArrayLength() > 0)
                {
                    return users[0].GetProperty("id").GetInt64();
                }

                // Create new user if not found
                var newUser = new
                {
                    user = new
                    {
                        name = name,
                        email = email,
                        verified = true
                    }
                };

                var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(newUser), Encoding.UTF8, "application/json");
                var createResponse = await client.PostAsync("users.json", content);

                var createJson = await HandleResponse(createResponse);
                var created = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(createJson);

                return created.GetProperty("user").GetProperty("id").GetInt64();
            }
            catch (Exception ex)
            {
                _logger.Error(ex,"Unexpected error in GetOrCreateZendeskUserIdAsync for {Email}", email);
                throw;
            }
        }
        private HttpClient CreateZendeskHttpClient()
        {
            if (string.IsNullOrEmpty(CommonConnection.ZendeskUserEmail) ||
                string.IsNullOrEmpty(CommonConnection.ZendeskApiToken) ||
                string.IsNullOrEmpty(CommonConnection.ZendeskUrl))
            {
                throw new ArgumentException("Zendesk credentials missing in configuration.");
            }

            var client = new HttpClient();

            // Ensure the URL ends with /api/v2/ for Zendesk API
            var baseUrl = CommonConnection.ZendeskUrl.EndsWith("/")
                ? CommonConnection.ZendeskUrl
                : CommonConnection.ZendeskUrl + "/";

            if (!baseUrl.EndsWith("api/v2/"))
            {
                baseUrl += "api/v2/";
            }

            client.BaseAddress = new Uri(baseUrl);

            var authString = Convert.ToBase64String(
                Encoding.ASCII.GetBytes($"{CommonConnection.ZendeskUserEmail}/token:{CommonConnection.ZendeskApiToken}")
            );

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authString);
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }

        public async Task<string> GetTicketByIdAsync(int ticketId,string email,Guid? customerId)
        {
            _logger.Information("[GetTicketByIdAsync] Started for TicketId: {TicketId}", ticketId);

            try
            {
                var customer = await _context.customerEntities.Where(x => x.Email.ToLower() == email.ToLower() && x.Id == customerId).FirstOrDefaultAsync();
                if (customer == null)
                {
                    _logger.Warning("Customer not found for email: {Email}", email);
                    return System.Text.Json.JsonSerializer.Serialize("");
                }
                using var client = CreateZendeskHttpClient();

                // Get Zendesk user id for logged user
                var requesterId = await GetOrCreateZendeskUserIdAsync(customer.UserName, email);

                // 1️⃣ Fetch Ticket
                var ticketUrl = $"{CommonConnection.ZendeskUrl}/tickets/{ticketId}.json";
                var ticketResponse = await client.GetAsync(ticketUrl);
                var ticketJson = await HandleResponse(ticketResponse);

                // 2️⃣ Fetch Ticket Comments
                var commentsUrl = $"{CommonConnection.ZendeskUrl}/tickets/{ticketId}/comments.json";
                var commentsResponse = await client.GetAsync(commentsUrl);
                var commentsJson = await HandleResponse(commentsResponse);

                // 3️⃣ Parse JSON
                using var ticketDoc = JsonDocument.Parse(ticketJson);
                using var commentsDoc = JsonDocument.Parse(commentsJson);
                if (ticketDoc == null || commentsDoc == null)
                {
                    _logger.Warning("ticketDoc not found for email: {Email}", email);
                    return System.Text.Json.JsonSerializer.Serialize("");
                }
                var ticketElement = ticketDoc.RootElement.GetProperty("ticket");
                var commentsArray = commentsDoc.RootElement.GetProperty("comments");
                var prioriry = ticketElement.TryGetProperty("priority", out var pr)? pr.GetString() : "normal";
                // 4️⃣ Build final response with chat-style direction
                var comments = commentsArray.EnumerateArray().Select(c => new
                {
                    author_id = c.GetProperty("author_id").GetInt64(),
                    body = c.TryGetProperty("body", out var body) ? body.GetString() : "",
                    created_at = c.GetProperty("created_at").GetString(),
                    isAdminZendesk = c.GetProperty("author_id").GetInt64() == requesterId,
                    attachments = c.GetProperty("attachments")
            .EnumerateArray()
            .Select(a => new
            {
                id = a.GetProperty("id").GetInt64().ToString(),
                contentUrl = a.GetProperty("content_url").GetString(),
                fileName = a.GetProperty("file_name").GetString(),
                fileSize = a.GetProperty("size").GetInt32(),
                state = "Submitted"
            })
            .ToList()
                }).ToList();


                var final = new
                {
                    ticket = new
                    {
                        id = ticketElement.GetProperty("id").GetInt64(),
                        subject = ticketElement.GetProperty("subject").GetString(),
                        description = ticketElement.TryGetProperty("description", out var desc) ? desc.GetString() : "",
                        status = CapitalizeFirst(ticketElement.GetProperty("status").GetString()),
                        created_at = ticketElement.GetProperty("created_at").GetString(),
                        updated_at = ticketElement.GetProperty("updated_at").GetString(),
                        priority = CapitalizeFirst(prioriry), // ✅ FIXED
                        comments = comments
                    }
                };

                return System.Text.Json.JsonSerializer.Serialize(final);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in GetTicketByIdAsync for TicketId: {TicketId}", ticketId);
                throw;
            }
        }


        public async Task<string> AddCommentAsync(int ticketId, ReplyRequest req, string email, List<string> uploadTokens,Guid? customerId)
        {
            _logger.Information("Adding comment to Zendesk TicketId: {TicketId} by {Email}", ticketId, email);

            try
            {
                // 1️⃣ Validate input
                if (string.IsNullOrWhiteSpace(req.Message))
                {
                    _logger.Warning("Cannot add empty message to ticket. TicketId: {TicketId}", ticketId);
                    return "Message cannot be empty.";
                }

                var customer = await _context.customerEntities
                    .Where(x => x.Email.ToLower() == email.ToLower() && x.Id == customerId)
                    .FirstOrDefaultAsync();

                if (customer == null)
                {
                    _logger.Error("Admin not found for email: {Email}. Cannot add comment.", email);
                    return System.Text.Json.JsonSerializer.Serialize("");
                }

                // 2️⃣ Get or create Zendesk user ID
                _logger.Information("Resolving Zendesk user for comment. Email: {Email}", email);
                var authorId = await GetOrCreateZendeskUserIdAsync(customer.UserName, email);

                if (authorId == 0)
                {
                    _logger.Error("Failed to resolve author ID for email: {Email}. Cannot add comment.", email);
                    return "Failed to resolve author.";
                }

                // 3️⃣ Build the comment payload
                var payload = new
                {
                    ticket = new
                    {
                        comment = new
                        {
                            body = req.Message,
                            @public = true,
                            author_id = authorId,
                            uploads = uploadTokens
                        }
                    }
                };

                string json = System.Text.Json.JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // 4️⃣ Call Zendesk API using per-call HttpClient
                using var client = CreateZendeskHttpClient();
                var url = $"{CommonConnection.ZendeskUrl}/tickets/{ticketId}.json";
                _logger.Information("Calling Zendesk PUT API: {URL}", url);

                var response = await client.PutAsync(url, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Error("Failed to add comment. TicketId: {TicketId}. Status: {StatusCode}, Body: {Body}",
                        ticketId, response.StatusCode, responseBody);
                    return responseBody;
                }

                _logger.Information("Successfully added comment to TicketId: {TicketId}", ticketId);
                return responseBody;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Exception occurred while adding comment to TicketId: {TicketId}", ticketId);
                throw;
            }
        }

        public async Task<string> CreateTicketAsync(TicketRequest req, string requesterEmail, List<string> uploadTokens,Guid? customerId)
        {
            try
            {
                _logger.Information("CreateTicketAsync started. Subject: {Subject}, Requester: {Email}", req.Subject, requesterEmail);

                // 1️⃣ Get customer details
                var customer = await _context.customerEntities.Where(x => x.Email.ToLower() == requesterEmail.ToLower() && x.Id == customerId).FirstOrDefaultAsync();

                if (customer == null)
                {
                    _logger.Error("Customer not found for email: {Email}. Cannot create ticket.", requesterEmail);
                    return System.Text.Json.JsonSerializer.Serialize("");
                }
                _logger.Information("Upload tokens collected: {Count}", uploadTokens.Count);
                // 2️⃣ Build ticket payload
                var payload = new
                {
                    ticket = new
                    {
                        subject = req.Subject,
                        priority = req.Priority.ToLower(), 
                        comment = new
                        {
                            body = req.Description,
                            @public = true,
                            uploads = uploadTokens
                        },
                        requester = new
                        {
                            name = customer.UserName,
                            email = requesterEmail
                        }
                    }
                };

                string json = System.Text.Json.JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // 3️⃣ Send request using per-call HttpClient
                using var client = CreateZendeskHttpClient();
                var url = $"{CommonConnection.ZendeskUrl}/tickets.json";
                _logger.Information("Sending CreateTicket request → {URL}", url);

                var response = await client.PostAsync(url, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Error("Zendesk CreateTicket failed. Status: {Status}, Body: {Body}", response.StatusCode, responseBody);
                    return $"Error: {response.StatusCode}, Details: {responseBody}";
                }

                _logger.Information("CreateTicketAsync completed successfully.");
                return responseBody;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Exception in CreateTicketAsync: {Message}", ex.Message);
                return $"Exception: {ex.Message}";
            }
        }

        private static async Task<string> HandleResponse(HttpResponseMessage response)
        {
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Zendesk API error ({(int)response.StatusCode}): {responseBody}");
            }

            return responseBody;
        }

        public async Task<string> UploadFileAsync(string fileUrl, string fileName)
        {
            using var client = CreateZendeskHttpClient();

            // 1️⃣ Download the blob
            using var http = new HttpClient();
            var fileBytes = await http.GetByteArrayAsync(fileUrl);
            using var stream = new MemoryStream(fileBytes);

            // 2️⃣ Upload to Zendesk
            var url = $"{CommonConnection.ZendeskUrl}/uploads.json?filename={fileName}";
            using var content = new StreamContent(stream);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/binary");

            var response = await client.PostAsync(url, content);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new DomainException($"Upload failed → {response.StatusCode} | {body}");

            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.GetProperty("upload").GetProperty("token").GetString();
        }

        public async Task<ZendeskAttachmentDto> DownloadAttachmentAsync(string contentUrl)
        {
            try
            {
                using var httpClient = new HttpClient(); // Zendesk token already in URL

                var response = await httpClient.GetAsync(contentUrl);
                if (!response.IsSuccessStatusCode)
                    throw new DomainException($"Failed to download attachment. Status: {response.StatusCode}");

                var fileBytes = await response.Content.ReadAsByteArrayAsync();

                var result = new ZendeskAttachmentDto
                {
                    FileName = GetFileNameFromUrl(contentUrl),
                    ContentType = response.Content.Headers.ContentType?.ToString(),
                    FileSize = fileBytes.Length,
                    FileBase64 = Convert.ToBase64String(fileBytes)
                };

                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Exception in DownloadAttachmentAsync: {Message}", ex.Message);
                throw new DomainException(ex.Message);
            }
        }

        private string GetFileNameFromUrl(string url) 
        { 
            try 
            { 
                var uri = new Uri(url); 
                var query = System.Web.HttpUtility.ParseQueryString(uri.Query); 
                return query["name"] ?? "attachment"; 
            } 
            catch 
            { 
                return "attachment"; 
            } 
        }

        #endregion zendesk








    }
}