using Notes.Samples;
using Xunit;

namespace Notes.EntityFrameworkCore.Domains;

[Collection(NotesTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<NotesEntityFrameworkCoreTestModule>
{

}
