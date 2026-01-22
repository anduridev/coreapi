namespace Core.API.Modules.Team.Entities
{
    public class AspNetUserClaimsEntity
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? ClaimType { get; set; }
        public string? ClaimValue { get; set; }
        public virtual AspNetUsersEntity? AspNetUsersEntity { get; set; }
    }
}
