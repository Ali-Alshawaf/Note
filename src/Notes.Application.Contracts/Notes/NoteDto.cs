using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace Notes.Notes
{
    public class NoteDto :AuditedEntityDto<Guid>
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;

        public bool IsSent { get; set; }

        public DateTime SendMessageTime { get; set; }

    }
}
