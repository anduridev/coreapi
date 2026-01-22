using System;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Entities
{
    public class CustomerNotesEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid NoteId { get; set; }

        public virtual CustomerEntity? Customer { get; set; }
        public virtual NotesEntity? Notes { get; set; }

    }
}
