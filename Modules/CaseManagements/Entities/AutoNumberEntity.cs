using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities
{
    public class AutoNumberEntity
    {
        public Guid Id { get; set; }
        public string? ScreenName { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public string? Format { get; set; }
        public string? GenerateNumber { get; set; }
    }
}
