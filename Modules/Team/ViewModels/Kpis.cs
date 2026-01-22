using System;

namespace NeoBankContainers.Services.Core.API.Modules.Team.ViewModels
{
    public class Kpis  // old class name TeamsKpisVm
    {
        public string? Name { get; set; }
        public decimal? Value { get; set; }
        public bool IsCount { get; set; }
    }


    public class AssignableMembers  //TeamEmployees
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
    }

    public class AgentKpiResponse
    {
        public string? Name { get; set; }
        public decimal? Value { get; set; }
        public bool IsCount { get; set; }
    }

    public class StudentResponse
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public long PhoneNumber { get; set; }
        public string? Country { get; set; }
    }
}
