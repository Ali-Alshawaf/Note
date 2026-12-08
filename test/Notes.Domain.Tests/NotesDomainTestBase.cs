using Volo.Abp.Modularity;

namespace Notes;

/* Inherit from this class for your domain layer tests. */
public abstract class NotesDomainTestBase<TStartupModule> : NotesTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
