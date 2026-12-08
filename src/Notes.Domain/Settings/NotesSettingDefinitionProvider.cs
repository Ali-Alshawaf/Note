using Volo.Abp.Settings;

namespace Notes.Settings;

public class NotesSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(NotesSettings.MySetting1));
    }
}
