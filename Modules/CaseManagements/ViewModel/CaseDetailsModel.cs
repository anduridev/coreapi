using System.Collections.Generic;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel
{
    public class CaseDetailsModel
    {
        public Guid Id { get; set; }
        public Guid? CaseId { get; set; }
        public bool IsChecked { get; set; }
        public string? DocumentName { get; set; }
        public string? State { get; set; }
    }
}
