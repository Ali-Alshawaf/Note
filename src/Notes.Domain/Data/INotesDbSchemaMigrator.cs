using System.Threading.Tasks;

namespace Notes.Data;

public interface INotesDbSchemaMigrator
{
    Task MigrateAsync();
}
