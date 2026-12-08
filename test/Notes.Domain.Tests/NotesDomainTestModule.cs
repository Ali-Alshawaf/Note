using Volo.Abp.Modularity;

namespace Notes;

[DependsOn(
    typeof(NotesDomainModule),
    typeof(NotesTestBaseModule)
)]
public class NotesDomainTestModule : AbpModule
{

}
