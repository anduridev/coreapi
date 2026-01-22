using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class SaveCreditsVM
    {
        public Guid Id { get; set; }
        public bool? areCreditsEnabled { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
