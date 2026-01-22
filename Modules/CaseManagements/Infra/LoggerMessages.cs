namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Infra
{
    public static class LoggerMessages
    {
        public const string MessageIsRequired = "Message is required";

        public const string GetAdminCasesCalledInController= "GetAdminCases Called In Controller with Id:{@id}";
        public const string GetAdminCasesCalledInService = "GetAdminCases Called In Service with Id:{@id}";
        public const string GetAdminCasesRetrievingInService= "Attempting to Retrieve cases with Id:{@id}";
        public const string GetAdminCase_Method_Executed_Successfully = "Cases retrieved successfully with Id:{@id}";

        public const string SaveCasesCalledInController = "SaveCases Called In Controller with cases:{@cases}";
        public const string ValidatingCasesInController= "Validating Cases in Controller with cases:{@cases}";
        public const string SaveCasesCalledInService = "SaveCases Called In Service with cases:{@cases}";
        public const string ValidatingCasesInService = "Validating Cases in Service with cases:{@cases}";
        public const string CaseValidationsExecutionStarted = "Case Validations Execution Started";
        public const string SaveCaseDetailsMethodExecutionStarted= "SaveCaseDetails Method Execution Started with Id:{@caseId}";
        public const string CaseNotificationExecutionStarted= "Case Notification Execution Started with cases:{@cases}";
        public const string AutoNumberBindingExecutionStarted= "AutoNumber Binding Execution Started with cases:{@cases}";
        public const string NewCaseAutoNumberExecutionStarted= "New Case AutoNumber Execution Started";
        public const string InsertCaseNumberExecutionStarted= "Insert Case Number Execution Started with cases:{@cases}";
        public const string FillCaseAssignersExecutionStarted = "FillCase Assigners Execution Started";
        public const string SaveCasesMethodExecutionCompletedInService= "SaveCases created successfully with cases:{@cases}";

        public const string AdminCasesCalledInController= "AdminCases Called In Controller";
        public const string GetCasesCalledInService= "GetCases Called In Service";
        public const string GetCasesRetrievingInService= "Attempting to Retrieve cases";

        public const string GetMyCasesCalledInController= "GetMyCases Called In Controller";
        public const string GetMyCasesCalledInService= "GetMyCases Called with Id:{@customerId}";
        public const string GetMyCasesRetrievingInService = "Attempting to Retrieve cases with Id:{@customerId}";
        public const string GetMyCaseKMethodExecutionCompletedInApplicationSerivce = "GetMyCases retrieved seccessfully with Id:{@customerId}";

        public const string UpdateCasesCalledIncontroller= "UpdateCases Called In Controller with cases:{@cases}";
        public const string ValidatingUpdateCasesInController = "Validating Update Cases in Controller with cases:{@cases}";
        public const string UpdateCasesCalledInService= "UpdateCases Called In Service with cases:{@cases}";
        public const string UpdateCasesValidatingInService = "Validating Update Cases in Service with cases:{@cases}";
        public const string FillEditCaseExecutionStarted = "FillEditCase Execution Started with cases:{@cases}";
        public const string UpdateDashBoardTitleExecutionStarted = "UpdateDashBoardTitle Execution Started with cases:{@cases}";
        public const string SendCaseNotificationsExecutionStarted = "SendCaseNotifications Execution Started with cases:{@cases}";
        public const string UpdateCasesMethodExecutionCompletedInApplicationService = "UpdateCases updated successfully with cases:{@cases}";

        public const string CaseStatusUpdateCalledInController = "CaseStatusUpdate Called In Controller with casestatus:{@caseAlertsStatus},Id:{@id}";
        public const string ValidatingCaseStatusUpdateInController = "Validating CaseStatusUpdate in Controller with casestatus:{@caseAlertsStatus},Id:{@id}";
        public const string InvalidCaseStatusInController= "Invalid CaseStatus recieved with casestatus:{@caseAlertsStatus},Id:{@id},{@ModelState}";
        public const string CaseStatusUpdateExecutionStarted = "CaseStatusUpdate Execution Started with casestatus:{@caseAlertsStatus},Id:{@id}";
        public const string CaseStatusUpdateCalledInService = "CaseStatusUpdate Called In Service with casestatus:{@caseAlertsStatus},Id:{@id}";
        public const string ValidatingCaseStatusUpdateInService = "Validating CaseStatusUpdate in Service with casestatus:{@caseAlertsStatus},Id:{@id}";
        public const string Cannotapprovecaserequireddocumentsarenotapprovedyet = "Cannot approve case required documents are not approved yet.";
        public const string CasesApprovedorReopenedExecutionStarted = "Cases ApprovedorReopened Execution Started with casestatus:{@caseAlertsStatus},Id:{@id}";
        public const string CaseStatusUpdate_Method_Execution_Completed = "CaseStatus updated Successfully with casestatus:{@caseAlertsStatus},Id:{@id}";

        public const string CustomerCaseCalledInController= "CustomerCase Called with Id:{@id}";
        public const string CreateCaseCalledInService= "CreateCase Called with Id:{@id}";
        public const string CreateCaseRetrievingInService = "Attempting to Retrieve cases with Id:{@id}";
        public const string FillDocuments1ExecutionStarted= "FillDocuments1 Execution Started with cases:{@cases}";
        public const string FillCaseAutoNumberExecutionStarted = "FillCaseAutoNumber Execution Started with cases:{@cases}";
        public const string CreateCase_Method_Executed_Successfully = "Create cases retrieved successfully with Id:{@id}";

        public const string PayeeCasesCalledIncontroller= "PayeeCases Called In Controller with Id:{@id}";
        public const string TransactionCasesCalledIncontroller = "TransactionCases Called In Controller with Id:{@id}";

        public const string AdminDocumentsMessagesCalledInController= "Admin DocumentsMessages Called with Id:{@id}";
        public const string GetMessagesCalledInservice = "GetMessages Called with Id:{@docdetailId}";
        public const string RetrievingGetMessagesInService = "Attempting to Retrieve messages with Id:{@docdetailId}";
        public const string GetMessages_Method_Executed_Successfully = "Messages retrieved Successfully with Id:{@docdetailId}";

        public const string SaveAdminMessagesCalledInController = "SaveAdminMessages Called In Controller with messages:{@model},Id:{@id}";
        public const string ValidatingSaveAdminMessagesInController = "Validating SaveAdminMessages in Controller with messages:{@model},Id:{@id}";
        public const string InvalidMessageIncontroller= "Invalid Message recieved with Id:{@id},{@ModelState}";
        public const string SaveMessagesExecutionStarted = "SaveMessages Execution Started with messages:{@model},Id:{@id}";
        public const string SaveMessagesCalledInService= "SaveMessages Called with messages:{@model},Id:{@customerId},CaseId:{@caseId}";
        public const string ValidatingSaveMessagesInService = "Validating SaveMessages with messages:{@model},Id:{@customerId},CaseId:{@caseId}";
        public const string SavecaseDocumentsExecutionStarted= "SavecaseDocuments Execution Started with messages:{@model}";
        public const string UpdateDocumentsExecutionStarted= "UpdateDocuments Execution Started with messages:{@model},Id:{@customerId}";
        public const string SaveMessagesMethodExecutedSuccessfully= "Messages saved Successfully with messages:{@model},Id:{@customerId},CaseId:{@caseId}";

        public const string CaseTemplatesCalledInController= "CaseTemplates Called In Controller";
        public const string CaseTemplatesCalledInService = "CaseTemplates Called In Service";
        public const string RetrievingCaseTemplatesInService= "Attempting to Retrieve CaseTemplates";
        public const string CasesTemplate_Method_Executed_Successfully = "CasesTemplate retrieved Successfully";

        public const string SaveCaseTemplateCalledInController= "SaveCaseTemplate Called In Controller with template:{@template}";
        public const string ValidatingSaveCaseTemplateInController = "Validating SaveCaseTemplate in Controller with template:{@template}";
        public const string InvalidCaseTemplateIncontroller= "Invalid CaseTemplate recieved with template:{@template},{@ModelState}";
        public const string SaveCaseTemplateExecutionStarted= "SaveCaseTemplate Execution Started with template:{@template}";
        public const string SaveCaseTemplateCalledInService = "SaveCaseTemplate Called In Service with template:{@casesTemplateVM}";
        public const string ValidatingSaveCaseTemplateInService = "Validating SaveCaseTemplate in Service with template:{@casesTemplateVM}";
        public const string ValidationsCasesTemplateExecutionStarted = "Validations CasesTemplate Execution Started with template:{@casesTemplateVM}";
        public const string SaveCaseTemplateMethodExecutionCompletedInApplicationService = "SaveCaseTemplate created successfully with template:{@casesTemplateVM}";

        public const string DashboardNoticesCalledIncontroller= "Dashboard Notices Called In Controller";
        public const string CasesKPICalledIncontroller= "Cases KPI Called In Controller";
        public const string GetDashboardNoticesCalledInService= "Dashboard Notices called with Id:{@customerId}";
        public const string CasesKPINoticesInService = "Attempting to Retrieve Cases with Id:{@customerId}";
        public const string RetrievingDashboardNoticesInService = "Attempting to Retrieve Dashboard Notices with Id:{@customerId}";
        public const string GetDashboardNoticesExecutionCompleted = "Dashboard Notices retrieved successfully with Id:{@customerId}";

        public const string UserDocumentsMessagesCalledInService = "User DocumentsMessages Called with Id:{@id}";
        public const string SaveUserMessagesCalledIncontroller = "SaveUserMessages Called with messages:{@model},Id:{@id}";
        public const string ValidatingSaveUserMessagesIncontroller = "Validating UserMessages with messages:{@model},Id:{@id}";
        public const string InvalidUserMessagesInController= "Invalid UserMessages recieved with messages:{@model},{@ModelState}";
        public const string SaveUserMessagesExecutionStarted = "SaveUserMessages Execution Started with messages:{@model},Id:{@id}";

        public const string MemberCasesCalledInController = "MemberCases Called In Controller";
        public const string GetCasesKCalledInService= "GetCasesK Called with Id:{@customerId}";
        public const string RetrievingGetCasesKInService = "Attempting to Retrieve Cases with Id:{@customerId}";
        public const string GetCasesKMethodExecutionCompletedInApplicationService = "Cases retrieved successfully with Id:{@customerId}";




        public const string GetMyCasesKMethodExecutionStarted = "GetMyCasesK Method Execution Started";
        public const string GetCasesKMethodExecutionStarted = "GetCasesK Method Execution Started";
        public const string SaveCasesCaseMethodExecutionStarted = "SaveCasesCase Method Execution Started";
        public const string UpdateCasesCaseMethodExecutionStarted = "UpdateCases Method Execution Started";
        public const string GetMyCasesKMethodExecutionCompleted = "GetMyCasesK Method Execution Completed";
        public const string GetMyCasesKMethodExecutionStartedInApplicationService =
            "GetMyCasesK Method Execution started in Application Service";
        public const string GetMyCasesKMethodExecutionCompletedInApplicationService =
           "GetMyCasesK Method Execution Completed in Application Service";
       

        public const string GetCasesKMethodExecutionStartedInApplicationService =
          "GetCasesK Method Execution Started in Application Service";
        public const string UpdateCasesMethodExecutionStartedInApplicationService =
         "UpdateCases Method Execution Started in Application Service";
        public const string SaveCasesMethodExecutionStartedInApplicationService =
         "SaveCases Method Execution Started in Application Service";
        public const string SaveCasesMethodExecutionCompletedInApplicationService =
         "SaveCases Method Execution Completed in Application Service";
        
        public const string SaveCasesTemplateMethodExecutionStartedInApplicationService = "SaveCasesTemplate Method Execution Started In ApplicationService";
        public const string SaveCasesTemplateMethodExecutionCompletedInApplicationService = "SaveCasesTemplate Method Execution Completed In ApplicationService";
        public const string CaseTemplatesExecutionStarted = "CaseTemplates Execution Method Request Came.";
        public const string SaveCasesTemplateExecutionStarted = "SaveCasesTemplate Execution Started";
        public const string DeleteCasesTemplateExecutionStarted = "DeleteCaseTemplate Execution Started";
        public const string CasesTemplateByIdMethodExecutionStarted = "CasesTemplateById Method Execution Started";
        public const string GetCaseTemplatesMethodExecutionStartedInApplicationService = "GetCaseTemplatesMethodExecutionStartedInApplicationService";
        public const string GetCaseTemplatesExecutionStarted = "GetCaseTemplates Execution Started";
        public const string DeleteCasesTemplateExecutionStartedInApplicationService = "DeleteCasesTemplate Execution Started In ApplicationService";
        public const string ErrorMessage = "An error occured. Exception : {ex}; {ErrorCode} ";
        public const string CaseStatusUpdate_Method_Execution_Started = "CaseStatusUpdate Method Execution Started in Controller";
        public const string CaseStatusUpdate_Method_Execution_Started_In_Service = "CaseStatusUpdate Method Request Came in Application Service.";
        
        public const string GetCasesCustomerExecutionStarted = "CasesCustomer Method Execution Started ";
        public const string SubmitedDocumentObjects = "Submited Document Objects ";
        public const string CaseAssignedBinding = "Case Assigned Binding ";
        public const string CaseStateandSubStateLU = "Case State and SubStateLU ";
        public const string GetMyCasesKExecutionStarted = "GetMyCasesK Execution Started ";
        public const string GetMyCaseKMethodExecutionStartedInApplicationSerivce = "GetMyCaseK Method Execution Started In Application Serivce";

        public const string CasesTemplate_Method_Request_Came = "CasesTemplate Method Request Came";
        public const string CasesTemplate_Method_Request_Came_In_Service = "CasesTemplate Method Request Came In Application Service.";
        
        public const string Statechange_Method_Request_Came = "CasesTemplate Method Request Came In Controller.";
        public const string Statechange_Method_Request_Came_In_Service = "CasesTemplate Method Request Came In Application Service.";
        public const string Statechange_Method_Executed_Successfully = "CasesTemplate Method Executed Successfully.";
        public const string GetCaseLu_Method_Request_Came = "GetCaseLu Method Request Came In Controller.";
        public const string GetCaseLu_Method_Request_Came_In_Service = "GetCaseLu Method Request Came In Application Service.";
        public const string GetCaseLu_Method_Executed_Successfully = "GetCaseLu Method Executed Successfully.";
        public const string GetMessages_Method_Request_Came = "GetMessages Method Request Came In Controller.";
        public const string GetMessages_Method_Request_Came_In_Service = "GetMessages Method Request Came In Application Service.";
        
        public const string GetTemplateLuExecutionStarted = "Get TemplateLu Execution Started";
        public const string GetTemplateLuExecutionStartedInApplicationService = "GetTemplateLu Execution Started In ApplicationService";
        public const string GetTemplateLuExecutionCompletedInApplicationService = "GetTemplateLu Execution Completed In ApplicationService";
        public const string DeleteTemplateExecutionStarted = "Delete Template Execution Started";
        public const string DeleteTemplateExecutionStartedInApplicationService = "DeleteTemplate Execution Started In ApplicationService";
        public const string DeleteTemplateExecutionCompletedInApplicationService = "DeleteTemplate Execution Completed In ApplicationService";
        public const string GetAdminCase_Method_Request_Came = "GetAdminCase Method Request Came In Controller.";
        public const string GetAdminCase_Method_Request_Came_In_Service = "GetAdminCase Method Request Came In Application Service.";
        
        public const string FillCaseModel_Method_Request_Came_In_Service = "FillCaseModel Method Request Came In Application Service.";
        public const string FillCaseModel_Method_Executed_Successfully = "FillCaseModel Method Executed Successfully.";
        public const string FillDocuments_Method_Request_Came_In_Service = "FillDocuments Method Request Came In Application Service.";
        public const string FillDocuments_Method_Executed_Successfully = "FillDocuments Method Executed Successfully.";
        public const string SaveCaseTemplate_Method_Request_Came = "SaveCaseTemplate Method Request Came In Controller.";
        public const string SaveCaseTemplate_Method_Request_Came_In_Service = "SaveCaseTemplate Method Request Came In Application Service.";
        public const string SaveCaseTemplate_Method_Executed_Successfully = "SaveCaseTemplate Method Executed Successfully.";
        public const string CaseNumberAlreadyExist = "CaseNumber Already Exist";
        public const string AlreadyCaseTitleCreatedForThisRecord = "Already Case Title Created for this Record";
        public const string CaseDocumentsarerequired = "Case Documents are required";
        public const string FillCommonModel1_Method_Request_Came_In_Service = "FillCommonModel1 Method Request Came In Application Service.";
        public const string FillCommonModel1_Method_Executed_Successfully = "FillCommonModel1 Method Executed Successfully.";
        public const string CreateCase_Method_Request_Came_In_Service = "CreateCase Method Request Came In Application Service.";
        
        public const string Template_Name_Alredy_Exists = "Template name alredy exists.";
        public const string GetCasesCustomerAddressBookExecutionStarted = "GetCases Customer AddressBook Execution Started";
        public const string DeleteCaseAssignersExecutionStarted = "Delete CaseAssigners Execution Started";
        public const string DeleteCaseAssignersExecutionStartedInApplicationService = "Delete CaseAssigners Execution Started In Application Service";
        public const string DeleteCaseAssignersExecutionCompletedInApplicationService = "Delete CaseAssigners Execution Completed In Application Service";
        public const string This_record_already_deleted = "This record already deleted";
        public const string FilePreviewExecutionStartedInApplicationService = "FilePreview Methd Execution Started In Application Service.";
        public const string FilePreviewExecutionStarted= "FilePreview Method Execution Started.";
        public const string FilePreview_Method_Executed_Successfully = "FilePreview Method Executed Successfully.";
        public const string SaveMessages_Method_Executed_Request_Came_In_Servce = "SaveMessages Method Request Came in Application Service.";
        public const string SaveMessages_Method_Executed_Request_Came = "SaveMessages Method Request Came.";
        public const string GetCaseExecutionStarted = "Get Case Execution Started.";
        public const string UploadFileExecutionStarted = "Upload File Execution Started";
        public const string UploadFilecheckingValidationExecutionStarted = "Upload File checking Validation Execution Started : screenName : {@screenName}";
        public const string UploadFilecheckingcryptofileExtensionValidationExecutionStarted = "Upload File checking crypto file Extension Validation Execution Started : screenName : {@screenName}";
        public const string UploadFilecheckingcryptofileLengthExtensionValidationExecutionStarted = "Upload File checking crypto file length Extension Validation Execution Started : screenName : {@screenName}";
        public const string DocumnetDetailsInsertionStarted = "Documnet Details Insertion Started : files :{@files}";
        public const string SaveUserMessageObject = "Save User Message Object : {@model}";
        public const string GetDashboardNotifications_Execution_Started = "Get dashboard notifications execution started";
        public const string GetDashboardNotifications_Execution_Started_In_Service = "Get dashboard notifications execution started in service";

        //ZenDesk
        public const string AdminTicketsCalledInController = "Admin Tickets Called In Controller";
        public const string Subjectisrequired = "Subject is required";
        public const string Messageisrequired = "Message is required";
        public const string SendMessageisrequired = "Send Message is required";
        public const string Priorityisrequired = "Priority is required";

    }
}
