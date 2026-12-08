using Microsoft.Extensions.Localization;
using Notes.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Notes;

[Dependency(ReplaceServices = true)]
public class NotesBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<NotesResource> _localizer;

    public NotesBrandingProvider(IStringLocalizer<NotesResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];

    public override string? LogoUrl => "~/images/logo/leptonxlite/logo-light-thumbnail.png";

    public override string? LogoIconUrl => "~/images/logo/leptonxlite/logo-dark-thumbnail.png";
}
