using Notes.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Notes.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class NotesController : AbpControllerBase
{
    protected NotesController()
    {
        LocalizationResource = typeof(NotesResource);
    }
}
