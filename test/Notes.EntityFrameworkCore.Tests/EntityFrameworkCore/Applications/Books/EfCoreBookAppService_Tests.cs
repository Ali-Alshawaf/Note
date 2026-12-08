using Notes.Books;
using Xunit;

namespace Notes.EntityFrameworkCore.Applications.Books;

[Collection(NotesTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<NotesEntityFrameworkCoreTestModule>
{

}