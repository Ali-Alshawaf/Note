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

        var booksPermission = myGroup.AddPermission(NotesPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(NotesPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(NotesPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(NotesPermissions.Books.Delete, L("Permission:Books.Delete"));

        var authorsPermission = myGroup.AddPermission(NotesPermissions.Authors.Default, L("Permission:Authors"));
        authorsPermission.AddChild(NotesPermissions.Authors.Create, L("Permission:Authors.Create"));
        authorsPermission.AddChild(NotesPermissions.Authors.Edit, L("Permission:Authors.Edit"));
        authorsPermission.AddChild(NotesPermissions.Authors.Delete, L("Permission:Authors.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(NotesPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<NotesResource>(name);
    }
}
