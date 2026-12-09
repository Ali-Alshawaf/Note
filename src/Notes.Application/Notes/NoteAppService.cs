using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Notes.Notes
{
    public class NoteAppService : CrudAppService<
        Note,
        NoteDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateNoteDto>,
        INoteAppService
    {
        public NoteAppService(IRepository<Note, Guid> noteRepository)
            : base(noteRepository)
        {
        }

        protected override Task<Note> MapToEntityAsync(CreateUpdateNoteDto createInput, Note entity)
        {
            entity.Title = createInput.Title;
            entity.Content = createInput.Content;
            entity.IsSent = createInput.IsSent;
            entity.SendMessageTime = createInput.SendMessageTime ?? default;

            if (entity.Id == Guid.Empty && CurrentUser.Id.HasValue)
            {
                entity.UserId = CurrentUser.Id.Value;
            }

            return Task.FromResult(entity);
        }
    }
}
