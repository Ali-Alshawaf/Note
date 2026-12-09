using Xunit;
using Notes.Notes;

namespace Notes.EntityFrameworkCore.Applications.Notes;

[Collection(NotesTestConsts.CollectionDefinitionName)]
public class EfCoreNotesAppService_Tests : NotesAppService_Tests<NotesEntityFrameworkCoreTestModule>
{

}