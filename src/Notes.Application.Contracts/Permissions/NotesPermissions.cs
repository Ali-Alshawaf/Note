namespace Notes.Permissions;

public static class NotesPermissions
{
    public const string GroupName = "Notes";


    public static class Notes
    {
        public const string Default = GroupName + ".Notes";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    //public static class Emails
    //{
    //    public const string Default = GroupName + ".Emails";
    //    public const string Delete = Default + ".Send";
    //}
    
    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";
}
