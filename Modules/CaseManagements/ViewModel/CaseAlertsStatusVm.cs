using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel
{
    public class CaseStatus //CaseAlertsStatusVm
    {

        public string? Status { get; set; }
        public string? Modifiedby { get; set; }
        public string? Reason { get; set; }
        public string? Laststatus { get; set; }
        public string? Metadata { get; set; }
    }
}
