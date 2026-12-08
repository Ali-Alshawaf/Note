using Volo.Abp.Modularity;

namespace Notes;

public abstract class NotesApplicationTestBase<TStartupModule> : NotesTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
