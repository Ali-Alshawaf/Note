using Notes.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Notes.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(NotesEntityFrameworkCoreModule),
    typeof(NotesApplicationContractsModule)
)]
public class NotesDbMigratorModule : AbpModule
{
}
