using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class UsersLookup
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public RecordStatus Status { get; set; }
    }
}
