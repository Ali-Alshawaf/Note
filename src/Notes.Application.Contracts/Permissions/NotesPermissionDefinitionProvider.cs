using Notes.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Notes.Permissions;

public class NotesPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(NotesPermissions.GroupName);

        var notesPermission = myGroup.AddPermission(NotesPermissions.Notes.Default, L("Permission:Notes"));
        notesPermission.AddChild(NotesPermissions.Notes.Create, L("Permission:Notes.Create"));
        notesPermission.AddChild(NotesPermissions.Notes.Edit, L("Permission:Notes.Edit"));
        notesPermission.AddChild(NotesPermissions.Notes.Delete, L("Permission:Notes.Delete"));

        //var emailsPermission = myGroup.AddPermission(NotesPermissions.Emails.Default, L("Permission:Emails"));
        //emailsPermission.AddChild(NotesPermissions.Emails.Send, L("Permission:Emails.Send"));

        //Define your own permissions here. Example:
        //myGroup.AddPermission(NotesPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<NotesResource>(name);
    }
}
