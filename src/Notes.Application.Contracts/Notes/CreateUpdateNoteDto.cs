using System;
using System.ComponentModel.DataAnnotations;

namespace Notes.Notes;

public class CreateUpdateNoteDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = null!;

    [Required]
    public string Content { get; set; } = null!;

    public bool IsSent { get; set; }

    public DateTime? SendMessageTime { get; set; }
}
