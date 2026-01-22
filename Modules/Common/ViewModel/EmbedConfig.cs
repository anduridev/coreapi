using Microsoft.PowerBI.Api.Models;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class EmbedConfig
    {
        public Guid Id { get; set; }

        public string? EmbedUrl { get; set; }

        public EmbedToken? EmbedToken { get; set; }

        public bool? IsEffectiveIdentityRolesRequired { get; set; }

        public bool? IsEffectiveIdentityRequired { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
