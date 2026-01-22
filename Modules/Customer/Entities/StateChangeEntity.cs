using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Entities
{
    public class StateChangeEntity
    {
        public Guid Id { get; set; }
        public string? Type { get; set; }
        public string? FromState { get; set; }
        public string? ToStates { get; set; }
        public bool Status { get; set; }
        public string? PreviousState { get; set; }
    }
}
