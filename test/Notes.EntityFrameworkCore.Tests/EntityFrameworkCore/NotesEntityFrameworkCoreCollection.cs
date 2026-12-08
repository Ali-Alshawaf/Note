using Xunit;

namespace Notes.EntityFrameworkCore;

[CollectionDefinition(NotesTestConsts.CollectionDefinitionName)]
public class NotesEntityFrameworkCoreCollection : ICollectionFixture<NotesEntityFrameworkCoreFixture>
{

}
