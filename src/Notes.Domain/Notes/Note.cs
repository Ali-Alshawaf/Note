using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace Notes.Notes
{
    public class Note : AuditedAggregateRoot<Guid>
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;

        public bool IsDeleted { get; set; }
        public bool IsSent { get; set; }

        public DateTime SendMessageTime { get; set; }

        public IdentityUser User { get; set; } 
        public Guid UserId { get; set; }
        
        
    }
}
