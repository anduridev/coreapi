namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class NotesCustomerEntity
    {
        public Guid? Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? NoteId { get; set; }
        public int? Status { get; set; }
    }
}
