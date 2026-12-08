using Volo.Abp.Modularity;

namespace Notes;

[DependsOn(
    typeof(NotesApplicationModule),
    typeof(NotesDomainTestModule)
)]
public class NotesApplicationTestModule : AbpModule
{

}
