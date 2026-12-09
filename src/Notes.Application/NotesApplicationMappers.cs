
using Notes.Notes;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using static Notes.Permissions.NotesPermissions;

namespace Notes;





[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class NoteToDtoMapper : MapperBase<Note, NoteDto>
{
    public override partial NoteDto Map(Note source);

    public override partial void Map(Note source, NoteDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
public partial class CreateUpdateNoteDtoToNoteMapper : MapperBase<CreateUpdateNoteDto, Note>
{
    public override partial Note Map(CreateUpdateNoteDto source);

    public override partial void Map(CreateUpdateNoteDto source, Note destination);
}

