using System.Collections.Generic;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Entities
{
    public class NotesEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }

        public virtual List<CustomerNotesEntity>? CustomerNotes { get; set; }
    }
}
