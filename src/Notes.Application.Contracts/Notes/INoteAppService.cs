using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Notes.Notes;

public interface INoteAppService :
    ICrudAppService<
        NoteDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateNoteDto>
{
}