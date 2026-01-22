using System;

namespace NeoBankContainers.Services.Core.API.Modules.Import.Entities
{
    public class ImportDetailsEntities
    {
        public Guid Id { get; set; }
        public Guid? ImportId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? BussinessName { get; set; }
        public string? UserName { get; set; } 
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; } 
        public string? Country { get; set; } 
        public bool? IsBussiness { get; set; }
        public string? Remarks { get; set; }
        public string? State { get; set; }
        public string? SystemRemarks { get; set; }

        public Guid? ProgramId { get; set; } 
        public string? MemberNumber { get; set; } 
        public string? Pin { get; set; } 
        public string? Type { get; set; } 
    }
}
