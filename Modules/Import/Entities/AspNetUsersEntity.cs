using System;

namespace NeoBankContainers.Services.Core.API.Modules.Import.Entities
{
    public class AspNetUsersEntity
    {
        public string? Id { get; set; }
        public string? UserName { get; set; }

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool TwoFactorEnabled { get; set; }

        public bool? EmailConfirmed { get; set; }
        public bool LockoutEnabled { get; set; }
        public DateTime? LockoutEnd { get; set; }
    }
}
