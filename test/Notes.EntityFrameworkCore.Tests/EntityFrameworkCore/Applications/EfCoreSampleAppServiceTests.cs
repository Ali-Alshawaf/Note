using Notes.Samples;
using Xunit;

namespace Notes.EntityFrameworkCore.Applications;

[Collection(NotesTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<NotesEntityFrameworkCoreTestModule>
{

}
