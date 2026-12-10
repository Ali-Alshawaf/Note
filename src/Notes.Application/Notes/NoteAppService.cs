using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;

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

        protected override async Task<Note> MapToEntityAsync(CreateUpdateNoteDto createInput)
        {
            var entity = await base.MapToEntityAsync(createInput);
            entity.SendMessageTime = createInput.SendMessageTime ?? default;
            entity.UserId = CurrentUser.Id
                ?? throw new AbpAuthorizationException("An authenticated user is required to create a note.");

            return entity;
        }

        protected override Task<Note> MapToEntityAsync(CreateUpdateNoteDto createInput, Note entity)
        {
            entity.Title = createInput.Title;
            entity.Content = createInput.Content;
            entity.IsSent = createInput.IsSent;
            entity.SendMessageTime = createInput.SendMessageTime ?? default;

            return Task.FromResult(entity);
        }
    }
}
