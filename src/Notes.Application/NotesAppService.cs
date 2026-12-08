using Notes.Localization;
using Volo.Abp.Application.Services;

namespace Notes;

/* Inherit your application services from this class.
 */
public abstract class NotesAppService : ApplicationService
{
    protected NotesAppService()
    {
        LocalizationResource = typeof(NotesResource);
    }
}
