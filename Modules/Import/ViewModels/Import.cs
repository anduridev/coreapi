using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Import.ViewModels
{
    public class Import
    {
        public string? Url { get; set; } = default!;
        public string? FileName { get; set; } = default!;
        public string? CreatedBy { get; set; }
        [Required]
        public string? Type { get; set; }
    }

    public class ImportDto
    {
        public string? Type { get; set; } 
        public string? Value { get; set; } 
    }
    public class ImportMemberDto
    {
        public string? MemberNumber { get; set; }
        public string? ProgramId { get; set; }
    }


}
