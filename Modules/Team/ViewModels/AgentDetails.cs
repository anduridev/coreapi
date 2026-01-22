namespace Core.API.Modules.Team.ViewModels
{
    public class Student
    {
        public Guid? Id{ get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? KycStatus { get; set; }
        public string? PaymentStatus { get; set; }
        public string? Email { get; set; }
        public string? Avatar { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public DateTime? InviteDate { get; set; }
        public DateTime? RegisteredDate { get; set; }
        public string? DocumentState { get; set; }
        public University? University { get; set; }
        public List<MemberDocument>? Documents { get; set; }
    }
    public class University
    {
        public DateTime? IntendedStartDate { get; set; }
        public string? DestinationCountry { get; set; }
        public string? ProgramType { get; set; }
        public string? CurrentUniversity { get; set; }
        public string? InstitutionType { get; set; }       
    }
    public class MemberDocument
    {
        public Guid Id { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentNumber { get; set; }
        public string? DocumentUrl { get; set; }
    } 
}